using System.Text.Json.Serialization;
using Isolarium.Sandbox.Resources;

namespace Isolarium.Sandbox;

/// <summary>Art eines Laufwerks auf diesem Rechner.</summary>
public enum DriveKind
{
    Unknown,

    /// <summary>Eingebaute Festplatte/SSD.</summary>
    Fixed,

    /// <summary>USB-Stick, Speicherkarte oder USB-Festplatte.</summary>
    Usb,

    /// <summary>CD/DVD/Blu-ray (immer nur lesbar).</summary>
    Optical,

    /// <summary>Verbundenes Netzlaufwerk (Laufwerksbuchstabe auf eine Server-Freigabe).</summary>
    Network,

    /// <summary>Virtuelles Laufwerk eines Programms (z. B. Google Drive) ohne Partition auf einem Datenträger.</summary>
    Virtual,
}

/// <summary>Was freigegeben wird.</summary>
public enum ShareKind
{
    /// <summary>Ein Ordner (auch auf einem Netzlaufwerk oder als UNC-Pfad).</summary>
    Folder,

    /// <summary>Ein ganzes Laufwerk; es erscheint in der Sandbox als Ordner auf dem Desktop.</summary>
    Drive,
}

/// <summary>
/// Eine Freigabe für die Sandbox. Neue Freigaben sind immer nur lesbar – Schreibzugriff gibt es
/// ausschließlich über <see cref="AllowWrite"/> (Häkchen im Dialog).
/// </summary>
public sealed record SandboxShare
{
    /// <summary>Pfad, wie ihn der Benutzer gewählt hat (z. B. „S:\Projekte“, „E:\“, „\\server\daten“).</summary>
    public required string Path { get; init; }

    /// <summary>False (Vorgabe): Die Sandbox darf nur lesen.</summary>
    public bool AllowWrite { get; init; }

    public ShareKind Kind { get; init; } = ShareKind.Folder;

    /// <summary>Art des Laufwerks, auf dem der Pfad liegt (beim Hinzufügen ermittelt).</summary>
    public DriveKind DriveKind { get; init; } = DriveKind.Unknown;

    /// <summary>Bezeichnung des Laufwerks (z. B. „Daten“, „Stick“), nur bei ganzen Laufwerken.</summary>
    public string? Label { get; init; }

    /// <summary>
    /// UNC-Pfad für Pfade auf einem Netzlaufwerk (z. B. „\\server\gruppe\Projekte“ für „S:\Projekte“).
    /// Windows Sandbox kennt die Laufwerksbuchstaben des Benutzers nicht, nur den UNC-Pfad.
    /// </summary>
    public string? NetworkPath { get; init; }

    /// <summary>Pfad, der der Sandbox als HostFolder übergeben wird.</summary>
    [JsonIgnore]
    public string HostFolder => NetworkPath ?? Path;

    /// <summary>True für UNC-Pfade und Pfade auf Netzlaufwerken.</summary>
    [JsonIgnore]
    public bool IsOnNetwork => DriveKind == DriveKind.Network || IsUncPath(Path);

    /// <summary>Laufwerksbuchstabe des Pfads (null bei UNC-Pfaden).</summary>
    [JsonIgnore]
    public char? DriveLetter => GetDriveLetter(Path);

    public static bool IsUncPath(string path) => path.Trim().StartsWith(@"\\", StringComparison.Ordinal);

    public static char? GetDriveLetter(string path)
    {
        var p = path.Trim();
        return p.Length >= 2 && p[1] == ':' && char.IsAsciiLetter(p[0]) ? char.ToUpperInvariant(p[0]) : null;
    }

    /// <summary>Ersetzt den Laufwerksbuchstaben durch den UNC-Pfad des Netzlaufwerks.</summary>
    public static string ToNetworkPath(string path, string driveUncPath)
    {
        var rest = path.Trim()[2..].TrimStart('\\', '/');
        var root = driveUncPath.TrimEnd('\\');
        return rest.Length == 0 ? root : root + "\\" + rest;
    }

    /// <summary>Text für die Art der Freigabe (für Liste und Meldungen).</summary>
    public static string KindText(DriveKind kind) => kind switch
    {
        DriveKind.Fixed => SandboxStrings.DriveKind_Fixed,
        DriveKind.Usb => SandboxStrings.DriveKind_Usb,
        DriveKind.Optical => SandboxStrings.DriveKind_Optical,
        DriveKind.Network => SandboxStrings.DriveKind_Network,
        DriveKind.Virtual => SandboxStrings.DriveKind_Virtual,
        _ => SandboxStrings.DriveKind_Other,
    };
}
