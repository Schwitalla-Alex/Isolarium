using System.Globalization;
using System.IO;
using Isolarium.Core.Localization;

namespace Isolarium.Tests.Localization;

public class UiLanguageTests
{
    private static readonly string[] Available = ["de", "en"];

    private static CultureInfo C(string name) => CultureInfo.GetCultureInfo(name);

    [Theory]
    [InlineData("en", "de-DE", "en")]
    [InlineData("de", "en-US", "de")]
    [InlineData("system", "de-AT", "de-AT")]
    [InlineData("", "en-GB", "en-GB")]
    [InlineData(null, "fr-FR", "en")]        // nicht übersetzt → Englisch, nie die neutrale Sprache durch die Hintertür
    [InlineData("xx-unknown", "de-DE", "de-DE")]
    [InlineData("fr", "de-DE", "de-DE")]     // gewählt, aber nicht vorhanden → Systemsprache
    [InlineData(null, "zh-TW", "en")]        // traditionelles Chinesisch → Englisch
    public void Resolve_FollowsSetting_ThenSystem_ThenEnglish(string? setting, string installed, string expected)
    {
        Assert.Equal(expected, UiLanguage.Resolve(setting, C(installed), Available).Name);
    }

    [Fact]
    public void Resolve_WithoutEnglish_FallsBackToNeutral()
    {
        Assert.Equal("de", UiLanguage.Resolve(null, C("fr-FR"), ["de"]).Name);
    }

    [Fact]
    public void AvailableCultures_ReadsSatelliteFolders()
    {
        var dir = Path.Combine(Path.GetTempPath(), "Isolarium-Test-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(dir, "en"));
            File.WriteAllText(Path.Combine(dir, "en", "Isolarium.resources.dll"), "");
            Directory.CreateDirectory(Path.Combine(dir, "fr"));                // ohne Ressourcen der App
            Directory.CreateDirectory(Path.Combine(dir, "runtimes"));          // kein Kulturname

            Assert.Equal(["de", "en"], UiLanguage.AvailableCultures(dir, "Isolarium"));
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void AvailableCultures_OfTheBuiltApp_ContainGermanAndEnglish()
    {
        var cultures = UiLanguage.AvailableCultures(AppContext.BaseDirectory, "Isolarium");
        Assert.Contains("de", cultures);
        Assert.Contains("en", cultures);
    }

    [Theory]
    [InlineData("de", "Deutsch")]
    [InlineData("en", "English")]
    [InlineData("fr", "Français")]
    public void NativeName_IsInTheLanguageItself(string culture, string expected)
    {
        Assert.Equal(expected, UiLanguage.NativeName(culture));
    }

    /// <summary>
    /// Eine beim Start begonnene Schleife trägt die Kultur ihres Ausführungskontexts mit; nach einem Sprachwechsel
    /// (neue Vorgabe) schrieb die Aktualisierung „Aktualisiert um …“ wieder in der Startsprache. FollowDefaults holt die
    /// Vorgabe in den laufenden Ablauf (hier: Ablauf auf Englisch, Vorgabe der Tests Deutsch).
    /// </summary>
    [Fact]
    public void FollowDefaults_UebernimmtDieGewaehlteSpracheInDenLaufendenAblauf()
    {
        using var scope = new CultureScope("en-US");
        UiLanguage.FollowDefaults();
        Assert.Equal(CultureInfo.DefaultThreadCurrentUICulture, CultureInfo.CurrentUICulture);
        Assert.Equal(CultureInfo.DefaultThreadCurrentCulture, CultureInfo.CurrentCulture);
        Assert.Equal("de-DE", CultureInfo.CurrentUICulture.Name);
    }

    /// <summary>Neutrales „zh“ ist vereinfachtes Chinesisch – WPF wählt danach Microsoft YaHei UI als Ersatzschrift.</summary>
    [Theory]
    [InlineData("zh", "zh-Hans")]
    [InlineData("zh-CN", "zh-CN")]
    [InlineData("ja", "ja")]
    [InlineData("de-AT", "de-AT")]
    public void LanguageTag_UsesSimplifiedChineseForNeutralZh(string culture, string expected) =>
        Assert.Equal(expected, UiLanguage.LanguageTag(C(culture)));

    [Theory]
    [InlineData("zh-CN", "zh-CN")]
    [InlineData("zh-Hans", "zh-Hans")]
    [InlineData("ja-JP", "ja-JP")]
    public void Resolve_SimplifiedChineseAndJapanese_KeepTheSystemRegion(string installed, string expected) =>
        Assert.Equal(expected, UiLanguage.Resolve("system", C(installed), ["de", "en", "zh", "ja"]).Name);
}
