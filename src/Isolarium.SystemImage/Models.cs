global using Isolarium.Core.Checks;
global using Isolarium.Core.Localization;
global using Isolarium.SystemImage.Resources;

namespace Isolarium.SystemImage;

/// <summary>BitLocker-Zustand eines Laufwerks.</summary>
public enum BitLockerState
{
    /// <summary>Nicht ermittelbar.</summary>
    Unknown,

    /// <summary>Aus bzw. für das Laufwerk nicht möglich.</summary>
    Off,

    /// <summary>An (auch „angehalten“: die Daten sind weiter verschlüsselt).</summary>
    On,

    /// <summary>Wird gerade verschlüsselt.</summary>
    Encrypting,

    /// <summary>Wird gerade entschlüsselt.</summary>
    Decrypting,

    /// <summary>Schutz angehalten – die Daten auf dem Datenträger sind trotzdem verschlüsselt.</summary>
    Suspended,
}

/// <summary>Art eines Volumes für die Auswahl in Disk2vhd.</summary>
public enum VolumeRole
{
    /// <summary>Laufwerk mit Windows (C:).</summary>
    Windows,

    /// <summary>EFI-Systempartition bzw. „System-reserviert“ – zum Starten nötig.</summary>
    System,

    /// <summary>Windows-Wiederherstellungspartition (WinRE).</summary>
    Recovery,

    /// <summary>Weitere Partition auf dem Systemdatenträger (z. B. Hersteller-Wiederherstellung).</summary>
    OtherOnSystemDisk,

    /// <summary>Volume auf einem anderen Datenträger.</summary>
    OtherDisk,

    /// <summary>Virtuelles Laufwerk ohne Partition (z. B. Cloud-Speicher wie Google Drive).</summary>
    Virtual,
}

/// <summary>Ein Volume des Rechners, wie Disk2vhd es zur Auswahl anbietet.</summary>
public sealed record VolumeInfo
{
    /// <summary>Volume-Pfad („\?\Volume{…}\“).</summary>
    public string DeviceId { get; init; } = "";

    /// <summary>Laufwerksbuchstabe mit Doppelpunkt („C:“) oder null.</summary>
    public string? DriveLetter { get; init; }

    public string Label { get; init; } = "";
    public string FileSystem { get; init; } = "";
    public long CapacityBytes { get; init; }
    public long FreeBytes { get; init; }
    public long UsedBytes => Math.Max(0, CapacityBytes - FreeBytes);

    /// <summary>Nummer des Datenträgers; null bei Volumes ohne Partition (virtuelle Laufwerke).</summary>
    public int? DiskNumber { get; init; }

    /// <summary>GPT-Partitionstyp (ohne Klammern, klein) oder null.</summary>
    public string? GptType { get; init; }

    /// <summary>MBR-Partitionstyp oder null.</summary>
    public int? MbrType { get; init; }

    /// <summary>Partition ist die Systempartition (EFI bzw. „System-reserviert“).</summary>
    public bool IsSystemPartition { get; init; }

    /// <summary>Partition enthält das laufende Windows.</summary>
    public bool IsBootPartition { get; init; }
}

/// <summary>Ein Volume mit der Empfehlung, ob es in Disk2vhd angehakt werden soll.</summary>
public sealed record VolumeChoice(VolumeInfo Volume, VolumeRole Role, bool Include, string Reason)
{
    /// <summary>So erscheint das Volume in Disk2vhd: Buchstabe oder Bezeichnung, dazu die Größe.</summary>
    public string DisplayName =>
        (Volume.DriveLetter is { } l ? l + " " : "")
        + (Volume.Label.Length > 0 ? Volume.Label : SystemImageStrings.Volume_NoLabel)
        + $" – {Isolarium.Core.Formatting.DisplayFormat.Bytes(Volume.CapacityBytes)}"
        + (Volume.FileSystem.Length > 0 ? $", {Volume.FileSystem}" : "");

    /// <summary>Name für Screenreader – sonst liest die Liste im Systemabbild-Dialog den ganzen Datensatz vor.</summary>
    public override string ToString() => DisplayName;
}

/// <summary>Angaben zum Ziel des Abbilds.</summary>
public sealed record TargetInfo
{
    /// <summary>Wurzel des Ziellaufwerks („D:\“ bzw. „\server\freigabe\“).</summary>
    public string Root { get; init; } = "";
    public bool Exists { get; init; }
    public string FileSystem { get; init; } = "";
    public long FreeBytes { get; init; }

    /// <summary>Verbundenes Netzlaufwerk mit Buchstaben (im erhöhten Prozess nicht sichtbar).</summary>
    public bool IsMappedNetworkDrive { get; init; }

    /// <summary>UNC-Pfad (\server\freigabe).</summary>
    public bool IsUncPath { get; init; }
}

/// <summary>Wie der aktuelle Benutzer Administratorrechte bekommt.</summary>
public enum ElevationKind
{
    /// <summary>Prozess läuft bereits mit Administratorrechten.</summary>
    AlreadyElevated,

    /// <summary>Administrator mit Benutzerkontensteuerung: UAC-Abfrage mit „Ja“.</summary>
    ConsentPrompt,

    /// <summary>Standardbenutzer: UAC fragt nach Name und Kennwort eines Administrators.</summary>
    CredentialsPrompt,
}

/// <summary>Ergebnis der Signaturprüfung einer Programmdatei.</summary>
public sealed record SignatureResult(bool IsValidMicrosoftSignature, string Message, string? Signer = null);
