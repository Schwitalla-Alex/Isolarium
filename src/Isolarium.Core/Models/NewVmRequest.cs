namespace Isolarium.Core.Models;

/// <summary>Wie die Festplatte der neuen VM bereitgestellt wird.</summary>
public enum DiskMode
{
    /// <summary>Neue dynamisch erweiterbare VHDX anlegen.</summary>
    New,

    /// <summary>Vorhandene VHDX anhängen.</summary>
    Existing,

    /// <summary>Keine Festplatte.</summary>
    None,
}

/// <summary>Vorlage für Secure Boot (nur Generation 2).</summary>
public enum SecureBootTemplate
{
    /// <summary>"MicrosoftWindows" – für Windows-Gäste.</summary>
    Windows,

    /// <summary>"MicrosoftUEFICertificateAuthority" – für viele Linux-Distributionen.</summary>
    UefiCertificateAuthority,
}

/// <summary>Alle Angaben, die zum Anlegen einer VM nötig sind.</summary>
public sealed record NewVmRequest
{
    public const long MegaByte = 1024L * 1024;
    public const long GigaByte = 1024L * MegaByte;

    public string Name { get; init; } = "";

    /// <summary>Basisordner; Hyper-V legt darin einen Unterordner mit dem VM-Namen an.</summary>
    public string Path { get; init; } = "";

    /// <summary>
    /// Konfiguration im Standardspeicherort von Hyper-V ablegen (New-VM ohne -Path).
    /// Nötig ohne Administratorrechte: In den Standardordner darf nur Hyper-V selbst schreiben,
    /// Mitglieder der Gruppe Hyper-V-Administratoren dürfen dort keinen Unterordner anlegen.
    /// </summary>
    public bool UseHostDefaultLocation { get; init; }

    /// <summary>Standardordner des Hosts für virtuelle Festplatten (gilt bei <see cref="UseHostDefaultLocation"/>).</summary>
    public string? HostDiskFolder { get; init; }
    public int Generation { get; init; } = 2;

    public long MemoryStartupMB { get; init; } = 2048;
    public bool DynamicMemory { get; init; }
    public long MemoryMinimumMB { get; init; } = 512;
    public long MemoryMaximumMB { get; init; } = 4096;

    public int ProcessorCount { get; init; } = 2;

    public DiskMode DiskMode { get; init; } = DiskMode.New;
    public int NewDiskSizeGB { get; init; } = 64;
    public string? ExistingDiskPath { get; init; }

    /// <summary>
    /// Weitere vorhandene Festplatten (z. B. bei einer übernommenen VM), angehängt nach der Startplatte –
    /// bei Generation 1 an einen SCSI-Controller, bei Generation 2 an den vorhandenen.
    /// </summary>
    public IReadOnlyList<string> AdditionalDiskPaths { get; init; } = [];

    /// <summary>Name des virtuellen Switches; null = Netzwerkkarte ohne Verbindung.</summary>
    public string? SwitchName { get; init; }

    /// <summary>
    /// True: die VM bekommt gar keine Netzwerkkarte („Kein Netzwerk“), <see cref="SwitchName"/> wird ignoriert.
    /// False: eine Netzwerkkarte, verbunden mit <see cref="SwitchName"/> oder nicht verbunden.
    /// </summary>
    public bool NoNetworkAdapter { get; init; }

    /// <summary>
    /// True: von einer ISO-Datei installieren (dann ist <see cref="IsoPath"/> Pflicht).
    /// False: bewusst ohne Installationsmedium anlegen.
    /// </summary>
    public bool InstallFromIso { get; init; }

    /// <summary>ISO-Datei als Installationsmedium (nur bei <see cref="InstallFromIso"/>).</summary>
    public string? IsoPath { get; init; }

    public bool SecureBoot { get; init; } = true;
    public SecureBootTemplate SecureBootTemplate { get; init; } = SecureBootTemplate.Windows;
    public bool EnableTpm { get; init; }

    /// <summary>
    /// Automatische Checkpoints von Hyper-V (bei jedem Start ein Checkpoint). Hyper-V schaltet sie
    /// für neue VMs von sich aus ein; diese App setzt den Wert immer ausdrücklich, Voreinstellung aus.
    /// </summary>
    public bool AutomaticCheckpoints { get; init; }

    /// <summary>Ordner der VM: &lt;Path&gt;\&lt;Name&gt;.</summary>
    public string GetVmFolder() => System.IO.Path.Combine(Path, Name);

    /// <summary>
    /// Pfad der neu anzulegenden VHDX: &lt;Path&gt;\&lt;Name&gt;\Virtual Hard Disks\&lt;Name&gt;.vhdx,
    /// beim Standardspeicherort &lt;HostDiskFolder&gt;\&lt;Name&gt;.vhdx.
    /// </summary>
    public string GetNewDiskPath() => UseHostDefaultLocation && !string.IsNullOrWhiteSpace(HostDiskFolder)
        ? System.IO.Path.Combine(HostDiskFolder, Name + ".vhdx")
        : System.IO.Path.Combine(GetVmFolder(), "Virtual Hard Disks", Name + ".vhdx");

    /// <summary>Vergleicht zwei Ordnerpfade (ohne Groß-/Kleinschreibung und abschließenden Backslash).</summary>
    public static bool IsSameFolder(string? a, string? b) =>
        !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b)
        && string.Equals(a.Trim().TrimEnd('\\', '/'), b.Trim().TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
}
