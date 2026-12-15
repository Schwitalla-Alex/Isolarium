using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Setup.Core.Resources;

namespace Isolarium.Setup.Core.ViewModels;

public enum WizardStep
{
    Welcome,
    SystemCheck,
    Folder,
    Options,
    Progress,
    Finished,
}

/// <summary>
/// Installationsassistent: Willkommen (mit Sprachauswahl) → Systemprüfung → Ordner → Optionen → Fortschritt → Fertig.
/// Bei einer vorhandenen Installation wird ein Update in deren Ordner durchgeführt. Die Systemprüfung verhindert die
/// Installation nie; die Aufnahme in die Gruppe „Hyper-V-Administratoren“ geschieht nur, wenn sie ausdrücklich gewählt
/// ist (Kästchen standardmäßig aus) – erst dann erscheint die UAC-Abfrage.
/// </summary>
public sealed partial class SetupWizardViewModel : ObservableObject
{
    private readonly InstallService _installService;
    private readonly IPathProvider _paths;
    private readonly IPayloadProvider _payload;
    private readonly IProcessService _processes;
    private readonly ISystemProbe _probe;
    private readonly IElevationService _elevation;
    private readonly IFolderPicker _folderPicker;
    private readonly ILicenseViewer _license;
    private readonly string _initialCulture;
    private readonly Action<CultureInfo> _applyCulture;
    private CancellationTokenSource? _cancel;

    public SetupWizardViewModel(InstallService installService, IPathProvider paths, IPayloadProvider payload,
        IProcessService processes, ISystemProbe probe, IElevationService elevation, IFolderPicker folderPicker,
        ILicenseViewer license, IReadOnlyList<string> availableCultures, CultureInfo startCulture,
        Action<CultureInfo>? applyCulture = null)
    {
        _installService = installService;
        _paths = paths;
        _payload = payload;
        _processes = processes;
        _probe = probe;
        _elevation = elevation;
        _folderPicker = folderPicker;
        _license = license;
        _applyCulture = applyCulture ?? UiLanguage.Apply;

        Languages = availableCultures.Select(c => new LanguageOption(c, UiLanguage.NativeName(c)))
            .OrderBy(o => o.NativeName, StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true))
            .ToList();
        _selectedLanguage = FindLanguage(startCulture) ?? Languages.First();
        _initialCulture = _selectedLanguage.Culture;
    }

    /// <summary>Das Fenster soll geschlossen werden.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Die Sprache wurde gewechselt – das Fenster baut seine Texte und die Schreibrichtung neu auf.</summary>
    public event EventHandler? LanguageChanged;

    // ------------------------------------------------------------------ Sprache

    public IReadOnlyList<LanguageOption> Languages { get; }

    [ObservableProperty]
    private LanguageOption _selectedLanguage;

    partial void OnSelectedLanguageChanged(LanguageOption value)
    {
        _applyCulture(CultureInfo.GetCultureInfo(value.Culture));
        if (CheckResult != null)
            CheckResult = SystemChecker.Evaluate(_probe);
        FolderError = _installService.ValidateInstallDirectory(InstallDirectory);
        OnPropertyChanged(string.Empty);
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    private LanguageOption? FindLanguage(CultureInfo culture) =>
        Languages.FirstOrDefault(l => l.Culture.Equals(culture.Name, StringComparison.OrdinalIgnoreCase))
        ?? Languages.FirstOrDefault(l => l.Culture.Equals(culture.TwoLetterISOLanguageName, StringComparison.OrdinalIgnoreCase));

    /// <summary>Für die App: nur eine bewusst andere Sprache als die von Windows vorgeschlagene.</summary>
    public string? LanguageForApp =>
        string.Equals(SelectedLanguage.Culture, _initialCulture, StringComparison.OrdinalIgnoreCase) ? null : SelectedLanguage.Culture;

    // ------------------------------------------------------------------ Zustand

    public string Version => _payload.Version;

    /// <summary>Version in Texten (für Handbuch-Bilder fest, siehe <see cref="ScreenshotValues"/>).</summary>
    private string ShownVersion => ScreenshotValues.Version(Version);

    public bool IsPayloadAvailable => _payload.IsAvailable;
    public string UserDataDirectory => _paths.UserDataDirectory;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsUpdate), nameof(IsDowngrade), nameof(InstalledVersion), nameof(UpdateText))]
    private ExistingInstallation? _existingInstallation;

    public bool IsUpdate => ExistingInstallation != null;
    public string? InstalledVersion => ExistingInstallation?.Manifest.Version;

    /// <summary>Installiert ist eine neuere Version als die des Setups.</summary>
    public bool IsDowngrade =>
        InstalledVersion != null && System.Version.TryParse(InstalledVersion, out var installed)
        && System.Version.TryParse(Version, out var offered) && installed > offered;

    public string WelcomeLead => Loc.Format(SetupStrings.Welcome_Lead, ("version", ShownVersion));

    public string UpdateText => IsUpdate
        ? Loc.Format(IsDowngrade ? SetupStrings.Welcome_DowngradeText : SetupStrings.Welcome_UpdateText,
            ("installed", ScreenshotValues.Version(InstalledVersion)), ("version", ShownVersion), ("folder", DisplayPath.Format(ExistingInstallation!.InstallDirectory)))
        : string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StepText), nameof(NextText), nameof(CanGoBack), nameof(CanGoNext), nameof(IsFinished), nameof(CanCancel))]
    [NotifyCanExecuteChangedFor(nameof(NextCommand), nameof(BackCommand))]
    private WizardStep _currentStep = WizardStep.Welcome;

    public int StepCount => Enum.GetValues<WizardStep>().Length;
    public string StepText => Loc.Format(SetupStrings.Wizard_Step, ("step", (int)CurrentStep + 1), ("count", StepCount));
    public bool IsFinished => CurrentStep == WizardStep.Finished;

    public string NextText => CurrentStep switch
    {
        WizardStep.Options => IsUpdate ? SetupStrings.Button_Update : SetupStrings.Button_Install,
        WizardStep.Finished => SetupStrings.Button_Finish,
        _ => SetupStrings.Button_Next,
    };

    // ------------------------------------------------------------------ Systemprüfung

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanJoinGroup), nameof(NeedsRelogon))]
    private SystemCheckResult? _checkResult;

    public bool CanJoinGroup => CheckResult?.CanJoinGroup == true;
    public bool NeedsRelogon => CheckResult?.NeedsRelogon == true;

    /// <summary>„Mich in die Gruppe aufnehmen“ – standardmäßig aus.</summary>
    [ObservableProperty]
    private bool _joinHyperVGroup;

    // ------------------------------------------------------------------ Ordner und Optionen

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGoNext))]
    [NotifyCanExecuteChangedFor(nameof(NextCommand))]
    private string _installDirectory = string.Empty;

    partial void OnInstallDirectoryChanged(string value) => FolderError = _installService.ValidateInstallDirectory(value);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGoNext))]
    [NotifyCanExecuteChangedFor(nameof(NextCommand))]
    private string? _folderError;

    public bool CanChangeFolder => !IsUpdate;

    [ObservableProperty] private bool _createMenuShortcut = true;
    [ObservableProperty] private bool _createDesktopShortcut = true;
    [ObservableProperty] private bool _launchAfterFinish = true;

    public string ActionText => IsUpdate
        ? Loc.Format(SetupStrings.Options_ActionUpdate, ("from", ScreenshotValues.Version(InstalledVersion)), ("to", ShownVersion))
        : Loc.Format(SetupStrings.Options_ActionNew, ("version", ShownVersion));

    public string UserDataKeptText => Loc.Format(SetupStrings.Options_UserDataKept, ("folder", DisplayPath.Format(UserDataDirectory)));

    public string GroupSummary => JoinHyperVGroup && CanJoinGroup ? SetupStrings.Options_GroupYes : SetupStrings.Options_GroupNo;

    // ------------------------------------------------------------------ Fortschritt

    [ObservableProperty] private int _progressPercent;
    [ObservableProperty] private string _statusMessage = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError), nameof(CanGoBack))]
    [NotifyCanExecuteChangedFor(nameof(BackCommand), nameof(RetryCommand))]
    private string? _errorMessage;

    public bool HasError => ErrorMessage != null;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanGoBack), nameof(CanCancel))]
    [NotifyCanExecuteChangedFor(nameof(BackCommand), nameof(RetryCommand), nameof(NextCommand))]
    private bool _isRunning;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GroupOutcomeText), nameof(HasGroupOutcome))]
    private GroupJoinOutcome _groupOutcome = GroupJoinOutcome.NotRequested;

    public bool HasGroupOutcome => GroupOutcome != GroupJoinOutcome.NotRequested;

    public string GroupOutcomeText => GroupOutcome switch
    {
        GroupJoinOutcome.Joined => SetupStrings.Finish_GroupJoined,
        GroupJoinOutcome.Cancelled => SetupStrings.Finish_GroupCancelled,
        GroupJoinOutcome.Failed => SetupStrings.Finish_GroupFailed,
        _ => string.Empty,
    };

    public string FinishedText => IsUpdate
        ? Loc.Format(SetupStrings.Finish_UpdateText, ("version", ShownVersion), ("folder", DisplayPath.Format(InstallDirectory)))
        : Loc.Format(SetupStrings.Finish_InstallText, ("version", ShownVersion), ("folder", DisplayPath.Format(InstallDirectory)));

    // ------------------------------------------------------------------ Ablauf

    /// <summary>Vorhandene Installation erkennen, Ordner vorbelegen, System prüfen.</summary>
    public void Initialize()
    {
        ExistingInstallation = _installService.FindExistingInstallation();
        InstallDirectory = ExistingInstallation?.InstallDirectory ?? _paths.DefaultInstallDirectory;
        CheckResult = SystemChecker.Evaluate(_probe);
        OnPropertyChanged(nameof(CanChangeFolder));
    }

    public bool CanGoNext => CurrentStep switch
    {
        WizardStep.Welcome => IsPayloadAvailable,
        WizardStep.SystemCheck => true,
        WizardStep.Folder => FolderError == null,
        WizardStep.Options => !IsRunning,
        WizardStep.Finished => true,
        _ => false,
    };

    public bool CanGoBack => CurrentStep is WizardStep.SystemCheck or WizardStep.Folder or WizardStep.Options
                             || (CurrentStep == WizardStep.Progress && HasError && !IsRunning);

    public bool CanCancel => CurrentStep != WizardStep.Finished && (CurrentStep != WizardStep.Progress || IsRunning || HasError);

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private async Task NextAsync()
    {
        switch (CurrentStep)
        {
            case WizardStep.Welcome:
                CurrentStep = WizardStep.SystemCheck;
                break;
            case WizardStep.SystemCheck:
                CurrentStep = WizardStep.Folder;
                break;
            case WizardStep.Folder:
                FolderError = _installService.ValidateInstallDirectory(InstallDirectory);
                if (FolderError == null)
                {
                    OnPropertyChanged(nameof(GroupSummary));
                    OnPropertyChanged(nameof(ActionText));
                    CurrentStep = WizardStep.Options;
                }
                break;
            case WizardStep.Options:
                await StartInstallationAsync();
                break;
            case WizardStep.Finished:
                Finish();
                break;
        }
    }

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private void Back()
    {
        ErrorMessage = null;
        CurrentStep = CurrentStep switch
        {
            WizardStep.SystemCheck => WizardStep.Welcome,
            WizardStep.Folder => WizardStep.SystemCheck,
            WizardStep.Options => WizardStep.Folder,
            WizardStep.Progress => WizardStep.Options,
            _ => CurrentStep,
        };
    }

    private bool CanRetry => HasError && !IsRunning;

    [RelayCommand(CanExecute = nameof(CanRetry))]
    private Task RetryAsync() => StartInstallationAsync();

    private async Task StartInstallationAsync()
    {
        ErrorMessage = null;
        IsRunning = true;
        ProgressPercent = 0;
        CurrentStep = WizardStep.Progress;
        _cancel = new CancellationTokenSource();

        var progress = new Progress<InstallProgress>(p =>
        {
            ProgressPercent = p.Percent;
            StatusMessage = p.Message;
        });

        try
        {
            await _installService.InstallAsync(new InstallOptions
            {
                InstallDirectory = InstallDirectory,
                CreateMenuShortcut = CreateMenuShortcut,
                CreateDesktopShortcut = CreateDesktopShortcut,
                AppLanguage = LanguageForApp,
            }, progress, _cancel.Token);

            // Gruppe nur auf ausdrücklichen Wunsch – erst jetzt erscheint die UAC-Abfrage
            if (JoinHyperVGroup && CanJoinGroup && _probe.UserSid is { } sid)
            {
                StatusMessage = SetupStrings.Progress_JoiningGroup;
                GroupOutcome = await Task.Run(() => _elevation.JoinHyperVAdministrators(sid));
            }

            OnPropertyChanged(nameof(FinishedText));
            CurrentStep = WizardStep.Finished;
        }
        catch (OperationCanceledException)
        {
            ErrorMessage = SetupStrings.Error_Cancelled;
        }
        catch (InstallException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorMessage = Loc.Format(SetupStrings.Error_Unexpected, ("error", ex.Message));
        }
        finally
        {
            IsRunning = false;
            _cancel.Dispose();
            _cancel = null;
        }
    }

    [RelayCommand]
    private void Browse()
    {
        if (IsUpdate)
            return;
        var picked = _folderPicker.PickFolder(NearestExisting(InstallDirectory));
        if (string.IsNullOrWhiteSpace(picked))
            return;

        // Gewählter Elternordner: Unterordner „Isolarium“ vorschlagen, wenn der Ordner selbst nicht geht
        var candidate = picked;
        if (_installService.ValidateInstallDirectory(candidate) != null)
        {
            var sub = Path.Combine(picked, Isolarium.Core.AppInfo.ProductName);
            if (_installService.ValidateInstallDirectory(sub) == null)
                candidate = sub;
        }
        InstallDirectory = candidate;
    }

    [RelayCommand]
    private void ResetFolder()
    {
        if (!IsUpdate)
            InstallDirectory = _paths.DefaultInstallDirectory;
    }

    [RelayCommand]
    private void ShowLicense() => _license.Show();

    /// <summary>„Fertig stellen“: Isolarium auf Wunsch starten und das Setup schließen.</summary>
    public void Finish()
    {
        if (CurrentStep == WizardStep.Finished && LaunchAfterFinish)
        {
            try
            {
                _processes.Start(Path.Combine(InstallDirectory, _paths.AppExecutableName), InstallDirectory);
            }
            catch (Exception)
            {
                // Start fehlgeschlagen – die Installation selbst ist trotzdem erfolgreich
            }
        }
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>„Abbrechen“: laufende Installation abbrechen, sonst das Setup schließen.</summary>
    [RelayCommand]
    private void Cancel()
    {
        if (IsRunning)
        {
            _cancel?.Cancel();
            return;
        }
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Darf das Fenster jetzt geschlossen werden? (Nicht während der Installation.)</summary>
    public bool CanClose => !IsRunning;

    /// <summary>Nächster vorhandener Ordner des Vorschlags (Startordner der Ordnerauswahl).</summary>
    internal static string? NearestExisting(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;
        try
        {
            var dir = Path.GetFullPath(path.Trim());
            while (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                dir = Path.GetDirectoryName(dir);
            return string.IsNullOrEmpty(dir) ? null : dir;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }
    }
}
