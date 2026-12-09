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

/// <summary>Inhalt der Statusdatei.</summary>
public sealed record HelperStatus(HelperState State, string? Message = null, int? ExitCode = null);

/// <summary>
/// Austausch zwischen der App (ohne Administratorrechte) und dem Hilfsprozess (mit Administratorrechten)
/// über einen Ordner je Lauf: „status.json“ schreibt der Hilfsprozess, „abbrechen“ legt die App an.
/// Ein Prozess ohne Administratorrechte kann einen erhöhten Prozess nicht beenden – daher die Datei.
/// </summary>
public static class HelperProtocol
{
    /// <summary>Befehlszeilenschalter, mit dem die App sich selbst als Hilfsprozess startet.</summary>
    public const string Switch = "--systemabbild-helfer";

    public const string StatusFileName = "status.json";
    public const string CancelFileName = "abbrechen";

    private static readonly JsonSerializerOptions JsonOptions = new() { Converters = { new JsonStringEnumConverter() } };

    public static string StatusFile(string runFolder) => Path.Combine(runFolder, StatusFileName);

    public static string CancelFile(string runFolder) => Path.Combine(runFolder, CancelFileName);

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

    /// <summary>Befehlszeile für den Hilfsprozess.</summary>
    public static IReadOnlyList<string> BuildArguments(string runFolder, string disk2VhdPath, string targetPath) =>
        [Switch, runFolder, disk2VhdPath, targetPath];
}
