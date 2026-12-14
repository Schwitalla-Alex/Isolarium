using System.Text.Json;
using System.Text.Json.Serialization;

namespace Isolarium.SystemImage;

/// <summary>Zustand des Hilfsprozesses, den er in die Statusdatei schreibt.</summary>
public enum HelperState
{
    /// <summary>Signatur wird geprüft.</summary>
    Checking,

    /// <summary>Disk2vhd läuft.</summary>
    Running,

    /// <summary>Disk2vhd wurde beendet (normal oder im eigenen Fenster abgebrochen).</summary>
    Exited,

    /// <summary>In der App abgebrochen; Disk2vhd beendet, unvollständige Datei gelöscht.</summary>
    Cancelled,

    /// <summary>Fehler (z. B. ungültige Signatur) – Disk2vhd wurde nicht gestartet.</summary>
    Failed,
}

/// <summary>
/// Inhalt der Statusdatei. Das Skript mit Administratorrechten schreibt keinen Text, sondern einen Grund
/// (<see cref="ElevatedHelperScript.Reasons"/>) und Angaben dazu; die Meldung bildet die App in ihrer Sprache.
/// </summary>
public sealed record HelperStatus(HelperState State, string? Message = null, int? ExitCode = null, string? Reason = null, string? Details = null)
{
    /// <summary>Meldung für die Anzeige (null, wenn es nichts zu melden gibt).</summary>
    public string? Describe() => Message ?? Reason switch
    {
        ElevatedHelperScript.Reasons.OpenFailed => Loc.Format(SystemImageStrings.Helper_OpenFailed, ("error", Details ?? "")),
        ElevatedHelperScript.Reasons.SignatureInvalid => Loc.Format(SystemImageStrings.Helper_SignatureInvalid,
            ("details", Loc.Format(SystemImageStrings.Signature_Invalid, ("reason", DescribeSignatureStatus(Details))))),
        ElevatedHelperScript.Reasons.NotMicrosoft => Loc.Format(SystemImageStrings.Helper_SignatureInvalid,
            ("details", Loc.Format(SystemImageStrings.Signature_NotMicrosoft, ("signer", Details ?? "")))),
        ElevatedHelperScript.Reasons.StartFailed => Loc.Format(SystemImageStrings.Helper_StartFailed,
            ("error", string.IsNullOrEmpty(Details) ? SystemImageStrings.Helper_ProcessNotStarted : Details)),
        ElevatedHelperScript.Reasons.Cancelled => SystemImageStrings.Helper_Cancelled,
        ElevatedHelperScript.Reasons.CancelledDeleted => SystemImageStrings.Helper_CancelledDeleted,
        ElevatedHelperScript.Reasons.CancelledDeleteFailed => Loc.Format(SystemImageStrings.Helper_CancelledDeleteFailed, ("error", Details ?? "")),
        _ => null,
    };

    /// <summary>Ergebnis von Get-AuthenticodeSignature (SignatureStatus) bzw. „NotEmbedded“ (nur Katalogsignatur).</summary>
    private static string DescribeSignatureStatus(string? status) => status switch
    {
        "NotSigned" or "NotEmbedded" => SystemImageStrings.Signature_Reason_NoSignature,
        "HashMismatch" => SystemImageStrings.Signature_Reason_Modified,
        "NotTrusted" => SystemImageStrings.Signature_Reason_UntrustedRoot,
        _ => Loc.Format(SystemImageStrings.Signature_Reason_Code, ("code", status ?? "?")),
    };
}

/// <summary>
/// Austausch zwischen der App (ohne Administratorrechte) und dem Skript mit Administratorrechten
/// (<see cref="ElevatedHelperScript"/>)
/// über einen Ordner je Lauf: „status.json“ schreibt der Hilfsprozess, „abbrechen“ legt die App an.
/// Ein Prozess ohne Administratorrechte kann einen erhöhten Prozess nicht beenden – daher die Datei.
/// </summary>
public static class HelperProtocol
{
    public const string StatusFileName = "status.json";
    public const string CancelFileName = "abbrechen";

    private static readonly JsonSerializerOptions JsonOptions = new() { Converters = { new JsonStringEnumConverter() } };

    public static string StatusFile(string runFolder) => Path.Combine(runFolder, StatusFileName);

    public static string CancelFile(string runFolder) => Path.Combine(runFolder, CancelFileName);

    /// <summary>Protokoll des Skripts mit Administratorrechten (nur bei Problemen vorhanden).</summary>
    public const string ErrorLogFileName = "fehler.log";

    public static string ErrorLogFile(string runFolder) => Path.Combine(runFolder, ErrorLogFileName);

    /// <summary>Letzte Zeile des Protokolls; null, wenn es keins gibt oder es nicht lesbar ist.</summary>
    public static string? ReadLastErrorLogLine(string runFolder)
    {
        try
        {
            var file = ErrorLogFile(runFolder);
            return File.Exists(file) ? File.ReadAllLines(file).LastOrDefault(l => l.Length > 0) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return ex.Message;
        }
    }

    /// <summary>Schreibt den Status atomar (erst Hilfsdatei, dann umbenennen).</summary>
    public static void WriteStatus(string runFolder, HelperStatus status)
    {
        var file = StatusFile(runFolder);
        var temp = file + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(status, JsonOptions));
        File.Move(temp, file, overwrite: true);
    }

    /// <summary>Liest den Status; null, wenn (noch) keiner da oder gerade nicht lesbar.</summary>
    public static HelperStatus? ReadStatus(string runFolder)
    {
        try
        {
            var file = StatusFile(runFolder);
            return File.Exists(file) ? JsonSerializer.Deserialize<HelperStatus>(File.ReadAllText(file), JsonOptions) : null;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
