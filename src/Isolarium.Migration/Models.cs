global using Isolarium.Core.Checks;

namespace Isolarium.Migration;

/// <summary>Firmware der Quell-VM; bestimmt die Hyper-V-Generation.</summary>
public enum FirmwareType
{
    Unknown,

    /// <summary>Klassisches BIOS → Generation 1.</summary>
    Bios,

    /// <summary>UEFI → Generation 2.</summary>
    Efi,
}

/// <summary>Betriebssystem im Gast (soweit aus der Konfiguration ablesbar).</summary>
public enum GuestOsFamily
{
    Unknown,
    Windows,
    Linux,
    Other,
}

/// <summary>Woher die Angaben stammen.</summary>
public enum ForeignSourceKind
{
    /// <summary>Konfiguration von VirtualBox (.vbox).</summary>
    VirtualBox,

    /// <summary>Konfiguration von VMware (.vmx).</summary>
    VMware,

    /// <summary>Exportformat OVF (.ovf, auch aus einer .ova).</summary>
    Ovf,

    /// <summary>Nur eine Festplattendatei ohne Konfiguration.</summary>
    DiskOnly,
}

/// <summary>Format einer Festplattendatei.</summary>
public enum DiskFormat
{
    Unknown,
    Vdi,
    Vmdk,
    Vhd,
    Vhdx,
}

/// <summary>Eine Festplatte der Quell-VM.</summary>
/// <param name="Path">Vollständiger Pfad der Datei (bei VMDK der Descriptor).</param>
/// <param name="CapacityBytes">Größe der virtuellen Platte; null = unbekannt.</param>
/// <param name="IsDifferencing">Differenzdatenträger (Snapshot): Inhalt hängt von einer Elternplatte ab.</param>
/// <param name="ParentHint">Hinweis auf die Elternplatte (z. B. aus parentFileNameHint).</param>
public sealed record ForeignDisk(
    string Path,
    DiskFormat Format,
    long? CapacityBytes = null,
    bool IsDifferencing = false,
    string? ParentHint = null)
{
    public string FileName => System.IO.Path.GetFileName(Path);

    /// <summary>False, wenn die Datei fehlt (nach dem Lesen der Kopfdaten gesetzt).</summary>
    public bool Exists { get; init; } = true;

    /// <summary>
    /// Belegter Platz der Quelle in Byte (bei VMDK alle Teildateien); null = unbekannt. Grundlage für
    /// die Platzprüfung, weil eine dynamische VHDX etwa so groß wird wie die belegten Daten.
    /// </summary>
    public long? FileSizeBytes { get; init; }

    /// <summary>Alle Dateien der Platte (bei VMDK Descriptor und Extents) – für die Sperrprüfung.</summary>
    public IReadOnlyList<string> AllFiles { get; init; } = [];
}

/// <summary>Was über die Quell-VM bekannt ist.</summary>
public sealed record ForeignVmInfo
{
    public required ForeignSourceKind Kind { get; init; }

    /// <summary>Die vom Benutzer gewählte Datei.</summary>
    public required string SourceFile { get; init; }

    /// <summary>Ausgewertete Konfigurationsdatei (.vbox, .vmx, .ovf); null = keine gefunden.</summary>
    public string? ConfigFile { get; init; }

    public string? Name { get; init; }
    public long? MemoryMB { get; init; }
    public int? ProcessorCount { get; init; }
    public FirmwareType Firmware { get; init; }
    public GuestOsFamily GuestOs { get; init; }

    /// <summary>Betriebssystem, wie es in der Konfiguration steht (z. B. „Windows10_64“).</summary>
    public string? GuestOsText { get; init; }

    /// <summary>Festplatten in Startreihenfolge: die erste ist die Startfestplatte.</summary>
    public IReadOnlyList<ForeignDisk> Disks { get; init; } = [];

    /// <summary>Hinweise auf Snapshots in der Quelle (leer = keine gefunden).</summary>
    public IReadOnlyList<string> SnapshotHints { get; init; } = [];

    /// <summary>Hinweise beim Lesen (z. B. Platte in der Konfiguration nicht gefunden).</summary>
    public IReadOnlyList<string> ReadWarnings { get; init; } = [];

    /// <summary>VM im „gespeicherten Zustand“ (VirtualBox stateFile, VMware .vmss) statt heruntergefahren.</summary>
    public bool HasSavedState { get; init; }

    public bool HasSnapshots => SnapshotHints.Count > 0 || Disks.Any(d => d.IsDifferencing);

    /// <summary>Vorgeschlagene Generation: BIOS → 1, EFI → 2, unbekannt → null.</summary>
    public int? SuggestedGeneration => Firmware switch
    {
        FirmwareType.Bios => 1,
        FirmwareType.Efi => 2,
        _ => null,
    };
}

/// <summary>Fehler beim Lesen einer Quelle, mit verständlicher Meldung.</summary>
public sealed class MigrationException(string message, Exception? inner = null) : Exception(message, inner)
{
    public string? TechnicalDetails { get; init; }
}
