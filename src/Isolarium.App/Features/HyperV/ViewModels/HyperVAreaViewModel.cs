using System.Globalization;
using Isolarium.App.Features.Help;
using Isolarium.App.Features.Migration.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Features.HyperV.Services;
using Isolarium.App.Resources;
using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.App.Features.SystemImage.Services;
using Isolarium.App.Services;
using Isolarium.App.Shell;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Core.Models;
using Isolarium.Core.Services;
using Isolarium.Sandbox;
using Isolarium.SystemImage;

namespace Isolarium.App.Features.HyperV.ViewModels;

/// <summary>
/// Übersicht: VMs, Sandbox-Profile und Systemabbilder in einer Liste, mit Aktionen je Typ,
/// Details und (bei VMs) Checkpoints. Die Sandbox- und Abbild-Aktionen stecken in
/// <see cref="SandboxEntryActions"/> und <see cref="SystemImageEntryActions"/>; hier wird nur
/// nach Typ verteilt.
/// </summary>
public sealed partial class HyperVAreaViewModel : ObservableObject, IFeatureArea, IDisposable
{
    private readonly IHyperVService _hyperV;
    private readonly IDialogService _dialogs;
    private readonly IHyperVDialogService _hyperVDialogs;
    private readonly IVmConsoleLauncher _console;
    private readonly SandboxEntryActions _sandboxes;
    private readonly SystemImageEntryActions _images;
    private readonly ISystemImageDialogService _systemImageDialog;
    private readonly SandboxStatusViewModel _sandboxStatus;
    private readonly IMigrationDialogService _migration;
    private CancellationTokenSource? _autoRefresh;
    private int _refreshRunning;

    /// <summary>Profil der laufenden Sandbox (null = keine bzw. außerhalb der App gestartet).</summary>
    private string? _runningProfile;

    public HyperVAreaViewModel(IHyperVService hyperV, IDialogService dialogs, IHyperVDialogService hyperVDialogs, IVmConsoleLauncher console,
        SandboxEntryActions sandboxes, SystemImageEntryActions images, ISystemImageDialogService systemImageDialog,
        SandboxStatusViewModel sandboxStatus, IMigrationDialogService migration, DisplayIdentity? identity = null, IHelpService? help = null)
    {
        _identity = identity ?? DisplayIdentity.Real;
        _help = help;
        _migration = migration;
        _hyperV = hyperV;
        _dialogs = dialogs;
        _hyperVDialogs = hyperVDialogs;
        _console = console;
        _sandboxes = sandboxes;
        _images = images;
        _systemImageDialog = systemImageDialog;
        _sandboxStatus = sandboxStatus;
        _sandboxStatus.PropertyChanged += OnSandboxStatusChanged;
    }

    public string Title => AppStrings.Overview_Title;
    public string IconGlyph => "\uE7F8";
    public int Order => 10;

    /// <summary>Abstand der automatischen Statusaktualisierung.</summary>
    public TimeSpan AutoRefreshInterval { get; init; } = TimeSpan.FromSeconds(3);

    /// <summary>Alle Einträge (ungefiltert).</summary>
    public ObservableCollection<EntryItemViewModel> Entries { get; } = [];

    /// <summary>Angezeigte Einträge: gefiltert, sortiert nach Typ und Name.</summary>
    public ObservableCollection<EntryItemViewModel> VisibleEntries { get; } = [];

    /// <summary>Die VMs der Übersicht, nach Name sortiert.</summary>
    public IEnumerable<VmItemViewModel> VirtualMachines =>
        Entries.OfType<VmItemViewModel>().OrderBy(v => v.Name, StringComparer.CurrentCultureIgnoreCase);

    public ObservableCollection<CheckpointItemViewModel> Checkpoints { get; } = [];

    /// <summary>Angaben zum Host (nach dem ersten Laden).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HostDisplayName))]
    public partial HostInfo? Host { get; private set; }

    // Screenshot-Modus: Standardordner des Rechners neutral anzeigen (siehe DisplayIdentity.UseHostFolders)
    partial void OnHostChanged(HostInfo? value) => _identity.UseHostFolders(value?.VirtualMachinePath, value?.VirtualHardDiskPath);

    private readonly DisplayIdentity _identity;
    private readonly IHelpService? _help;

    /// <summary>„Isolarium unterstützen ❤“ nur, wenn es einen Spendenweg gibt.</summary>
    public bool CanSupport => _help?.CanSupport == true;

    [RelayCommand]
    private void ShowAbout() => _help?.ShowAbout();

    [RelayCommand]
    private void ReportTranslation() => _help?.ReportTranslation();

    [RelayCommand]
    private void ShowSupport() => _help?.ShowSupport();

    /// <summary>Rechnername für die Kopfzeile (im Screenshot-Modus ein Platzhalter).</summary>
    public string HostDisplayName => Host is null ? "" : _identity.ComputerName(Host.ComputerName);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection), nameof(SelectedVm), nameof(SelectedSandbox), nameof(SelectedImage),
        nameof(IsVmSelected), nameof(IsSandboxSelected), nameof(IsImageSelected))]
    public partial EntryItemViewModel? SelectedEntry { get; set; }

    /// <summary>Ausgewählte VM (für Checkpoints und VM-Aktionen); null bei anderem Typ.</summary>
    public VmItemViewModel? SelectedVm
    {
        get => SelectedEntry as VmItemViewModel;
        set => SelectedEntry = value;
    }

    public SandboxProfileItemViewModel? SelectedSandbox => SelectedEntry as SandboxProfileItemViewModel;
    public SystemImageItemViewModel? SelectedImage => SelectedEntry as SystemImageItemViewModel;

    public bool HasSelection => SelectedEntry is not null;
    public bool IsVmSelected => SelectedEntry is VmItemViewModel;
    public bool IsSandboxSelected => SelectedEntry is SandboxProfileItemViewModel;
    public bool IsImageSelected => SelectedEntry is SystemImageItemViewModel;

    /// <summary>Filter „Alle / VMs / Sandboxen / Abbilder“.</summary>
    [ObservableProperty]
    public partial EntryFilter Filter { get; set; }

    partial void OnFilterChanged(EntryFilter value)
    {
        if (SelectedEntry is { } selected && !EntryListSync.Matches(selected, value))
            SelectedEntry = null;
        UpdateVisible();
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ApplyCheckpointCommand), nameof(DeleteCheckpointCommand))]
    public partial CheckpointItemViewModel? SelectedCheckpoint { get; set; }

    /// <summary>True beim ersten Laden (für die Ladeanzeige).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowEmptyHint))]
    public partial bool IsLoading { get; private set; }

    [ObservableProperty]
    public partial bool IsLoadingCheckpoints { get; private set; }

    [ObservableProperty]
    public partial bool IsCheckpointBusy { get; private set; }

    /// <summary>Fehlermeldung für die Hinweisleiste; null = keine.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string? ErrorMessage { get; set; }

    public bool HasError => ErrorMessage is not null;

    /// <summary>Vollständiger technischer Fehlertext für "Details anzeigen".</summary>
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

    [ObservableProperty]
    public partial string? LastRefreshText { get; private set; }

    private DateTime? _lastRefreshTime;

    private void SetLastRefresh(DateTime time)
    {
        _lastRefreshTime = time;
        LastRefreshText = Loc.Format(AppStrings.Overview_LastRefresh, ("time", ScreenshotValues.Time(time).ToString("T", UiLanguage.FormatCulture)));
    }

    /// <summary>Nach einem Sprachwechsel: Uhrzeit der letzten Aktualisierung im Format der neuen Sprache. Auswahl und Filter bleiben.</summary>
    public void RefreshTexts()
    {
        if (_lastRefreshTime is { } time)
            SetLastRefresh(time);
    }

    public bool ShowEmptyHint => !IsLoading && Entries.Count == 0;

    // ---------------------------------------------------------------- Bereich

    public async Task ActivateAsync()
    {
        if (_autoRefresh is not null)
            return;

        _autoRefresh = new CancellationTokenSource();
        var token = _autoRefresh.Token;

        IsLoading = true;
        try
        {
            await LoadHostAsync();
            await RefreshEntriesAsync(reportErrors: true);
        }
        finally
        {
            IsLoading = false;
        }

        _ = RunAutoRefreshAsync(token);
    }

    public void Deactivate()
    {
        _autoRefresh?.Cancel();
        _autoRefresh?.Dispose();
        _autoRefresh = null;
    }

    public void Dispose()
    {
        Deactivate();
        _sandboxStatus.PropertyChanged -= OnSandboxStatusChanged;
    }

    private async Task RunAutoRefreshAsync(CancellationToken token)
    {
        using var timer = new PeriodicTimer(AutoRefreshInterval);
        try
        {
            while (await timer.WaitForNextTickAsync(token))
            {
                UiLanguage.FollowDefaults(); // Sprachwechsel auch in dieser Schleife übernehmen
                await RefreshEntriesAsync(reportErrors: false);
            }
        }
        catch (OperationCanceledException)
        {
            // Bereich wurde verlassen.
        }
    }

    private async Task LoadHostAsync()
    {
        try
        {
            Host = await _hyperV.GetHostInfoAsync();
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
        }
    }

    /// <summary>Gerätemeldung von Windows (Laufwerk angeschlossen/getrennt): Abbilder sofort neu prüfen.</summary>
    public void OnDevicesChanged() => RefreshImages();

    // ---------------------------------------------------------------- Aktualisieren

    [RelayCommand]
    private async Task RefreshAsync()
    {
        ErrorMessage = null;
        if (Host is null)
            await LoadHostAsync();
        await RefreshEntriesAsync(reportErrors: true);
        await LoadCheckpointsAsync();
    }

    /// <summary>
    /// Holt VMs, Sandbox-Profile und Abbilder und gleicht sie mit der Anzeige ab (Auswahl bleibt
    /// erhalten). Läuft schon eine Aktualisierung, wird diese hier übersprungen.
    /// </summary>
    private async Task RefreshEntriesAsync(bool reportErrors)
    {
        if (Interlocked.Exchange(ref _refreshRunning, 1) == 1)
            return;

        try
        {
            try
            {
                var vms = await _hyperV.GetVirtualMachinesAsync();
                MergeVms(vms);
                SetLastRefresh(DateTime.Now);

                // Eine Fehlermeldung der automatischen Aktualisierung verschwindet, sobald es wieder klappt.
                if (!reportErrors && ErrorMessage == _lastAutoRefreshError)
                    ErrorMessage = null;
                _lastAutoRefreshError = null;
            }
            catch (HyperVException ex)
            {
                if (reportErrors || ErrorMessage is null)
                {
                    ShowError(ex);
                    if (!reportErrors)
                        _lastAutoRefreshError = ex.Message;
                }
            }

            // Profile und Abbilder sind nur Dateien – auch ohne Hyper-V-Zugriff anzeigen.
            RefreshSandboxes();
            RefreshImages();
        }
        finally
        {
            Volatile.Write(ref _refreshRunning, 0);
        }
    }

    private string? _lastAutoRefreshError;

    private void MergeVms(IReadOnlyList<VirtualMachineInfo> vms)
    {
        var byId = vms.ToDictionary(v => v.Id);
        foreach (var gone in Entries.OfType<VmItemViewModel>().Where(v => !byId.ContainsKey(v.Id)).ToList())
            Entries.Remove(gone);

        var selectedStateChanged = false;
        foreach (var info in vms)
        {
            var existing = Entries.OfType<VmItemViewModel>().FirstOrDefault(v => v.Id == info.Id);
            if (existing is null)
            {
                Entries.Add(new VmItemViewModel(info));
            }
            else
            {
                var oldParent = existing.Info.ParentCheckpointId;
                if (existing.Update(info) && existing == SelectedEntry)
                {
                    selectedStateChanged = true;
                    if (oldParent != info.ParentCheckpointId)
                        _ = LoadCheckpointsAsync();
                }
            }
        }

        AfterMerge(selectedStateChanged);
    }

    private void RefreshSandboxes()
    {
        var files = _sandboxes.LoadProfiles();
        foreach (var gone in Entries.OfType<SandboxProfileItemViewModel>()
                     .Where(s => !files.Any(f => string.Equals(f.Name, s.Name, StringComparison.OrdinalIgnoreCase))).ToList())
            Entries.Remove(gone);

        var selectedChanged = false;
        foreach (var file in files)
        {
            var existing = Entries.OfType<SandboxProfileItemViewModel>()
                .FirstOrDefault(s => string.Equals(s.Name, file.Name, StringComparison.OrdinalIgnoreCase));
            if (existing is null)
            {
                var item = new SandboxProfileItemViewModel(file.Name, file.Path);
                item.Update(file.Name, file.Path, file.Settings, file.LoadError);
                Entries.Add(item);
            }
            else if (existing.Update(file.Name, file.Path, file.Settings, file.LoadError) && existing == SelectedEntry)
            {
                selectedChanged = true;
            }
        }

        ApplySandboxStatus();
        AfterMerge(selectedChanged);
    }

    private void RefreshImages()
    {
        var entries = _images.List();
        foreach (var gone in Entries.OfType<SystemImageItemViewModel>()
                     .Where(i => !entries.Any(e => SystemImageRegistry.SamePath(e.Path, i.FilePath))).ToList())
            Entries.Remove(gone);

        var selectedChanged = false;
        foreach (var entry in entries)
        {
            var existing = Entries.OfType<SystemImageItemViewModel>().FirstOrDefault(i => SystemImageRegistry.SamePath(i.FilePath, entry.Path));
            if (existing is null)
                Entries.Add(new SystemImageItemViewModel(entry, LocateImage, RemoveImageEntry));
            else if (existing.Update(entry) && existing == SelectedEntry)
                selectedChanged = true;
        }

        AfterMerge(selectedChanged);

        // Zustand (vorhanden / Datei fehlt / Laufwerk fehlt) im Hintergrund, mit Zeitlimit.
        foreach (var item in Entries.OfType<SystemImageItemViewModel>().ToList())
            _ = EvaluateImageAsync(item);
    }

    private async Task EvaluateImageAsync(SystemImageItemViewModel item)
    {
        SystemImageStatus status;
        try
        {
            status = await _images.EvaluateAsync(item.FilePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return;
        }

        if (item.SetStatus(status) && item == SelectedEntry)
            UpdateCommandStates();
    }

    private void AfterMerge(bool selectedChanged)
    {
        if (SelectedEntry is not null && !Entries.Contains(SelectedEntry))
            SelectedEntry = null;
        if (selectedChanged)
            UpdateCommandStates();
        UpdateVisible();
        OnPropertyChanged(nameof(ShowEmptyHint));
    }

    private void UpdateVisible()
    {
        var desired = Entries.Where(e => EntryListSync.Matches(e, Filter)).ToList();
        desired.Sort(EntryListSync.Compare);
        EntryListSync.SyncTo(VisibleEntries, desired);
    }

    /// <summary>Wählt einen Eintrag aus; passt er nicht zum Filter, wird auf „Alle“ umgeschaltet.</summary>
    private void Select(EntryItemViewModel? entry)
    {
        if (entry is null)
            return;
        if (!EntryListSync.Matches(entry, Filter))
            Filter = EntryFilter.All;
        SelectedEntry = entry;
    }

    // ---------------------------------------------------------------- Sandbox-Zustand

    private void OnSandboxStatusChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SandboxStatusViewModel.Status))
            ApplySandboxStatus();
    }

    private void ApplySandboxStatus()
    {
        var status = _sandboxStatus.Status;
        _runningProfile = _sandboxes.RunningProfile(status);
        var changed = false;
        foreach (var item in Entries.OfType<SandboxProfileItemViewModel>())
        {
            var running = status.IsRunning && string.Equals(item.Name, _runningProfile, StringComparison.OrdinalIgnoreCase);
            changed |= item.SetRunning(running, status.IsWindowOpen, status.Id);
        }

        if (changed || SelectedEntry is SandboxProfileItemViewModel)
            UpdateCommandStates();
    }

    /// <summary>Warum keine Sandbox gestartet werden kann, weil schon eine läuft; null, wenn keine läuft.</summary>
    public string? SandboxRunningReason => SandboxEntryActions.AlreadyRunningReason(_sandboxStatus.Status, _runningProfile);

    // ---------------------------------------------------------------- Auswahl

    partial void OnSelectedEntryChanged(EntryItemViewModel? value)
    {
        UpdateCommandStates();
        _ = LoadCheckpointsAsync();
        if (value is SystemImageItemViewModel image)
            _ = LoadImageUsageAsync(image);
    }

    private async Task LoadCheckpointsAsync()
    {
        var vm = SelectedVm;
        if (vm is null)
        {
            Checkpoints.Clear();
            return;
        }

        IsLoadingCheckpoints = true;
        try
        {
            var checkpoints = await _hyperV.GetCheckpointsAsync(vm.Id);
            if (SelectedVm != vm)
                return; // Auswahl hat sich inzwischen geändert

            var selectedId = SelectedCheckpoint?.Id;
            Checkpoints.Clear();
            foreach (var item in CheckpointItemViewModel.BuildTree(checkpoints, vm.Info.ParentCheckpointId))
                Checkpoints.Add(item);
            SelectedCheckpoint = Checkpoints.FirstOrDefault(c => c.Id == selectedId);
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsLoadingCheckpoints = false;
        }
    }

    /// <summary>Details eines Abbilds: Benutzt eine VM die Datei als Festplatte?</summary>
    private async Task LoadImageUsageAsync(SystemImageItemViewModel image)
    {
        try
        {
            image.SetUsedBy(await _images.FindUsingVmAsync(image.FilePath, VirtualMachines));
        }
        catch (HyperVException)
        {
            // Nur eine Zusatzangabe; beim Löschen wird ohnehin noch einmal geprüft.
        }
    }

    private void UpdateCommandStates()
    {
        StartCommand.NotifyCanExecuteChanged();
        ShutDownCommand.NotifyCanExecuteChanged();
        TurnOffCommand.NotifyCanExecuteChanged();
        PauseCommand.NotifyCanExecuteChanged();
        ResumeCommand.NotifyCanExecuteChanged();
        ConnectCommand.NotifyCanExecuteChanged();
        DeleteCommand.NotifyCanExecuteChanged();
        EditCommand.NotifyCanExecuteChanged();
        CreateVmFromImageCommand.NotifyCanExecuteChanged();
        CreateCheckpointCommand.NotifyCanExecuteChanged();
        ApplyCheckpointCommand.NotifyCanExecuteChanged();
        DeleteCheckpointCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(StartToolTip));
        OnPropertyChanged(nameof(TurnOffToolTip));
        OnPropertyChanged(nameof(ConnectToolTip));
        OnPropertyChanged(nameof(DeleteToolTip));
        OnPropertyChanged(nameof(CreateVmFromImageToolTip));
        OnPropertyChanged(nameof(SandboxRunningReason));
    }

    [RelayCommand]
    private void DismissError() => ErrorMessage = null;

    // ---------------------------------------------------------------- Tooltips der Leiste (auch an gesperrten Buttons)

    public string StartToolTip => SelectedEntry switch
    {
        VmItemViewModel => AppStrings.Overview_Start_Vm,
        SandboxProfileItemViewModel { LoadError: not null } => AppStrings.Overview_Start_ProfileUnreadable,
        SandboxProfileItemViewModel s when !_sandboxes.IsAvailable => AppStrings.Overview_Start_NoSandbox,
        SandboxProfileItemViewModel => SandboxRunningReason ?? AppStrings.Overview_Start_Sandbox,
        SystemImageItemViewModel => AppStrings.Overview_Start_Image,
        _ => AppStrings.Overview_SelectFirst,
    };

    public string TurnOffToolTip => SelectedEntry switch
    {
        SandboxProfileItemViewModel { IsRunning: true } => AppStrings.Overview_TurnOff_Sandbox,
        SandboxProfileItemViewModel => AppStrings.Overview_SandboxNotRunning,
        SystemImageItemViewModel => AppStrings.Overview_NotForImages,
        _ => AppStrings.Overview_TurnOff_Vm,
    };

    public string ConnectToolTip => SelectedEntry switch
    {
        SandboxProfileItemViewModel { IsRunning: true, IsWindowOpen: true } => AppStrings.Overview_Connect_WindowOpen,
        SandboxProfileItemViewModel { IsRunning: true } => AppStrings.Overview_Connect_ReopenWindow,
        SandboxProfileItemViewModel => AppStrings.Overview_SandboxNotRunning,
        SystemImageItemViewModel => AppStrings.Overview_NotForImages,
        _ => AppStrings.Overview_Connect_Vm,
    };

    public string DeleteToolTip => SelectedEntry switch
    {
        SandboxProfileItemViewModel { IsRunning: true } => AppStrings.Overview_Delete_ProfileInUse,
        SandboxProfileItemViewModel => AppStrings.Overview_Delete_Profile,
        SystemImageItemViewModel i => i.UnavailableReason ?? AppStrings.Overview_Delete_Image,
        _ => AppStrings.Overview_Delete_Vm,
    };

    public string CreateVmFromImageToolTip => SelectedImage?.UnavailableReason ?? AppStrings.Overview_CreateVmFromImageToolTip;

    // ---------------------------------------------------------------- Aktionen je Typ

    private bool IsIdle(Func<VmState, bool> allowed) =>
        SelectedVm is { IsBusy: false } vm && allowed(vm.State);

    private bool CanStart() => SelectedEntry switch
    {
        VmItemViewModel => IsIdle(s => s.CanStart()),
        SandboxProfileItemViewModel s => !s.IsBusy && s.LoadError is null && _sandboxes.IsAvailable && !_sandboxStatus.Status.IsRunning,
        _ => false,
    };

    private bool CanShutDown() => IsIdle(s => s.CanShutDown());

    private bool CanTurnOff() => SelectedEntry switch
    {
        VmItemViewModel => IsIdle(s => s.CanTurnOff()),
        SandboxProfileItemViewModel s => s is { IsRunning: true, IsBusy: false, SandboxId: not null },
        _ => false,
    };

    private bool CanPause() => IsIdle(s => s.CanPause());
    private bool CanResume() => IsIdle(s => s.CanResume());

    private bool CanConnect() => SelectedEntry switch
    {
        VmItemViewModel => true,
        SandboxProfileItemViewModel s => s is { IsRunning: true, IsWindowOpen: false, IsBusy: false, SandboxId: not null },
        _ => false,
    };

    [RelayCommand(CanExecute = nameof(CanStart), AllowConcurrentExecutions = true)]
    private Task StartAsync() => SelectedEntry switch
    {
        SandboxProfileItemViewModel s => StartSandboxAsync(s),
        _ => RunVmActionAsync(AppStrings.Overview_Busy_Starting, (id, ct) => _hyperV.StartAsync(id, ct)),
    };

    [RelayCommand(CanExecute = nameof(CanShutDown), AllowConcurrentExecutions = true)]
    private Task ShutDownAsync() => RunVmActionAsync(AppStrings.Overview_Busy_ShuttingDown, (id, ct) => _hyperV.ShutDownAsync(id, ct));

    [RelayCommand(CanExecute = nameof(CanTurnOff), AllowConcurrentExecutions = true)]
    private Task TurnOffAsync()
    {
        if (SelectedEntry is SandboxProfileItemViewModel sandbox)
            return RunSandboxActionAsync(sandbox, AppStrings.Overview_Busy_Stopping, () => _sandboxes.StopAsync(sandbox));

        var vm = SelectedVm!;
        if (!_dialogs.Confirm(AppStrings.Overview_TurnOff_Title,
                Loc.Format(AppStrings.Overview_TurnOff_Question, ("name", vm.Name)),
                AppStrings.Overview_Toolbar_TurnOff, isDangerous: true))
            return Task.CompletedTask;

        return RunVmActionAsync(AppStrings.Overview_Busy_TurningOff, (id, ct) => _hyperV.TurnOffAsync(id, ct));
    }

    [RelayCommand(CanExecute = nameof(CanPause), AllowConcurrentExecutions = true)]
    private Task PauseAsync() => RunVmActionAsync(AppStrings.Overview_Busy_Pausing, (id, ct) => _hyperV.PauseAsync(id, ct));

    [RelayCommand(CanExecute = nameof(CanResume), AllowConcurrentExecutions = true)]
    private Task ResumeAsync() => RunVmActionAsync(AppStrings.Overview_Busy_Resuming, (id, ct) => _hyperV.ResumeAsync(id, ct));

    [RelayCommand(CanExecute = nameof(CanConnect))]
    private async Task ConnectAsync()
    {
        if (SelectedEntry is SandboxProfileItemViewModel sandbox)
        {
            await RunSandboxActionAsync(sandbox, AppStrings.Overview_Busy_OpeningWindow, async () =>
            {
                await _sandboxes.ConnectAsync(sandbox);
                return true;
            });
            return;
        }

        try
        {
            _console.Connect(SelectedVm!.Id, SelectedVm.Name);
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
        }
    }

    /// <summary>Führt eine Aktion für die ausgewählte VM aus; die VM ist währenddessen gesperrt.</summary>
    private async Task RunVmActionAsync(string busyText, Func<Guid, CancellationToken, Task> action)
    {
        var vm = SelectedVm;
        if (vm is null)
            return;

        ErrorMessage = null;
        vm.BusyText = busyText;
        vm.IsBusy = true;
        UpdateCommandStates();
        try
        {
            await action(vm.Id, CancellationToken.None);
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
        }
        finally
        {
            vm.IsBusy = false;
            vm.BusyText = null;
            await RefreshEntriesAsync(reportErrors: false);
            UpdateCommandStates();
        }
    }

    // ---------------------------------------------------------------- Sandbox

    private Task StartSandboxAsync(SandboxProfileItemViewModel sandbox) =>
        RunSandboxActionAsync(sandbox, AppStrings.Overview_Busy_CheckingStarting, () => _sandboxes.StartAsync(sandbox));

    /// <summary>Sandbox-Aktion mit Warteanzeige am Eintrag; danach Zustand neu abfragen.</summary>
    private async Task RunSandboxActionAsync(SandboxProfileItemViewModel sandbox, string busyText, Func<Task<bool>> action)
    {
        sandbox.SetBusy(busyText);
        UpdateCommandStates();
        try
        {
            await action();
        }
        finally
        {
            sandbox.SetBusy(null);
            await _sandboxStatus.RefreshAsync();
            RefreshSandboxes(); // „Bearbeiten“ aus der Fehlermeldung kann das Profil geändert haben
            UpdateCommandStates();
        }
    }

    private bool CanEdit() => SelectedEntry is SandboxProfileItemViewModel { IsBusy: false };

    /// <summary>„Bearbeiten“ (nur Sandbox-Profile): Profil-Dialog im Modus Bearbeiten.</summary>
    [RelayCommand(CanExecute = nameof(CanEdit))]
    private async Task EditAsync()
    {
        var sandbox = SelectedSandbox!;
        var saved = _sandboxes.Edit(sandbox);
        await _sandboxStatus.RefreshAsync();
        RefreshSandboxes();
        if (saved is not null)
            Select(FindSandbox(saved));
    }

    /// <summary>„+ Neu ▾ → Neue Sandbox …“.</summary>
    [RelayCommand]
    private async Task NewSandboxAsync()
    {
        var saved = _sandboxes.NewProfile();
        if (saved is null)
            return;
        await _sandboxStatus.RefreshAsync(); // „Speichern und starten“
        RefreshSandboxes();
        Select(FindSandbox(saved));
    }

    /// <summary>„+ Neu ▾ → Sandbox → Vorhandenes Profil hinzufügen (.wsb) …“: kopieren, dann auswählen.</summary>
    [RelayCommand]
    private void AddExistingSandboxProfile()
    {
        var saved = _sandboxes.AddExisting();
        if (saved is null)
            return;
        RefreshSandboxes();
        Select(FindSandbox(saved));
    }

    private SandboxProfileItemViewModel? FindSandbox(string name) =>
        Entries.OfType<SandboxProfileItemViewModel>().FirstOrDefault(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));

    // ---------------------------------------------------------------- Abbilder

    private bool CanCreateVmFromImage() => SelectedImage is { IsPresent: true };

    /// <summary>„VM daraus erstellen“ (nur Abbilder): „Neue VM“ mit dem Abbild als Festplatte.</summary>
    [RelayCommand(CanExecute = nameof(CanCreateVmFromImage))]
    private Task CreateVmFromImageAsync() => CreateVmFromSystemImageAsync(SelectedImage!.FilePath);

    /// <summary>„+ Neu ▾ → Neues Systemabbild …“: bisheriger Dialog; das Abbild trägt sich selbst in die Liste ein.</summary>
    [RelayCommand]
    private async Task NewSystemImageAsync()
    {
        var vhdx = _systemImageDialog.ShowDialog();
        RefreshImages();
        if (vhdx is not null)
            await CreateVmFromSystemImageAsync(vhdx);
    }

    /// <summary>„+ Neu ▾ → Vorhandenes Abbild hinzufügen …“: nur eintragen, die Datei bleibt unverändert.</summary>
    [RelayCommand]
    private void AddExistingImage()
    {
        var path = _images.AddExisting();
        if (path is null)
            return;
        RefreshImages();
        Select(FindImage(path));
    }

    private void LocateImage(SystemImageItemViewModel image)
    {
        var path = _images.Locate(image);
        if (path is null)
            return;
        RefreshImages();
        Select(FindImage(path));
    }

    private void RemoveImageEntry(SystemImageItemViewModel image)
    {
        if (_images.RemoveEntry(image))
            RefreshImages();
    }

    private SystemImageItemViewModel? FindImage(string path) =>
        Entries.OfType<SystemImageItemViewModel>().FirstOrDefault(i => SystemImageRegistry.SamePath(i.FilePath, path));

    // ---------------------------------------------------------------- Löschen

    private bool CanDelete() => SelectedEntry switch
    {
        VmItemViewModel vm => !vm.IsBusy,
        SandboxProfileItemViewModel s => s is { IsRunning: false, IsBusy: false },
        SystemImageItemViewModel i => i.IsPresent,
        _ => false,
    };

    [RelayCommand(CanExecute = nameof(CanDelete))]
    private async Task DeleteAsync()
    {
        switch (SelectedEntry)
        {
            case SandboxProfileItemViewModel sandbox:
                if (_sandboxes.Delete(sandbox))
                    RefreshSandboxes();
                return;
            case SystemImageItemViewModel image:
                if (await _images.DeleteAsync(image, VirtualMachines))
                    RefreshImages();
                return;
            case VmItemViewModel:
                await DeleteVmAsync();
                return;
        }
    }

    private async Task DeleteVmAsync()
    {
        var vm = SelectedVm!;
        IReadOnlyList<string> diskFiles;
        try
        {
            diskFiles = await _hyperV.GetDiskFilesAsync(vm.Id);
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
            return;
        }

        var answer = _hyperVDialogs.ConfirmDeleteVm(vm.Name, vm.State is not (VmState.Off or VmState.Saved), diskFiles);
        if (answer is null)
            return;

        ErrorMessage = null;
        vm.BusyText = AppStrings.Overview_Busy_Deleting;
        vm.IsBusy = true;
        UpdateCommandStates();
        try
        {
            var result = await _hyperV.DeleteVirtualMachineAsync(vm.Id, answer.DeleteDiskFiles);
            if (result.FailedFiles.Count > 0)
            {
                _dialogs.ShowError(AppStrings.Overview_DeleteFailed_Title,
                    Loc.Format(AppStrings.Overview_DeleteFailed_Text, ("name", vm.Name), ("files", string.Join("\n", result.FailedFiles))));
            }
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
        }
        finally
        {
            vm.IsBusy = false;
            vm.BusyText = null;
            await RefreshEntriesAsync(reportErrors: true);
            UpdateCommandStates();
        }
    }

    // ---------------------------------------------------------------- Neue VM

    [RelayCommand]
    private Task NewVmAsync() => ShowNewVmDialogAsync(systemImagePath: null);

    /// <summary>Öffnet „Neue VM“ mit den Vorgaben für ein Systemabbild (Gen. 2, vorhandene VHDX, TPM, kein Netzwerk).</summary>
    public Task CreateVmFromSystemImageAsync(string vhdxPath) => ShowNewVmDialogAsync(vhdxPath);

    /// <summary>„+ Neu ▾ → Virtuelle Maschine → Hyper-V-Export importieren …“.</summary>
    [RelayCommand]
    private async Task ImportVmAsync()
    {
        ErrorMessage = null;
        IReadOnlyList<VirtualSwitchInfo> switches;
        try
        {
            Host ??= await _hyperV.GetHostInfoAsync();
            switches = await _hyperV.GetSwitchesAsync();
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
            return;
        }

        var imported = _migration.ImportVm(Host, switches, VirtualMachines.Select(v => v.Name).ToList());
        if (imported is null)
            return;
        await RefreshEntriesAsync(reportErrors: true);
        Select(VirtualMachines.FirstOrDefault(v => v.Id == imported.Id));
    }

    /// <summary>
    /// „+ Neu ▾ → Virtuelle Maschine → Von VirtualBox/VMware übernehmen …“: Platten umwandeln, dann
    /// „Neue VM“ mit den übernommenen Werten. Die VHDX-Dateien stehen danach in der Abbild-Liste.
    /// </summary>
    [RelayCommand]
    private async Task AdoptForeignVmAsync()
    {
        ErrorMessage = null;
        try
        {
            Host ??= await _hyperV.GetHostInfoAsync();
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
            return;
        }

        var preset = _migration.AdoptForeignVm(Host);
        if (preset is null)
            return;
        RefreshImages();
        await ShowNewVmDialogAsync(systemImagePath: null, preset);
    }

    private async Task ShowNewVmDialogAsync(string? systemImagePath, ForeignVmPreset? foreignPreset = null)
    {
        ErrorMessage = null;
        IReadOnlyList<VirtualSwitchInfo> switches;
        try
        {
            Host ??= await _hyperV.GetHostInfoAsync();
            switches = await _hyperV.GetSwitchesAsync();
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
            return;
        }

        var existingNames = VirtualMachines.Select(v => v.Name).ToList();
        var created = await _hyperVDialogs.ShowNewVmDialogAsync(Host, switches, existingNames, systemImagePath, foreignPreset);
        if (created is null)
            return;

        await RefreshEntriesAsync(reportErrors: true);
        Select(VirtualMachines.FirstOrDefault(v => v.Id == created.Id));
    }

    // ---------------------------------------------------------------- Checkpoints

    private bool CanCreateCheckpoint() => SelectedVm is { IsBusy: false } && !IsCheckpointBusy;
    private bool CanUseCheckpoint() => SelectedVm is { IsBusy: false } && SelectedCheckpoint is not null && !IsCheckpointBusy;

    partial void OnIsCheckpointBusyChanged(bool value) => UpdateCommandStates();

    /// <summary>Vorschlag für einen neuen Checkpoint wie in Hyper-V: „Name - (Datum - Uhrzeit)“ im Format der Oberflächensprache.</summary>
    public static string SuggestCheckpointName(string vmName, DateTime now) =>
        Loc.FormatName(AppStrings.Checkpoint_DefaultName, ("vm", vmName),
            ("date", now.ToString("d", UiLanguage.FormatCulture)), ("time", now.ToString("T", UiLanguage.FormatCulture)));
    [RelayCommand(CanExecute = nameof(CanCreateCheckpoint))]
    private async Task CreateCheckpointAsync()
    {
        var vm = SelectedVm!;
        var name = _dialogs.AskText(AppStrings.Overview_CreateCheckpoint_Title, Loc.Format(AppStrings.Overview_CreateCheckpoint_Prompt, ("name", vm.Name)),
            SuggestCheckpointName(vm.Name, DateTime.Now));
        if (string.IsNullOrWhiteSpace(name))
            return;

        await RunCheckpointActionAsync(vm, () => _hyperV.CreateCheckpointAsync(vm.Id, name.Trim()));
    }

    [RelayCommand(CanExecute = nameof(CanUseCheckpoint))]
    private async Task ApplyCheckpointAsync()
    {
        var vm = SelectedVm!;
        var checkpoint = SelectedCheckpoint!;
        if (!_dialogs.Confirm(AppStrings.Overview_ApplyCheckpoint_Title,
                Loc.Format(AppStrings.Overview_ApplyCheckpoint_Question, ("vm", vm.Name), ("checkpoint", checkpoint.Name)),
                AppStrings.Overview_Checkpoint_Apply, isDangerous: true))
            return;

        await RunCheckpointActionAsync(vm, () => _hyperV.ApplyCheckpointAsync(vm.Id, checkpoint.Id));
    }

    [RelayCommand(CanExecute = nameof(CanUseCheckpoint))]
    private async Task DeleteCheckpointAsync()
    {
        var vm = SelectedVm!;
        var checkpoint = SelectedCheckpoint!;
        if (!_dialogs.Confirm(AppStrings.Overview_DeleteCheckpoint_Title,
                Loc.Format(AppStrings.Overview_DeleteCheckpoint_Question, ("checkpoint", checkpoint.Name)),
                AppStrings.Overview_Toolbar_Delete, isDangerous: true))
            return;

        await RunCheckpointActionAsync(vm, () => _hyperV.DeleteCheckpointAsync(vm.Id, checkpoint.Id));
    }

    private async Task RunCheckpointActionAsync(VmItemViewModel vm, Func<Task> action)
    {
        ErrorMessage = null;
        IsCheckpointBusy = true;
        try
        {
            await action();
        }
        catch (HyperVException ex)
        {
            ShowError(ex);
        }
        finally
        {
            IsCheckpointBusy = false;
            await RefreshEntriesAsync(reportErrors: false);
            if (SelectedVm == vm)
                await LoadCheckpointsAsync();
        }
    }
}
