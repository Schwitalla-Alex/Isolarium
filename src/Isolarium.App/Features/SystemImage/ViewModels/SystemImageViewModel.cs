using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Features.SystemImage.Services;
using Isolarium.App.Controls;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Checks;
using Isolarium.Core.Formatting;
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
    public const string ConfirmTitle = "Systemabbild erstellen";

    public const string ConfirmMessage =
        "Bitte vor dem Start lesen:\n\n" +
        "• Das Abbild enthält ALLE Daten dieses Rechners – Dokumente, gespeicherte Kennwörter, Zertifikate – " +
        "und zwar unverschlüsselt. Die VHDX-Datei entsprechend schützen und nicht weitergeben.\n\n" +
        "• Auf einem Arbeitsrechner ist eine solche Kopie gegebenenfalls mit dem Arbeitgeber abzustimmen.\n\n" +
        "• Eine VM aus diesem Abbild hat denselben Computernamen und dieselbe Domänenmitgliedschaft wie dieser " +
        "Rechner. Sie darf deshalb nicht ins selbe Netzwerk wie dieser Rechner – die App legt sie ohne Netzwerk an.\n\n" +
        "• Die VHDX vor dem ersten Start der VM nicht auf diesem Rechner öffnen (Doppelklick bindet sie ein und " +
        "kann die Startkonfiguration verändern).\n\n" +
        "Danach erscheint eine UAC-Abfrage für den Abbild-Vorgang, und Disk2vhd öffnet sich.";

    private readonly SystemImageChecker _checker;
    private readonly IDisk2VhdLocator _locator;
    private readonly ISystemImageRunner _runner;
    private readonly IFilePickerService _filePicker;
    private readonly IDialogService _dialogs;
    private readonly ISystemImageShell _shell;
    private readonly SystemImageRegistry? _registry;

    private CancellationTokenSource? _pendingCheck;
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
        ? "Mindestens eine Prüfung ist fehlgeschlagen – „Starten“ ist gesperrt."
        : "Alle Pflichtprüfungen bestanden.";

    /// <summary>Was in Disk2vhd einzustellen ist.</summary>
    public string Disk2VhdHint =>
        "In Disk2vhd: „Use Vhdx“ und „Use Volume Shadow Copy“ anhaken, als „VHD File name“ " +
        $"„{TargetPath}“ eintragen (Button „Pfad kopieren“), nur die Volumes links anhaken und dann „Create“ wählen.";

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
            await RefreshChecksAsync();
        }
        catch (OperationCanceledException)
        {
            // Neue Eingabe – die spätere Prüfung zählt.
        }
    }

    /// <summary>Führt alle Prüfungen aus (im Hintergrund – WMI und Shell brauchen etwas Zeit).</summary>
    [RelayCommand]
    public async Task RefreshChecksAsync()
    {
        IsChecking = true;
        try
        {
            var request = new SystemImageRequest(TargetFolder ?? "", FileName ?? "");
            var report = await Task.Run(() => _checker.Run(request));
            ApplyReport(report);
        }
        catch (Exception ex) when (ex is System.Management.ManagementException or System.Runtime.InteropServices.COMException or UnauthorizedAccessException or IOException)
        {
            Checks.Clear();
            Checks.Add(new CheckItemViewModel(new CheckResult("Prüfungen", CheckStatus.Error, "Die Prüfungen ließen sich nicht ausführen: " + ex.Message)));
            HasCheckErrors = true;
        }
        finally
        {
            IsChecking = false;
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
        if (_filePicker.PickFolder("Zielordner für das Systemabbild wählen", TargetFolder) is { } folder)
            TargetFolder = folder;
    }

    [RelayCommand]
    private void InstallDisk2Vhd()
    {
        if (!_dialogs.Confirm("Disk2vhd installieren",
                "Disk2vhd gehört zur „Sysinternals Suite“ von Microsoft. Sie wird jetzt mit winget installiert:\n\n" +
                $"winget install --id {Disk2VhdLocator.WingetPackageId} --exact --source winget\n\n" +
                "Es öffnet sich ein Konsolenfenster. Bitte dort gegebenenfalls die Bedingungen der Quelle bestätigen. " +
                "Die Lizenzbedingungen von Disk2vhd erscheinen beim ersten Start von Disk2vhd.\n\n" +
                "Danach hier „Erneut prüfen“ wählen.",
                "Installieren"))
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
        var file = _filePicker.PickFile("Disk2vhd wählen",
            "Disk2vhd (disk2vhd*.exe)|disk2vhd*.exe|Programme (*.exe)|*.exe", _locator.CustomPath);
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

        if (!_dialogs.Confirm(ConfirmTitle, ConfirmMessage, "Verstanden – starten", isDangerous: true))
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
            ErrorMessage = "Die UAC-Abfrage wurde nicht bestätigt – es wurde nichts gestartet.";
            return;
        }

        _run = run;
        IsCancelRequested = false;
        StateText = "Warte auf die UAC-Abfrage und Disk2vhd …";
        Phase = SystemImagePhase.Running;
        _ = MonitorAsync();
    }

    private async Task MonitorAsync()
    {
        using var timer = new PeriodicTimer(ProgressInterval);
        do
        {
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

        StateText = IsCancelRequested ? "Wird abgebrochen …"
            : p.State switch
            {
                null => "Warte auf die UAC-Abfrage …",
                HelperState.Checking => "Signatur von Disk2vhd wird geprüft …",
                _ when p.WrittenBytes == 0 => "Disk2vhd ist geöffnet – bitte dort die Einstellungen vornehmen und „Create“ wählen.",
                _ => "Disk2vhd schreibt das Abbild …",
            };

        IsProgressIndeterminate = p.Percent is null || p.WrittenBytes == 0;
        ProgressPercent = p.Percent ?? 0;
        ProgressText = p.WrittenBytes == 0 ? null
            : $"{DisplayFormat.Bytes(p.WrittenBytes)} von ungefähr {DisplayFormat.Bytes(p.ExpectedBytes)} geschrieben (etwa {p.Percent:0} %)";
        return false;
    }

    private void Finish(SystemImageProgress p)
    {
        IsProgressIndeterminate = false;
        switch (p.State)
        {
            case HelperState.Failed:
                ErrorMessage = p.Message ?? "Der Abbild-Vorgang ist fehlgeschlagen.";
                ResultText = "Es wurde kein Abbild erstellt.";
                break;
            case HelperState.Cancelled:
                ResultText = p.Message ?? "Abgebrochen.";
                break;
            default:
                if (p.WrittenBytes > 0)
                {
                    IsSuccess = true;
                    ProgressPercent = 100;
                    ResultVhdxPath = _run!.TargetPath;
                    Register(_run.TargetPath);
                    ResultText = $"Disk2vhd ist beendet. Das Abbild liegt unter „{_run.TargetPath}“ ({DisplayFormat.Bytes(p.WrittenBytes)}). " +
                                 "Es ist vollständig, wenn Disk2vhd zuletzt „Completed“ gemeldet hat.";
                }
                else
                {
                    ResultText = $"Disk2vhd wurde geschlossen, unter „{_run!.TargetPath}“ liegt aber keine Datei. " +
                                 "Wurde in Disk2vhd ein anderer Pfad angegeben oder dort abgebrochen? Eine andere VHDX lässt sich mit „VHDX wählen …“ angeben.";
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
        if (!_dialogs.Confirm("Abbild abbrechen",
                "Disk2vhd wird beendet und die unvollständige Abbild-Datei gelöscht.", "Abbrechen", isDangerous: true))
            return;

        try
        {
            _run.Cancel();
            IsCancelRequested = true;
            StateText = "Wird abgebrochen …";
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
        }
    }

    [RelayCommand]
    private void ChooseOtherVhdx()
    {
        if (_filePicker.PickFile("Abbild (VHDX) wählen", "Virtuelle Festplatten (*.vhdx)|*.vhdx", TargetPath) is { } file)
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
            ErrorMessage = $"Das Abbild konnte nicht in die Liste eingetragen werden: {ex.Message}";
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
            "Das Abbild wird noch erstellt. Bitte warten, bis Disk2vhd fertig ist, oder vorher „Abbrechen“ wählen.");
        return false;
    }
}
