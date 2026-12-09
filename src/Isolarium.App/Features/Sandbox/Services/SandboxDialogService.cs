using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.App.Features.Sandbox.Views;
using Isolarium.App.Services;
using Isolarium.Sandbox;

namespace Isolarium.App.Features.Sandbox.Services;

/// <summary>WPF-Umsetzung der Sandbox-Dialoge.</summary>
public sealed class SandboxDialogService(
    ISandboxService sandbox,
    SandboxEnvironmentProbe probe,
    IDriveInfoProvider drives,
    SandboxProfileStore profiles,
    ISandboxProfileDialogs dialogs,
    SandboxRunRegistry runs,
    IFilePickerService filePicker,
    IPathProbe paths) : ISandboxDialogService
{
    public string? AddExistingProfile()
    {
        var file = filePicker.PickFile("Vorhandenes Sandbox-Profil hinzufügen", "Windows-Sandbox-Konfiguration (*.wsb)|*.wsb", null);
        if (file is null)
            return null;
        var viewModel = new AddSandboxProfileViewModel(profiles, paths, file);
        var window = new AddSandboxProfileWindow(viewModel) { Owner = DialogService.Owner };
        return window.ShowDialog() == true ? viewModel.SavedName : null;
    }

    public string? ShowProfileDialog(string? profileName)
    {
        var viewModel = new SandboxProfileViewModel(sandbox, probe, drives, profiles, dialogs, runs, profileName);
        var window = new SandboxProfileWindow(viewModel) { Owner = DialogService.Owner };
        window.ShowDialog();
        // Auch nach einem gescheiterten „Speichern und starten“ ist das Profil gespeichert.
        return viewModel.SavedName;
    }
}

/// <summary>Kleine Dialoge des Sandbox-Profil-Dialogs.</summary>
public sealed class SandboxProfileDialogs(IFilePickerService filePicker, IDialogService dialogs) : ISandboxProfileDialogs
{
    public string? PickFolder(string? initialFolder) => filePicker.PickFolder("Ordner für die Sandbox freigeben", initialFolder);

    public DriveEntry? PickDrive(IReadOnlyList<DriveEntry> drives)
    {
        var window = new SandboxDrivePickerWindow(drives) { Owner = DialogService.Owner };
        return window.ShowDialog() == true ? window.SelectedDrive : null;
    }


    public bool Confirm(string title, string message, string confirmText, bool isDangerous = false) =>
        dialogs.Confirm(title, message, confirmText, isDangerous);

    public void ShowError(string title, string message) => dialogs.ShowError(title, message);
}
