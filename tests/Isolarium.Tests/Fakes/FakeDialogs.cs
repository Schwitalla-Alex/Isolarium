using Isolarium.App.Features.HyperV.Services;
using Isolarium.App.Services;
using Isolarium.Core.Models;
using Isolarium.Core.Services;

namespace Isolarium.Tests.Fakes;

/// <summary>Attrappe der allgemeinen Dialoge mit vorher festgelegten Antworten.</summary>
internal sealed class FakeDialogService : IDialogService
{
    public bool ConfirmAnswer { get; set; } = true;
    public string? TextAnswer { get; set; } = "Mein Checkpoint";
    public List<string> Confirmations { get; } = [];
    public List<string> Errors { get; } = [];

    public bool Confirm(string title, string message, string confirmText, bool isDangerous = false)
    {
        Confirmations.Add(title);
        ConfirmMessages.Add(message);
        return ConfirmAnswer;
    }

    public List<string> ConfirmMessages { get; } = [];

    /// <summary>Antwort auf Fehlermeldungen mit Auswahl (true = erste Schaltfläche, z. B. „Bearbeiten“).</summary>
    public bool ChoiceAnswer { get; set; }

    public bool ShowErrorWithChoice(string title, string message, string actionText, string closeText)
    {
        Errors.Add(message);
        return ChoiceAnswer;
    }

    public string? AskText(string title, string prompt, string defaultValue) => TextAnswer;
    public void ShowError(string title, string message) => Errors.Add(message);
    public List<string> Infos { get; } = [];
    public void ShowInfo(string title, string message) => Infos.Add(message);
}

/// <summary>Attrappe der Hyper-V-Dialoge.</summary>
internal sealed class FakeHyperVDialogService(FakeHyperVService hyperV) : IHyperVDialogService
{
    /// <summary>Antwort der Löschabfrage; null = Abbrechen.</summary>
    public DeleteVmAnswer? DeleteAnswer { get; set; } = new(false);
    public IReadOnlyList<string>? ShownDiskFiles { get; private set; }
    public bool? ShownIsRunning { get; private set; }

    /// <summary>Name der VM, die der Dialog "Neue VM" anlegt; null = Abbrechen.</summary>
    public string? NewVmName { get; set; }

    public DeleteVmAnswer? ConfirmDeleteVm(string vmName, bool isRunning, IReadOnlyList<string> diskFiles)
    {
        ShownDiskFiles = diskFiles;
        ShownIsRunning = isRunning;
        return DeleteAnswer;
    }

    public string? ShownSystemImagePath { get; private set; }

    public Isolarium.App.Features.HyperV.ViewModels.ForeignVmPreset? ShownForeignPreset { get; private set; }

    public Task<VirtualMachineInfo?> ShowNewVmDialogAsync(HostInfo host, IReadOnlyList<VirtualSwitchInfo> switches, IReadOnlyList<string> existingVmNames,
        string? systemImagePath = null, Isolarium.App.Features.HyperV.ViewModels.ForeignVmPreset? foreignPreset = null)
    {
        ShownSystemImagePath = systemImagePath;
        ShownForeignPreset = foreignPreset;
        return Task.FromResult(NewVmName is null ? null : hyperV.AddVm(NewVmName));
    }
}

internal sealed class FakeConsoleLauncher : IVmConsoleLauncher
{
    public List<string> Connected { get; } = [];
    public List<Guid> ConnectedIds { get; } = [];
    public void Connect(Guid vmId, string vmName) { ConnectedIds.Add(vmId); Connected.Add(vmName); }
}

internal sealed class FakeFilePicker : IFilePickerService
{
    public string? Folder { get; set; }
    public string? File { get; set; }
    public string? PickFolder(string title, string? initialFolder) => Folder;
    public string? PickFile(string title, string filter, string? initialPath) => File;
}
