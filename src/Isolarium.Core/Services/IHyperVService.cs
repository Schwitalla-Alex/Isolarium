using Isolarium.Core.Models;

namespace Isolarium.Core.Services;

/// <summary>
/// Zugriff auf Hyper-V. Alle Methoden laufen asynchron im Hintergrund und werfen bei
/// Fehlern eine <see cref="HyperVException"/> mit deutscher Meldung.
/// </summary>
public interface IHyperVService
{
    Task<HostInfo> GetHostInfoAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VirtualMachineInfo>> GetVirtualMachinesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VirtualSwitchInfo>> GetSwitchesAsync(CancellationToken cancellationToken = default);

    Task StartAsync(Guid vmId, CancellationToken cancellationToken = default);

    /// <summary>Fährt das Gastsystem über den Integrationsdienst herunter.</summary>
    Task ShutDownAsync(Guid vmId, CancellationToken cancellationToken = default);

    /// <summary>Schaltet die VM hart aus (wie Stecker ziehen).</summary>
    Task TurnOffAsync(Guid vmId, CancellationToken cancellationToken = default);

    Task PauseAsync(Guid vmId, CancellationToken cancellationToken = default);

    Task ResumeAsync(Guid vmId, CancellationToken cancellationToken = default);

    Task<VirtualMachineInfo> CreateVirtualMachineAsync(NewVmRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Liefert die Festplattendateien der VM, die beim Löschen mit entfernt würden
    /// (angehängte Platten samt Checkpoint-Dateien *.avhdx).
    /// </summary>
    Task<IReadOnlyList<string>> GetDiskFilesAsync(Guid vmId, CancellationToken cancellationToken = default);

    /// <summary>Löscht die VM. Festplattendateien nur, wenn <paramref name="deleteDiskFiles"/> gesetzt ist.</summary>
    Task<DeleteVmResult> DeleteVirtualMachineAsync(Guid vmId, bool deleteDiskFiles, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CheckpointInfo>> GetCheckpointsAsync(Guid vmId, CancellationToken cancellationToken = default);

    Task CreateCheckpointAsync(Guid vmId, string name, CancellationToken cancellationToken = default);

    Task ApplyCheckpointAsync(Guid vmId, Guid checkpointId, CancellationToken cancellationToken = default);

    Task DeleteCheckpointAsync(Guid vmId, Guid checkpointId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Wandelt eine VHD in eine dynamisch wachsende VHDX um (Convert-VHD). Die Quelle wird nur gelesen;
    /// eine vorhandene Zieldatei wird nicht überschrieben.
    /// </summary>
    Task ConvertVhdAsync(string sourcePath, string targetPath, CancellationToken cancellationToken = default);

    /// <summary>Prüft einen Hyper-V-Export mit Compare-VM, ohne etwas zu importieren.</summary>
    Task<ImportPreview> CompareImportAsync(ImportVmRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Importiert einen Hyper-V-Export (Compare-VM, Entscheidungen zu den Netzwerkkarten anwenden,
    /// Import-VM, ggf. umbenennen). Lässt sich nicht sinnvoll abbrechen.
    /// </summary>
    Task<VirtualMachineInfo> ImportVirtualMachineAsync(ImportVmRequest request, CancellationToken cancellationToken = default);
}
