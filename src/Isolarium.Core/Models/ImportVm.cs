namespace Isolarium.Core.Models;

/// <summary>Wie ein Hyper-V-Export importiert wird.</summary>
public enum ImportMode
{
    /// <summary>
    /// Kopieren mit neuer ID (Import-VM -Copy -GenerateNewId): Dateien werden in die Zielordner
    /// kopiert, das Original bleibt unverändert. Sicherste Variante.
    /// </summary>
    CopyWithNewId,

    /// <summary>An Ort und Stelle registrieren (Import-VM -Register): Hyper-V nutzt die Dateien direkt.</summary>
    RegisterInPlace,
}

/// <summary>Was mit einer Netzwerkkarte der importierten VM geschieht.</summary>
public abstract record AdapterChoice
{
    /// <summary>Unverändert lassen (Switch gibt es auf diesem Host).</summary>
    public sealed record Keep : AdapterChoice;

    /// <summary>Mit diesem Switch verbinden.</summary>
    public sealed record Connect(string SwitchName) : AdapterChoice;

    /// <summary>Netzwerkkarte entfernen („Kein Netzwerk“).</summary>
    public sealed record Remove : AdapterChoice;

    /// <summary>Für den Skriptparameter: „keep:“, „connect:&lt;Switch&gt;“, „remove:“.</summary>
    public string ToToken() => this switch
    {
        Connect c => "connect:" + c.SwitchName,
        Remove => "remove:",
        _ => "keep:",
    };
}

/// <summary>Angaben für Compare-VM bzw. Import-VM.</summary>
public sealed record ImportVmRequest
{
    /// <summary>Konfigurationsdatei im Export (…\Virtual Machines\&lt;ID&gt;.vmcx).</summary>
    public required string ConfigPath { get; init; }

    public ImportMode Mode { get; init; } = ImportMode.CopyWithNewId;

    /// <summary>Ziel für Konfiguration, Checkpoints und Smart Paging (nur beim Kopieren).</summary>
    public string? VirtualMachinePath { get; init; }

    /// <summary>Ziel für die Festplatten (nur beim Kopieren).</summary>
    public string? VhdDestinationPath { get; init; }

    /// <summary>Entscheidung je Netzwerkkarte, in der Reihenfolge von <see cref="ImportPreview.Adapters"/>.</summary>
    public IReadOnlyList<AdapterChoice> Adapters { get; init; } = [];

    /// <summary>Neuer Name nach dem Import (null = Name aus dem Export).</summary>
    public string? NewName { get; init; }
}

/// <summary>Eine Netzwerkkarte der zu importierenden VM.</summary>
/// <param name="SwitchName">Switch laut Export (null = nicht verbunden).</param>
/// <param name="SwitchMissing">Den Switch gibt es auf diesem Host nicht.</param>
public sealed record ImportAdapter(int Index, string Name, string? SwitchName, bool SwitchMissing);

/// <summary>Ein Problem, das Compare-VM meldet.</summary>
/// <param name="AdapterIndex">Betroffene Netzwerkkarte (null = anderes Problem).</param>
public sealed record ImportIssue(long MessageId, string Message, int? AdapterIndex);

/// <summary>Ergebnis von Compare-VM: was importiert würde und welche Probleme es gibt.</summary>
public sealed record ImportPreview
{
    public required string Name { get; init; }
    public Guid Id { get; init; }
    public int Generation { get; init; }
    public IReadOnlyList<ImportAdapter> Adapters { get; init; } = [];
    public IReadOnlyList<ImportIssue> Issues { get; init; } = [];

    /// <summary>Probleme, die nicht über die Auswahl eines Switches lösbar sind.</summary>
    public IEnumerable<ImportIssue> OtherIssues => Issues.Where(i => i.AdapterIndex is null);
}
