using CommunityToolkit.Mvvm.ComponentModel;
using Isolarium.App.Resources;
using Isolarium.Core.Localization;

namespace Isolarium.App.Features.HyperV.ViewModels;

/// <summary>Art eines Eintrags der Übersicht (Reihenfolge = Sortierung).</summary>
public enum EntryKind
{
    Vm = 0,
    Sandbox = 1,
    SystemImage = 2,
}

/// <summary>Farbe des Zustandspunkts vor dem Status.</summary>
public enum EntryDot
{
    Neutral,
    Good,
    Caution,
    Critical,
    Busy,
}

/// <summary>Filter über der Übersicht.</summary>
public enum EntryFilter
{
    All,
    Vms,
    Sandboxes,
    SystemImages,
}

/// <summary>
/// Eine Zeile der Übersicht: VM, Sandbox-Profil oder Systemabbild. Die VM-Spalten
/// (Generation, CPUs …) bleiben bei den anderen Typen leer.
/// </summary>
public abstract class EntryItemViewModel : ObservableObject
{
    public abstract EntryKind Kind { get; }

    public string KindText => Kind switch
    {
        EntryKind.Vm => AppStrings.Entry_Kind_Vm,
        EntryKind.Sandbox => AppStrings.Entry_Kind_Sandbox,
        _ => AppStrings.Entry_Kind_Image,
    };

    /// <summary>Symbol der Schrift Segoe Fluent Icons.</summary>
    public string KindGlyph => Kind switch
    {
        EntryKind.Vm => "\uE7F8",
        EntryKind.Sandbox => "\uE7B8",
        _ => "\uEDA2",
    };

    public abstract string Name { get; }

    public abstract string StatusText { get; }

    public abstract EntryDot Dot { get; }

    /// <summary>Zeile ausgegraut (z. B. Abbild auf einem nicht angeschlossenen Laufwerk).</summary>
    public virtual bool IsDimmed => false;

    /// <summary>Name durchgestrichen (z. B. Abbild-Datei nicht gefunden).</summary>
    public virtual bool IsStruckThrough => false;

    // VM-Spalten; bei Sandbox und Abbild leer.
    public virtual string? GenerationColumn => null;
    public virtual string? ProcessorColumn => null;
    public virtual string? MemoryColumn => null;
    public virtual string? CpuUsageColumn => null;
    public virtual string? UptimeColumn => null;

    /// <summary>Name für Bedienungshilfen (Sprachausgabe, UI Automation): Typ, Name und Status.</summary>
    public virtual string AccessibleName => Loc.Format(AppStrings.Entry_AccessibleName, ("kind", KindText), ("name", Name), ("status", StatusText));

    public override string ToString() => AccessibleName;

    /// <summary>Alle Anzeigeeigenschaften neu lesen lassen.</summary>
    protected void NotifyAll() => OnPropertyChanged(string.Empty);
}
