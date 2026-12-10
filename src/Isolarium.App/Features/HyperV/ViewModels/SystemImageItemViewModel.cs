using System.Globalization;
using System.IO;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Resources;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.SystemImage;

namespace Isolarium.App.Features.HyperV.ViewModels;

/// <summary>
/// Ein Systemabbild (VHDX) in der Übersicht. Zustände: vorhanden, Datei fehlt (durchgestrichen,
/// mit „Suchen …“ und „Eintrag entfernen“ in der Zeile) oder Laufwerk fehlt (ausgegraut).
/// </summary>
public sealed partial class SystemImageItemViewModel : EntryItemViewModel
{
    private readonly Action<SystemImageItemViewModel> _locate;
    private readonly Action<SystemImageItemViewModel> _removeEntry;

    public SystemImageItemViewModel(SystemImageEntry entry, Action<SystemImageItemViewModel> locate, Action<SystemImageItemViewModel> removeEntry)
    {
        Entry = entry;
        _locate = locate;
        _removeEntry = removeEntry;
    }

    public SystemImageEntry Entry { get; private set; }

    public override EntryKind Kind => EntryKind.SystemImage;

    public string FilePath => Entry.Path;

    public override string Name => Path.GetFileName(Entry.Path);

    /// <summary>Ergebnis der letzten Prüfung; null, solange noch nicht geprüft.</summary>
    public SystemImageStatus? Status { get; private set; }

    public bool IsPresent => Status?.State == SystemImageState.Present;
    public bool IsFileMissing => Status?.State == SystemImageState.FileMissing;
    public bool IsDriveMissing => Status?.State == SystemImageState.DriveMissing;

    public override bool IsDimmed => IsDriveMissing;
    public override bool IsStruckThrough => IsFileMissing;

    /// <summary>VM, die die Datei als Festplatte benutzt (für die Details; null = keine bzw. unbekannt).</summary>
    public string? UsedByVm { get; private set; }

    public override string StatusText => Status?.Text ?? AppStrings.ImageItem_Checking;

    public override EntryDot Dot => Status?.State switch
    {
        SystemImageState.FileMissing => EntryDot.Critical,
        _ => EntryDot.Neutral,
    };

    public string SizeText => Status?.SizeBytes is { } size ? DisplayFormat.Bytes(size) : "–";

    public string AddedAtText => Entry.AddedAt.ToString("g", CultureInfo.CurrentCulture);

    public string UsedByText => UsedByVm is { } vm ? Loc.Format(AppStrings.ImageItem_UsedBy, ("vm", vm)) : AppStrings.ImageItem_NotUsed;

    /// <summary>Warum „Löschen“ bzw. „VM daraus erstellen“ gesperrt ist; null, wenn es geht.</summary>
    public string? UnavailableReason => Status?.State switch
    {
        null => AppStrings.ImageItem_Unavailable_Checking,
        SystemImageState.FileMissing => AppStrings.ImageItem_Unavailable_FileMissing,
        SystemImageState.DriveMissing => Loc.Format(AppStrings.ImageItem_Unavailable_DriveMissing, ("status", Status.Text)),
        _ => null,
    };

    /// <summary>Name des Knopfs „Suchen …“ für Bedienungshilfen.</summary>
    public string LocateAccessibleName => Loc.Format(AppStrings.ImageItem_LocateName, ("name", Name));

    /// <summary>Name des Knopfs „Eintrag entfernen“ für Bedienungshilfen.</summary>
    public string RemoveEntryAccessibleName => Loc.Format(AppStrings.ImageItem_RemoveName, ("name", Name));

    /// <summary>„Suchen …“: Datei neu zuordnen (nur bei „Datei fehlt“ sichtbar).</summary>
    [RelayCommand]
    private void Locate() => _locate(this);

    /// <summary>„Eintrag entfernen“: nur der Listeneintrag, die Datei bleibt unberührt.</summary>
    [RelayCommand]
    private void RemoveEntry() => _removeEntry(this);

    /// <summary>Übernimmt den Listeneintrag (z. B. neuer Pfad); meldet nur bei echter Änderung.</summary>
    public bool Update(SystemImageEntry entry)
    {
        if (entry == Entry)
            return false;
        var pathChanged = !string.Equals(entry.Path, Entry.Path, StringComparison.OrdinalIgnoreCase);
        Entry = entry;
        if (pathChanged)
            Status = null;
        NotifyAll();
        return true;
    }

    /// <summary>Übernimmt das Prüfergebnis; meldet nur bei echter Änderung.</summary>
    public bool SetStatus(SystemImageStatus status)
    {
        if (status == Status)
            return false;
        Status = status;
        NotifyAll();
        return true;
    }

    public void SetUsedBy(string? vm)
    {
        if (vm == UsedByVm)
            return;
        UsedByVm = vm;
        OnPropertyChanged(nameof(UsedByVm));
        OnPropertyChanged(nameof(UsedByText));
    }
}
