using System.Collections.ObjectModel;

namespace Isolarium.App.Features.HyperV.ViewModels;

/// <summary>
/// Gleicht eine angezeigte Liste mit dem gewünschten Stand ab – mit Verschieben statt Neuaufbau,
/// damit Auswahl und Bildlaufposition erhalten bleiben. (Bewusst ohne ICollectionView: deren
/// Standardansicht verträgt keine Änderungen aus Hintergrund-Fortsetzungen, z. B. in Tests.)
/// </summary>
public static class EntryListSync
{
    /// <summary>Sortierung der Übersicht: Typ (VM, Sandbox, Abbild), dann Name.</summary>
    public static int Compare(EntryItemViewModel a, EntryItemViewModel b)
    {
        var kind = a.Kind.CompareTo(b.Kind);
        return kind != 0 ? kind : string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
    }

    public static bool Matches(EntryItemViewModel entry, EntryFilter filter) => filter switch
    {
        EntryFilter.Vms => entry.Kind == EntryKind.Vm,
        EntryFilter.Sandboxes => entry.Kind == EntryKind.Sandbox,
        EntryFilter.SystemImages => entry.Kind == EntryKind.SystemImage,
        _ => true,
    };

    public static void SyncTo<T>(ObservableCollection<T> target, IReadOnlyList<T> desired) where T : class
    {
        for (var i = 0; i < desired.Count; i++)
        {
            var item = desired[i];
            if (i < target.Count && ReferenceEquals(target[i], item))
                continue;
            var old = IndexOf(target, item, i + 1);
            if (old >= 0)
                target.Move(old, i);
            else
                target.Insert(i, item);
        }

        while (target.Count > desired.Count)
            target.RemoveAt(target.Count - 1);
    }

    private static int IndexOf<T>(ObservableCollection<T> list, T item, int start) where T : class
    {
        for (var i = start; i < list.Count; i++)
        {
            if (ReferenceEquals(list[i], item))
                return i;
        }

        return -1;
    }
}
