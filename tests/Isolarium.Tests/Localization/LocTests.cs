using Isolarium.Core.Localization;
using Isolarium.Migration.Resources;

namespace Isolarium.Tests.Localization;

public class LocTests
{
    private const string Checkpoints = "{count, plural, one {# Checkpoint} other {# Checkpoints}}";

    [Fact]
    public void Format_InsertsNamedValues()
    {
        Assert.Equal("VM „Test“ löschen", Loc.Format("VM „{name}“ löschen", ("name", "Test")));
    }

    [Theory]
    [InlineData(0, "0 Checkpoints")]
    [InlineData(1, "1 Checkpoint")]
    [InlineData(2, "2 Checkpoints")]
    public void Format_ChoosesGermanPlural(int count, string expected)
    {
        using var scope = new CultureScope("de-DE");
        Assert.Equal(expected, Loc.Format(Checkpoints, ("count", count)));
    }

    [Fact]
    public void Format_FollowsUiCulture_ForPluralRules()
    {
        // Polnisch: one / few / many
        const string pattern = "{n, plural, one {jeden} few {kilka} many {wiele} other {inne}}";
        using var scope = new CultureScope("pl");
        Assert.Equal("jeden", Loc.Format(pattern, ("n", 1)));
        Assert.Equal("kilka", Loc.Format(pattern, ("n", 3)));
        Assert.Equal("wiele", Loc.Format(pattern, ("n", 5)));
    }

    [Fact]
    public void Format_Portuguese_UsesEuropeanRules()
    {
        using var scope = new CultureScope("pt");
        Assert.Equal("0 ficheiros", Loc.Format("{n, plural, one {# ficheiro} other {# ficheiros}}", ("n", 0)));
    }

    [Fact]
    public void Format_Empty_ReturnsEmpty() => Assert.Equal("", Loc.Format("", ("x", 1)));

    [Fact]
    public void List_UsesSeparator_AndIsolatesRightToLeftNames()
    {
        using (new CultureScope("de-DE"))
            Assert.Equal("A, B", Loc.List(["A", null, "", "B"]));

        using (new CultureScope("de-DE"))
            Assert.Equal("⁨A⁩, ⁨م⁩", Loc.List(["A", "م"]));
    }

    /// <summary>
    /// Mehrzahl an einem echten Text der App. Der Text kommt über den typisierten Schlüssel
    /// (<c>MigrationStrings.Analyze_VirtualBoxSnapshotDisks</c>), nie über eine Suche nach dem Wortlaut – sonst bräche der
    /// Test bei jeder Umformulierung, und ein umbenannter Schlüssel fiele erst zur Laufzeit statt beim Bauen auf.
    /// </summary>
    [Theory]
    [InlineData("de-DE", 1, "Im Ordner „Snapshots“ liegt eine Differenzplatte.")]
    [InlineData("de-DE", 3, "Im Ordner „Snapshots“ liegen 3 Differenzplatten.")]
    [InlineData("en-US", 1, "The “Snapshots” folder contains a differencing disk.")]
    [InlineData("en-US", 3, "The “Snapshots” folder contains 3 differencing disks.")]
    public void Mehrzahl_Beispiel_Differenzplatten(string culture, int count, string expected)
    {
        using var _ = new CultureScope(culture);
        Assert.Equal(expected, Loc.Format(MigrationStrings.Analyze_VirtualBoxSnapshotDisks, ("count", count)));
    }
}
