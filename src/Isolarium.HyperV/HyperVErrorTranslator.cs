using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.HyperV.Resources;

namespace Isolarium.HyperV;

/// <summary>Die für die Übersetzung relevanten Angaben eines PowerShell-Fehlers.</summary>
/// <param name="Category">ErrorCategory als Text, z. B. "PermissionDenied".</param>
/// <param name="ExceptionType">Kurzname des Ausnahmetyps, z. B. "CommandNotFoundException".</param>
/// <param name="Message">Originalmeldung (in der Sprache von Windows) bzw. bei eigenen Kennungen „Hvm.*“ nur die Daten.</param>
/// <param name="Details">Vollständiger technischer Text (Fehler-ID, Ausnahmekette …) für "Details anzeigen".</param>
/// <param name="ErrorId">
/// Sprachunabhängige Fehlerkennung: der erste Teil der FullyQualifiedErrorId, z. B. "AccessDenied", "InvalidState",
/// "OutOfMemory" (Kennungen der Hyper-V-Cmdlets) oder eine eigene Kennung der Skripte wie "Hvm.ImportIncompatible".
/// </param>
/// <param name="Codes">
/// Sprachunabhängige Fehlercodes aus der Ausnahmekette: HRESULTs, Win32-Fehler und Fehlercodes der Hyper-V-Aufträge
/// (z. B. 32769 = Zugriff verweigert, 32775 = ungültiger Zustand, 32778 = zu wenig Arbeitsspeicher).
/// </param>
public sealed record PowerShellErrorInfo(
    string? Category,
    string? ExceptionType,
    string? Message,
    string? Details = null,
    string? ErrorId = null,
    IReadOnlyList<long>? Codes = null);

/// <summary>Ein Eintrag aus den Hyper-V-Ereignisprotokollen.</summary>
public sealed record HyperVEventEntry(DateTime Time, int Id, string Level, string LogName, string Message);

/// <summary>Hyper-V-Fehler mit den Rohdaten, damit er nachträglich um Ereignisse ergänzt werden kann.</summary>
public sealed class PowerShellHyperVException(string message, Exception? inner, string context, PowerShellErrorInfo error)
    : HyperVException(message, inner)
{
    public string Context { get; } = context;
    public PowerShellErrorInfo Error { get; } = error;
}

/// <summary>
/// Übersetzt technische Fehler von Hyper-V/PowerShell in verständliche Meldungen der Oberflächensprache.
/// Erkannt wird zuerst über sprachunabhängige Merkmale (eigene Kennungen der Skripte, Fehlerkennung der Cmdlets,
/// Kategorie, HRESULT/Fehlercodes); Meldungstexte werden nur als Rückfall ausgewertet – dann in Deutsch und Englisch
/// (siehe docs\Entscheidungen.md, „Erkennung von Fehlern unabhängig von der Windows-Sprache“).
/// </summary>
public static class HyperVErrorTranslator
{
    /// <summary>Eigene Fehlerkennungen der Skripte in <see cref="HyperVScripts"/> (Write-Error -ErrorId …).</summary>
    public static class ScriptErrors
    {
        public const string VmNotFound = "Hvm.VmNotFound";
        public const string CheckpointNotFound = "Hvm.CheckpointNotFound";
        public const string NoShutdownService = "Hvm.NoShutdownService";
        public const string FileExists = "Hvm.FileExists";
        public const string ImportIncompatible = "Hvm.ImportIncompatible";
    }

    /// <summary>Ereignis 18072 (Hyper-V-VMMS): „VM mit diesem Bezeichner ist bereits vorhanden“.</summary>
    public const int EventDuplicateVmId = 18072;

    public static string AccessDenied => HyperVStrings.Error_AccessDenied;

    public static string ModuleMissing => HyperVStrings.Error_ModuleMissing;

    public static string NoShutdownService => HyperVStrings.Error_NoShutdownService;

    public static string NotEnoughMemory => HyperVStrings.Error_NotEnoughMemory;

    public static string NotFound => HyperVStrings.Error_NotFound;

    public static string AlreadyExists => HyperVStrings.Error_AlreadyExists;

    public static string InvalidState => HyperVStrings.Error_InvalidState;

    public static string FileAccessDenied => HyperVStrings.Error_FileAccessDenied;

    // Fehlercodes (sprachunabhängig). Hyper-V-Aufträge melden die CIM-Rückgabewerte 32768 ff. oder ein HRESULT.
    private const long EAccessDenied = unchecked((int)0x80070005);
    private const long EOutOfMemory = unchecked((int)0x8007000E);
    private const long ENoSystemResources = unchecked((int)0x800705AA);
    private const long EAlreadyExists = unchecked((int)0x800700B7);
    private const long EFileExists = unchecked((int)0x80070050);

    private static readonly HashSet<long> AccessDeniedCodes = [EAccessDenied, 0x80070005, 5, 32769];
    private static readonly HashSet<long> MemoryCodes = [EOutOfMemory, 0x8007000E, ENoSystemResources, 0x800705AA, 8, 1450, 32778];
    private static readonly HashSet<long> AlreadyExistsCodes = [EAlreadyExists, 0x800700B7, EFileExists, 0x80070050, 80, 183];
    private const long InvalidStateCode = 32775;

    // HRESULTs, wie sie in Meldungen und Ereignissen als Text stehen – unabhängig von der Sprache.
    private static readonly string[] AccessDeniedHex = ["0x80070005"];
    private static readonly string[] MemoryHex = ["0x8007000E", "0x800705AA"];

    // Rückfall: Meldungstexte in Deutsch und Englisch (nur wenn kein Code vorhanden ist).
    private static readonly string[] AccessDeniedTerms =
        ["Zugriff verweigert", "Zugriff wurde verweigert", "erforderliche Berechtigung", "Access is denied", "access denied", "required permission"];

    private static readonly string[] MemoryTerms =
        ["nicht genügend Arbeitsspeicher", "nicht genügend Systemressourcen", "Nicht genügend Speicher",
         "Not enough memory", "Insufficient system resources", "not enough memory"];

    private static readonly string[] ShutdownServiceTerms =
        ["Integrationsdienst", "Herunterfahren-Integration", "integration service", "Shutdown Integration"];

    private static readonly string[] AlreadyExistsTerms = ["bereits vorhanden", "existiert bereits", "already exists"];

    private static readonly string[] InvalidStateTerms = ["Zustand", "Status", "state"];

    /// <summary>Erzeugt eine <see cref="HyperVException"/> aus Kontext ("Die VM konnte nicht gestartet werden.") und Ursache.</summary>
    public static PowerShellHyperVException Translate(string context, PowerShellErrorInfo error, Exception? inner = null)
    {
        var message = Loc.Format(HyperVStrings.Error_ContextAndReason, ("context", context), ("reason", GetReason(error)));
        return new PowerShellHyperVException(message, inner, context, error) { TechnicalDetails = error.Details ?? error.Message };
    }

    /// <summary>
    /// Ergänzt einen Fehler um Einträge aus den Hyper-V-Ereignisprotokollen. Dort steht oft die
    /// eigentliche Ursache (z. B. "Zugriff verweigert"), die das Cmdlet nicht weitergibt.
    /// </summary>
    public static HyperVException Enrich(PowerShellHyperVException ex, IReadOnlyList<HyperVEventEntry> events)
    {
        if (events.Count == 0)
            return ex;

        var reason = GetReason(ex.Error, events.Select(e => e.Message).ToList());
        var details = (ex.TechnicalDetails ?? "") + Environment.NewLine + Environment.NewLine
            + HyperVStrings.Details_EventLogHeading + Environment.NewLine
            + string.Join(Environment.NewLine, events.Select(e =>
                $"  {e.Time:HH:mm:ss}  [{e.Level} {e.Id}, {e.LogName}]{Environment.NewLine}    {e.Message.Replace(Environment.NewLine, Environment.NewLine + "    ")}"));

        return new PowerShellHyperVException(Loc.Format(HyperVStrings.Error_ContextAndReason, ("context", ex.Context), ("reason", reason)), ex.InnerException, ex.Context, ex.Error)
        {
            TechnicalDetails = details,
            EventIds = events.Select(e => e.Id).Distinct().ToList(),
        };
    }

    /// <summary>
    /// Ermittelt die verständliche Ursache. Liefert die Fehlermeldung selbst nichts Genaues,
    /// werden die Meldungen aus dem Ereignisprotokoll ausgewertet.
    /// </summary>
    public static string GetReason(PowerShellErrorInfo error, IReadOnlyList<string>? eventMessages = null)
    {
        var direct = GetDirectReason(error, out var isSpecific);
        if (isSpecific || eventMessages is not { Count: > 0 })
            return direct;

        var events = string.Join("\n", eventMessages);
        if (ContainsAny(events, AccessDeniedHex) || ContainsAny(events, AccessDeniedTerms))
            return FileAccessDenied;
        if (ContainsAny(events, MemoryHex) || ContainsAny(events, MemoryTerms))
            return NotEnoughMemory;

        // Der erste protokollierte Fehler ist meist der Auslöser.
        return Loc.Format(HyperVStrings.Error_HyperVReports, ("message", eventMessages[0].Trim()));
    }

    /// <summary>Sprachunabhängige Fehlerkennung aus der FullyQualifiedErrorId ("InvalidState,Microsoft.HyperV…" → "InvalidState").</summary>
    public static string? ErrorIdOf(string? fullyQualifiedErrorId)
    {
        if (string.IsNullOrWhiteSpace(fullyQualifiedErrorId))
            return null;
        var comma = fullyQualifiedErrorId.IndexOf(',');
        return (comma < 0 ? fullyQualifiedErrorId : fullyQualifiedErrorId[..comma]).Trim();
    }

    private static string GetDirectReason(PowerShellErrorInfo error, out bool isSpecific)
    {
        isSpecific = true;
        var message = error.Message?.Trim() ?? "";
        var category = error.Category ?? "";
        var id = error.ErrorId ?? "";
        var codes = error.Codes ?? [];

        // 1. Eigene Kennungen der Skripte: Die Meldung enthält nur die Daten, der Text kommt aus den Ressourcen.
        switch (id)
        {
            case ScriptErrors.VmNotFound:
                return HyperVStrings.Error_VmNotFound;
            case ScriptErrors.CheckpointNotFound:
                return HyperVStrings.Error_CheckpointNotFound;
            case ScriptErrors.NoShutdownService:
                return NoShutdownService;
            case ScriptErrors.FileExists:
                return Loc.Format(HyperVStrings.Error_FileExists, ("path", message));
            case ScriptErrors.ImportIncompatible:
                return Loc.Format(HyperVStrings.Error_ImportIncompatible, ("issues", Environment.NewLine + message));
        }

        // 2. Kennungen, Kategorien und Codes von PowerShell und Hyper-V.
        if (error.ExceptionType is "CommandNotFoundException")
            return ModuleMissing;

        if (category == "PermissionDenied" || id == "AccessDenied" || codes.Any(AccessDeniedCodes.Contains))
            return AccessDenied;

        if (id == "OutOfMemory" || codes.Any(MemoryCodes.Contains))
            return NotEnoughMemory;

        if (category == "ObjectNotFound" || id == "ObjectNotFound")
            return NotFound;

        if (category == "ResourceExists" || codes.Any(AlreadyExistsCodes.Contains))
            return AlreadyExists;

        if (id == "InvalidState" || codes.Contains(InvalidStateCode))
            return InvalidState;

        // 3. Rückfall über HRESULT im Text und Meldungstexte (Deutsch und Englisch).
        if (ContainsAny(message, AccessDeniedHex) || ContainsAny(message, AccessDeniedTerms))
            return AccessDenied;

        if (ContainsAny(message, ShutdownServiceTerms))
            return NoShutdownService;

        if (ContainsAny(message, MemoryHex) || ContainsAny(message, MemoryTerms))
            return NotEnoughMemory;

        if (ContainsAny(message, AlreadyExistsTerms))
            return AlreadyExists;

        if (category == "InvalidOperation" && ContainsAny(message, InvalidStateTerms))
            return InvalidState;

        isSpecific = false;
        return string.IsNullOrEmpty(message)
            ? HyperVStrings.Error_NoReason
            : Loc.Format(HyperVStrings.Error_HyperVReports, ("message", message));
    }

    private static bool ContainsAny(string text, params string[] parts) =>
        parts.Any(p => text.Contains(p, StringComparison.OrdinalIgnoreCase));
}
