using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.Core.Models;

namespace Isolarium.App.Features.Migration.Services;

/// <summary>Dialoge „Hyper-V-Export importieren“ und „Von VirtualBox/VMware übernehmen“ (in Tests eine Attrappe).</summary>
public interface IMigrationDialogService
{
    /// <summary>Ordner wählen, prüfen und importieren. Gibt die importierte VM zurück, sonst null.</summary>
    VirtualMachineInfo? ImportVm(HostInfo host, IReadOnlyList<VirtualSwitchInfo> switches, IReadOnlyList<string> existingVmNames);

    /// <summary>
    /// Datei wählen, prüfen und Platten umwandeln. Gibt die Vorgaben für „Neue VM“ zurück, sonst null
    /// (abgebrochen oder nichts gewählt).
    /// </summary>
    ForeignVmPreset? AdoptForeignVm(HostInfo host);
}
