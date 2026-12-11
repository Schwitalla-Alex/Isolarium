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

        // LTR-Oberfläche: der arabische Name steht in RLM … RLM, außen LRM (WPF kennt keine Isolates).
        using (new CultureScope("de-DE"))
            Assert.Equal("A, \u200E\u200Fم\u200F\u200E", Loc.List(["A", "م"]));
    }

    [Fact]
    public void List_RightToLeftUi_IsolatesLatinNames()
    {
        using var _ = new CultureScope("ar");
        var list = Loc.List(["Test VM (2)", "ب"]);
        Assert.StartsWith("\u200F\u200ETest VM (2)\u200E\u200F", list);
        Assert.EndsWith("\u200Fب\u200F", list);
    }

    [Fact]
    public void Format_RightToLeftUi_IsolatesSimpleValues_ButNotChoiceArguments()
    {
        using var _ = new CultureScope("ar");
        var text = Loc.Format("{name}: {n, plural, other {# x}} {kind, select, a {A} other {B}}",
            ("name", @"C:\VMs\"), ("n", 2), ("kind", "a"));
        Assert.Equal("\u200F\u200EC:\\VMs\\\u200E\u200F: 2 x A", text);
    }

    [Fact]
    public void Format_LeftToRightUi_LeavesLatinValuesUnchanged()
    {
        using var _ = new CultureScope("de-DE");
        Assert.Equal(@"Pfad C:\VMs\", Loc.Format("Pfad {path}", ("path", @"C:\VMs\")));
    }

    [Fact]
    public void FormatName_NeverAddsMarks()
    {
        using var _ = new CultureScope("ar");
        Assert.Equal("Web - 1", Loc.FormatName("{name} - {n}", ("name", "Web"), ("n", "1")));
    }

    [Theory]
    [InlineData("abc", false)]
    [InlineData("١ abc", false)]
    [InlineData("1٫0 TB", false)]
    [InlineData("(م)", true)]
    [InlineData("123", null)]
    public void FirstStrong_FindsTheFirstLetter(string text, bool? expected)
    {
        Assert.Equal(expected, BidiText.FirstStrongIsRightToLeft(text));
    }

    [Fact]
    public void RemoveMarks_UndoesIsolate()
    {
        Assert.Equal("x (1)", BidiText.RemoveMarks(BidiText.Isolate("x (1)", rightToLeftParagraph: true)));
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
