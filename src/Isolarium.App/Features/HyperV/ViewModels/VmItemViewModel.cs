using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Isolarium.App.Resources;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.Core.Models;

namespace Isolarium.App.Features.HyperV.ViewModels;

/// <summary>Eine VM in der Übersicht.</summary>
public sealed partial class VmItemViewModel : EntryItemViewModel
{
    public VmItemViewModel(VirtualMachineInfo info) => Info = info;

    public VirtualMachineInfo Info { get; private set; }

    public override EntryKind Kind => EntryKind.Vm;

    public Guid Id => Info.Id;
    public override string Name => Info.Name;
    public VmState State => Info.State;
    public string StateText => IsBusy && BusyText is { } busy ? busy : Info.State.ToDisplayText();
    public override string StatusText => StateText;
    public int Generation => Info.Generation;
    public int ProcessorCount => Info.ProcessorCount;

    public override EntryDot Dot => IsBusy ? EntryDot.Busy : State switch
    {
        VmState.Running => EntryDot.Good,
        VmState.Paused or VmState.Saved => EntryDot.Caution,
        _ => EntryDot.Neutral,
    };

    /// <summary>Zugewiesener Arbeitsspeicher; bei ausgeschalteter VM "–".</summary>
    public string MemoryAssignedText => DisplayFormat.Bytes(Info.MemoryAssignedBytes);

    public string MemoryStartupText => DisplayFormat.Bytes(Info.MemoryStartupBytes);

    public string MemoryConfigurationText => Info.MemoryStartupBytes <= 0 ? "–"
        : Info.DynamicMemoryEnabled
        ? Loc.Format(AppStrings.Vm_MemoryDynamic, ("min", DisplayFormat.Bytes(Info.MemoryMinimumBytes)),
            ("max", DisplayFormat.Bytes(Info.MemoryMaximumBytes)), ("startup", DisplayFormat.Bytes(Info.MemoryStartupBytes)))
        : Loc.Format(AppStrings.Vm_MemoryStatic, ("startup", DisplayFormat.Bytes(Info.MemoryStartupBytes)));

    public string UptimeText => DisplayFormat.Uptime(Info.Uptime);
    public string CpuUsageText => Info.State == VmState.Running ? Loc.Format(AppStrings.Vm_CpuUsage, ("percent", Info.CpuUsagePercent)) : "–";
    public string GenerationText => Loc.Format(AppStrings.Vm_GenerationText, ("generation", Info.Generation));
    public string PathText => string.IsNullOrWhiteSpace(Info.Path) ? "–" : Info.Path;
    public string VersionText => string.IsNullOrWhiteSpace(Info.ConfigurationVersion) ? "–" : Info.ConfigurationVersion;

    /// <summary>
    /// Prozessoren für die Details: laufend mit Auslastung („2 (Auslastung 5 %)“), sonst nur die Anzahl – nie ein
    /// Platzhalter im Satz („2 (Auslastung –)“).
    /// </summary>
    public string ProcessorText => Info.State == VmState.Running
        ? Loc.Format(AppStrings.Vm_ProcessorText, ("count", ProcessorCount), ("usage", CpuUsageText))
        : ProcessorCount.ToString(CultureInfo.CurrentCulture);

    /// <summary>Konfigurationsversion für die Details, z. B. „Version 12.0“; unbekannt nur „–“ (nicht „Version –“).</summary>
    public string ConfigurationText => string.IsNullOrWhiteSpace(Info.ConfigurationVersion)
        ? "–"
        : Loc.Format(AppStrings.Vm_ConfigurationVersion, ("version", Info.ConfigurationVersion));

    public string? Notes => string.IsNullOrWhiteSpace(Info.Notes) ? null : Info.Notes;

    public override string GenerationColumn => Generation.ToString();
    public override string ProcessorColumn => ProcessorCount.ToString();
    public override string MemoryColumn => MemoryAssignedText;
    public override string CpuUsageColumn => CpuUsageText;
    public override string UptimeColumn => UptimeText;

    /// <summary>Name für Bedienungshilfen: Name und Status (VMs ohne Typ-Vorsatz, wie bisher).</summary>
    public override string AccessibleName => Loc.Format(AppStrings.Vm_AccessibleName, ("name", Name), ("state", StateText));

    /// <summary>True, solange eine Aktion für diese VM läuft.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StateText), nameof(StatusText), nameof(AccessibleName), nameof(Dot))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StateText), nameof(StatusText), nameof(AccessibleName))]
    public partial string? BusyText { get; set; }

    /// <summary>Übernimmt neue Daten aus Hyper-V; meldet nur bei echter Änderung.</summary>
    public bool Update(VirtualMachineInfo info)
    {
        if (info == Info)
            return false;

        Info = info;
        NotifyAll();
        return true;
    }
}
