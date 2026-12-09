using System.Windows;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Features.HyperV.Views;
using Isolarium.App.Services;
using Isolarium.Core.Models;
using Isolarium.Core.Services;
using Isolarium.Core.Validation;

namespace Isolarium.App.Features.HyperV.Services;

/// <summary>WPF-Umsetzung der Hyper-V-Dialoge.</summary>
public sealed class HyperVDialogService(
    IHyperVService hyperV,
    NewVmRequestValidator validator,
    IFilePickerService filePicker) : IHyperVDialogService
{
    public DeleteVmAnswer? ConfirmDeleteVm(string vmName, bool isRunning, IReadOnlyList<string> diskFiles)
    {
        var window = new DeleteVmWindow(vmName, isRunning, diskFiles) { Owner = DialogService.Owner };
        return window.ShowDialog() == true ? new DeleteVmAnswer(window.DeleteDiskFiles) : null;
    }

    public Task<VirtualMachineInfo?> ShowNewVmDialogAsync(HostInfo host, IReadOnlyList<VirtualSwitchInfo> switches, IReadOnlyList<string> existingVmNames,
        string? systemImagePath = null, ForeignVmPreset? foreignPreset = null)
    {
        var viewModel = new NewVmViewModel(hyperV, validator, filePicker, host, switches, existingVmNames);
        if (systemImagePath is not null)
            viewModel.ApplySystemImagePreset(systemImagePath);
        if (foreignPreset is not null)
            viewModel.ApplyForeignVmPreset(foreignPreset);
        var window = new NewVmWindow(viewModel) { Owner = DialogService.Owner };
        var created = window.ShowDialog() == true ? viewModel.CreatedVm : null;
        return Task.FromResult(created);
    }
}
