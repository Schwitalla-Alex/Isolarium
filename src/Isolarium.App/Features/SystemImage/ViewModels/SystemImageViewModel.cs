using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Features.SystemImage.Services;
using Isolarium.App.Controls;
using Isolarium.App.Resources;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Checks;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.SystemImage;

namespace Isolarium.App.Features.SystemImage.ViewModels;

/// <summary>Abschnitte des Dialogs.</summary>
public enum SystemImagePhase
{
    /// <summary>Ziel wählen, Prüfungen ansehen.</summary>
    Prepare,

    /// <summary>Disk2vhd läuft.</summary>
    Running,

    /// <summary>Vorbei (fertig, abgebrochen oder Fehler).</summary>
    Finished,
}

/// <summary>ViewModel des Dialogs „Systemabbild erstellen“.</summary>
public sealed partial class SystemImageViewModel : ObservableObject
{
    public static string ConfirmTitle => AppStrings.SystemImage_Title;

    public static string ConfirmMessage => AppStrings.SystemImage_ConfirmMessage;

    private readonly SystemImageChecker _checker;
    private readonly IDisk2VhdLocator _locator;
    private readonly ISystemImageRunner _runner;
    private readonly IFilePickerService _filePicker;
    private readonly IDialogService _dialogs;
    private readonly ISystemImageShell _shell;
    private readonly SystemImageRegistry? _registry;

    private CancellationTokenSource? _pendingCheck;
    private int _checkVersion;
    private readonly object _checkGate = new();
    private SystemImageCheckReport? _report;
    private ISystemImageRun? _run;

    public SystemImageViewModel(SystemImageChecker checker, IDisk2VhdLocator locator, ISystemImageRunner runner,
        IFilePickerService filePicker, IDialogService dialogs, ISystemImageShell shell, DateTime today,
        SystemImageRegistry? registry = null)
    {
        _checker = checker;
        _locator = locator;
        _runner = runner;
        _filePicker = filePicker;
        _dialogs = dialogs;
        _shell = shell;
        _registry = registry;
        FileName = checker.DefaultFileName(today);
    }

    /// <summary>Wartezeit nach einer Eingabe, bevor neu geprüft wird.</summary>
    public TimeSpan CheckDelay { get; init; } = TimeSpan.FromMilliseconds(400);

    /// <summary>Abstand der Fortschrittsabfrage.</summary>
    public TimeSpan ProgressInterval { get; init; } = TimeSpan.FromSeconds(1);

    /// <summary>Gesetzt, wenn der Benutzer „VM aus diesem Abbild anlegen“ wählt.</summary>
    public string? VmFromImagePath { get; private set; }

    /// <summary>Wird ausgelöst, wenn der Dialog geschlossen werden soll.</summary>
    public event EventHandler? CloseRequested;

    // ---------------------------------------------------------------- Eingaben

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TargetPath), nameof(Disk2VhdHint))]
    public partial string TargetFolder { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TargetPath), nameof(Disk2VhdHint))]
    public partial string FileName { get; set; }

    public string TargetPath => string.IsNullOrWhiteSpace(TargetFolder) ? FileName.Trim() : Path.Combine(TargetFolder.Trim(), FileName.Trim());

    partial void OnTargetFolderChanged(string value) => ScheduleCheck();
    partial void OnFileNameChanged(string value) => ScheduleCheck();

    // ---------------------------------------------------------------- Prüfungen

    public ObservableCollection<CheckItemViewModel> Checks { get; } = [];
    public ObservableCollection<VolumeChoice> VolumesToInclude { get; } = [];
    public ObservableCollection<VolumeChoice> VolumesToExclude { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    public partial bool IsChecking { get; private set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyPropertyChangedFor(nameof(CheckSummary))]
    public partial bool HasCheckErrors { get; private set; } = true;

    [ObservableProperty]
    public partial bool IsDisk2VhdMissing { get; private set; }

    public string CheckSummary => HasCheckErrors
        ? AppStrings.SystemImage_Summary_Errors
        : AppStrings.SystemImage_Summary_Ok;

    /// <summary>Was in Disk2vhd einzustellen ist.</summary>
    public string Disk2VhdHint =>
        Loc.Format(AppStrings.SystemImage_Disk2VhdHint, ("path", TargetPath));

    private void ScheduleCheck()
    {
        if (Phase != SystemImagePhase.Prepare)
            return;
        _pendingCheck?.Cancel();
        var cts = _pendingCheck = new CancellationTokenSource();
        _ = DelayedCheckAsync(cts.Token);
    }

    private async Task DelayedCheckAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(CheckDelay, token);
        }
        catch (OperationCanceledException)
        {
            return; // Neue Eingabe – die spätere Prüfung zählt.
        }

        await RunChecksAsync();
    }

    /// <summary>
    /// Führt alle Prüfungen sofort aus (im Hintergrund – WMI und Shell brauchen etwas Zeit). Eine noch wartende
    /// verzögerte Prüfung entfällt.
    /// </summary>
    [RelayCommand]
    public Task RefreshChecksAsync()
    {
        _pendingCheck?.Cancel();
        return RunChecksAsync();
    }

    // Prüfungen können sich überlappen (Eingabe während einer laufenden Prüfung). Nur die neueste übernimmt ihr
    // Ergebnis und setzt IsChecking zurück – sonst überschriebe eine ältere, später fertige Prüfung das Ergebnis der
    // neueren (z. B. „Ordner fehlt“ für einen halb eingegebenen Pfad) und sperrte den Start bis zur nächsten Eingabe.
    private async Task RunChecksAsync()
    {
        int version;
        lock (_checkGate)
        {
            version = ++_checkVersion;
            IsChecking = true;
        }
        try
        {
            var request = new SystemImageRequest(TargetFolder ?? "", FileName ?? "");
            var report = await Task.Run(() => _checker.Run(request));
            if (version == _checkVersion)
                ApplyReport(report);
        }
        catch (Exception ex) when (ex is System.Management.ManagementException or System.Runtime.InteropServices.COMException or UnauthorizedAccessException or IOException)
        {
            if (version == _checkVersion)
            {
                Checks.Clear();
                Checks.Add(new CheckItemViewModel(new CheckResult(AppStrings.SystemImage_Checks, CheckStatus.Error, Loc.Format(AppStrings.SystemImage_ChecksFailed, ("error", ex.Message)))));
                HasCheckErrors = true;
            }
        }
        finally
        {
            lock (_checkGate)
            {
                if (version == _checkVersion)
                    IsChecking = false;
            }
        }
    }

    private void ApplyReport(SystemImageCheckReport report)
    {
        _report = report;
        Checks.Clear();
        foreach (var check in report.Checks)
            Checks.Add(new CheckItemViewModel(check));

        VolumesToInclude.Clear();
        VolumesToExclude.Clear();
        foreach (var volume in report.Volumes)
            (volume.Include ? VolumesToInclude : VolumesToExclude).Add(volume);

        IsDisk2VhdMissing = report.Disk2VhdPath is null;
        HasCheckErrors = report.HasErrors;
    }

    [RelayCommand(CanExecute = nameof(IsPreparing))]
    private void BrowseTargetFolder()
    {
        if (_filePicker.PickFolder(AppStrings.SystemImage_PickTargetFolder, TargetFolder) is { } folder)
            TargetFolder = folder;
    }

    [RelayCommand]
    private void InstallDisk2Vhd()
    {
        if (!_dialogs.Confirm(AppStrings.SystemImage_InstallTitle,
                Loc.Format(AppStrings.SystemImage_InstallMessage,
                    ("command", $"winget install --id {Disk2VhdLocator.WingetPackageId} --exact --source winget")),
                AppStrings.SystemImage_Install))
            return;

        try
        {
            _shell.StartWingetInstall(Disk2VhdLocator.WingetPackageId);
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
        }
    }

    [RelayCommand]
    private void OpenDownloadPage() => _shell.OpenUrl(Disk2VhdLocator.DownloadPage);

    [RelayCommand]
    private async Task ChooseDisk2VhdAsync()
    {
        var file = _filePicker.PickFile(AppStrings.SystemImage_PickDisk2Vhd,
            AppStrings.SystemImage_PickDisk2VhdFilter, _locator.CustomPath);
        if (file is null)
            return;
        _locator.CustomPath = file;
        await RefreshChecksAsync();
    }

    [RelayCommand]
    private void CopyTargetPath() => _shell.CopyToClipboard(TargetPath);

    // ---------------------------------------------------------------- Ablauf

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPreparing), nameof(IsRunning), nameof(IsFinished))]
    [NotifyCanExecuteChangedFor(nameof(StartCommand), nameof(CancelRunCommand), nameof(BrowseTargetFolderCommand))]
    public partial SystemImagePhase Phase { get; private set; } = SystemImagePhase.Prepare;

    public bool IsPreparing => Phase == SystemImagePhase.Prepare;
    public bool IsRunning => Phase == SystemImagePhase.Running;
    public bool IsFinished => Phase == SystemImagePhase.Finished;

    [ObservableProperty]
    public partial string? StateText { get; private set; }

    [ObservableProperty]
    public partial string? ProgressText { get; private set; }

    [ObservableProperty]
    public partial double ProgressPercent { get; private set; }

    [ObservableProperty]
    public partial bool IsProgressIndeterminate { get; private set; } = true;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CancelRunCommand))]
    public partial bool IsCancelRequested { get; private set; }

    [ObservableProperty]
    public partial string? ResultText { get; private set; }

    [ObservableProperty]
    public partial bool IsSuccess { get; private set; }

    /// <summary>VHDX, aus der eine VM angelegt werden kann (nach dem Lauf).</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateVmCommand))]
    public partial string? ResultVhdxPath { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string? ErrorMessage { get; set; }

    public bool HasError => ErrorMessage is not null;

    [ObservableProperty]
    public partial string? ErrorDetails { get; private set; }

    partial void OnErrorMessageChanged(string? value)
    {
        if (value is null)
            ErrorDetails = null;
    }

    private void ShowError(HyperVException ex)
    {
        ErrorMessage = ex.Message;
        ErrorDetails = ex.TechnicalDetails;
    }

    private bool CanStart() => IsPreparing && !IsChecking && !HasCheckErrors;

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync()
    {
        ErrorMessage = null;
        _pendingCheck?.Cancel();

        // Unmittelbar vor dem Start noch einmal prüfen – seit der letzten Prüfung kann sich etwas geändert haben.
        await RefreshChecksAsync();
        if (HasCheckErrors || _report?.Disk2VhdPath is not { } disk2Vhd)
            return;

        if (!_dialogs.Confirm(ConfirmTitle, ConfirmMessage, AppStrings.SystemImage_ConfirmStart, isDangerous: true))
            return;

        var expected = _report.Volumes.Where(v => v.Include).Sum(v => v.Volume.UsedBytes);
        ISystemImageRun? run;
        try
        {
            run = _runner.Start(disk2Vhd, TargetPath, expected);
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
            return;
        }

        if (run is null)
        {
            ErrorMessage = AppStrings.SystemImage_UacDeclined;
            return;
        }

        _run = run;
        IsCancelRequested = false;
        StateText = AppStrings.SystemImage_State_WaitingUacAndDisk2Vhd;
        Phase = SystemImagePhase.Running;
        _ = MonitorAsync();
    }

    private async Task MonitorAsync()
    {
        using var timer = new PeriodicTimer(ProgressInterval);
        do
        {
            UiLanguage.FollowDefaults(); // Sprachwechsel während des Laufs übernehmen
            if (UpdateProgress())
                return;
        }
        while (await timer.WaitForNextTickAsync());
    }

    /// <summary>Liest den Fortschritt einmal. True, wenn der Lauf vorbei ist.</summary>
    public bool UpdateProgress()
    {
        if (_run is null || Phase != SystemImagePhase.Running)
            return true;

        var p = _run.GetProgress();
        if (p.IsFinished)
        {
            Finish(p);
            return true;
        }

        StateText = IsCancelRequested ? AppStrings.SystemImage_State_Cancelling
            : p.State switch
            {
                null => AppStrings.SystemImage_State_WaitingUac,
                HelperState.Checking => AppStrings.SystemImage_State_Checking,
                _ when p.WrittenBytes == 0 => AppStrings.SystemImage_State_Open,
                _ => AppStrings.SystemImage_State_Writing,
            };

        IsProgressIndeterminate = p.Percent is null || p.WrittenBytes == 0;
        ProgressPercent = p.Percent ?? 0;
        ProgressText = p.WrittenBytes == 0 ? null
            : Loc.Format(AppStrings.SystemImage_ProgressText, ("written", DisplayFormat.Bytes(p.WrittenBytes)),
                ("expected", DisplayFormat.Bytes(p.ExpectedBytes)), ("percent", (int)Math.Round(p.Percent ?? 0)));
        return false;
    }

    private void Finish(SystemImageProgress p)
    {
        IsProgressIndeterminate = false;
        switch (p.State)
        {
            case HelperState.Failed:
                ErrorMessage = p.Message ?? AppStrings.SystemImage_Failed;
                ResultText = AppStrings.SystemImage_NoImage;
                break;
            case HelperState.Cancelled:
                ResultText = p.Message ?? AppStrings.SystemImage_Cancelled;
                break;
            default:
                // Disk2vhd ist beendet, aber der Hilfsprozess meldet ein Problem (z. B. Zustand nicht immer meldbar).
                if (p.Message is not null)
                    ErrorMessage = p.Message;
                if (p.WrittenBytes > 0)
                {
                    IsSuccess = true;
                    ProgressPercent = 100;
                    ResultVhdxPath = _run!.TargetPath;
                    Register(_run.TargetPath);
                    ResultText = Loc.Format(AppStrings.SystemImage_Done,
                        ("path", _run.TargetPath), ("size", DisplayFormat.Bytes(p.WrittenBytes)));
                }
                else
                {
                    ResultText = Loc.Format(AppStrings.SystemImage_NoFile, ("path", _run!.TargetPath));
                }

                break;
        }

        StateText = null;
        Phase = SystemImagePhase.Finished;
    }

    private bool CanCancelRun() => IsRunning && !IsCancelRequested;

    [RelayCommand(CanExecute = nameof(CanCancelRun))]
    private void CancelRun()
    {
        if (_run is null)
            return;
        if (!_dialogs.Confirm(AppStrings.SystemImage_CancelTitle,
                AppStrings.SystemImage_CancelMessage, AppStrings.Common_Cancel, isDangerous: true))
            return;

        try
        {
            _run.Cancel();
            IsCancelRequested = true;
            StateText = AppStrings.SystemImage_State_Cancelling;
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
        }
    }

    [RelayCommand]
    private void ChooseOtherVhdx()
    {
        if (_filePicker.PickFile(AppStrings.SystemImage_PickVhdx, AppStrings.SystemImage_VhdxFilter, TargetPath) is { } file)
        {
            ResultVhdxPath = file;
            Register(file);
        }
    }

    /// <summary>Trägt das Abbild in die Liste des Hauptfensters ein (nur die Liste, die Datei bleibt unberührt).</summary>
    private void Register(string path)
    {
        try
        {
            _registry?.Add(path, DateTime.Now);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ErrorMessage = Loc.Format(AppStrings.SystemImage_RegisterFailed, ("error", ex.Message));
        }
    }

    [RelayCommand(CanExecute = nameof(CanCreateVm))]
    private void CreateVm()
    {
        VmFromImagePath = ResultVhdxPath;
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    private bool CanCreateVm() => ResultVhdxPath is not null;

    [RelayCommand]
    private void Close() => CloseRequested?.Invoke(this, EventArgs.Empty);

    /// <summary>Darf das Fenster geschlossen werden? Während Disk2vhd läuft nicht.</summary>
    public bool CanClose()
    {
        if (!IsRunning)
            return true;
        _dialogs.ShowInfo(ConfirmTitle,
            AppStrings.SystemImage_StillRunning);
        return false;
    }
}
