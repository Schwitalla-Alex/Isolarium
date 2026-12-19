using System.IO;
using System.Text.Json;
using Isolarium.Setup.Core;

namespace Isolarium.Tests.Setup;

/// <summary>Installation, Update und Deinstallation im Testordner (Paket, Verknüpfungen und Registry als Attrappen).</summary>
public sealed class InstallServiceTests : IDisposable
{
    private readonly SetupSandbox _box = new();
    private string Dir => _box.Paths.DefaultInstallDirectory;

    public void Dispose() => _box.Dispose();

    private Task<InstallManifest> Install(string? dir = null, string? language = null) =>
        _box.CreateService().InstallAsync(new InstallOptions { InstallDirectory = dir ?? Dir, AppLanguage = language });

    [Fact]
    public async Task Neuinstallation_EntpacktManifestVerknuepfungenUndAppsEintrag()
    {
        var manifest = await Install();

        Assert.True(File.Exists(Path.Combine(Dir, "Isolarium.exe")));
        Assert.True(File.Exists(Path.Combine(Dir, "en", "Isolarium.resources.dll")));
        Assert.Contains("en/Isolarium.resources.dll", manifest.Files);
        Assert.Equal("9.8.7", InstallService.TryReadManifest(Dir)!.Version);
        Assert.Equal(2, _box.Shortcuts.Existing.Count);
        Assert.Equal(Dir, _box.Entry.Location);
        Assert.Equal(Path.Combine(Dir, "Isolarium.Setup.exe"), _box.Entry.UninstallerPath);
        Assert.False(Directory.Exists(_box.Paths.UserDataDirectory));   // Datenordner unberührt
    }

    [Fact]
    public async Task Update_EntferntAlteDateien_BehaeltFremdeUndDaten()
    {
        _box.Payload.Files["alt.dll"] = "alt";
        await Install();
        File.WriteAllText(Path.Combine(Dir, "fremd.txt"), "vom Benutzer");
        Directory.CreateDirectory(_box.Paths.UserDataDirectory);
        var settings = Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json");
        File.WriteAllText(settings, """{ "Language": "fr" }""");

        _box.Payload.Files.Remove("alt.dll");
        _box.Payload.Files["Isolarium.exe"] = "neu";
        _box.Payload.Version = "9.9.0";
        var service = _box.CreateService();
        Assert.NotNull(service.FindExistingInstallation());
        await service.InstallAsync(new InstallOptions { InstallDirectory = Dir, AppLanguage = "ja" });

        Assert.False(File.Exists(Path.Combine(Dir, "alt.dll")));
        Assert.True(File.Exists(Path.Combine(Dir, "fremd.txt")));
        Assert.Equal("neu", File.ReadAllText(Path.Combine(Dir, "Isolarium.exe")));
        Assert.Equal("9.9.0", _box.Entry.Version);
        Assert.Equal(2, _box.Shortcuts.Existing.Count);                      // alte entfernt, neue angelegt
        Assert.Contains("\"fr\"", File.ReadAllText(settings));               // Update schreibt nie in die Einstellungen
    }

    [Fact]
    public async Task Neuinstallation_SchreibtGewaehlteSprache_NurOhneVorhandeneEinstellungen()
    {
        await Install(language: "ja");
        var file = Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json");
        Assert.Equal("ja", JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(file)).GetProperty("Language").GetString());
    }

    [Fact]
    public async Task Neuinstallation_UeberschreibtVorhandeneEinstellungenNicht()
    {
        Directory.CreateDirectory(_box.Paths.UserDataDirectory);
        var file = Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json");
        File.WriteAllText(file, """{ "Language": "fr" }""");

        await Install(language: "ja");

        Assert.Contains("\"fr\"", File.ReadAllText(file));
    }

    [Fact]
    public async Task Neuinstallation_OhneSprachwahl_LegtKeinenDatenordnerAn()
    {
        await Install(language: null);
        Assert.False(Directory.Exists(_box.Paths.UserDataDirectory));
    }

    [Theory]
    [InlineData("../boese.exe")]
    [InlineData("C:/Windows/boese.exe")]
    [InlineData("install.json")]
    public async Task ManipuliertesPaket_SchreibtGarNichts(string entry)
    {
        _box.Payload.Files[entry] = "x";
        await Assert.ThrowsAsync<InstallException>(() => Install());
        Assert.False(Directory.Exists(Dir) && Directory.EnumerateFileSystemEntries(Dir).Any());
    }

    [Fact]
    public async Task PaketOhneProgramm_WirdAbgelehnt()
    {
        _box.Payload.Files.Remove("Isolarium.exe");
        await Assert.ThrowsAsync<InstallException>(() => Install());
    }

    [Fact]
    public async Task FehlerBeiNeuinstallation_RaeumtAllesWiederAuf()
    {
        _box.Shortcuts.Fail = true;
        await Assert.ThrowsAsync<InstallException>(() => Install());
        Assert.False(Directory.Exists(Dir));
        Assert.Null(_box.Entry.Location);
    }

    [Fact]
    public async Task LaufendeApp_VerhindertInstallation()
    {
        _box.Processes.Running = true;
        await Assert.ThrowsAsync<InstallException>(() => Install());
        Assert.False(Directory.Exists(Dir));
    }

    [Fact]
    public async Task FehlendesPaket_WirdGemeldet()
    {
        _box.Payload.IsAvailable = false;
        await Assert.ThrowsAsync<InstallException>(() => Install());
    }

    [Fact]
    public void Ordnerpruefung_LehntUngeeigneteOrdnerAb()
    {
        var service = _box.CreateService();
        Assert.NotNull(service.ValidateInstallDirectory(""));
        Assert.NotNull(service.ValidateInstallDirectory("relativ\\Ordner"));
        Assert.NotNull(service.ValidateInstallDirectory(@"C:\"));
        Assert.NotNull(service.ValidateInstallDirectory(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)));
        Assert.NotNull(service.ValidateInstallDirectory(_box.Paths.UserDataDirectory));
        Assert.NotNull(service.ValidateInstallDirectory(Path.Combine(_box.Paths.UserDataDirectory, "Programm")));

        var foreign = Path.Combine(_box.Root, "Fremd");
        Directory.CreateDirectory(foreign);
        File.WriteAllText(Path.Combine(foreign, "datei.txt"), "x");
        Assert.NotNull(service.ValidateInstallDirectory(foreign));

        Assert.Null(service.ValidateInstallDirectory(Dir));
    }

    [Fact]
    public async Task Deinstallation_EntferntNurDateienAusDemManifest_UndBehaeltDaten()
    {
        await Install();
        File.WriteAllText(Path.Combine(Dir, "fremd.txt"), "x");
        Directory.CreateDirectory(_box.Paths.UserDataDirectory);
        File.WriteAllText(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json"), "{}");

        var result = await _box.CreateService().UninstallAsync(new UninstallOptions { InstallDirectory = Dir });

        Assert.False(File.Exists(Path.Combine(Dir, "Isolarium.exe")));
        Assert.False(File.Exists(Path.Combine(Dir, InstallService.ManifestFileName)));
        Assert.True(File.Exists(Path.Combine(Dir, "fremd.txt")));
        Assert.Empty(_box.Shortcuts.Existing);
        Assert.Null(_box.Entry.Location);
        Assert.False(result.UserDataDeleted);
        Assert.True(File.Exists(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json")));
    }

    [Fact]
    public async Task Deinstallation_LaufendesDeinstallationsprogramm_WirdSpaeterGeloescht()
    {
        await Install();
        _box.Processes.CurrentExecutablePath = Path.Combine(Dir, "Isolarium.Setup.exe");

        await _box.CreateService().UninstallAsync(new UninstallOptions { InstallDirectory = Dir });

        // Es läuft aus dem Ordner und lädt noch Laufzeitdateien nach: alles erst nach seinem Ende löschen
        Assert.Contains(Path.Combine(Dir, "Isolarium.Setup.exe"), _box.Deleter.Scheduled);
        Assert.Contains(Path.Combine(Dir, "Isolarium.exe"), _box.Deleter.Scheduled);
        Assert.True(File.Exists(Path.Combine(Dir, "Isolarium.exe")));
        Assert.Null(InstallService.TryReadManifest(Dir));
    }

    [Fact]
    public async Task Deinstallation_DeinstallationsprogrammAusAnderemOrdner_LoeschtSofort()
    {
        await Install();
        _box.Processes.CurrentExecutablePath = Path.Combine(_box.Root, "Downloads", "Isolarium-Setup.exe");

        await _box.CreateService().UninstallAsync(new UninstallOptions { InstallDirectory = Dir });

        Assert.Empty(_box.Deleter.Scheduled);
        Assert.False(File.Exists(Path.Combine(Dir, "Isolarium.exe")));
    }

    [Fact]
    public async Task Deinstallation_MitDaten_LoeschtBekannteDaten_AberNieFestplatten()
    {
        await Install();
        var data = _box.Paths.UserDataDirectory;
        Directory.CreateDirectory(Path.Combine(data, "Sandbox", "Profile"));
        File.WriteAllText(Path.Combine(data, "Sandbox", "Profile", "TEST.wsb"), "<Configuration />");
        File.WriteAllText(Path.Combine(data, "systemabbilder.json"), "[]");
        File.WriteAllText(Path.Combine(data, "Sandbox", "Profile", "TEST.vhdx"), "platte");

        var result = await _box.CreateService().UninstallAsync(new UninstallOptions { InstallDirectory = Dir, DeleteUserData = true });

        Assert.True(result.UserDataDeleted);
        Assert.False(File.Exists(Path.Combine(data, "Sandbox", "Profile", "TEST.wsb")));
        Assert.False(File.Exists(Path.Combine(data, "systemabbilder.json")));
        Assert.True(File.Exists(Path.Combine(data, "Sandbox", "Profile", "TEST.vhdx")));
        Assert.Contains(Path.Combine(data, "Sandbox", "Profile", "TEST.vhdx"), result.KeptDiskFiles);
    }

    [Fact]
    public async Task Deinstallation_LaufendeApp_BrichtAb()
    {
        await Install();
        _box.Processes.Running = true;
        await Assert.ThrowsAsync<InstallException>(() => _box.CreateService().UninstallAsync(new UninstallOptions { InstallDirectory = Dir }));
        Assert.True(File.Exists(Path.Combine(Dir, "Isolarium.exe")));
    }

    [Fact]
    public void VorhandeneInstallation_WirdUeberAppsEintragGefunden()
    {
        var other = Path.Combine(_box.Root, "Woanders");
        Directory.CreateDirectory(other);
        File.WriteAllText(Path.Combine(other, InstallService.ManifestFileName), """{ "Version": "1.0.0" }""");
        _box.Entry.Location = other;

        var found = _box.CreateService().FindExistingInstallation();

        Assert.Equal(other, found?.InstallDirectory);
        Assert.Equal("1.0.0", found?.Manifest.Version);
    }

    [Theory]
    [InlineData("a/b.dll", true)]
    [InlineData("../x.dll", false)]
    [InlineData("C:\\x.dll", false)]
    [InlineData("x.dll:stream", false)]
    public void SafeCombine_BleibtImOrdner(string relative, bool ok)
    {
        Assert.Equal(ok, InstallService.SafeCombine(Dir, relative) != null);
    }
}
