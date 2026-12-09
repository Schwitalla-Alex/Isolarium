using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Controls;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Features.SystemImage.Services;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Checks;
using Isolarium.Core.Formatting;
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
        ? $"Vorgeschlagen: Generation {g} ({(Info.Firmware == FirmwareType.Efi ? "UEFI" : "BIOS")} in der Quelle)."
        : "Die Firmware der Quelle ist unbekannt – bitte wählen. Eine falsche Generation ist der häufigste Grund, warum die VM nicht startet.";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyPropertyChangedFor(nameof(CheckSummary))]
    public partial bool IsChecking { get; private set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyPropertyChangedFor(nameof(CheckSummary))]
    public partial ForeignVmCheckReport? Report { get; private set; }

    public string CheckSummary => IsChecking ? "Wird geprüft …"
        : Report is null ? ""
        : Report.HasErrors ? "Die Übernahme ist so nicht möglich – bitte die Fehler beheben."
        : Report.Checks.Any(c => c.Status == CheckStatus.Warning) ? "Übernahme möglich – bitte die Warnungen beachten."
        : "Alles bereit.";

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
            Fail($"„{Path.GetFileName(SourcePath)}“ ließ sich nicht lesen: {ex.Message}", ex.ToString());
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
        yield return "Quelle: " + info.Kind switch
        {
            ForeignSourceKind.VirtualBox => "VirtualBox",
            ForeignSourceKind.VMware => "VMware",
            ForeignSourceKind.Ovf => Path.GetExtension(info.SourceFile).Equals(".ova", StringComparison.OrdinalIgnoreCase) ? "OVA-Archiv" : "OVF-Export",
            _ => "einzelne Festplatte",
        } + (info.ConfigFile is { } c ? $" („{Path.GetFileName(c)}“)" : "");
        yield return "Arbeitsspeicher: " + (info.MemoryMB is { } mb ? DisplayFormat.Bytes(mb * 1024 * 1024) : "unbekannt");
        yield return "Prozessoren: " + (info.ProcessorCount?.ToString() ?? "unbekannt");
        yield return "Firmware: " + info.Firmware switch { FirmwareType.Efi => "UEFI", FirmwareType.Bios => "BIOS", _ => "unbekannt" };
        yield return "Gastsystem: " + info.GuestOs switch
        {
            GuestOsFamily.Windows => "Windows",
            GuestOsFamily.Linux => "Linux",
            GuestOsFamily.Other => "anderes",
            _ => "unbekannt",
        } + (info.GuestOsText is { } os ? $" ({os})" : "");
        for (var i = 0; i < info.Disks.Count; i++)
        {
            var d = info.Disks[i];
            yield return $"Festplatte {i + 1}{(i == 0 ? " (Start)" : "")}: {d.FileName}"
                         + (d.CapacityBytes is { } cap ? $", {DisplayFormat.Bytes(cap)} groß" : "")
                         + (d.FileSizeBytes is { } used ? $", {DisplayFormat.Bytes(used)} belegt" : "");
        }
    }

    /// <summary>Zeichen, die in Dateinamen nicht erlaubt sind, ersetzen (VM-Name bestimmt die VHDX-Namen).</summary>
    public static string CleanName(string name)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return name.Trim().TrimEnd('.');
    }

    public static string? ValidateName(string? name)
    {
        var n = name?.Trim() ?? "";
        if (n.Length == 0)
            return "Bitte einen Namen eingeben.";
        if (n.Length > 100)
            return "Der Name ist zu lang (höchstens 100 Zeichen).";
        if (n.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || n.EndsWith('.'))
            return "Der Name bestimmt die Dateinamen und darf keines dieser Zeichen enthalten: \\ / : * ? \" < > |";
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

        await RefreshChecksAsync();
    }

    [RelayCommand]
    public async Task RefreshChecksAsync()
    {
        if (Info is not { } info || !IsPreparing)
            return;
        var version = ++_checkVersion;
        IsChecking = true;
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
                report = new ForeignVmCheckReport([new CheckResult("Prüfungen", CheckStatus.Error, "Die Prüfungen ließen sich nicht ausführen: " + ex.Message)]);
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
            if (version == _checkVersion)
                IsChecking = false;
        }
    }

    // ---------------------------------------------------------------- Werkzeug

    [RelayCommand]
    private void InstallQemu()
    {
        if (!_dialogs.Confirm("QEMU installieren",
                "qemu-img gehört zu QEMU (freie Software, Lizenz GPL-2). QEMU wird jetzt mit winget installiert:\n\n" +
                $"winget install --id {QemuImgLocator.WingetPackageId} --exact --source winget\n\n" +
                "Es öffnet sich ein Konsolenfenster. Bitte dort gegebenenfalls die Bedingungen bestätigen; " +
                "das Installationsprogramm fragt nach Administratorrechten.\n\nDanach hier „Erneut prüfen“ wählen.",
                "Installieren"))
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
        var file = _filePicker.PickFile("qemu-img wählen", "qemu-img (qemu-img.exe)|qemu-img.exe|Programme (*.exe)|*.exe", _locator.CustomPath);
        if (file is null)
            return;
        _locator.CustomPath = file;
        await RefreshChecksAsync();
    }

    [RelayCommand(CanExecute = nameof(IsPreparing))]
    private void BrowseTargetFolder()
    {
        if (_filePicker.PickFolder("Zielordner für die VHDX-Dateien wählen", TargetFolder) is { } folder)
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
        ProgressText = "Umwandlung startet …";
        Phase = AdoptPhase.Converting;

        var progress = new Progress<ConversionProgress>(p =>
        {
            ProgressPercent = p.Percent;
            ProgressText = (p.DiskCount > 1 ? $"Festplatte {p.DiskIndex} von {p.DiskCount}: " : "") + $"{p.DiskName} – {p.Percent:0} %";
        });

        IReadOnlyList<string> created;
        try
        {
            created = await _converter.ConvertAsync(info, request, progress, _conversion.Token);
        }
        catch (OperationCanceledException)
        {
            ErrorMessage = "Die Umwandlung wurde abgebrochen. Unvollständige Zieldateien wurden gelöscht; die Quelle ist unverändert.";
            Phase = AdoptPhase.Prepare;
            await RefreshChecksAsync();
            return;
        }
        catch (MigrationException ex)
        {
            ErrorMessage = ex.Message + " Angelegte Zieldateien wurden gelöscht; die Quelle ist unverändert.";
            ErrorDetails = ex.TechnicalDetails;
            Phase = AdoptPhase.Prepare;
            await RefreshChecksAsync();
            return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            ErrorMessage = "Die Umwandlung ist fehlgeschlagen: " + ex.Message;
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

    private bool CanCancelConversion() => IsConverting && !IsCancelRequested;

    [RelayCommand(CanExecute = nameof(CanCancelConversion))]
    private void CancelConversion()
    {
        IsCancelRequested = true;
        ProgressText = "Wird abgebrochen …";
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
        if (_dialogs.Confirm("Umwandlung abbrechen",
                "Die Umwandlung läuft noch. Abbrechen? Unvollständige Zieldateien werden gelöscht, die Quelle bleibt unverändert.",
                "Abbrechen", isDangerous: true))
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
