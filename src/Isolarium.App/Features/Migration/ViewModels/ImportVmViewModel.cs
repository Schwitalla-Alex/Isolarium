using System.Collections.ObjectModel;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Controls;
using Isolarium.Core;
using Isolarium.Core.Checks;
using Isolarium.Core.Formatting;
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
        var options = new List<AdapterOption> { new("Kein Netzwerk (Netzwerkkarte entfernen)", new AdapterChoice.Remove()) };
        if (adapter.SwitchName is { } own && !adapter.SwitchMissing)
            options.Add(new($"Unverändert: „{own}“", new AdapterChoice.Keep()));
        else if (adapter.SwitchName is null)
            options.Add(new("Unverändert: nicht verbunden", new AdapterChoice.Keep()));
        options.AddRange(switches
            .Where(s => !string.Equals(s.Name, adapter.SwitchName, StringComparison.OrdinalIgnoreCase) || adapter.SwitchMissing)
            .Select(s => new AdapterOption($"Verbinden mit „{s.Name}“", new AdapterChoice.Connect(s.Name))));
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

    public string Label => $"{Adapter.Name}" + (Adapter.SwitchName is { } sw
        ? Adapter.SwitchMissing ? $" – im Export mit „{sw}“ verbunden, den es hier nicht gibt" : $" – verbunden mit „{sw}“"
        : " – nicht verbunden");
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
        ? $"Konfiguration: {VmFolder}{Environment.NewLine}Festplatten: {DiskFolder}"
        : $"Die VM nutzt die Dateien direkt in „{SelectedEntry?.ExportFolder}“.";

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
            ShowOnly(new CheckResult("Export", CheckStatus.Error,
                $"In „{Folder}“ wurde keine exportierte VM gefunden (Ordner „Virtual Machines“ mit einer .vmcx-Datei).",
                "Den Ordner wählen, den „Exportieren“ im Hyper-V-Manager bzw. Export-VM angelegt hat."));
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
            var hint = IsRegister && IsDuplicateIdError(ex.Message + ex.TechnicalDetails)
                ? "Eine VM mit derselben ID ist auf diesem Host schon registriert. Bitte „Kopieren mit neuer ID“ wählen."
                : IsRegister ? "Wenn eine VM mit derselben ID schon registriert ist, „Kopieren mit neuer ID“ wählen." : null;
            ShowOnly(new CheckResult("Export", CheckStatus.Error, ex.Message, hint));
            ErrorDetails = ex.TechnicalDetails;
        }
        finally
        {
            if (version == _compareVersion)
                IsComparing = false;
        }
    }

    /// <summary>Meldung „VM mit diesem Bezeichner ist bereits vorhanden“ (deutsch oder englisch, je nach Windows-Sprache).</summary>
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
            new("Export", CheckStatus.Ok, $"„{Path.GetFileName(entry.ConfigPath)}“: VM „{preview.Name}“, Generation {preview.Generation}."),
        };

        var name = VmName.Trim();
        if (name.Length == 0)
            checks.Add(new("Name", CheckStatus.Error, "Bitte einen Namen für die VM eingeben."));
        else if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            checks.Add(new("Name", CheckStatus.Error, "Der Name darf keines dieser Zeichen enthalten: \\ / : * ? \" < > |"));
        else if (_existingNames.Contains(name, StringComparer.OrdinalIgnoreCase))
            checks.Add(new("Name", CheckStatus.Error, $"Eine VM „{name}“ gibt es schon. Bitte einen anderen Namen eingeben."));
        else if (NameWasTaken)
            checks.Add(new("Name", CheckStatus.Info, $"„{preview.Name}“ ist schon vergeben – die VM wird als „{name}“ importiert."));
        else
            checks.Add(new("Name", CheckStatus.Ok, name));

        foreach (var adapter in Adapters.Where(a => a.Adapter.SwitchMissing))
            checks.Add(adapter.Selected.Choice is AdapterChoice.Remove
                ? new("Netzwerk", CheckStatus.Info, $"Den Switch „{adapter.Adapter.SwitchName}“ gibt es hier nicht – die Netzwerkkarte wird entfernt („Kein Netzwerk“).")
                : new("Netzwerk", CheckStatus.Ok, $"„{adapter.Adapter.Name}“: {adapter.Selected.DisplayName}."));
        if (!Adapters.Any(a => a.Adapter.SwitchMissing))
            checks.Add(new("Netzwerk", CheckStatus.Ok, Adapters.Count == 0 ? "Die VM hat keine Netzwerkkarte." : "Alle Switches sind vorhanden."));

        foreach (var issue in preview.OtherIssues)
            checks.Add(new("Hyper-V meldet", CheckStatus.Error, $"{issue.Message} (Meldung {issue.MessageId})"));

        if (IsCopy)
        {
            var needed = HyperVExportLocator.DiskBytes(entry.ExportFolder);
            if (_freeBytes(_host.VirtualHardDiskPath) is { } free)
                checks.Add(free < needed + ForeignVmChecker.FixedReserveBytes
                    ? new("Speicherplatz", CheckStatus.Error,
                        $"Am Ziel sind {DisplayFormat.Bytes(free)} frei, die Festplatten des Exports belegen {DisplayFormat.Bytes(needed)}.")
                    : new("Speicherplatz", CheckStatus.Ok, $"{DisplayFormat.Bytes(free)} frei, kopiert werden {DisplayFormat.Bytes(needed)}."));
            if (Directory.Exists(DiskFolder) && Directory.EnumerateFileSystemEntries(DiskFolder).Any())
                checks.Add(new("Zielordner", CheckStatus.Error, $"„{DiskFolder}“ gibt es schon und ist nicht leer.",
                    "Einen anderen Namen für die VM wählen."));
        }
        else
        {
            checks.Add(new("Speicherort", CheckStatus.Warning,
                $"Die VM läuft direkt aus „{entry.ExportFolder}“ und behält ihre ID. Hyper-V schreibt dort weiter (z. B. Checkpoints).",
                "Den Ordner danach nicht verschieben oder löschen. Für eine unabhängige Kopie „Kopieren mit neuer ID“ wählen."));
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
