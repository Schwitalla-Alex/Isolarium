using Isolarium.Core.Localization;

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
}
