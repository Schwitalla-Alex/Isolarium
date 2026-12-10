using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Controls;
using Isolarium.App.Resources;
using Isolarium.Core;
using Isolarium.Core.Checks;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.Core.Resources;
using Isolarium.Core.Models;
using Isolarium.Core.Services;
using Isolarium.Migration;

namespace Isolarium.App.Features.Migration.ViewModels;

/// <summary>Eine Auswahl im Netzwerk-Feld einer Netzwerkkarte.</summary>
public sealed record AdapterOption(string DisplayName, AdapterChoice Choice)
{
    public override string ToString() => DisplayName;
}

/// <summary>Eine Netzwerkkarte der zu importierenden VM mit der Auswahl des Switches.</summary>
public sealed partial class ImportAdapterViewModel : ObservableObject
{
    public ImportAdapterViewModel(ImportAdapter adapter, IReadOnlyList<VirtualSwitchInfo> switches, Action changed)
    {
        Adapter = adapter;
        var options = new List<AdapterOption> { new(AppStrings.Import_Adapter_None, new AdapterChoice.Remove()) };
        if (adapter.SwitchName is { } own && !adapter.SwitchMissing)
            options.Add(new(Loc.Format(AppStrings.Import_Adapter_Keep, ("switch", own)), new AdapterChoice.Keep()));
        else if (adapter.SwitchName is null)
            options.Add(new(AppStrings.Import_Adapter_KeepNotConnected, new AdapterChoice.Keep()));
        options.AddRange(switches
            .Where(s => !string.Equals(s.Name, adapter.SwitchName, StringComparison.OrdinalIgnoreCase) || adapter.SwitchMissing)
            .Select(s => new AdapterOption(Loc.Format(AppStrings.Import_Adapter_Connect, ("switch", s.Name)), new AdapterChoice.Connect(s.Name))));
        Options = options;
        // Fehlt der Switch, ist „Kein Netzwerk“ vorgewählt – die VM kommt nicht unbeabsichtigt ins Netz.
        Selected = adapter.SwitchMissing ? options[0] : options.First(o => o.Choice is AdapterChoice.Keep);
        _changed = changed;
    }

    private readonly Action? _changed;

    public ImportAdapter Adapter { get; }

    public IReadOnlyList<AdapterOption> Options { get; }

    [ObservableProperty]
    public partial AdapterOption Selected { get; set; }

    partial void OnSelectedChanged(AdapterOption value) => _changed?.Invoke();

    public string Label => Adapter.SwitchName is { } sw
        ? Adapter.SwitchMissing
            ? Loc.Format(AppStrings.Import_AdapterLabel_Missing, ("adapter", Adapter.Name), ("switch", sw))
            : Loc.Format(AppStrings.Import_AdapterLabel_Connected, ("adapter", Adapter.Name), ("switch", sw))
        : Loc.Format(AppStrings.Import_AdapterLabel_NotConnected, ("adapter", Adapter.Name));

    /// <summary>Name für Screenreader (das ItemsControl meldet Einträge über ToString).</summary>
    public override string ToString() => Label;
}

/// <summary>
/// Dialog „Hyper-V-Export importieren“: Export wählen, Importart, Compare-VM, Probleme lösen
/// (fehlender Switch, Name vergeben), dann Import-VM. Während des Imports gibt es keinen Abbruch.
/// </summary>
public sealed partial class ImportVmViewModel : ObservableObject
{
    private readonly IHyperVService _hyperV;
    private readonly HostInfo _host;
    private readonly IReadOnlyList<VirtualSwitchInfo> _switches;
    private readonly IReadOnlyList<string> _existingNames;
    private readonly Func<string, long?> _freeBytes;
    private int _compareVersion;
    private bool _started; // erst nach dem ersten CompareAsync auf Änderungen reagieren

    public ImportVmViewModel(IHyperVService hyperV, HostInfo host, IReadOnlyList<VirtualSwitchInfo> switches,
        IReadOnlyList<string> existingNames, string folder, Func<string, long?>? freeBytes = null)
    {
        _hyperV = hyperV;
        _host = host;
        _switches = switches;
        _existingNames = existingNames;
        _freeBytes = freeBytes ?? ForeignVmProbe.GetFreeBytes;
        Folder = folder;
        Entries = HyperVExportLocator.Find(folder);
        SelectedEntry = Entries.FirstOrDefault();
    }

    public string Folder { get; }

    public IReadOnlyList<HyperVExportEntry> Entries { get; }

    public bool HasEntries => Entries.Count > 0;

    public bool HasSeveralEntries => Entries.Count > 1;

    public event EventHandler<bool>? CloseRequested;

    [ObservableProperty]
    public partial HyperVExportEntry? SelectedEntry { get; set; }

    partial void OnSelectedEntryChanged(HyperVExportEntry? value)
    {
        if (_started)
            _ = CompareAsync();
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCopy), nameof(IsRegister), nameof(TargetText))]
    public partial ImportMode Mode { get; set; } = ImportMode.CopyWithNewId;

    partial void OnModeChanged(ImportMode value)
    {
        if (_started)
            _ = CompareAsync();
    }

    public bool IsCopy { get => Mode == ImportMode.CopyWithNewId; set { if (value) Mode = ImportMode.CopyWithNewId; } }
    public bool IsRegister { get => Mode == ImportMode.RegisterInPlace; set { if (value) Mode = ImportMode.RegisterInPlace; } }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPreview), nameof(TargetText))]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
    public partial ImportPreview? Preview { get; private set; }

    public bool HasPreview => Preview is not null;

    public ObservableCollection<ImportAdapterViewModel> Adapters { get; } = [];

    public ObservableCollection<CheckItemViewModel> Checks { get; } = [];

    /// <summary>Name nach dem Import (vorbelegt mit dem Namen aus dem Export, bei Konflikt mit einem freien Namen).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TargetText))]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
    public partial string VmName { get; set; } = "";

    partial void OnVmNameChanged(string value) => UpdateChecks();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNameConflict))]
    public partial bool NameWasTaken { get; private set; }

    public bool HasNameConflict => NameWasTaken;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
    public partial bool IsComparing { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand), nameof(CloseCommand))]
    public partial bool IsImporting { get; private set; }

    public bool IsIdle => !IsImporting;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
    public partial bool HasCheckErrors { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string? ErrorMessage { get; private set; }

    public bool HasError => ErrorMessage is not null;

    [ObservableProperty]
    public partial string? ErrorDetails { get; private set; }

    /// <summary>Importierte VM (nach Erfolg).</summary>
    public VirtualMachineInfo? ImportedVm { get; private set; }

    /// <summary>Wohin beim Kopieren importiert wird.</summary>
    public string TargetText => IsCopy
        ? Loc.Format(AppStrings.Import_Target_Config, ("folder", VmFolder)) + Environment.NewLine
          + Loc.Format(AppStrings.Import_Target_Disks, ("folder", DiskFolder))
        : Loc.Format(AppStrings.Import_Target_Register, ("folder", SelectedEntry?.ExportFolder));

    private string SafeName => string.IsNullOrWhiteSpace(VmName) ? Preview?.Name ?? "VM" : VmName.Trim();
    private string VmFolder => Path.Combine(_host.VirtualMachinePath, SafeName);
    private string DiskFolder => Path.Combine(_host.VirtualHardDiskPath, SafeName);

    private ImportVmRequest BuildRequest() => new()
    {
        ConfigPath = SelectedEntry!.ConfigPath,
        Mode = Mode,
        VirtualMachinePath = IsCopy ? VmFolder : null,
        VhdDestinationPath = IsCopy ? DiskFolder : null,
        Adapters = Adapters.Select(a => a.Selected.Choice).ToList(),
        NewName = Preview is { } p && !string.Equals(VmName.Trim(), p.Name, StringComparison.Ordinal) ? VmName.Trim() : null,
    };

    // ---------------------------------------------------------------- Compare-VM

    /// <summary>Export mit Compare-VM prüfen (beim Öffnen, bei anderer Auswahl oder Importart).</summary>
    public async Task CompareAsync()
    {
        _started = true;
        if (SelectedEntry is null)
        {
            ShowOnly(new CheckResult(AppStrings.Import_Export, CheckStatus.Error,
                Loc.Format(AppStrings.Import_NoExport, ("folder", Folder)),
                AppStrings.Import_NoExport_Action));
            return;
        }

        var version = ++_compareVersion;
        IsComparing = true;
        ErrorMessage = null;
        try
        {
            // Für Compare-VM einen vorläufigen Zielordner verwenden (Name aus dem Export); umbenannt wird nach dem Import.
            var request = BuildRequest();
            var preview = await _hyperV.CompareImportAsync(request);
            if (version != _compareVersion)
                return;

            var nameChanged = Preview?.Name != preview.Name;
            Preview = preview;
            Adapters.Clear();
            foreach (var adapter in preview.Adapters)
                Adapters.Add(new ImportAdapterViewModel(adapter, _switches, UpdateChecks));
            if (nameChanged || string.IsNullOrWhiteSpace(VmName))
            {
                NameWasTaken = _existingNames.Contains(preview.Name, StringComparer.OrdinalIgnoreCase);
                VmName = NameWasTaken ? UniqueName(preview.Name) : preview.Name;
            }

            UpdateChecks();
        }
        catch (HyperVException ex)
        {
            if (version != _compareVersion)
                return;
            Preview = null;
            Adapters.Clear();
            var hint = IsRegister && IsDuplicateIdError(ex)
                ? AppStrings.Import_DuplicateId
                : IsRegister ? AppStrings.Import_DuplicateIdMaybe : null;
            ShowOnly(new CheckResult(AppStrings.Import_Export, CheckStatus.Error, ex.Message, hint));
            ErrorDetails = ex.TechnicalDetails;
        }
        finally
        {
            if (version == _compareVersion)
                IsComparing = false;
        }
    }

    /// <summary>
    /// „VM mit diesem Bezeichner ist bereits vorhanden“: sprachunabhängig über das Hyper-V-Ereignis 18072,
    /// sonst als Rückfall über den Meldungstext (Deutsch oder Englisch).
    /// </summary>
    public static bool IsDuplicateIdError(HyperVException ex) =>
        ex.EventIds.Contains(Isolarium.HyperV.HyperVErrorTranslator.EventDuplicateVmId)
        || IsDuplicateIdError(ex.Message + ex.TechnicalDetails);

    /// <summary>Rückfall über den Meldungstext (Deutsch „Bezeichner“, Englisch „identifier“).</summary>
    public static bool IsDuplicateIdError(string text) =>
        text.Contains("Bezeichner", StringComparison.OrdinalIgnoreCase) || text.Contains("identifier", StringComparison.OrdinalIgnoreCase);

    private void ShowOnly(CheckResult check)
    {
        Checks.Clear();
        Checks.Add(new CheckItemViewModel(check));
        HasCheckErrors = true;
    }

    private string UniqueName(string baseName)
    {
        var name = baseName;
        for (var i = 2; _existingNames.Contains(name, StringComparer.OrdinalIgnoreCase); i++)
            name = $"{baseName} ({i})";
        return name;
    }

    /// <summary>Prüfliste aus dem Compare-VM-Ergebnis und den Eingaben.</summary>
    public void UpdateChecks()
    {
        if (Preview is not { } preview || SelectedEntry is not { } entry)
            return;
        var checks = new List<CheckResult>
        {
            new(AppStrings.Import_Export, CheckStatus.Ok, Loc.Format(AppStrings.Import_ExportOk,
                ("file", Path.GetFileName(entry.ConfigPath)), ("name", preview.Name), ("generation", preview.Generation))),
        };

        var name = VmName.Trim();
        var nameTitle = AppStrings.NewVm_Name;
        if (name.Length == 0)
            checks.Add(new(nameTitle, CheckStatus.Error, CoreStrings.NewVm_Error_NameEmpty));
        else if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            checks.Add(new(nameTitle, CheckStatus.Error, CoreStrings.NewVm_Error_NameInvalidChars));
        else if (_existingNames.Contains(name, StringComparer.OrdinalIgnoreCase))
            checks.Add(new(nameTitle, CheckStatus.Error, Loc.Format(AppStrings.Import_Name_Exists, ("name", name))));
        else if (NameWasTaken)
            checks.Add(new(nameTitle, CheckStatus.Info, Loc.Format(AppStrings.Import_Name_Renamed, ("original", preview.Name), ("name", name))));
        else
            checks.Add(new(nameTitle, CheckStatus.Ok, name));

        var networkTitle = AppStrings.NewVm_Network;
        foreach (var adapter in Adapters.Where(a => a.Adapter.SwitchMissing))
            checks.Add(adapter.Selected.Choice is AdapterChoice.Remove
                ? new(networkTitle, CheckStatus.Info, Loc.Format(AppStrings.Import_Network_Removed, ("switch", adapter.Adapter.SwitchName)))
                : new(networkTitle, CheckStatus.Ok, Loc.Format(AppStrings.Import_Network_Choice,
                    ("adapter", adapter.Adapter.Name), ("choice", adapter.Selected.DisplayName))));
        if (!Adapters.Any(a => a.Adapter.SwitchMissing))
            checks.Add(new(networkTitle, CheckStatus.Ok, Adapters.Count == 0 ? AppStrings.Import_Network_NoAdapter : AppStrings.Import_Network_AllPresent));

        foreach (var issue in preview.OtherIssues)
            checks.Add(new(AppStrings.Import_Check_HyperV, CheckStatus.Error, Loc.Format(AppStrings.Import_Issue,
                ("message", issue.Message), ("id", issue.MessageId.ToString(CultureInfo.InvariantCulture)))));

        if (IsCopy)
        {
            var needed = HyperVExportLocator.DiskBytes(entry.ExportFolder);
            if (_freeBytes(_host.VirtualHardDiskPath) is { } free)
                checks.Add(free < needed + ForeignVmChecker.FixedReserveBytes
                    ? new(AppStrings.Import_Check_Space, CheckStatus.Error, Loc.Format(AppStrings.Import_Space_TooLittle,
                        ("free", DisplayFormat.Bytes(free)), ("needed", DisplayFormat.Bytes(needed))))
                    : new(AppStrings.Import_Check_Space, CheckStatus.Ok, Loc.Format(AppStrings.Import_Space_Ok,
                        ("free", DisplayFormat.Bytes(free)), ("needed", DisplayFormat.Bytes(needed)))));
            if (Directory.Exists(DiskFolder) && Directory.EnumerateFileSystemEntries(DiskFolder).Any())
                checks.Add(new(AppStrings.Import_Check_TargetFolder, CheckStatus.Error, Loc.Format(AppStrings.Import_TargetNotEmpty, ("folder", DiskFolder)),
                    AppStrings.Import_TargetNotEmpty_Action));
        }
        else
        {
            checks.Add(new(AppStrings.NewVm_Location, CheckStatus.Warning,
                Loc.Format(AppStrings.Import_Register_Warning, ("folder", entry.ExportFolder)),
                AppStrings.Import_Register_Warning_Action));
        }

        Checks.Clear();
        foreach (var check in checks)
            Checks.Add(new CheckItemViewModel(check));
        HasCheckErrors = checks.Any(c => c.Status == CheckStatus.Error);
    }

    // ---------------------------------------------------------------- Import

    private bool CanImport() => Preview is not null && !IsComparing && !IsImporting && !HasCheckErrors && !string.IsNullOrWhiteSpace(VmName);

    [RelayCommand(CanExecute = nameof(CanImport))]
    private async Task ImportAsync()
    {
        ErrorMessage = null;
        IsImporting = true;
        try
        {
            ImportedVm = await _hyperV.ImportVirtualMachineAsync(BuildRequest());
        }
        catch (HyperVException ex)
        {
            ErrorMessage = ex.Message;
            ErrorDetails = ex.TechnicalDetails;
        }
        finally
        {
            IsImporting = false;
        }

        if (ImportedVm is not null)
            CloseRequested?.Invoke(this, true);
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private void Close() => CloseRequested?.Invoke(this, false);
}
