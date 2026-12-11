namespace Isolarium.App.Features.HyperV.Views;

/// <summary>Platzbedarf einer Spalte; <see cref="HideOrder"/> null = immer sichtbar, sonst fällt die kleinste Zahl zuerst weg.</summary>
public readonly record struct ColumnDemand(double Width, int? HideOrder = null);

/// <summary>
/// Welche Spalten der Übersicht bei der verfügbaren Breite wegfallen, damit die Liste ohne waagrechten Bildlauf
/// auskommt. Rein rechnerisch, ohne WPF (testbar).
/// </summary>
public static class ColumnFit
{
    /// <summary>Indizes der Spalten, die ausgeblendet werden – in fester Reihenfolge, bis der Rest hineinpasst.</summary>
    public static IReadOnlySet<int> Hidden(double available, IReadOnlyList<ColumnDemand> columns)
    {
        var hidden = new HashSet<int>();
        var total = columns.Sum(c => c.Width);
        foreach (var (column, index) in columns.Select((c, i) => (c, i))
                     .Where(x => x.c.HideOrder is not null)
                     .OrderBy(x => x.c.HideOrder))
        {
            if (total <= available)
                break;
            hidden.Add(index);
            total -= column.Width;
        }
        return hidden;
    }
}
