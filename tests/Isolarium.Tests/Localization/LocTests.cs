using Isolarium.Core.Localization;
using Isolarium.Migration.Resources;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Die Mechanik von <see cref="Loc"/> (Platzhalter, Regeln je Sprache, Liste). Die Mehrzahl wird an einem echten Text der
/// App geprüft (<see cref="Mehrzahl_Beispiel_Differenzplatten"/>); dass jeder Mehrzahl-Text in jeder Sprache formatiert,
/// prüft <see cref="LocalizationCoverageTests.JedeMehrzahl_FormatiertMit0_1_2_UndVielen"/>, die Kategorien je Sprache
/// <see cref="ResourceTests.EveryPlural_UsesExactlyTheCategoriesOfItsLanguage"/>.
/// </summary>
public class LocTests
{
    [Fact]
    public void Format_InsertsNamedValues()
    {
        Assert.Equal("VM „Test“ löschen", Loc.Format("VM „{name}“ löschen", ("name", "Test")));
    }

    [Fact]
    public void Format_Portuguese_UsesEuropeanRules()
    {
        // Brasilianische Regeln wählten für 0 die Einzahl; Isolarium übersetzt in europäisches Portugiesisch.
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
    /// Mehrzahl an einem echten Text der App, je Sprache mit ihren eigenen Regeln (Polnisch: one / few / many). Der Text
    /// kommt über den typisierten Schlüssel (<c>MigrationStrings.Analyze_VirtualBoxSnapshotDisks</c>), nie über eine Suche
    /// nach dem Wortlaut – sonst bräche der Test bei jeder Umformulierung, und ein umbenannter Schlüssel fiele erst zur
    /// Laufzeit statt beim Bauen auf.
    /// </summary>
    [Theory]
    [InlineData("de-DE", 0, "Im Ordner „Snapshots“ liegen 0 Differenzplatten.")]
    [InlineData("de-DE", 1, "Im Ordner „Snapshots“ liegt eine Differenzplatte.")]
    [InlineData("de-DE", 3, "Im Ordner „Snapshots“ liegen 3 Differenzplatten.")]
    [InlineData("en-US", 1, "The “Snapshots” folder contains a differencing disk.")]
    [InlineData("en-US", 3, "The “Snapshots” folder contains 3 differencing disks.")]
    [InlineData("pl-PL", 1, "Folder „Snapshots” zawiera dysk różnicowy.")]
    [InlineData("pl-PL", 3, "Folder „Snapshots” zawiera 3 dyski różnicowe.")]
    [InlineData("pl-PL", 5, "Folder „Snapshots” zawiera 5 dysków różnicowych.")]
    [InlineData("pl-PL", 22, "Folder „Snapshots” zawiera 22 dyski różnicowe.")]
    public void Mehrzahl_Beispiel_Differenzplatten(string culture, int count, string expected)
    {
        using var _ = new CultureScope(culture);
        Assert.Equal(expected, Loc.Format(MigrationStrings.Analyze_VirtualBoxSnapshotDisks, ("count", count)));
    }
}
