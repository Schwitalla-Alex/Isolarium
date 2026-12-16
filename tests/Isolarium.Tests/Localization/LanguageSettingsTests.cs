using System.Globalization;
using System.IO;
using Isolarium.App.Services;
using Isolarium.Core.Settings;

namespace Isolarium.Tests.Localization;

/// <summary>Einstellungsdatei und Sprachdienst – nur in einem eigenen Temp-Ordner, nie in %LOCALAPPDATA%\Isolarium.</summary>
public sealed class LanguageSettingsTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "Isolarium-Test-" + Guid.NewGuid().ToString("N"));
    private string File => Path.Combine(_dir, "einstellungen.json");

    public void Dispose()
    {
        if (Directory.Exists(_dir))
            Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public void Store_WithoutFile_ReturnsSystem()
    {
        Assert.Equal("system", new AppSettingsStore(File).Load().Language);
    }

    [Fact]
    public void Store_SavesAndLoads_WithoutLeftoverTempFile()
    {
        var store = new AppSettingsStore(File);
        store.Save(new AppSettings("en"));

        Assert.Equal("en", new AppSettingsStore(File).Load().Language);
        Assert.False(System.IO.File.Exists(File + ".tmp"));
    }

    [Fact]
    public void Store_DamagedFile_IsSetAside_AndDefaultsApply()
    {
        Directory.CreateDirectory(_dir);
        System.IO.File.WriteAllText(File, "{ kaputt");

        Assert.Equal("system", new AppSettingsStore(File).Load().Language);
        Assert.True(System.IO.File.Exists(File + ".defekt"));
        Assert.False(System.IO.File.Exists(File));
    }

    [Fact]
    public void DefaultFile_LiesInTheDataFolder()
    {
        Assert.Equal(Path.Combine(Isolarium.Core.AppDataPaths.Root, "einstellungen.json"), AppSettingsStore.DefaultFile);
    }

    private UiLanguageService Service(List<CultureInfo> applied, string installed = "de-DE") =>
        new(new AppSettingsStore(File), ["de", "en"], CultureInfo.GetCultureInfo(installed), applied.Add);

    [Fact]
    public void Service_StartsWithSavedSetting()
    {
        new AppSettingsStore(File).Save(new AppSettings("en"));
        var service = Service([]);

        Assert.Equal("en", service.Setting);
        Assert.Equal("en", service.Current.Name);
    }

    [Fact]
    public void Service_OffersSystemAndEveryLanguage_InItsOwnName()
    {
        var options = Service([], installed: "fr-FR").Options;

        Assert.Equal(["system", "de", "en"], options.Select(o => o.Setting));
        Assert.Equal("Wie System (English)", options[0].DisplayName);   // Französisch gibt es nicht → Englisch
        Assert.Equal("Deutsch", options[1].DisplayName);
        Assert.Equal("English", options[2].DisplayName);
    }

    [Fact]
    public void Service_SystemOption_NamesTheLanguageWithoutRegion()
    {
        Assert.Equal("Wie System (Deutsch)", Service([], installed: "de-DE").Options[0].DisplayName);
    }

    [Fact]
    public void Change_Saves_AppliesCulture_AndAnnounces()
    {
        var applied = new List<CultureInfo>();
        var service = Service(applied);
        var announced = 0;
        service.LanguageChanged += (_, _) => announced++;

        service.Change("en");

        Assert.Equal("en", new AppSettingsStore(File).Load().Language);
        Assert.Equal("en", Assert.Single(applied).Name);
        Assert.Equal("en", service.Current.Name);
        Assert.Equal(1, announced);
    }

    [Fact]
    public void Change_BackToSystem_UsesWindowsLanguage()
    {
        var applied = new List<CultureInfo>();
        var service = Service(applied, installed: "de-AT");
        service.Change("en");

        service.Change("system");

        Assert.Equal("system", service.Setting);
        Assert.Equal("de-AT", applied.Last().Name);
    }

    [Theory]
    [InlineData("en", true, "en")]     // Screenshot-Modus: „As system (English)“ im englischen Handbuch-Bild
    [InlineData("ar", true, "ar")]
    [InlineData("en", false, "de-DE")] // ohne Screenshot-Modus immer die echte Windows-Sprache
    [InlineData(null, true, "de-DE")]  // keine erzwungene Sprache: Windows-Sprache
    [InlineData("  ", true, "de-DE")]
    public void SystemLanguage_ImScreenshotModus_IstDieErzwungeneSprache(string? forced, bool screenshot, string expected)
    {
        var installed = CultureInfo.GetCultureInfo("de-DE");
        string[] available = ["ar", "de", "en"];

        Assert.Equal(expected, UiLanguageService.SystemLanguageFor(forced, screenshot, installed, available).Name);
    }
}
