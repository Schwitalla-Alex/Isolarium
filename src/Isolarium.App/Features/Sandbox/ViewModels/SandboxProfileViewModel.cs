using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Features.Sandbox.Services;
using Isolarium.Core;
using Isolarium.Sandbox;

namespace Isolarium.App.Features.Sandbox.ViewModels;

/// <summary>
/// ViewModel des Sandbox-Profil-Dialogs („Neue Sandbox“ bzw. „Bearbeiten“): Profilname,
/// Freigaben, erweiterte Einstellungen und laufende Prüfung. Die Prüfung läuft im Hintergrund
/// (nie mehr als eine gleichzeitig) und nach jeder Änderung von selbst neu. Fehler sperren nur
/// „Speichern und starten“ – speichern lässt sich das Profil trotzdem (z. B. Stick gerade nicht
/// eingesteckt).
/// </summary>
public sealed partial class SandboxProfileViewModel : ObservableObject
{
    /// <summary>Zeitlimit für das Lesen der Laufwerksliste (Größen von Netzlaufwerken).</summary>
    private static readonly TimeSpan DriveListTimeout = TimeSpan.FromSeconds(3);

    private readonly ISandboxService _sandbox;
    private readonly SandboxEnvironmentProbe _probe;
    private readonly IDriveInfoProvider _drives;
    private readonly SandboxProfileStore _profiles;
    private readonly ISandboxProfileDialogs _dialogs;
    private readonly SandboxRunRegistry _runs;

    private bool _loading;
    private bool _nameTouched;

    /// <summary>Name der Profildatei, wie sie gerade auf der Platte liegt (nach einem Speichern der neue).</summary>
    private string? _currentName;
    private volatile int _version;
    private readonly object _gate = new();
    private Task? _checkLoop;
    private bool _loopRunning;
    private bool _pending;
    private bool _pendingForce;
    private SandboxEnvironment? _lastEnvironment;

    public SandboxProfileViewModel(ISandboxService sandbox, SandboxEnvironmentProbe probe, IDriveInfoProvider drives,
        SandboxProfileStore profiles, ISandboxProfileDialogs dialogs, SandboxRunRegistry runs, string? profileName = null)
    {
        _sandbox = sandbox;
        _probe = probe;
        _drives = drives;
        _profiles = profiles;
        _dialogs = dialogs;
        _runs = runs;
        OriginalName = _currentName = profileName;
        MemoryMB = SandboxSettings.DefaultMemoryMB.ToString(CultureInfo.CurrentCulture);
        Shares.CollectionChanged += (_, _) => OnSharesChanged();
    }

    /// <summary>Wird ausgelöst, wenn der Dialog geschlossen werden soll (true = gespeichert).</summary>
    public event EventHandler<bool>? CloseRequested;

    /// <summary>Name, unter dem das Profil gespeichert wurde (nach „Speichern“), sonst null.</summary>
    public string? SavedName { get; private set; }

    /// <summary>True, wenn mit „Speichern und starten“ eine Sandbox gestartet wurde.</summary>
    public bool Started { get; private set; }

    // ---------------------------------------------------------------- Einstellungen

    public ObservableCollection<SandboxShareItemViewModel> Shares { get; } = [];

    public bool HasShares => Shares.Count > 0;

    [ObservableProperty]
    public partial bool Networking { get; set; } = true;

    [ObservableProperty]
    public partial string MemoryMB { get; set; }

    [ObservableProperty]
    public partial bool Clipboard { get; set; } = true;

    [ObservableProperty]
    public partial bool Printer { get; set; }

    [ObservableProperty]
    public partial bool Microphone { get; set; }

    [ObservableProperty]
    public partial bool Camera { get; set; }

    [ObservableProperty]
    public partial bool VGpu { get; set; }

    [ObservableProperty]
    public partial string LogonCommand { get; set; } = "";

    /// <summary>Bereich „Erweitert“ (standardmäßig eingeklappt).</summary>
    [ObservableProperty]
    public partial bool IsAdvancedExpanded { get; set; }

    partial void OnNetworkingChanged(bool value) => SettingsChanged();
    partial void OnMemoryMBChanged(string value) => SettingsChanged();
    partial void OnClipboardChanged(bool value) => SettingsChanged();
    partial void OnPrinterChanged(bool value) => SettingsChanged();
    partial void OnMicrophoneChanged(bool value) => SettingsChanged();
    partial void OnCameraChanged(bool value) => SettingsChanged();
    partial void OnVGpuChanged(bool value) => SettingsChanged();
    partial void OnLogonCommandChanged(string value) => SettingsChanged();

    /// <summary>Text unter dem Startbefehl: was ohne eigenen Befehl passiert.</summary>
    public string LogonCommandHint => Shares.Count > 0
        ? $"Leer lassen: Nach der Anmeldung öffnet sich „{Shares[0].DesktopName}“ im Explorer."
        : "Leer lassen: Nach der Anmeldung passiert nichts Besonderes.";

    // ---------------------------------------------------------------- Prüfung

    /// <summary>Alle Meldungen gesammelt (über der Start-Schaltfläche).</summary>
    public ObservableCollection<CheckMessageViewModel> Checks { get; } = [];

    public AreaCheckViewModel SharesCheck { get; } = new();
    public AreaCheckViewModel NetworkingCheck { get; } = new();
    public AreaCheckViewModel MemoryCheck { get; } = new();
    public AreaCheckViewModel ClipboardCheck { get; } = new();
    public AreaCheckViewModel PrinterCheck { get; } = new();
    public AreaCheckViewModel MicrophoneCheck { get; } = new();
    public AreaCheckViewModel CameraCheck { get; } = new();
    public AreaCheckViewModel VGpuCheck { get; } = new();
    public AreaCheckViewModel LogonCommandCheck { get; } = new();

    [ObservableProperty]
    public partial bool IsChecking { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CheckSummary), nameof(HasErrors), nameof(SaveAndStartHint))]
    [NotifyCanExecuteChangedFor(nameof(SaveAndStartCommand))]
    public partial int ErrorCount { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CheckSummary))]
    public partial int WarningCount { get; private set; }

    /// <summary>True, wenn das Prüfergebnis zum aktuellen Stand der Einstellungen gehört.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CheckSummary), nameof(SaveAndStartHint))]
    [NotifyCanExecuteChangedFor(nameof(SaveAndStartCommand))]
    public partial bool IsCheckCurrent { get; private set; }

    public bool HasErrors => ErrorCount > 0;

    /// <summary>Zusammenfassung über der Meldungsliste.</summary>
    public string CheckSummary
    {
        get
        {
            if (!IsCheckCurrent)
                return "Einstellungen werden geprüft …";
            var errors = ErrorCount == 1 ? "1 Fehler" : $"{ErrorCount} Fehler";
            var warnings = WarningCount == 1 ? "1 Warnung" : $"{WarningCount} Warnungen";
            return (ErrorCount, WarningCount) switch
            {
                (0, 0) => "Alles geprüft – bereit zum Start.",
                (0, _) => $"{warnings} – Start ist möglich.",
                (_, 0) => $"{errors} – bitte beheben, vorher ist der Start gesperrt.",
                _ => $"{errors}, {warnings} – bitte die Fehler beheben, vorher ist der Start gesperrt.",
            };
        }
    }

    // ---------------------------------------------------------------- Profilname

    /// <summary>Name des Profils beim Öffnen (Modus Bearbeiten), bei einem neuen Profil null.</summary>
    public string? OriginalName { get; }

    public bool IsEditMode => OriginalName is not null;

    public string WindowTitle => IsEditMode ? $"Sandbox-Profil „{OriginalName}“ bearbeiten" : "Neue Sandbox";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NameError), nameof(VisibleNameError), nameof(SaveAndStartHint))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand), nameof(SaveAndStartCommand))]
    public partial string ProfileName { get; set; } = "";

    partial void OnProfileNameChanged(string value)
    {
        if (!_loading)
            _nameTouched = true;
        OnPropertyChanged(nameof(VisibleNameError));
    }

    /// <summary>Profil, mit dem die laufende Sandbox gestartet wurde (null, wenn keine läuft oder unbekannt).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NameError), nameof(VisibleNameError), nameof(SaveAndStartHint), nameof(IsRunningWithThisProfile))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand), nameof(SaveAndStartCommand))]
    public partial string? RunningProfile { get; private set; }

    /// <summary>Läuft gerade irgendeine Sandbox (auch außerhalb der App gestartet)?</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveAndStartHint))]
    [NotifyCanExecuteChangedFor(nameof(SaveAndStartCommand))]
    public partial bool IsSandboxRunning { get; private set; }

    /// <summary>Hinweis im Modus Bearbeiten: Änderungen wirken erst beim nächsten Start.</summary>
    public bool IsRunningWithThisProfile =>
        _currentName is not null && string.Equals(RunningProfile, _currentName, StringComparison.OrdinalIgnoreCase);

    private bool IsRename => _currentName is not null && !string.Equals(ProfileName.Trim(), _currentName, StringComparison.Ordinal);

    /// <summary>Fehler am Namensfeld; null, wenn der Name passt.</summary>
    public string? NameError
    {
        get
        {
            if (SandboxProfileStore.ValidateName(ProfileName) is { } error)
                return error;
            var name = ProfileName.Trim();
            var sameAsOriginal = string.Equals(name, _currentName, StringComparison.OrdinalIgnoreCase);
            if (!sameAsOriginal && SafeExists(name))
                return $"Ein Profil „{name}“ gibt es schon. Bitte einen anderen Namen wählen.";
            if (IsRename && IsRunningWithThisProfile)
                return "Umbenennen geht nicht, solange eine Sandbox mit diesem Profil läuft. Erst die Sandbox beenden.";
            return null;
        }
    }

    /// <summary>Fehler am Namensfeld erst zeigen, wenn der Benutzer etwas eingegeben hat (bzw. beim Bearbeiten sofort).</summary>
    public string? VisibleNameError => _nameTouched || IsEditMode ? NameError : null;

    /// <summary>Warum „Speichern und starten“ gesperrt ist (Tooltip); null, wenn es geht.</summary>
    public string? SaveAndStartHint
    {
        get
        {
            if (NameError is not null)
                return "Erst einen gültigen Profilnamen eingeben.";
            if (IsSandboxRunning)
                return RunningProfile is { } p
                    ? $"Es läuft schon eine Sandbox („{p}“) – erst beenden."
                    : "Es läuft schon eine Sandbox (außerhalb dieser App gestartet) – erst beenden.";
            if (!IsCheckCurrent)
                return "Die Einstellungen werden noch geprüft.";
            if (ErrorCount > 0)
                return "Erst die Fehler in der Prüfliste beheben. Speichern geht trotzdem.";
            return null;
        }
    }

    // ---------------------------------------------------------------- Start

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveAndStartCommand), nameof(SaveCommand), nameof(CancelCommand), nameof(AddFolderCommand),
        nameof(AddDriveCommand))]
    public partial bool IsStarting { get; private set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddDriveCommand))]
    public partial bool IsLoadingDrives { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string? ErrorMessage { get; set; }

    public bool HasError => ErrorMessage is not null;

    partial void OnErrorMessageChanged(string? value)
    {
        if (value is null)
            ErrorDetails = null;
    }

    [ObservableProperty]
    public partial string? ErrorDetails { get; private set; }

    /// <summary>Lädt im Modus Bearbeiten das Profil, ermittelt die laufende Sandbox und startet die erste Prüfung.</summary>
    public async Task InitializeAsync()
    {
        if (OriginalName is not null)
        {
            _loading = true;
            try
            {
                ProfileName = OriginalName;
            }
            finally
            {
                _loading = false;
            }

            LoadProfile(OriginalName);
        }

        await RefreshRunningAsync();
        await CheckAsync();
    }

    /// <summary>Welche Sandbox läuft gerade (für „Speichern und starten“ und das Umbenennen)?</summary>
    public async Task RefreshRunningAsync()
    {
        try
        {
            var status = await _sandbox.GetStatusAsync();
            IsSandboxRunning = status.IsRunning;
            RunningProfile = _runs.RunningProfile(status);
        }
        catch (Exception ex) when (ex is HyperVException or IOException or UnauthorizedAccessException)
        {
            // Unbekannt: beim nächsten Takt neu versuchen; der Start prüft ohnehin noch einmal.
        }
    }

    // ---------------------------------------------------------------- Freigaben

    private bool CanEdit() => !IsStarting;

    [RelayCommand(CanExecute = nameof(CanEdit))]
    private void AddFolder()
    {
        var folder = _dialogs.PickFolder(Shares.Count > 0 ? Shares[^1].Path : null);
        if (folder is null)
            return;
        AddShare(CreateFolderShare(folder, _drives.GetDrives()));
    }

    /// <summary>Freigabe für einen gewählten Ordner (immer nur lesbar).</summary>
    public static SandboxShare CreateFolderShare(string folder, IReadOnlyList<DriveEntry> drives)
    {
        var letter = SandboxShare.GetDriveLetter(folder);
        var drive = letter is null ? null : drives.FirstOrDefault(d => d.Letter == letter);
        var isRoot = letter is not null && folder.Trim().TrimEnd('\\').Length <= 2;
        if (isRoot && drive is not null)
            return CreateDriveShare(drive);

        return new SandboxShare
        {
            Path = folder.Trim(),
            AllowWrite = false,
            Kind = ShareKind.Folder,
            DriveKind = drive?.Kind ?? DriveKind.Unknown,
            NetworkPath = drive is { Kind: DriveKind.Network, NetworkPath: { } unc } ? SandboxShare.ToNetworkPath(folder, unc) : null,
        };
    }

    /// <summary>Freigabe für ein ganzes Laufwerk (immer nur lesbar, in der Sandbox als Desktop-Ordner).</summary>
    public static SandboxShare CreateDriveShare(DriveEntry drive) => new()
    {
        Path = drive.Root,
        AllowWrite = false,
        Kind = ShareKind.Drive,
        DriveKind = drive.Kind,
        Label = drive.Label,
        NetworkPath = drive.Kind == DriveKind.Network ? drive.NetworkPath : null,
    };

    private bool CanAddDrive() => CanEdit() && !IsLoadingDrives;

    [RelayCommand(CanExecute = nameof(CanAddDrive))]
    private async Task AddDriveAsync()
    {
        IReadOnlyList<DriveEntry> drives;
        IsLoadingDrives = true;
        try
        {
            drives = await _drives.GetDetailedDrivesAsync(DriveListTimeout);
        }
        finally
        {
            IsLoadingDrives = false;
        }

        var drive = _dialogs.PickDrive(drives);
        if (drive is not null)
            AddShare(CreateDriveShare(drive));
    }

    private void AddShare(SandboxShare share) =>
        Shares.Add(new SandboxShareItemViewModel(share, RemoveShare, SettingsChanged));

    private void RemoveShare(SandboxShareItemViewModel item)
    {
        if (!IsStarting)
            Shares.Remove(item);
    }

    private void OnSharesChanged()
    {
        if (_loading)
            return;
        var names = SandboxConfigBuilder.GetDesktopNames(Shares.Select(s => s.Share).ToList());
        for (var i = 0; i < Shares.Count; i++)
            Shares[i].DesktopName = names[i];
        OnPropertyChanged(nameof(HasShares));
        OnPropertyChanged(nameof(LogonCommandHint));
        SettingsChanged();
    }

    // ---------------------------------------------------------------- Einstellungen ↔ Profil

    public SandboxSettings BuildSettings() => new()
    {
        Shares = Shares.Select(s => s.Share).ToList(),
        Networking = Networking,
        MemoryMB = ParseMemory() ?? 0,
        Clipboard = Clipboard,
        Printer = Printer,
        Microphone = Microphone,
        Camera = Camera,
        VGpu = VGpu,
        LogonCommand = string.IsNullOrWhiteSpace(LogonCommand) ? null : LogonCommand.Trim(),
    };

    private int? ParseMemory() =>
        int.TryParse(MemoryMB, NumberStyles.Integer, CultureInfo.CurrentCulture, out var mb) ? mb : null;

    /// <summary>Übernimmt Einstellungen (z. B. aus einem Profil) in den Dialog.</summary>
    public void ApplySettings(SandboxSettings settings)
    {
        _loading = true;
        try
        {
            Shares.Clear();
            foreach (var share in settings.Shares)
                AddShare(share);
            Networking = settings.Networking;
            MemoryMB = settings.MemoryMB.ToString(CultureInfo.CurrentCulture);
            Clipboard = settings.Clipboard;
            Printer = settings.Printer;
            Microphone = settings.Microphone;
            Camera = settings.Camera;
            VGpu = settings.VGpu;
            LogonCommand = settings.LogonCommand ?? "";

            // Abweichungen von den Vorgaben im Bereich „Erweitert“ sichtbar machen.
            IsAdvancedExpanded |= settings.Printer || settings.Microphone || settings.Camera || settings.VGpu
                                  || !settings.Clipboard || !string.IsNullOrWhiteSpace(settings.LogonCommand);
        }
        finally
        {
            _loading = false;
        }

        OnSharesChanged();
    }

    private void LoadProfile(string name)
    {
        ErrorMessage = null;
        try
        {
            ApplySettings(_profiles.Load(name));
        }
        catch (Exception ex) when (ex is SandboxException or IOException or UnauthorizedAccessException)
        {
            ErrorMessage = $"Das Profil „{name}“ konnte nicht geladen werden.";
            ErrorDetails = ex is HyperVException h ? h.TechnicalDetails ?? ex.Message : ex.Message;
        }
    }

    private bool CanSave() => !IsStarting && NameError is null;

    /// <summary>Speichert das Profil – auch mit Prüffehlern (gesperrt ist dann nur das Starten).</summary>
    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        if (SaveProfile())
            CloseRequested?.Invoke(this, true);
    }

    /// <summary>Speichert unter dem eingegebenen Namen; beim Umbenennen wird die alte Datei entfernt.</summary>
    private bool SaveProfile()
    {
        if (NameError is { } error)
        {
            _dialogs.ShowError("Profil speichern", error);
            return false;
        }

        var name = ProfileName.Trim();
        try
        {
            var settings = BuildSettings() with { MemoryMB = ParseMemory() ?? SandboxSettings.DefaultMemoryMB };
            _profiles.Save(name, settings);

            // Umbenannt (nicht nur Groß-/Kleinschreibung geändert): alte Datei weg, gemerkten Lauf mitziehen.
            if (_currentName is not null && !string.Equals(_currentName, name, StringComparison.OrdinalIgnoreCase))
            {
                _profiles.Delete(_currentName);
                _runs.Rename(_currentName, name);
            }

            _profiles.LastUsed = name;
            SavedName = _currentName = name;
            OnPropertyChanged(nameof(NameError));
            OnPropertyChanged(nameof(VisibleNameError));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            _dialogs.ShowError("Profil speichern", $"Das Profil „{name}“ konnte nicht gespeichert werden: {ex.Message}");
            return false;
        }
    }

    private bool SafeExists(string name)
    {
        try
        {
            return _profiles.Exists(name);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return false;
        }
    }

    // ---------------------------------------------------------------- Prüfung

    private void SettingsChanged()
    {
        if (_loading)
            return;
        _version++;
        IsCheckCurrent = false;
        ScheduleCheck(force: false);
    }

    /// <summary>Gerätemeldung von Windows (USB-Stick eingesteckt/entfernt, Netzlaufwerk verbunden …).</summary>
    public void OnDevicesChanged()
    {
        _probe.InvalidateDevices();
        ScheduleCheck(force: false);
    }

    /// <summary>Regelmäßige Prüfung im Hintergrund (freier Arbeitsspeicher, Netzlaufwerke, laufende Sandbox).</summary>
    public void OnTimer()
    {
        if (IsStarting)
            return;
        ScheduleCheck(force: false);
        _ = RefreshRunningAsync();
    }

    /// <summary>„Erneut prüfen“: auch nicht erreichbare Server sofort neu abfragen. Bleibt immer bedienbar.</summary>
    [RelayCommand]
    private void Recheck() => ScheduleCheck(force: true);

    /// <summary>Startet eine Prüfung bzw. merkt sie vor, wenn gerade eine läuft. Fertig, wenn keine mehr aussteht.</summary>
    public Task CheckAsync(bool force = false)
    {
        ScheduleCheck(force);
        return _checkLoop ?? Task.CompletedTask;
    }

    private void ScheduleCheck(bool force)
    {
        lock (_gate)
        {
            if (_loopRunning)
            {
                // Eine Prüfung läuft: keine zweite starten, sondern danach noch einmal prüfen.
                _pending = true;
                _pendingForce |= force;
                return;
            }

            _loopRunning = true;
        }

        _checkLoop = RunCheckLoopAsync(force);
    }

    private async Task RunCheckLoopAsync(bool force)
    {
        IsChecking = true;
        try
        {
            while (true)
            {
                var version = _version;
                var settings = BuildSettings();
                SandboxEnvironment env;
                try
                {
                    env = await _probe.ProbeAsync(settings, force);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Unerwarteter Fehler beim Ermitteln: mit dem letzten Stand weiterprüfen.
                    env = _lastEnvironment ?? new SandboxEnvironment();
                }

                _lastEnvironment = env;
                IsSandboxRunning = env.SandboxRunning;
                if (!env.SandboxRunning)
                    RunningProfile = null;
                var current = version == _version;
                if (current)
                {
                    Apply(SandboxChecker.Check(settings, env));
                    IsCheckCurrent = true;
                }

                lock (_gate)
                {
                    if (current && !_pending)
                    {
                        _loopRunning = false;
                        break;
                    }

                    // Während der Prüfung geändert oder neu angefordert – gleich noch einmal.
                    force = _pendingForce;
                    _pending = false;
                    _pendingForce = false;
                }
            }
        }
        catch
        {
            lock (_gate)
                _loopRunning = false;
            throw;
        }
        finally
        {
            IsChecking = false;
        }
    }

    private void Apply(IReadOnlyList<SandboxCheck> checks)
    {
        var list = checks.ToList();
        if (ParseMemory() is null)
        {
            // Keine Zahl: eigene Meldung statt der Speicherprüfungen.
            list.RemoveAll(c => c.Area == CheckArea.Memory);
            list.Insert(0, new SandboxCheck(CheckSeverity.Error, CheckArea.Memory,
                $"Arbeitsspeicher „{MemoryMB}“ geht nicht, weil das keine ganze Zahl ist. So beheben: eine Zahl in MB eintragen, z. B. {SandboxSettings.DefaultMemoryMB}."));
        }

        Checks.Clear();
        foreach (var check in list.OrderByDescending(c => c.Severity))
            Checks.Add(new CheckMessageViewModel(check));

        for (var i = 0; i < Shares.Count; i++)
        {
            var index = i;
            Shares[i].SetMessages(list.Where(c => c.ShareIndex == index));
        }

        IEnumerable<SandboxCheck> Area(CheckArea area) => list.Where(c => c.Area == area && c.ShareIndex < 0);
        SharesCheck.Set(Area(CheckArea.Shares).Concat(Area(CheckArea.General)));
        NetworkingCheck.Set(Area(CheckArea.Networking));
        MemoryCheck.Set(Area(CheckArea.Memory));
        ClipboardCheck.Set(Area(CheckArea.Clipboard));
        PrinterCheck.Set(Area(CheckArea.Printer));
        MicrophoneCheck.Set(Area(CheckArea.Microphone));
        CameraCheck.Set(Area(CheckArea.Camera));
        VGpuCheck.Set(Area(CheckArea.VGpu));
        LogonCommandCheck.Set(Area(CheckArea.LogonCommand));

        ErrorCount = list.Count(c => c.IsError);
        WarningCount = list.Count - ErrorCount;
        OnPropertyChanged(nameof(CheckSummary));
    }

    // ---------------------------------------------------------------- Speichern und starten / Abbrechen

    private bool CanSaveAndStart() => SaveAndStartHint is null && !IsStarting;

    /// <summary>Speichert, prüft unmittelbar vorher noch einmal, startet die Sandbox und merkt sich Profil und ID.</summary>
    [RelayCommand(CanExecute = nameof(CanSaveAndStart))]
    private async Task SaveAndStartAsync()
    {
        ErrorMessage = null;
        var started = false;
        IsStarting = true;
        try
        {
            if (!SaveProfile())
                return;

            // Unmittelbar vor dem Start noch einmal alles prüfen (z. B. Stick inzwischen gezogen).
            await CheckAsync(force: true);
            await RefreshRunningAsync();
            if (ErrorCount > 0 || !IsCheckCurrent || IsSandboxRunning)
                return;

            // Netzlaufwerke mit dem aktuellen UNC-Pfad freigeben.
            var drives = _lastEnvironment?.Drives ?? [];
            foreach (var item in Shares)
            {
                var share = item.Share;
                if (share.DriveLetter is { } letter && drives.FirstOrDefault(d => d.Letter == letter) is { Kind: DriveKind.Network })
                    item.UpdateNetworkPath(SandboxEnvironmentProbe.ResolveHostFolder(share, drives));
            }

            await _sandbox.StartAsync(BuildSettings());
            started = true;
            Started = true;
            await RememberRunAsync(SavedName!);
        }
        catch (HyperVException ex)
        {
            ErrorMessage = ex.Message;
            ErrorDetails = ex.TechnicalDetails;
        }
        finally
        {
            IsStarting = false;
        }

        // Erst nach IsStarting = false schließen – sonst bricht OnClosing das Schließen ab.
        // Gespeichert ist das Profil auch bei einem Startfehler; der Dialog bleibt dann offen.
        if (started)
            CloseRequested?.Invoke(this, true);
    }

    /// <summary>Merkt sich, mit welchem Profil die Sandbox läuft („wsb list“ kennt nur die ID).</summary>
    private async Task RememberRunAsync(string profile)
    {
        try
        {
            var status = await _sandbox.GetStatusAsync();
            _runs.Remember(profile, status.Id, DateTime.Now);
        }
        catch (Exception ex) when (ex is HyperVException or IOException or UnauthorizedAccessException)
        {
            // Nur für die Anzeige „läuft“ in der Liste – kein Fehler für den Start.
        }
    }

    [RelayCommand(CanExecute = nameof(CanEdit))]
    private void Cancel() => CloseRequested?.Invoke(this, false);
}
