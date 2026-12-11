using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Resources;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Core.Models;
using Isolarium.Core.Services;
using Isolarium.Core.Validation;

namespace Isolarium.App.Features.HyperV.ViewModels;

/// <summary>Auswahl im Feld "Netzwerk".</summary>
/// <param name="NoAdapter">True bei „Kein Netzwerk“: die VM bekommt keine Netzwerkkarte.</param>
public sealed record SwitchOption(string DisplayName, string? SwitchName, bool NoAdapter = false)
{
    // Bei jedem Zugriff neu (Text in der aktuellen Sprache); als record gleich, solange Text und Werte gleich sind.
    public static SwitchOption NoNetwork => new(AppStrings.NewVm_NoNetwork, null, NoAdapter: true);
    public static SwitchOption NotConnected => new(AppStrings.NewVm_NotConnected, null);
}

/// <summary>
/// Vorgaben für eine übernommene VM (VirtualBox/VMware): Werte aus der Konfiguration und die
/// umgewandelten VHDX-Dateien (die erste ist die Startplatte).
/// </summary>
/// <param name="Source">Woher die Werte stammen (für den Hinweis im Dialog), z. B. „TEST.vbox“.</param>
public sealed record ForeignVmPreset(
    string Name,
    long? MemoryMB,
    int? ProcessorCount,
    int Generation,
    IReadOnlyList<string> DiskPaths,
    global::Isolarium.Migration.GuestOsFamily GuestOs,
    string Source);

/// <summary>ViewModel des Dialogs "Neue VM".</summary>
public sealed partial class NewVmViewModel : ObservableObject
{
    private readonly IHyperVService _hyperV;
    private readonly NewVmRequestValidator _validator;
    private readonly IFilePickerService _filePicker;
    private readonly HostInfo _host;
    private readonly IReadOnlyList<string> _existingNames;

    /// <summary>Fehler erst anzeigen, wenn der Benutzer das Feld bearbeitet oder "Erstellen" gewählt hat.</summary>
    private readonly HashSet<string> _touched = new(StringComparer.Ordinal);
    private bool _showAllErrors;

    public NewVmViewModel(
        IHyperVService hyperV,
        NewVmRequestValidator validator,
        IFilePickerService filePicker,
        HostInfo host,
        IReadOnlyList<VirtualSwitchInfo> switches,
        IReadOnlyList<string> existingVmNames)
    {
        _hyperV = hyperV;
        _validator = validator;
        _filePicker = filePicker;
        _host = host;
        _existingNames = existingVmNames;

        SwitchOptions = [SwitchOption.NoNetwork, SwitchOption.NotConnected, .. switches.Select(s => new SwitchOption(s.DisplayName, s.Name))];
        SelectedSwitch = SwitchOptions.FirstOrDefault(o => o.SwitchName == "Default Switch")
                         ?? SwitchOptions.Skip(2).FirstOrDefault()
                         ?? SwitchOption.NotConnected;

        Name = UniqueName(AppStrings.NewVm_DefaultName);
        Path = host.VirtualMachinePath;
        ProcessorCount = Math.Min(2, Math.Max(1, host.LogicalProcessorCount)).ToString(CultureInfo.CurrentCulture);

        // Vorgaben gelten nicht als "bearbeitet" – Fehler erscheinen erst nach Eingaben.
        _touched.Clear();
        Validate();
    }

    /// <summary>Wird ausgelöst, wenn der Dialog geschlossen werden soll (true = VM angelegt).</summary>
    public event EventHandler<bool>? CloseRequested;

    public IReadOnlyList<SwitchOption> SwitchOptions { get; }

    public FieldErrors Errors { get; } = new();

    public int MaxProcessorCount => Math.Max(1, _host.LogicalProcessorCount);

    public string HostMemoryText => Core.Formatting.DisplayFormat.Bytes(_host.MemoryCapacityBytes);

    /// <summary>Hinweis unter dem Arbeitsspeicher, z. B. „Dieser Rechner hat 32,0 GB.“</summary>
    public string HostMemoryHint => Loc.Format(AppStrings.NewVm_HostMemory, ("memory", HostMemoryText));

    /// <summary>Hinweis unter den Prozessoren, z. B. „Höchstens 14 (logische Prozessoren).“</summary>
    public string MaxProcessorHint => Loc.Format(AppStrings.NewVm_MaxProcessors, ("max", MaxProcessorCount));

    /// <summary>Die angelegte VM (nach Erfolg).</summary>
    public VirtualMachineInfo? CreatedVm { get; private set; }

    // ---------------------------------------------------------------- Eingaben

    [ObservableProperty] public partial string Name { get; set; } = "";
    [ObservableProperty] public partial string Path { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsGeneration1), nameof(IsGeneration2))]
    public partial int Generation { get; set; } = 2;

    public bool IsGeneration1
    {
        get => Generation == 1;
        set { if (value) Generation = 1; }
    }

    public bool IsGeneration2
    {
        get => Generation == 2;
        set { if (value) Generation = 2; }
    }

    [ObservableProperty] public partial string MemoryStartupMB { get; set; } = "2048";
    [ObservableProperty] public partial bool DynamicMemory { get; set; }
    [ObservableProperty] public partial string MemoryMinimumMB { get; set; } = "512";
    [ObservableProperty] public partial string MemoryMaximumMB { get; set; } = "4096";
    [ObservableProperty] public partial string ProcessorCount { get; set; } = "2";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNewDisk), nameof(IsExistingDisk), nameof(IsNoDisk))]
    public partial DiskMode DiskMode { get; set; } = DiskMode.New;

    public bool IsNewDisk { get => DiskMode == DiskMode.New; set { if (value) DiskMode = DiskMode.New; } }
    public bool IsExistingDisk { get => DiskMode == DiskMode.Existing; set { if (value) DiskMode = DiskMode.Existing; } }
    public bool IsNoDisk { get => DiskMode == DiskMode.None; set { if (value) DiskMode = DiskMode.None; } }

    [ObservableProperty] public partial string NewDiskSizeGB { get; set; } = "64";
    [ObservableProperty] public partial string ExistingDiskPath { get; set; } = "";

    /// <summary>Weitere vorhandene Platten (nur bei übernommenen VMs; werden nach der Startplatte angehängt).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasAdditionalDisks), nameof(AdditionalDisksText))]
    public partial IReadOnlyList<string> AdditionalDiskPaths { get; private set; } = [];

    public bool HasAdditionalDisks => AdditionalDiskPaths.Count > 0;

    public string AdditionalDisksText => string.Join(Environment.NewLine, AdditionalDiskPaths);

    /// <summary>Hinweis oben im Dialog, woher die Vorgaben stammen (null = keiner).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPresetHint))]
    public partial string? PresetHint { get; private set; }

    public bool HasPresetHint => PresetHint is not null;
    [ObservableProperty] public partial SwitchOption SelectedSwitch { get; set; }
    /// <summary>Installationsmedium: ISO-Datei (Voreinstellung) oder bewusst keines.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNoInstallMedia))]
    public partial bool InstallFromIso { get; set; } = true;

    public bool IsNoInstallMedia { get => !InstallFromIso; set { if (value) InstallFromIso = false; } }

    [ObservableProperty] public partial string IsoPath { get; set; } = "";
    [ObservableProperty] public partial bool SecureBoot { get; set; } = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWindowsTemplate), nameof(IsLinuxTemplate))]
    public partial SecureBootTemplate SecureBootTemplate { get; set; } = SecureBootTemplate.Windows;

    public bool IsWindowsTemplate { get => SecureBootTemplate == SecureBootTemplate.Windows; set { if (value) SecureBootTemplate = SecureBootTemplate.Windows; } }
    public bool IsLinuxTemplate { get => SecureBootTemplate == SecureBootTemplate.UefiCertificateAuthority; set { if (value) SecureBootTemplate = SecureBootTemplate.UefiCertificateAuthority; } }

    [ObservableProperty] public partial bool EnableTpm { get; set; }

    /// <summary>Automatische Checkpoints beim Start der VM – standardmäßig aus.</summary>
    [ObservableProperty] public partial bool AutomaticCheckpoints { get; set; }

    /// <summary>True, wenn der Standardspeicherort von Hyper-V gewählt ist.</summary>
    public bool IsDefaultLocation => NewVmRequest.IsSameFolder(Path, _host.VirtualMachinePath);

    /// <summary>Erklärung unter dem Speicherort.</summary>
    public string LocationHint => IsDefaultLocation
        ? Loc.Format(AppStrings.NewVm_LocationHintDefault, ("folder", _host.VirtualHardDiskPath))
        : AppStrings.NewVm_LocationHintCustom;

    /// <summary>Vorschau, wo die neue VHDX angelegt wird (nur der Pfad; die Beschriftung steht in der Ansicht, damit der Pfad
    /// links nach rechts laufen kann).</summary>
    public string NewDiskPathPreview =>
        string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Path) ? "" : BuildRequest(out _).GetNewDiskPath();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CreateCommand), nameof(CancelCommand))]
    public partial bool IsCreating { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string? ErrorMessage { get; private set; }

    /// <summary>Vollständiger technischer Fehlertext für "Details anzeigen".</summary>
    [ObservableProperty]
    public partial string? ErrorDetails { get; private set; }

    partial void OnErrorMessageChanged(string? value)
    {
        if (value is null)
            ErrorDetails = null;
    }

    public bool HasError => ErrorMessage is not null;

    private static string CorrectInputsMessage => AppStrings.NewVm_CorrectInputs;

    protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.PropertyName is nameof(Errors) or nameof(IsCreating) or nameof(ErrorMessage) or nameof(HasError)
            or nameof(ErrorDetails) or nameof(NewDiskPathPreview) or nameof(IsDefaultLocation) or nameof(LocationHint) or null)
            return;

        _touched.Add(e.PropertyName!);
        if (e.PropertyName is nameof(Name) or nameof(Path))
            OnPropertyChanged(nameof(NewDiskPathPreview));
        if (e.PropertyName is nameof(Path))
        {
            OnPropertyChanged(nameof(IsDefaultLocation));
            OnPropertyChanged(nameof(LocationHint));
        }

        // Die Sammelmeldung verschwindet, sobald alle Eingaben stimmen.
        if (Validate() && ErrorMessage == CorrectInputsMessage)
            ErrorMessage = null;
    }

    // ---------------------------------------------------------------- Befehle

    /// <summary>Vorgaben für einen Windows-11-Gast: Gen. 2, Secure Boot, TPM, 4 GB, 2 CPUs, 64 GB.</summary>
    [RelayCommand]
    private void ApplyWindows11Preset()
    {
        Generation = 2;
        SecureBoot = true;
        SecureBootTemplate = SecureBootTemplate.Windows;
        EnableTpm = true;
        AutomaticCheckpoints = false;
        DynamicMemory = false;
        MemoryStartupMB = "4096";
        ProcessorCount = Math.Min(2, MaxProcessorCount).ToString(CultureInfo.CurrentCulture);
        if (DiskMode == DiskMode.New && ParseInt(NewDiskSizeGB) is null or < 64)
            NewDiskSizeGB = "64";
    }

    /// <summary>
    /// Vorgaben für eine VM aus einem Systemabbild (Disk2vhd): Generation 2, vorhandene VHDX,
    /// Secure Boot und TPM an, kein Installationsmedium und <b>kein Netzwerk</b> – eine Kopie des
    /// eigenen Rechners hat denselben Computernamen und gehört nicht ins selbe Netzwerk.
    /// </summary>
    public void ApplySystemImagePreset(string vhdxPath)
    {
        ApplyWindows11Preset();
        DiskMode = DiskMode.Existing;
        ExistingDiskPath = vhdxPath;
        IsNoInstallMedia = true;
        SelectedSwitch = SwitchOption.NoNetwork;
        Name = UniqueName(System.IO.Path.GetFileNameWithoutExtension(vhdxPath));
        _touched.Clear();
        Validate();
    }

    /// <summary>
    /// Vorgaben für eine übernommene VM: Werte der Quelle, die umgewandelten Platten, kein
    /// Installationsmedium und <b>kein Netzwerk</b> – damit eine fremde VM nicht unbeabsichtigt ins
    /// Netzwerk kommt. Secure Boot richtet sich nach dem Gast (Linux → Vorlage „Microsoft UEFI CA“).
    /// </summary>
    public void ApplyForeignVmPreset(ForeignVmPreset preset)
    {
        Generation = preset.Generation;
        DynamicMemory = false;
        AutomaticCheckpoints = false;
        MemoryStartupMB = (preset.MemoryMB ?? 2048).ToString(CultureInfo.CurrentCulture);
        ProcessorCount = Math.Clamp(preset.ProcessorCount ?? 2, 1, MaxProcessorCount).ToString(CultureInfo.CurrentCulture);
        DiskMode = DiskMode.Existing;
        ExistingDiskPath = preset.DiskPaths.FirstOrDefault() ?? "";
        AdditionalDiskPaths = preset.DiskPaths.Skip(1).ToList();
        IsNoInstallMedia = true;
        SelectedSwitch = SwitchOption.NoNetwork;

        var unknownGuest = false;
        switch (preset.GuestOs)
        {
            case global::Isolarium.Migration.GuestOsFamily.Linux:
                SecureBoot = true;
                SecureBootTemplate = SecureBootTemplate.UefiCertificateAuthority;
                EnableTpm = false;
                break;
            case global::Isolarium.Migration.GuestOsFamily.Windows:
                SecureBoot = true;
                SecureBootTemplate = SecureBootTemplate.Windows;
                EnableTpm = preset.Generation == 2;
                break;
            case global::Isolarium.Migration.GuestOsFamily.Other:
                SecureBoot = false;
                EnableTpm = false;
                break;
            default:
                SecureBoot = true;
                SecureBootTemplate = SecureBootTemplate.Windows;
                EnableTpm = false;
                if (preset.Generation == 2)
                    unknownGuest = true;
                break;
        }

        PresetHint = Loc.Format(unknownGuest ? AppStrings.NewVm_PresetHint_UnknownGuest : AppStrings.NewVm_PresetHint, ("source", preset.Source));
        Name = UniqueName(preset.Name);
        _touched.Clear();
        Validate();
    }

    [RelayCommand]
    private void UseDefaultPath() => Path = _host.VirtualMachinePath;

    [RelayCommand]
    private void BrowsePath()
    {
        if (_filePicker.PickFolder(AppStrings.NewVm_PickFolder, Path) is { } folder)
            Path = folder;
    }

    [RelayCommand]
    private void BrowseExistingDisk()
    {
        if (_filePicker.PickFile(AppStrings.NewVm_PickDisk,
                AppStrings.NewVm_PickDiskFilter,
                string.IsNullOrWhiteSpace(ExistingDiskPath) ? System.IO.Path.Combine(_host.VirtualHardDiskPath, "x") : ExistingDiskPath) is { } file)
        {
            ExistingDiskPath = file;
            DiskMode = DiskMode.Existing;
        }
    }

    [RelayCommand]
    private void BrowseIso()
    {
        if (_filePicker.PickFile(AppStrings.NewVm_PickIso,
                AppStrings.NewVm_PickIsoFilter, IsoPath) is { } file)
        {
            IsoPath = file;
            InstallFromIso = true;
        }
    }

    private bool CanCreate() => !IsCreating;

    [RelayCommand(CanExecute = nameof(CanCreate))]
    private async Task CreateAsync()
    {
        _showAllErrors = true;
        ErrorMessage = null;
        if (!Validate())
        {
            ErrorMessage = CorrectInputsMessage;
            return;
        }

        var request = BuildRequest(out _);
        IsCreating = true;
        try
        {
            CreatedVm = await _hyperV.CreateVirtualMachineAsync(request);
        }
        catch (HyperVException ex)
        {
            ErrorMessage = ex.Message;
            ErrorDetails = ex.TechnicalDetails;
        }
        finally
        {
            IsCreating = false;
        }

        // Erst nach IsCreating = false schließen – sonst bricht OnClosing des Fensters das Schließen ab.
        if (CreatedVm is not null)
            CloseRequested?.Invoke(this, true);
    }

    [RelayCommand(CanExecute = nameof(CanCreate))]
    private void Cancel() => CloseRequested?.Invoke(this, false);

    // ---------------------------------------------------------------- Prüfung

    /// <summary>Baut die Anfrage aus den Eingaben; Zahlen, die sich nicht lesen lassen, landen in <paramref name="parseErrors"/>.</summary>
    public NewVmRequest BuildRequest(out Dictionary<string, string> parseErrors)
    {
        var errors = new Dictionary<string, string>();
        parseErrors = errors;
        long ParseMemory(string text, string field)
        {
            if (ParseLong(text) is { } value) return value;
            errors[field] = AppStrings.NewVm_Error_WholeNumberMb;
            return 0;
        }

        var cpu = ParseInt(ProcessorCount);
        if (cpu is null) parseErrors[nameof(NewVmRequest.ProcessorCount)] = AppStrings.NewVm_Error_WholeNumber;
        var size = ParseInt(NewDiskSizeGB);
        if (size is null && DiskMode == DiskMode.New) parseErrors[nameof(NewVmRequest.NewDiskSizeGB)] = AppStrings.NewVm_Error_WholeNumberGb;

        return new NewVmRequest
        {
            Name = Name ?? "",
            Path = (Path ?? "").Trim(),
            UseHostDefaultLocation = IsDefaultLocation,
            HostDiskFolder = _host.VirtualHardDiskPath,
            Generation = Generation,
            MemoryStartupMB = ParseMemory(MemoryStartupMB, nameof(NewVmRequest.MemoryStartupMB)),
            DynamicMemory = DynamicMemory,
            MemoryMinimumMB = DynamicMemory ? ParseMemory(MemoryMinimumMB, nameof(NewVmRequest.MemoryMinimumMB)) : 0,
            MemoryMaximumMB = DynamicMemory ? ParseMemory(MemoryMaximumMB, nameof(NewVmRequest.MemoryMaximumMB)) : 0,
            ProcessorCount = cpu ?? 0,
            DiskMode = DiskMode,
            NewDiskSizeGB = size ?? 0,
            ExistingDiskPath = DiskMode == DiskMode.Existing ? NullIfEmpty(ExistingDiskPath) : null,
            AdditionalDiskPaths = DiskMode == DiskMode.Existing ? AdditionalDiskPaths : [],
            SwitchName = SelectedSwitch?.SwitchName,
            NoNetworkAdapter = SelectedSwitch?.NoAdapter == true,
            InstallFromIso = InstallFromIso,
            IsoPath = InstallFromIso ? NullIfEmpty(IsoPath) : null,
            SecureBoot = SecureBoot,
            SecureBootTemplate = SecureBootTemplate,
            EnableTpm = Generation == 2 && EnableTpm,
            AutomaticCheckpoints = AutomaticCheckpoints,
        };
    }

    /// <summary>Prüft alle Eingaben und aktualisiert die Fehleranzeige. True, wenn alles gültig ist.</summary>
    public bool Validate()
    {
        var request = BuildRequest(out var parseErrors);
        var result = _validator.Validate(request, _existingNames, MaxProcessorCount, _host.MemoryCapacityBytes);

        var all = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (field, messages) in result.Errors)
            all[field] = messages[0];
        foreach (var (field, message) in parseErrors)
            all[field] = message;

        var visible = _showAllErrors ? all : all.Where(kv => _touched.Contains(kv.Key)).ToDictionary();
        Errors.Set(visible);
        return all.Count == 0;
    }

    private string UniqueName(string baseName)
    {
        var name = baseName;
        for (var i = 2; _existingNames.Contains(name, StringComparer.OrdinalIgnoreCase); i++)
            name = $"{baseName} ({i})";
        return name;
    }

    private static long? ParseLong(string? text) =>
        long.TryParse(text?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var v) ? v : null;

    private static int? ParseInt(string? text) =>
        int.TryParse(text?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out var v) ? v : null;

    private static string? NullIfEmpty(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
