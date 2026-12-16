using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Controls;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Features.SystemImage.Services;
using Isolarium.App.Resources;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Checks;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.Core.Models;
using Isolarium.Migration;
using Isolarium.SystemImage;

namespace Isolarium.App.Features.Migration.ViewModels;

/// <summary>Abschnitte des Dialogs „Von VirtualBox/VMware übernehmen“.</summary>
public enum AdoptPhase
{
    /// <summary>Quelle wird gelesen (bei .ova: entpackt).</summary>
    Analyzing,

    /// <summary>Werte prüfen und anpassen.</summary>
    Prepare,

    /// <summary>Platten werden umgewandelt.</summary>
    Converting,

    /// <summary>Quelle ließ sich nicht lesen.</summary>
    Failed,
}

/// <summary>
/// Dialog „Von VirtualBox/VMware übernehmen“: Quelle analysieren, prüfen, Platten in VHDX umwandeln.
/// Danach öffnet die Übersicht „Neue VM“ mit <see cref="ResultPreset"/>. Die Quelle wird nur gelesen.
/// </summary>
public sealed partial class AdoptForeignVmViewModel : ObservableObject, IDisposable
{
    private readonly ForeignVmAnalyzer _analyzer;
    private readonly IForeignVmProbe _probe;
    private readonly DiskConversionRunner _converter;
    private readonly IQemuImgLocator _locator;
    private readonly IFilePickerService _filePicker;
    private readonly IDialogService _dialogs;
    private readonly ISystemImageShell _shell;
    private readonly SystemImageRegistry _registry;
    private ForeignVmAnalysis? _analysis;
    private CancellationTokenSource? _conversion;
    private CancellationTokenSource? _pendingCheck;
    private int _checkVersion;
    // Prüfungen können sich überlappen (verzögerte Prüfung nach einer Eingabe, „Erneut prüfen“, Start). Nummer und
    // IsChecking gemeinsam unter dieser Sperre ändern: Nur die neueste Prüfung setzt IsChecking zurück – das muss auch
    // gelten, wenn die Fortsetzungen auf verschiedenen Threads laufen (Tests ohne SynchronizationContext).
    private readonly object _checkGate = new();

    public AdoptForeignVmViewModel(ForeignVmAnalyzer analyzer, IForeignVmProbe probe, DiskConversionRunner converter,
        IQemuImgLocator locator, IFilePickerService filePicker, IDialogService dialogs, ISystemImageShell shell,
        SystemImageRegistry registry, HostInfo host, string sourcePath)
    {
        _analyzer = analyzer;
        _probe = probe;
        _converter = converter;
        _locator = locator;
        _filePicker = filePicker;
        _dialogs = dialogs;
        _shell = shell;
        _registry = registry;
        SourcePath = sourcePath;
        TargetFolder = host.VirtualHardDiskPath;
    }

    /// <summary>Verzögerung, bevor nach einer Eingabe neu geprüft wird.</summary>
    public TimeSpan CheckDelay { get; init; } = TimeSpan.FromMilliseconds(400);

    public string SourcePath { get; }

    /// <summary>Anzeige, während die Quelle gelesen wird.</summary>
    public string ReadingText => Loc.Format(AppStrings.Adopt_Reading, ("path", SourcePath));

    public event EventHandler<bool>? CloseRequested;

    // ---------------------------------------------------------------- Zustand

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAnalyzing), nameof(IsPreparing), nameof(IsConverting), nameof(IsFailed), nameof(ShowDetails))]
    [NotifyCanExecuteChangedFor(nameof(StartCommand), nameof(CancelConversionCommand), nameof(BrowseTargetFolderCommand), nameof(CloseCommand))]
    public partial AdoptPhase Phase { get; private set; } = AdoptPhase.Analyzing;

    public bool IsAnalyzing => Phase == AdoptPhase.Analyzing;
    public bool IsPreparing => Phase == AdoptPhase.Prepare;
    public bool IsConverting => Phase == AdoptPhase.Converting;
    public bool IsFailed => Phase == AdoptPhase.Failed;
    public bool ShowDetails => Phase is AdoptPhase.Prepare or AdoptPhase.Converting;

    [ObservableProperty]
    public partial ForeignVmInfo? Info { get; private set; }

    /// <summary>Zusammenfassung der Quelle (je Zeile ein Wert).</summary>
    public ObservableCollection<string> SourceLines { get; } = [];

    public ObservableCollection<CheckItemViewModel> Checks { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    public partial string VmName { get; set; } = "";

    partial void OnVmNameChanged(string value)
    {
        VmNameError = ValidateName(value);
        ScheduleCheck();
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    public partial string? VmNameError { get; private set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    public partial string TargetFolder { get; set; }

    partial void OnTargetFolderChanged(string value) => ScheduleCheck();

    /// <summary>Gewählte Generation (null = noch nicht gewählt, Firmware unbekannt).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsGeneration1), nameof(IsGeneration2))]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    public partial int? Generation { get; set; }

    partial void OnGenerationChanged(int? value) => ScheduleCheck();

    public bool IsGeneration1 { get => Generation == 1; set { if (value) Generation = 1; } }
    public bool IsGeneration2 { get => Generation == 2; set { if (value) Generation = 2; } }

    /// <summary>Hinweis neben der Generationsauswahl.</summary>
    public string GenerationHint => Info?.SuggestedGeneration is { } g
        ? Loc.Format(AppStrings.Adopt_GenerationHint_Suggested, ("generation", g), ("firmware", Info.Firmware == FirmwareType.Efi ? "UEFI" : "BIOS"))
        : AppStrings.Adopt_GenerationHint_Unknown;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyPropertyChangedFor(nameof(CheckSummary))]
    public partial bool IsChecking { get; private set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyPropertyChangedFor(nameof(CheckSummary))]
    public partial ForeignVmCheckReport? Report { get; private set; }

    public string CheckSummary => IsChecking ? AppStrings.Adopt_Checking
        : Report is null ? ""
        : Report.HasErrors ? AppStrings.Adopt_Summary_Errors
        : Report.Checks.Any(c => c.Status == CheckStatus.Warning) ? AppStrings.Adopt_Summary_Warnings
        : AppStrings.Adopt_Summary_Ready;

    [ObservableProperty]
    public partial bool IsQemuMissing { get; private set; }

    [ObservableProperty]
    public partial double ProgressPercent { get; private set; }

    [ObservableProperty]
    public partial string? ProgressText { get; private set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CancelConversionCommand))]
    public partial bool IsCancelRequested { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string? ErrorMessage { get; private set; }

    public bool HasError => ErrorMessage is not null;

    [ObservableProperty]
    public partial string? ErrorDetails { get; private set; }

    /// <summary>Ergebnis: Vorgaben für „Neue VM“ (nach erfolgreicher Umwandlung).</summary>
    public ForeignVmPreset? ResultPreset { get; private set; }

    // ---------------------------------------------------------------- Analyse und Prüfung

    /// <summary>Quelle lesen, Werte übernehmen, erste Prüfung.</summary>
    public async Task LoadAsync()
    {
        try
        {
            _analysis = await _analyzer.AnalyzeAsync(SourcePath);
        }
        catch (MigrationException ex)
        {
            Fail(ex.Message, ex.TechnicalDetails);
            return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            Fail(Loc.Format(AppStrings.Adopt_ReadFailed, ("file", Path.GetFileName(SourcePath)), ("reason", ex.Message)), ex.ToString());
            return;
        }

        var info = _analysis.Info;
        Info = info;
        SourceLines.Clear();
        foreach (var line in Describe(info))
            SourceLines.Add(line);
        Generation = info.SuggestedGeneration;
        VmName = CleanName(info.Name ?? Path.GetFileNameWithoutExtension(SourcePath));
        OnPropertyChanged(nameof(GenerationHint));
        Phase = AdoptPhase.Prepare;
        await RefreshChecksAsync();
    }

    private void Fail(string message, string? details)
    {
        ErrorMessage = message;
        ErrorDetails = details;
        Phase = AdoptPhase.Failed;
    }

    public static IEnumerable<string> Describe(ForeignVmInfo info)
    {
        var kind = info.Kind switch
        {
            ForeignSourceKind.VirtualBox => "VirtualBox",
            ForeignSourceKind.VMware => "VMware",
            ForeignSourceKind.Ovf => Path.GetExtension(info.SourceFile).Equals(".ova", StringComparison.OrdinalIgnoreCase)
                ? AppStrings.Adopt_Kind_Ova
                : AppStrings.Adopt_Kind_Ovf,
            _ => AppStrings.Adopt_Kind_Disk,
        };
        yield return info.ConfigFile is { } c
            ? Loc.Format(AppStrings.Adopt_Line_SourceWithFile, ("kind", kind), ("file", Path.GetFileName(c)))
            : Loc.Format(AppStrings.Adopt_Line_Source, ("kind", kind));
        yield return Loc.Format(AppStrings.Adopt_Line_Memory,
            ("value", info.MemoryMB is { } mb ? DisplayFormat.Bytes(mb * 1024 * 1024) : AppStrings.Adopt_Unknown));
        yield return Loc.Format(AppStrings.Adopt_Line_Processors,
            ("value", info.ProcessorCount?.ToString(UiLanguage.FormatCulture) ?? AppStrings.Adopt_Unknown));
        yield return Loc.Format(AppStrings.Adopt_Line_Firmware,
            ("value", info.Firmware switch { FirmwareType.Efi => "UEFI", FirmwareType.Bios => "BIOS", _ => AppStrings.Adopt_Unknown }));
        var guest = info.GuestOs switch
        {
            GuestOsFamily.Windows => "Windows",
            GuestOsFamily.Linux => "Linux",
            GuestOsFamily.Other => AppStrings.Adopt_Guest_Other,
            _ => AppStrings.Adopt_Unknown,
        };
        yield return info.GuestOsText is { } os
            ? Loc.Format(AppStrings.Adopt_Line_GuestWithText, ("value", guest), ("os", os))
            : Loc.Format(AppStrings.Adopt_Line_Guest, ("value", guest));
        for (var i = 0; i < info.Disks.Count; i++)
        {
            var d = info.Disks[i];
            var details = (d.CapacityBytes, d.FileSizeBytes) switch
            {
                ({ } cap, { } used) => Loc.Format(AppStrings.Adopt_Disk_Both,
                    ("file", d.FileName), ("capacity", DisplayFormat.Bytes(cap)), ("used", DisplayFormat.Bytes(used))),
                ({ } cap, null) => Loc.Format(AppStrings.Adopt_Disk_Capacity, ("file", d.FileName), ("capacity", DisplayFormat.Bytes(cap))),
                (null, { } used) => Loc.Format(AppStrings.Adopt_Disk_Used, ("file", d.FileName), ("used", DisplayFormat.Bytes(used))),
                _ => d.FileName,
            };
            yield return i == 0
                ? Loc.Format(AppStrings.Adopt_Line_BootDisk, ("number", i + 1), ("details", details))
                : Loc.Format(AppStrings.Adopt_Line_Disk, ("number", i + 1), ("details", details));
        }
    }

    /// <summary>Zeichen, die in Dateinamen nicht erlaubt sind, ersetzen (VM-Name bestimmt die VHDX-Namen).</summary>
    public static string CleanName(string name)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return name.Trim().TrimEnd('.');
    }

    /// <summary>Höchste Länge des VM-Namens.</summary>
    public const int MaxNameLength = 100;

    public static string? ValidateName(string? name)
    {
        var n = name?.Trim() ?? "";
        if (n.Length == 0)
            return AppStrings.Adopt_Name_Empty;
        if (n.Length > MaxNameLength)
            return Loc.Format(AppStrings.Adopt_Name_TooLong, ("max", MaxNameLength));
        if (n.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || n.EndsWith('.'))
            return AppStrings.Adopt_Name_InvalidChars;
        return null;
    }

    private ForeignVmRequest Request => new(VmName.Trim(), TargetFolder?.Trim() ?? "", Generation);

    private void ScheduleCheck()
    {
        if (!IsPreparing)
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
            return;
        }

        await RunChecksAsync();
    }

    /// <summary>
    /// Prüft sofort. Eine noch wartende verzögerte Prüfung entfällt – sonst könnte sie nach dieser beginnen, wäre dann
    /// die neueste und ließe <see cref="IsChecking"/> nach dem Ende dieser Prüfung noch gesetzt.
    /// </summary>
    [RelayCommand]
    public Task RefreshChecksAsync()
    {
        _pendingCheck?.Cancel();
        return RunChecksAsync();
    }

    private async Task RunChecksAsync()
    {
        if (Info is not { } info || !IsPreparing)
            return;
        int version;
        lock (_checkGate)
        {
            version = ++_checkVersion;
            IsChecking = true;
        }
        try
        {
            var request = Request;
            ForeignVmCheckReport report;
            try
            {
                var env = await _probe.ProbeAsync(info, request);
                report = ForeignVmChecker.Check(info, request, env);
                if (version == _checkVersion)
                    IsQemuMissing = ForeignVmChecker.NeedsQemuImg(info) && env.QemuImgPath is null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                report = new ForeignVmCheckReport([new CheckResult(AppStrings.Migration_Checks, CheckStatus.Error,
                    Loc.Format(AppStrings.Adopt_ChecksFailed, ("reason", ex.Message)))]);
            }

            if (version != _checkVersion)
                return; // inzwischen neuere Prüfung gestartet
            Report = report;
            Checks.Clear();
            foreach (var check in report.Checks)
                Checks.Add(new CheckItemViewModel(check));
        }
        finally
        {
            // Auch bei einer Ausnahme: Die neueste Prüfung gibt den Start wieder frei; ältere lassen IsChecking stehen,
            // denn die neueste läuft dann noch (und setzt es selbst zurück).
            lock (_checkGate)
            {
                if (version == _checkVersion)
                    IsChecking = false;
            }
        }
    }

    // ---------------------------------------------------------------- Werkzeug

    [RelayCommand]
    private void InstallQemu()
    {
        if (!_dialogs.Confirm(AppStrings.Adopt_InstallQemu_Title,
                Loc.Format(AppStrings.Adopt_InstallQemu_Message,
                    ("command", $"winget install --id {QemuImgLocator.WingetPackageId} --exact --source winget")),
                AppStrings.Adopt_InstallQemu_Confirm))
            return;
        try
        {
            _shell.StartWingetInstall(QemuImgLocator.WingetPackageId);
        }
        catch (HyperVException ex)
        {
            ErrorMessage = ex.Message;
            ErrorDetails = ex.TechnicalDetails;
        }
    }

    [RelayCommand]
    private void OpenDownloadPage() => _shell.OpenUrl(QemuImgLocator.DownloadPage);

    [RelayCommand]
    private async Task ChooseQemuAsync()
    {
        var file = _filePicker.PickFile(AppStrings.Adopt_PickQemu, AppStrings.Adopt_PickQemuFilter, _locator.CustomPath);
        if (file is null)
            return;
        _locator.CustomPath = file;
        await RefreshChecksAsync();
    }

    [RelayCommand(CanExecute = nameof(IsPreparing))]
    private void BrowseTargetFolder()
    {
        if (_filePicker.PickFolder(AppStrings.Adopt_PickTargetFolder, TargetFolder) is { } folder)
            TargetFolder = folder;
    }

    // ---------------------------------------------------------------- Umwandlung

    private bool CanStart() =>
        IsPreparing && !IsChecking && Report is { HasErrors: false } && Generation is not null && VmNameError is null;

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync()
    {
        ErrorMessage = null;
        _pendingCheck?.Cancel();

        // Unmittelbar vorher noch einmal prüfen (z. B. VM inzwischen gestartet).
        await RefreshChecksAsync();
        if (!CanStart() || Info is not { } info)
            return;

        var request = Request;
        _conversion = new CancellationTokenSource();
        IsCancelRequested = false;
        ProgressPercent = 0;
        ProgressText = AppStrings.Adopt_Progress_Starting;
        Phase = AdoptPhase.Converting;

        var progress = new Progress<ConversionProgress>(p =>
        {
            ProgressPercent = p.Percent;
            var percent = p.Percent.ToString("0", UiLanguage.FormatCulture);
            ProgressText = p.DiskCount > 1
                ? Loc.Format(AppStrings.Adopt_Progress_DiskOf, ("index", p.DiskIndex), ("count", p.DiskCount), ("name", p.DiskName), ("percent", percent))
                : Loc.Format(AppStrings.Adopt_Progress_Disk, ("name", p.DiskName), ("percent", percent));
        });

        IReadOnlyList<string> created;
        try
        {
            created = await _converter.ConvertAsync(info, request, progress, _conversion.Token);
        }
        catch (OperationCanceledException ex)
        {
            ErrorMessage = DiskConversionRunner.GetLeftoverFiles(ex) is { Count: > 0 } left
                ? Loc.Format(AppStrings.Adopt_CancelledFilesLeft, ("files", Loc.List(left.Select(l => l.Path))))
                : AppStrings.Adopt_Cancelled;
            ErrorDetails = LeftoverDetails(ex);
            Phase = AdoptPhase.Prepare;
            await RefreshChecksAsync();
            return;
        }
        catch (MigrationException ex)
        {
            ErrorMessage = DiskConversionRunner.GetLeftoverFiles(ex) is { Count: > 0 } left
                ? Loc.Format(AppStrings.Adopt_FailedFilesLeft, ("message", ex.Message), ("files", Loc.List(left.Select(l => l.Path))))
                : Loc.Format(AppStrings.Adopt_FailedCleaned, ("message", ex.Message));
            ErrorDetails = LeftoverDetails(ex) is { } leftDetails ? string.Join(Environment.NewLine, new[] { ex.TechnicalDetails, leftDetails }.OfType<string>()) : ex.TechnicalDetails;
            Phase = AdoptPhase.Prepare;
            await RefreshChecksAsync();
            return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            var failed = Loc.Format(AppStrings.Adopt_Failed, ("reason", ex.Message));
            ErrorMessage = DiskConversionRunner.GetLeftoverFiles(ex) is { Count: > 0 } left
                ? Loc.Format(AppStrings.Adopt_FailedFilesLeft, ("message", failed), ("files", Loc.List(left.Select(l => l.Path))))
                : failed;
            ErrorDetails = ex.ToString();
            Phase = AdoptPhase.Prepare;
            await RefreshChecksAsync();
            return;
        }
        finally
        {
            _conversion.Dispose();
            _conversion = null;
        }

        // In die Abbild-Liste der Übersicht eintragen (auch wenn „Neue VM“ danach abgebrochen wird).
        foreach (var path in created)
        {
            try
            {
                _registry.Add(path, DateTime.Now);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Nur die Liste – die VHDX ist da.
            }
        }

        ResultPreset = new ForeignVmPreset(request.VmName, info.MemoryMB, info.ProcessorCount, request.Generation!.Value, created,
            info.GuestOs, Path.GetFileName(info.ConfigFile ?? info.SourceFile));
        Dispose(); // entpackte .ova sofort aufräumen
        CloseRequested?.Invoke(this, true);
    }

    /// <summary>Zieldateien, die nicht gelöscht werden konnten, mit Grund (für „Details“); null, wenn alle gelöscht sind.</summary>
    private static string? LeftoverDetails(Exception ex) =>
        DiskConversionRunner.GetLeftoverFiles(ex) is { Count: > 0 } left
            ? string.Join(Environment.NewLine, left.Select(l => $"{l.Path}: {l.Reason}"))
            : null;

    private bool CanCancelConversion() => IsConverting && !IsCancelRequested;

    [RelayCommand(CanExecute = nameof(CanCancelConversion))]
    private void CancelConversion()
    {
        IsCancelRequested = true;
        ProgressText = AppStrings.Adopt_Cancelling;
        _conversion?.Cancel();
    }

    private bool CanCloseCommand() => !IsConverting;

    [RelayCommand(CanExecute = nameof(CanCloseCommand))]
    private void Close() => CloseRequested?.Invoke(this, false);

    /// <summary>Schließen des Fensters während der Umwandlung: nachfragen und abbrechen.</summary>
    public bool CanClose()
    {
        if (!IsConverting)
            return true;
        if (_dialogs.Confirm(AppStrings.Adopt_CancelConfirm_Title, AppStrings.Adopt_CancelConfirm_Message,
                AppStrings.Common_Cancel, isDangerous: true))
            CancelConversion();
        return false; // Fenster bleibt offen, bis der Abbruch fertig ist
    }

    public void Dispose()
    {
        _pendingCheck?.Cancel();
        _analysis?.Dispose();
        _analysis = null;
    }
}
