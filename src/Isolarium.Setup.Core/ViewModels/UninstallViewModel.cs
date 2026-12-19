using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Setup.Core.Resources;

namespace Isolarium.Setup.Core.ViewModels;

public enum UninstallStep
{
    Confirm,
    Progress,
    Finished,
}

/// <summary>
/// Deinstallation: Bestätigung (optional mit Löschen der Daten von Isolarium – standardmäßig aus, mit
/// Sicherheitsabfrage) → Fortschritt → Fertig. Virtuelle Maschinen, Festplatten und die Mitgliedschaft in der Gruppe
/// „Hyper-V-Administratoren“ bleiben immer unberührt. Für alle Benutzer entfernt eine erhöhte Instanz die
/// Programmdateien (UAC-Abfrage); die eigenen Daten löscht auf Wunsch diese Instanz ohne Administratorrechte – die
/// Daten anderer Benutzer bleiben.
/// </summary>
public sealed partial class UninstallViewModel(InstallService installService, IPathProvider paths,
    IAllUsersSetup? allUsers = null, bool forAllUsers = false) : ObservableObject
{
    /// <summary>Wird die Installation für alle Benutzer entfernt?</summary>
    public bool IsAllUsers { get; } = forAllUsers && allUsers != null;

    public event EventHandler? CloseRequested;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsConfirm), nameof(IsFinished))]
    private UninstallStep _currentStep = UninstallStep.Confirm;

    public bool IsConfirm => CurrentStep == UninstallStep.Confirm;
    public bool IsFinished => CurrentStep == UninstallStep.Finished;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsInstalled), nameof(InstallDirectory), nameof(ConfirmText))]
    [NotifyCanExecuteChangedFor(nameof(UninstallCommand))]
    private ExistingInstallation? _existingInstallation;

    public bool IsInstalled => ExistingInstallation != null;
    public string InstallDirectory => ExistingInstallation?.InstallDirectory ?? string.Empty;
    public string UserDataDirectory => paths.UserDataDirectory;

    public string ConfirmText => ExistingInstallation is { } e
        ? Loc.Format(IsAllUsers ? SetupStrings.Uninstall_ConfirmTextAllUsers : SetupStrings.Uninstall_ConfirmText,
            ("version", ScreenshotValues.Version(e.Manifest.Version)), ("folder", DisplayPath.Format(e.InstallDirectory)))
        : SetupStrings.Uninstall_NotFound;

    public string DeleteDataText => Loc.Format(SetupStrings.Uninstall_DeleteData, ("folder", DisplayPath.Format(UserDataDirectory)));

    public string ConfirmDeleteText => Loc.Format(SetupStrings.Uninstall_ConfirmDeleteText, ("folder", DisplayPath.Format(UserDataDirectory)));

    /// <summary>Sandbox-Profile, Abbild-Liste und Einstellungen mitlöschen – standardmäßig aus.</summary>
    [ObservableProperty]
    private bool _deleteUserData;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UninstallCommand))]
    private bool _isDeleteConfirmationVisible;

    [ObservableProperty] private int _progressPercent;
    [ObservableProperty] private string _statusMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    public bool HasError => ErrorMessage != null;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UninstallCommand), nameof(CloseCommand))]
    private bool _isRunning;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FinishedText), nameof(KeptDiskFiles), nameof(HasKeptDiskFiles))]
    private UninstallResult? _result;

    public string FinishedText => Result?.UserDataDeleted == true
        ? SetupStrings.Uninstall_FinishedWithData
        : Loc.Format(SetupStrings.Uninstall_FinishedKeepData, ("folder", DisplayPath.Format(UserDataDirectory)));

    public IReadOnlyList<string> KeptDiskFiles => Result?.KeptDiskFiles ?? [];
    public bool HasKeptDiskFiles => KeptDiskFiles.Count > 0;

    public void Initialize() => ExistingInstallation = IsAllUsers ? allUsers!.FindExisting() : installService.FindExistingInstallation();

    private bool CanUninstall => IsInstalled && !IsRunning && !IsDeleteConfirmationVisible;

    /// <summary>„Deinstallieren“: bei angehaktem Löschen erst die Sicherheitsabfrage zeigen.</summary>
    [RelayCommand(CanExecute = nameof(CanUninstall))]
    private Task UninstallAsync()
    {
        if (DeleteUserData)
        {
            IsDeleteConfirmationVisible = true;
            return Task.CompletedTask;
        }
        return RunAsync(deleteUserData: false);
    }

    /// <summary>Sicherheitsabfrage bestätigt: deinstallieren und Daten löschen.</summary>
    [RelayCommand]
    private Task ConfirmDeleteAsync()
    {
        if (!IsDeleteConfirmationVisible)
            return Task.CompletedTask;
        IsDeleteConfirmationVisible = false;
        return RunAsync(deleteUserData: true);
    }

    /// <summary>Sicherheitsabfrage abgebrochen: nichts passiert, die Auswahl bleibt.</summary>
    [RelayCommand]
    private void CancelDelete() => IsDeleteConfirmationVisible = false;

    private async Task RunAsync(bool deleteUserData)
    {
        ErrorMessage = null;
        IsRunning = true;
        CurrentStep = UninstallStep.Progress;

        var progress = new Progress<InstallProgress>(p =>
        {
            ProgressPercent = p.Percent;
            StatusMessage = p.Message;
        });

        try
        {
            Result = IsAllUsers
                ? await UninstallForAllUsersAsync(deleteUserData)
                : await installService.UninstallAsync(new UninstallOptions
                {
                    InstallDirectory = InstallDirectory,
                    DeleteUserData = deleteUserData,
                }, progress);
            CurrentStep = UninstallStep.Finished;
        }
        catch (InstallException ex)
        {
            ErrorMessage = ex.Message;
            CurrentStep = UninstallStep.Confirm;
        }
        catch (Exception ex)
        {
            ErrorMessage = Loc.Format(SetupStrings.Error_Unexpected, ("error", ex.Message));
            CurrentStep = UninstallStep.Confirm;
        }
        finally
        {
            IsRunning = false;
        }
    }

    /// <summary>Programmdateien über die erhöhte Instanz, danach die eigenen Daten ohne Administratorrechte.</summary>
    private async Task<UninstallResult> UninstallForAllUsersAsync(bool deleteUserData)
    {
        ProgressPercent = 10;
        StatusMessage = SetupStrings.Progress_WaitingForElevation;
        var code = await Task.Run(() => allUsers!.Uninstall());
        if (code != SetupExitCodes.Success)
            throw new InstallException(SetupExitCodes.Describe(code));

        IReadOnlyList<string> keptDisks = [];
        if (deleteUserData)
        {
            ProgressPercent = 90;
            StatusMessage = SetupStrings.Progress_RemovingUserData;
            keptDisks = await Task.Run(() => UserDataCleaner.Delete(paths.UserDataDirectory).KeptDiskFiles);
        }
        ProgressPercent = 100;
        StatusMessage = SetupStrings.Progress_Removed;
        return new UninstallResult { UserDataDeleted = deleteUserData, KeptDiskFiles = keptDisks };
    }

    private bool CanClose => !IsRunning;

    [RelayCommand(CanExecute = nameof(CanClose))]
    private void Close() => CloseRequested?.Invoke(this, EventArgs.Empty);

    public bool CanCloseWindow => !IsRunning;
}
