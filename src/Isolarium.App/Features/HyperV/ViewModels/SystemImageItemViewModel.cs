using System.IO;
using CommunityToolkit.Mvvm.Input;
using Isolarium.Core.Formatting;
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

    public override string StatusText => Status?.Text ?? "Wird geprüft …";

    public override EntryDot Dot => Status?.State switch
    {
        SystemImageState.FileMissing => EntryDot.Critical,
        _ => EntryDot.Neutral,
    };

    public string SizeText => Status?.SizeBytes is { } size ? DisplayFormat.Bytes(size) : "–";

    public string AddedAtText => Entry.AddedAt.ToString("dd.MM.yyyy HH:mm");

    public string UsedByText => UsedByVm is { } vm ? $"Festplatte der VM „{vm}“" : "von keiner VM benutzt";

    /// <summary>Warum „Löschen“ bzw. „VM daraus erstellen“ gesperrt ist; null, wenn es geht.</summary>
    public string? UnavailableReason => Status?.State switch
    {
        null => "Das Abbild wird noch geprüft.",
        SystemImageState.FileMissing => "Die Datei wurde nicht gefunden. Mit „Suchen …“ in der Zeile neu zuordnen oder den Eintrag entfernen.",
        SystemImageState.DriveMissing => $"{Status.Text} – erst das Laufwerk anschließen.",
        _ => null,
    };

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
