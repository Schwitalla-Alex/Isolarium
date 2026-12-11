using Isolarium.App.Features.HyperV.Views;

namespace Isolarium.Tests.Controls;

public class ColumnFitTests
{
    private static readonly ColumnDemand[] Columns =
    [
        new(100), new(150), new(150),          // Typ, Name, Status: immer sichtbar
        new(50, 1), new(60, 3), new(120, 5),   // Gen., CPUs, Arbeitsspeicher
        new(80, 2), new(90, 4),                // CPU-Last, Laufzeit
    ];

    [Fact]
    public void GenugPlatz_BlendetNichtsAus() => Assert.Empty(ColumnFit.Hidden(800, Columns));

    [Fact]
    public void WenigPlatz_BlendetInFesterReihenfolgeAus()
    {
        // 800 benötigt; ohne Gen. (50) und CPU-Last (80) bleiben 670
        Assert.Equal(new[] { 3, 6 }, ColumnFit.Hidden(700, Columns).Order());
    }

    [Fact]
    public void SehrWenigPlatz_PflichtspaltenBleiben()
    {
        Assert.Equal(new[] { 3, 4, 5, 6, 7 }, ColumnFit.Hidden(200, Columns).Order());
    }
}
