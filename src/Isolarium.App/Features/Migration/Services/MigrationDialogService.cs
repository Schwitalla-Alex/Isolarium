using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Features.Migration.ViewModels;
using Isolarium.App.Features.Migration.Views;
using Isolarium.App.Features.SystemImage.Services;
using Isolarium.App.Services;
using Isolarium.Core.Models;
using Isolarium.Core.Services;
using Isolarium.Migration;
using Isolarium.SystemImage;

namespace Isolarium.App.Features.Migration.Services;

/// <summary>WPF-Umsetzung der Dialoge für Import und Übernahme.</summary>
public sealed class MigrationDialogService(
    IHyperVService hyperV,
    ForeignVmAnalyzer analyzer,
    IForeignVmProbe probe,
    DiskConversionRunner converter,
    IQemuImgLocator locator,
    IFilePickerService filePicker,
    IDialogService dialogs,
    ISystemImageShell shell,
    SystemImageRegistry registry) : IMigrationDialogService
{
    public VirtualMachineInfo? ImportVm(HostInfo host, IReadOnlyList<VirtualSwitchInfo> switches, IReadOnlyList<string> existingVmNames)
    {
        var folder = filePicker.PickFolder("Ordner des Hyper-V-Exports wählen (enthält „Virtual Machines“)", null);
        if (folder is null)
            return null;
        var viewModel = new ImportVmViewModel(hyperV, host, switches, existingVmNames, folder);
        var window = new ImportVmWindow(viewModel) { Owner = DialogService.Owner };
        return window.ShowDialog() == true ? viewModel.ImportedVm : null;
    }

    public ForeignVmPreset? AdoptForeignVm(HostInfo host)
    {
        var file = filePicker.PickFile("VM von VirtualBox oder VMware wählen", ForeignVmAnalyzer.FileFilter, null);
        if (file is null)
            return null;
        using var viewModel = new AdoptForeignVmViewModel(analyzer, probe, converter, locator, filePicker, dialogs, shell, registry, host, file);
        var window = new AdoptForeignVmWindow(viewModel) { Owner = DialogService.Owner };
        return window.ShowDialog() == true ? viewModel.ResultPreset : null;
    }
}
