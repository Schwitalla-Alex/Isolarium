using System.Globalization;
using System.Resources;
using Isolarium.Core.Localization;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Englisch als Rückfall für fehlende Texte (Directory.Build.targets, build/i18n/FillTranslationGaps.cs): Der Prüfsatz
/// <c>Localization/Fallback/FallbackStrings</c> hat eine französische Übersetzung mit Lücken. Geprüft wird die beim
/// Build erzeugte Satellitenassembly – also genau das, was die App zur Laufzeit liest.
/// </summary>
public class FallbackResourceTests
{
    private static readonly ResourceManager Strings =
        new("Isolarium.Tests.Localization.Fallback.FallbackStrings", typeof(FallbackResourceTests).Assembly);

    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    [Fact]
    public void TranslatedText_StaysTranslated() =>
        Assert.Equal("Bonjour", Strings.GetString("Greeting", French));

    [Fact]
    public void MissingText_FallsBackToEnglish_NotToGerman() =>
        Assert.Equal("Only in English", Strings.GetString("OnlyEnglish", French));

    [Fact]
    public void EmptyText_FallsBackToEnglish() =>
        Assert.Equal("Empty in French", Strings.GetString("EmptyInFrench", French));

    [Fact]
    public void GermanAndEnglish_AreUnchanged()
    {
        Assert.Equal("Nur auf Deutsch", Strings.GetString("OnlyEnglish", TestCulture.German));
        Assert.Equal("{count, plural, one {# slide} other {# slides}}", Strings.GetString("Slides", TestCulture.English));
    }

    [Fact]
    public void EnglishPlural_UsesExactlyOne_UnderFrenchRules()
    {
        var pattern = Strings.GetString("Slides", French)!;
        Assert.Equal("{count, plural, =1 {# slide} other {# slides}}", pattern);

        // Französisch wählt „one“ auch für 0 – mit „=1“ bleibt die englische Mehrzahl richtig.
        using var scope = new CultureScope(French);
        Assert.Equal("0 slides", Loc.Format(pattern, ("count", 0)));
        Assert.Equal("1 slide", Loc.Format(pattern, ("count", 1)));
    }

    [Fact]
    public void Ordinal_Nested_AndQuoted_AreKeptCorrectly()
    {
        Assert.Equal("{n, selectordinal, one {#st} two {#nd} few {#rd} other {#th}}", Strings.GetString("Rank", French));
        Assert.Equal("{who, select, a {{count, plural, =1 {one file} other {# files}}} other {nothing}}", Strings.GetString("Nested", French));
        Assert.Equal("Word '{one}' stays: {count, plural, =1 {# entry} other {# entries}}", Strings.GetString("Quoted", French));
    }
}
