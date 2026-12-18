using System.Management.Automation;
using System.Management.Automation.Runspaces;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.HyperV.Resources;
using Microsoft.PowerShell;

namespace Isolarium.HyperV;

/// <summary>
/// Führt PowerShell-Skripte im eingebetteten PowerShell 7 aus – immer im Hintergrund,
/// mit einem Pool vorbereiteter Runspaces, in denen das Hyper-V-Modul geladen ist.
/// </summary>
public sealed class PowerShellRunner : IDisposable
{
    private readonly Lazy<RunspacePool> _pool;

    /// <param name="functions">Zusätzliche Funktionen in jedem Runspace.</param>
    /// <param name="module">Modul, das jeder Runspace lädt (Tests: ein Modul, das es nicht gibt).</param>
    public PowerShellRunner(IEnumerable<SessionStateFunctionEntry>? functions = null, string module = "Hyper-V")
    {
        var functionList = functions?.ToList() ?? [];
        _pool = new Lazy<RunspacePool>(() => CreatePool(functionList, module), LazyThreadSafetyMode.ExecutionAndPublication);
    }

    private static RunspacePool CreatePool(IReadOnlyList<SessionStateFunctionEntry> functions, string module)
    {
        // Fehlt das Modul, gar nicht erst öffnen: Ein gescheitertes Open() lässt seinen Runspace-Thread (ReuseThread,
        // Vordergrund) zurück, auch nach Dispose() – die App lief dann nach dem Schließen unsichtbar weiter.
        if (!IsModuleInstalled(module))
            throw new RunspaceOpenModuleLoadException(module);

        var state = InitialSessionState.CreateDefault2();
        state.ExecutionPolicy = ExecutionPolicy.Bypass; // gilt nur für diese eingebettete Sitzung
        state.ThreadOptions = PSThreadOptions.ReuseThread;
        state.ImportPSModule(module);

        // Jeder Fehler bricht das Skript ab, damit kein halber Zustand unbemerkt bleibt.
        state.Variables.Add(new SessionStateVariableEntry("ErrorActionPreference", ActionPreference.Stop, "Fehler brechen ab"));
        state.Variables.Add(new SessionStateVariableEntry("ProgressPreference", ActionPreference.SilentlyContinue, "Keine Fortschrittsanzeige"));
        state.Variables.Add(new SessionStateVariableEntry("ConfirmPreference", ConfirmImpact.None, "Keine Rückfragen"));

        foreach (var function in functions)
            state.Commands.Add(function);

        var pool = RunspaceFactory.CreateRunspacePool(state);
        pool.SetMinRunspaces(1);
        pool.SetMaxRunspaces(4);
        OpenOrDispose(pool);
        return pool;
    }

    /// <summary>
    /// Liegt das Modul in einem Modulordner? Hyper-V installiert es unter
    /// <c>%SystemRoot%\System32\WindowsPowerShell\v1.0\Modules\Hyper-V</c>; dazu die Ordner aus <c>PSModulePath</c>.
    /// </summary>
    public static bool IsModuleInstalled(string module)
    {
        var folders = new List<string> { Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "Modules") };
        folders.AddRange((Environment.GetEnvironmentVariable("PSModulePath") ?? "")
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        return folders.Any(folder => Directory.Exists(Path.Combine(folder, module)));
    }

    /// <summary>
    /// Öffnet den Pool; scheitert das, wird er sofort entsorgt (der <see cref="Lazy{T}"/> merkt sich sonst nur die
    /// Ausnahme, <see cref="Dispose"/> erreicht den Pool nie). Zweite Absicherung: Den Runspace-Thread eines
    /// gescheiterten Open() beendet auch Dispose() nicht – deshalb prüft <see cref="IsModuleInstalled"/> vorher.
    /// </summary>
    public static void OpenOrDispose(RunspacePool pool)
    {
        try
        {
            pool.Open();
        }
        catch
        {
            pool.Dispose();
            throw;
        }
    }

    /// <summary>Öffnet den Runspace-Pool vorab, damit der erste echte Aufruf schnell ist.</summary>
    public Task WarmUpAsync() => Task.Run(() => _ = _pool.Value);

    /// <summary>
    /// Führt ein Skript aus. Fehler werden als <see cref="HyperVException"/> mit
    /// <paramref name="errorContext"/> als Einleitung gemeldet.
    /// </summary>
    public Task<IReadOnlyList<PSObject>> InvokeAsync(
        string script,
        IReadOnlyDictionary<string, object?>? parameters,
        string errorContext,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => Invoke(script, parameters, errorContext, cancellationToken), cancellationToken);

    private IReadOnlyList<PSObject> Invoke(
        string script,
        IReadOnlyDictionary<string, object?>? parameters,
        string errorContext,
        CancellationToken cancellationToken)
    {
        RunspacePool pool;
        try
        {
            pool = _pool.Value;
        }
        catch (Exception ex)
        {
            throw StartFailure(errorContext, ex);
        }

        using var ps = PowerShell.Create();
        ps.RunspacePool = pool;
        ps.AddScript(script, useLocalScope: true);
        if (parameters is not null)
        {
            foreach (var (name, value) in parameters)
                ps.AddParameter(name, value);
        }

        using var registration = cancellationToken.Register(() =>
        {
            try { ps.BeginStop(null, null); } catch { /* bereits beendet */ }
        });

        try
        {
            var results = ps.Invoke();

            if (ps.Streams.Error.Count > 0)
                throw ToException(errorContext, ps.Streams.Error[0], null);

            return results;
        }
        catch (PipelineStoppedException) when (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException(cancellationToken);
        }
        catch (RuntimeException ex)
        {
            throw ToException(errorContext, ex.ErrorRecord, ex);
        }
    }

    /// <summary>
    /// Fehler beim Öffnen des Runspace-Pools. Fehlt das Hyper-V-Modul (Hyper-V nicht aktiviert, z. B. in der
    /// Windows Sandbox), scheitert schon das Laden des Moduls – dann die verständliche Meldung dazu statt
    /// „PowerShell konnte nicht gestartet werden“.
    /// </summary>
    public static HyperVException StartFailure(string errorContext, Exception ex)
    {
        // Wegen ErrorActionPreference = Stop bricht der Modulfehler das Öffnen ab (ActionPreferenceStopException);
        // erkannt wird er sprachunabhängig an der Fehlerkennung „Modules_ModuleNotFound“.
        var moduleMissing = false;
        for (var e = ex; e is not null; e = e.InnerException)
        {
            moduleMissing |= e is RunspaceOpenModuleLoadException
                || (e is IContainsErrorRecord { ErrorRecord: { } record }
                    && record.FullyQualifiedErrorId?.StartsWith("Modules_ModuleNotFound", StringComparison.Ordinal) == true);
        }

        var message = moduleMissing
            ? Loc.Format(HyperVStrings.Error_ContextAndReason, ("context", errorContext), ("reason", HyperVErrorTranslator.ModuleMissing))
            : Loc.Format(HyperVStrings.Error_PowerShellStart, ("context", errorContext));
        return new HyperVException(message, ex) { TechnicalDetails = ex.Message };
    }

    private static HyperVException ToException(string context, ErrorRecord record, Exception? inner)
    {
        var message = record.ErrorDetails?.Message ?? record.Exception?.Message;
        var info = new PowerShellErrorInfo(
            record.CategoryInfo.Category.ToString(),
            record.Exception?.GetType().Name,
            message,
            BuildDetails(record, message),
            HyperVErrorTranslator.ErrorIdOf(record.FullyQualifiedErrorId),
            CollectCodes(record.Exception));
        return HyperVErrorTranslator.Translate(context, info, inner ?? record.Exception);
    }

    /// <summary>Allgemeines HRESULT von .NET-Ausnahmen (COR_E_EXCEPTION) – sagt nichts über die Ursache.</summary>
    private const int GenericHResult = unchecked((int)0x80131500);

    /// <summary>
    /// Sprachunabhängige Fehlercodes der Ausnahmekette: HRESULT (außer dem allgemeinen von .NET),
    /// „ErrorCode“ der Hyper-V-Aufträge (VirtualizationOperationFailedException) und „NativeErrorCode“ (Win32).
    /// </summary>
    public static IReadOnlyList<long> CollectCodes(Exception? exception)
    {
        var codes = new List<long>();
        for (var ex = exception; ex is not null; ex = ex.InnerException)
        {
            if (ex.HResult != 0 && ex.HResult != GenericHResult)
                codes.Add(ex.HResult);
            foreach (var name in new[] { "ErrorCode", "NativeErrorCode" })
            {
                var value = ex.GetType().GetProperty(name)?.GetValue(ex);
                if (value is not null && value.GetType().IsPrimitive && Convert.ToInt64(value) is var code and not 0)
                    codes.Add(code);
            }
        }

        return codes.Distinct().ToList();
    }

    /// <summary>Vollständiger technischer Text: Meldung, Fehler-ID, Befehl, Ausnahmekette.</summary>
    private static string BuildDetails(ErrorRecord record, string? message)
    {
        var text = new System.Text.StringBuilder();
        text.AppendLine(Loc.Format(HyperVStrings.Details_Message, ("message", message)));
        text.AppendLine(Loc.Format(HyperVStrings.Details_ErrorId, ("id", record.FullyQualifiedErrorId)));
        text.AppendLine(Loc.Format(HyperVStrings.Details_Category, ("category", record.CategoryInfo.ToString())));
        if (record.InvocationInfo?.MyCommand?.Name is { Length: > 0 } command)
            text.AppendLine(Loc.Format(HyperVStrings.Details_Command, ("command", command)));
        if (record.ErrorDetails?.RecommendedAction is { Length: > 0 } recommended)
            text.AppendLine(Loc.Format(HyperVStrings.Details_Recommendation, ("recommendation", recommended)));

        text.AppendLine(HyperVStrings.Details_Exceptions);
        for (var ex = record.Exception; ex is not null; ex = ex.InnerException)
        {
            text.Append($"  {ex.GetType().FullName}: {ex.Message}");
            // Hyper-V-Ausnahmen haben weitere aufschlussreiche Eigenschaften (Vorgang, Fehlercode).
            foreach (var name in new[] { "Operation", "ErrorCode" })
            {
                if (ex.GetType().GetProperty(name)?.GetValue(ex) is { } value)
                    text.Append($" | {name}={value}");
            }
            text.AppendLine();
        }

        return text.ToString().TrimEnd();
    }

    public void Dispose()
    {
        if (_pool.IsValueCreated)
            _pool.Value.Dispose();
    }
}
