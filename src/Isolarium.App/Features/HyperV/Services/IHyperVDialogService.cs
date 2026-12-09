using Isolarium.Core.Models;

namespace Isolarium.App.Features.HyperV.Services;

/// <summary>Antwort der Sicherheitsabfrage beim Löschen einer VM.</summary>
public sealed record DeleteVmAnswer(bool DeleteDiskFiles);

/// <summary>Dialoge des Bereichs Hyper-V.</summary>
public interface IHyperVDialogService
{
    /// <summary>Sicherheitsabfrage zum Löschen. Null bei Abbruch.</summary>
    DeleteVmAnswer? ConfirmDeleteVm(string vmName, bool isRunning, IReadOnlyList<string> diskFiles);

    /// <summary>
    /// Zeigt den Dialog "Neue VM". Der Dialog legt die VM selbst an (Fehler bleiben im Dialog sichtbar).
    /// Gibt die angelegte VM zurück oder null bei Abbruch.
    /// </summary>
    /// <param name="systemImagePath">Optional: VHDX eines Systemabbilds – der Dialog startet dann mit den passenden Vorgaben.</param>
    /// <param name="foreignPreset">Optional: Vorgaben einer übernommenen VM (VirtualBox/VMware).</param>
    Task<VirtualMachineInfo?> ShowNewVmDialogAsync(HostInfo host, IReadOnlyList<VirtualSwitchInfo> switches, IReadOnlyList<string> existingVmNames,
        string? systemImagePath = null, ViewModels.ForeignVmPreset? foreignPreset = null);
}
