using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.HyperV.Resources;

namespace Isolarium.HyperV;

/// <summary>Die für die Übersetzung relevanten Angaben eines PowerShell-Fehlers.</summary>
/// <param name="Category">ErrorCategory als Text, z. B. "PermissionDenied".</param>
/// <param name="ExceptionType">Kurzname des Ausnahmetyps, z. B. "CommandNotFoundException".</param>
/// <param name="Message">Originalmeldung.</param>
/// <param name="Details">Vollständiger technischer Text (Fehler-ID, Ausnahmekette …) für "Details anzeigen".</param>
public sealed record PowerShellErrorInfo(string? Category, string? ExceptionType, string? Message, string? Details = null);

/// <summary>Ein Eintrag aus den Hyper-V-Ereignisprotokollen.</summary>
public sealed record HyperVEventEntry(DateTime Time, int Id, string Level, string LogName, string Message);

/// <summary>Hyper-V-Fehler mit den Rohdaten, damit er nachträglich um Ereignisse ergänzt werden kann.</summary>
public sealed class PowerShellHyperVException(string message, Exception? inner, string context, PowerShellErrorInfo error)
    : HyperVException(message, inner)
{
    public string Context { get; } = context;
    public PowerShellErrorInfo Error { get; } = error;
}

/// <summary>Übersetzt technische Fehler von Hyper-V/PowerShell in verständliche Meldungen der Oberflächensprache.</summary>
public static class HyperVErrorTranslator
{
    public static string AccessDenied => HyperVStrings.Error_AccessDenied;

    public static string ModuleMissing => HyperVStrings.Error_ModuleMissing;

    public static string NoShutdownService => HyperVStrings.Error_NoShutdownService;

    public static string NotEnoughMemory => HyperVStrings.Error_NotEnoughMemory;

    public static string NotFound => HyperVStrings.Error_NotFound;

    public static string AlreadyExists => HyperVStrings.Error_AlreadyExists;

    public static string InvalidState => HyperVStrings.Error_InvalidState;

    public static string FileAccessDenied => HyperVStrings.Error_FileAccessDenied;

    private static readonly string[] AccessDeniedTerms =
        ["0x80070005", "Zugriff verweigert", "Access is denied", "Zugriff wurde verweigert", "erforderliche Berechtigung", "required permission"];

    private static readonly string[] MemoryTerms =
        ["nicht genügend Arbeitsspeicher", "Not enough memory", "nicht genügend Systemressourcen", "Insufficient system resources", "Nicht genügend Speicher"];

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

        return new PowerShellHyperVException(Loc.Format(HyperVStrings.Error_ContextAndReason, ("context", ex.Context), ("reason", reason)), ex.InnerException, ex.Context, ex.Error) { TechnicalDetails = details };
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
        if (ContainsAny(events, AccessDeniedTerms))
            return FileAccessDenied;
        if (ContainsAny(events, MemoryTerms))
            return NotEnoughMemory;

        // Der erste protokollierte Fehler ist meist der Auslöser.
        return Loc.Format(HyperVStrings.Error_HyperVReports, ("message", eventMessages[0].Trim()));
    }

    private static string GetDirectReason(PowerShellErrorInfo error, out bool isSpecific)
    {
        isSpecific = true;
        var message = error.Message?.Trim() ?? "";
        var category = error.Category ?? "";

        if (error.ExceptionType is "CommandNotFoundException")
            return ModuleMissing;

        if (category == "PermissionDenied" || ContainsAny(message, AccessDeniedTerms))
            return AccessDenied;

        if (ContainsAny(message, "Integrationsdienst", "integration service", "Shutdown Integration", "Herunterfahren-Integration"))
            return NoShutdownService;

        if (ContainsAny(message, MemoryTerms))
            return NotEnoughMemory;

        if (category == "ObjectNotFound")
            return NotFound;

        if (category == "ResourceExists" || ContainsAny(message, "already exists", "bereits vorhanden", "existiert bereits"))
            return AlreadyExists;

        if (category == "InvalidOperation" && ContainsAny(message, "state", "Zustand", "Status"))
            return InvalidState;

        isSpecific = false;
        return string.IsNullOrEmpty(message)
            ? HyperVStrings.Error_NoReason
            : Loc.Format(HyperVStrings.Error_HyperVReports, ("message", message));
    }

    private static bool ContainsAny(string text, params string[] parts) =>
        parts.Any(p => text.Contains(p, StringComparison.OrdinalIgnoreCase));
}
