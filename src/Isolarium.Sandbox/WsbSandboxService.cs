using System.Text.Json;
using Isolarium.Sandbox.Resources;

namespace Isolarium.Sandbox;

/// <summary>
/// Steuert Windows Sandbox über die Befehlszeile wsb.exe. Fehlt wsb.exe, wird ersatzweise eine
/// temporäre .wsb-Datei geöffnet (dann ist der Status nur über die Prozesse erkennbar).
/// </summary>
public sealed class WsbSandboxService : ISandboxService
{
    /// <summary>Prozess des Sandbox-Fensters (Remotesitzung).</summary>
    public const string WindowProcess = "WindowsSandboxRemoteSession";

    /// <summary>Arbeitsspeicher-Prozess einer laufenden Sandbox.</summary>
    public const string RunningProcess = "vmmemWindowsSandbox";

    public static string AlreadyRunningMessage => SandboxStrings.Service_AlreadyRunning;

    /// <summary>Fehlercode von wsb.exe, wenn schon eine Sandbox läuft (CO_E_APPSINGLEUSE).</summary>
    private const string SingleUseCode = "0x800401F6";

    private readonly IProcessRunner _runner;
    private readonly string? _wsbPath;
    private readonly string? _legacyPath;

    public WsbSandboxService(IProcessRunner runner)
    {
        _runner = runner;
        _wsbPath = runner.FindExecutable("wsb.exe");
        _legacyPath = runner.FindExecutable("WindowsSandbox.exe");
    }

    public SandboxAvailability Availability =>
        _wsbPath is not null ? SandboxAvailability.Wsb
        : _legacyPath is not null ? SandboxAvailability.WsbFileOnly
        : SandboxAvailability.NotInstalled;

    public async Task<SandboxStatus> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var windowOpen = _runner.IsAnyProcessRunning(WindowProcess);
        if (_wsbPath is null)
        {
            var running = windowOpen || _runner.IsAnyProcessRunning(RunningProcess);
            return running ? new SandboxStatus(true, null, windowOpen) : SandboxStatus.NotRunning;
        }

        var result = await RunWsbAsync(["list", "--raw"], SandboxStrings.Service_StatusFailed, cancellationToken);
        var id = ParseListIds(result.Output).FirstOrDefault();
        return id is null ? SandboxStatus.NotRunning : new SandboxStatus(true, id, windowOpen);
    }

    public async Task StartAsync(SandboxSettings settings, CancellationToken cancellationToken = default)
    {
        if (Availability == SandboxAvailability.NotInstalled)
            throw new SandboxException(SandboxStrings.Service_NotInstalled);

        var status = await GetStatusAsync(cancellationToken);
        if (status.IsRunning)
            throw new SandboxException(AlreadyRunningMessage);

        var config = SandboxConfigBuilder.BuildXml(settings);

        if (_wsbPath is null)
        {
            // Ersatzweg: klassische .wsb-Datei öffnen; Windows Sandbox liest sie beim Start.
            var file = _runner.WriteTempFile("Sandbox.wsb", config);
            _runner.OpenWithShell(file);
            return;
        }

        var result = await _runner.RunAsync(_wsbPath, ["start", "--raw", "--config", config], cancellationToken);
        if (result.ExitCode != 0)
        {
            if (result.Combined.Contains(SingleUseCode, StringComparison.OrdinalIgnoreCase))
                throw new SandboxException(AlreadyRunningMessage) { TechnicalDetails = result.Combined };
            throw new SandboxException(StartErrorMessage(result.Combined))
            {
                TechnicalDetails = ExitCodeLine("wsb start", result.ExitCode) + Environment.NewLine + result.Combined
                                   + Environment.NewLine + Environment.NewLine + SandboxStrings.Details_Configuration
                                   + Environment.NewLine + config,
            };
        }

        var id = ParseStartId(result.Output)
                 ?? throw new SandboxException(SandboxStrings.Service_UnknownId)
                 {
                     TechnicalDetails = result.Combined,
                 };

        // „wsb start“ startet die Sandbox ohne Fenster – das Fenster öffnet „wsb connect“.
        await ConnectAsync(id, cancellationToken);
    }

    public async Task ConnectAsync(string id, CancellationToken cancellationToken = default)
    {
        if (_wsbPath is null)
            throw new SandboxException(SandboxStrings.Service_ConnectNeedsWsb);
        await RunWsbAsync(["connect", "--id", id], SandboxStrings.Service_ConnectFailed, cancellationToken);
    }

    public async Task StopAsync(string id, CancellationToken cancellationToken = default)
    {
        if (_wsbPath is null)
            throw new SandboxException(SandboxStrings.Service_StopNeedsWsb);
        await RunWsbAsync(["stop", "--id", id], SandboxStrings.Service_StopFailed, cancellationToken);
    }

    private async Task<ProcessResult> RunWsbAsync(string[] arguments, string message, CancellationToken cancellationToken)
    {
        ProcessResult result;
        try
        {
            result = await _runner.RunAsync(_wsbPath!, arguments, cancellationToken);
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            throw new SandboxException(message, ex) { TechnicalDetails = ex.Message };
        }

        if (result.ExitCode != 0)
            throw new SandboxException(message)
            {
                TechnicalDetails = ExitCodeLine("wsb " + string.Join(' ', arguments), result.ExitCode)
                                   + Environment.NewLine + result.Combined,
            };
        return result;
    }

    /// <summary>Zeile „Befehl – Exitcode n“ der technischen Details (Exitcode ohne Tausendertrenner).</summary>
    private static string ExitCodeLine(string command, int code) =>
        Isolarium.Core.Localization.Loc.Format(SandboxStrings.Details_ExitCode,
            ("command", command), ("code", code.ToString(System.Globalization.CultureInfo.InvariantCulture)));

    /// <summary>Verständliche Meldung zu bekannten Fehlercodes von „wsb start“.</summary>
    public static string StartErrorMessage(string output)
    {
        if (output.Contains("0x80070005", StringComparison.OrdinalIgnoreCase))
            return SandboxStrings.Service_StartAccessDenied;
        if (output.Contains("0x80070003", StringComparison.OrdinalIgnoreCase) || output.Contains("0x80070002", StringComparison.OrdinalIgnoreCase))
            return SandboxStrings.Service_StartNotFound;
        return SandboxStrings.Service_StartFailed;
    }

    /// <summary>Liest die IDs aus „wsb list --raw“ ({"WindowsSandboxEnvironments":[{"Id":"…"}]}).</summary>
    public static IReadOnlyList<string> ParseListIds(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("WindowsSandboxEnvironments", out var list) || list.ValueKind != JsonValueKind.Array)
                return [];
            return list.EnumerateArray()
                .Select(e => e.TryGetProperty("Id", out var id) ? id.GetString() : null)
                .OfType<string>()
                .Where(s => s.Length > 0)
                .ToList();
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Liest die ID aus „wsb start --raw“ ({"Id":"…"}).</summary>
    public static string? ParseStartId(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("Id", out var id) ? id.GetString() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
