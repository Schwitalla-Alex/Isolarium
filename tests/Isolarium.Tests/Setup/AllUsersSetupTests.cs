using System.IO;
using System.Text;
using Isolarium.Setup.Core;

namespace Isolarium.Tests.Setup;

/// <summary>
/// Installation für alle Benutzer, stille Installation, Erkennung laufender Instanzen und Update ohne halben Zustand –
/// alles im Testordner mit Attrappen, ohne Registry, Program Files oder UAC.
/// </summary>
public sealed class AllUsersSetupTests : IDisposable
{
    private readonly SetupSandbox _box = new();

    public void Dispose() => _box.Dispose();

    private static readonly string[] Languages = ["de", "en", "fr", "zh"];

    // ------------------------------------------------------------ Helfer: nur feste Aktionen

    [Theory]
    [InlineData(new[] { "--alle-benutzer", "installieren" }, true, false, false)]
    [InlineData(new[] { "--alle-benutzer", "installieren", "--startmenue" }, true, true, false)]
    [InlineData(new[] { "--alle-benutzer", "installieren", "--desktop", "--startmenue" }, true, true, true)]
    [InlineData(new[] { "--alle-benutzer", "entfernen" }, false, false, false)]
    public void Helfer_FesteAktionen_WerdenAngenommen(string[] args, bool install, bool menu, bool desktop)
    {
        Assert.Equal(new AllUsersRequest(install, menu, desktop), AllUsersHelper.Parse(args));
    }

    [Theory]
    [InlineData("")]
    [InlineData("--alle-benutzer")]
    [InlineData(@"--alle-benutzer|installieren|C:\Temp\Isolarium")]          // kein Pfad
    [InlineData(@"--alle-benutzer|installieren|--ordner|C:\Böse")]
    [InlineData("--alle-benutzer|installieren|--startmenue|--startmenue")]   // doppelt
    [InlineData("--alle-benutzer|entfernen|--desktop")]
    [InlineData(@"--alle-benutzer|entfernen|C:\Windows")]
    [InlineData("--alle-benutzer|loeschen")]
    [InlineData("--ALLE-BENUTZER|installieren")]                              // genau so geschrieben
    [InlineData("--alle-benutzer|Installieren")]
    [InlineData("--hyperv-gruppe|installieren")]
    public void Helfer_AllesAndere_WirdAbgelehnt(string joined)
    {
        Assert.Null(AllUsersHelper.Parse(joined.Length == 0 ? [] : joined.Split('|')));
    }

    [Fact]
    public void Helfer_Befehlszeile_PasstZumParser()
    {
        foreach (var request in new[] { new AllUsersRequest(true), new AllUsersRequest(true, true, true), new AllUsersRequest(false) })
        {
            var args = AllUsersHelper.BuildArguments(request).Split(' ');
            Assert.Equal(request, AllUsersHelper.Parse(args));
            Assert.DoesNotContain(args, a => a.Contains('\\') || a.Contains(':'));
        }
    }

    [Fact]
    public void Helfer_OhneAdministratorrechte_AbgelehntMitCode740()
    {
        if (ProcessElevation.IsElevated())
            return;   // nur sinnvoll in einer Sitzung ohne Administratorrechte (wie hier und in der CI nicht immer)
        Assert.Equal(SetupExitCodes.ElevationRequired,
            AllUsersHelper.Run(["--alle-benutzer", "entfernen"], typeof(AllUsersSetupTests).Assembly));
    }

    [Fact]
    public void Helfer_UngueltigeArgumente_Code87()
    {
        Assert.Equal(SetupExitCodes.InvalidArguments,
            AllUsersHelper.Run(["--alle-benutzer", "installieren", @"C:\x"], typeof(AllUsersSetupTests).Assembly));
    }

    // ------------------------------------------------------------ Dienst für alle Benutzer

    [Fact]
    public void FuerAlle_Installation_NurImFestenOrdner_OhneSpracheDerApp()
    {
        var service = _box.CreateAllUsersService();
        Assert.NotNull(service.ValidateInstallDirectory(Path.Combine(_box.Root, "Anders")));
        Assert.Null(service.ValidateInstallDirectory(_box.AllUsersDirectory));

        service.Install(new InstallOptions { InstallDirectory = _box.AllUsersDirectory, AppLanguage = "fr" }, null, CancellationToken.None);

        Assert.True(File.Exists(Path.Combine(_box.AllUsersDirectory, "Isolarium.exe")));
        Assert.Equal(_box.AllUsersDirectory, _box.AllUsersEntry.Location);
        Assert.False(Directory.Exists(_box.Paths.UserDataDirectory));   // nichts im Datenordner des (fremden) Kontos
        Assert.Empty(_box.Entry.Location ?? "");                         // eigener Eintrag unberührt
    }

    [Fact]
    public void FuerAlle_FindetNurDenFestenOrdner_NichtDenPfadAusDerRegistry()
    {
        _box.CreateService().Install(new InstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory }, null, CancellationToken.None);
        _box.AllUsersEntry.Location = _box.Paths.DefaultInstallDirectory;

        Assert.Null(_box.CreateAllUsersService().FindExistingInstallation());
    }

    [Fact]
    public void NurFuerMich_IgnoriertDenOrdnerFuerAlle()
    {
        AllUsersHelper.Execute(_box.CreateAllUsersService(), new AllUsersRequest(true));
        _box.Entry.Location = _box.AllUsersDirectory;

        Assert.Null(_box.CreateService().FindExistingInstallation());
    }

    [Fact]
    public void FuerAlle_Deinstallation_AndererOrdner_WirdAbgelehnt()
    {
        _box.CreateService().Install(new InstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory }, null, CancellationToken.None);

        var ex = Assert.Throws<InstallException>(() => _box.CreateAllUsersService().Uninstall(
            new UninstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory }, null, CancellationToken.None));
        Assert.Equal(InstallErrorKind.NotInstalled, ex.Kind);
        Assert.True(File.Exists(Path.Combine(_box.Paths.DefaultInstallDirectory, "Isolarium.exe")));
    }

    [Fact]
    public void Helfer_Execute_RueckgabecodesNachFehlerart()
    {
        var service = _box.CreateAllUsersService();
        Assert.Equal(SetupExitCodes.NotInstalled, AllUsersHelper.Execute(service, new AllUsersRequest(false)));

        _box.Payload.IsAvailable = false;
        Assert.Equal(SetupExitCodes.PackageMissing, AllUsersHelper.Execute(service, new AllUsersRequest(true)));

        _box.Payload.IsAvailable = true;
        Assert.Equal(SetupExitCodes.Success, AllUsersHelper.Execute(service, new AllUsersRequest(true, true, false)));
        Assert.Equal([@"X:\Startmenue\Isolarium.lnk"], _box.AllUsersShortcuts.Existing);

        _box.Processes.State = RunningState.OtherUser;
        Assert.Equal(SetupExitCodes.AppRunningOtherUser, AllUsersHelper.Execute(service, new AllUsersRequest(true)));
        Assert.Equal(SetupExitCodes.AppRunningOtherUser, AllUsersHelper.Execute(service, new AllUsersRequest(false)));
        Assert.True(File.Exists(Path.Combine(_box.AllUsersDirectory, "Isolarium.exe")));
    }

    [Fact]
    public void Unlesbarer_Prozess_ZaehltFuerAlle_AlsAndererBenutzer_NichtFuerMich()
    {
        _box.Processes.State = RunningState.Unknown;

        // Für mich: Isolarium eines anderen Benutzers aus dessen eigenem Ordner stört nicht
        _box.CreateService().Install(new InstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory }, null, CancellationToken.None);

        // Für alle (mit Administratorrechten wäre der Pfad lesbar): vorsichtshalber abbrechen
        var ex = Assert.Throws<InstallException>(() => _box.CreateAllUsersService().Install(
            new InstallOptions { InstallDirectory = _box.AllUsersDirectory }, null, CancellationToken.None));
        Assert.Equal(InstallErrorKind.AppRunningOtherUser, ex.Kind);
        Assert.False(Directory.Exists(_box.AllUsersDirectory));
    }

    // ------------------------------------------------------------ Nie halb aktualisieren

    [Fact]
    public void Update_GesperrteDatei_NichtsVeraendert()
    {
        var service = _box.CreateService();
        var dir = _box.Paths.DefaultInstallDirectory;
        _box.Payload.Version = "0.2.5";
        service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None);
        var before = Snapshot(dir);

        _box.Payload.Version = "0.3.0";
        _box.Payload.Files = new() { ["Isolarium.exe"] = "app neu", ["Isolarium.dll"] = "lib neu", ["Isolarium.Setup.exe"] = "un neu" };

        // Ein laufendes Programm (eines anderen Benutzers, Pfad nicht lesbar) hält die Exe offen
        _box.Processes.State = RunningState.Unknown;
        using (new FileStream(Path.Combine(dir, "Isolarium.exe"), FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var ex = Assert.Throws<InstallException>(() => service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None));
            Assert.Equal(InstallErrorKind.AppRunningOtherUser, ex.Kind);
        }

        Assert.Equal(before, Snapshot(dir));
        Assert.Equal("0.2.5", InstallService.TryReadManifest(dir)!.Version);
    }

    [Fact]
    public void Update_FehlerBeimTausch_AlteVersionKommtZurueck()
    {
        var service = _box.CreateService();
        var dir = _box.Paths.DefaultInstallDirectory;
        _box.Payload.Version = "0.2.5";
        _box.Payload.Files = new() { ["Isolarium.exe"] = "app alt", ["alt.dll"] = "nur alt", ["Isolarium.Setup.exe"] = "un alt" };
        service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None);
        var before = Snapshot(dir);

        // Im Zielordner liegt ein Ordner, wo die neue Version eine Datei braucht: Der Tausch scheitert mittendrin
        _box.Payload.Version = "0.3.0";
        _box.Payload.Files = new() { ["Isolarium.exe"] = "app neu", ["Isolarium.Setup.exe"] = "un neu", ["zz/blockiert"] = "x" };
        Directory.CreateDirectory(Path.Combine(dir, "zz", "blockiert"));

        Assert.Throws<InstallException>(() => service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None));

        if (Directory.Exists(Path.Combine(dir, "zz")))
            Directory.Delete(Path.Combine(dir, "zz"), recursive: true);
        Assert.Equal(before, Snapshot(dir));
        Assert.Equal("0.2.5", InstallService.TryReadManifest(dir)!.Version);
        Assert.False(Directory.Exists(Path.Combine(dir, InstallService.StagingFolderName)));
        Assert.False(Directory.Exists(Path.Combine(dir, InstallService.BackupFolderName)));
    }

    [Fact]
    public void Update_Erfolgreich_KeineZwischenordner_AlteDateienWeg()
    {
        var service = _box.CreateService();
        var dir = _box.Paths.DefaultInstallDirectory;
        _box.Payload.Files = new() { ["Isolarium.exe"] = "app alt", ["alt.dll"] = "nur alt", ["Isolarium.Setup.exe"] = "un" };
        service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None);

        _box.Payload.Files = new() { ["Isolarium.exe"] = "app neu", ["Isolarium.Setup.exe"] = "un" };
        service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None);

        Assert.Equal("app neu", File.ReadAllText(Path.Combine(dir, "Isolarium.exe")));
        Assert.False(File.Exists(Path.Combine(dir, "alt.dll")));
        Assert.False(Directory.Exists(Path.Combine(dir, InstallService.StagingFolderName)));
        Assert.False(Directory.Exists(Path.Combine(dir, InstallService.BackupFolderName)));
    }

    [Fact]
    public void Update_ResteEinesAbgebrochenenLaufs_WerdenAufgeraeumt()
    {
        var service = _box.CreateService();
        var dir = _box.Paths.DefaultInstallDirectory;
        service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None);
        Directory.CreateDirectory(Path.Combine(dir, InstallService.StagingFolderName, "sub"));
        File.WriteAllText(Path.Combine(dir, InstallService.StagingFolderName, "sub", "rest.dll"), "x");

        service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None);
        Assert.False(Directory.Exists(Path.Combine(dir, InstallService.StagingFolderName)));
    }

    [Fact]
    public void Paket_MitEintragImZwischenordner_WirdAbgelehnt()
    {
        _box.Payload.Files = new() { ["Isolarium.exe"] = "app", [".setup-alt/Isolarium.exe"] = "böse" };
        var ex = Assert.Throws<InstallException>(() => _box.CreateService().Install(
            new InstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory }, null, CancellationToken.None));
        Assert.Equal(InstallErrorKind.PackageCorrupt, ex.Kind);
        Assert.False(Directory.Exists(_box.Paths.DefaultInstallDirectory));
    }

    [Fact]
    public void Deinstallation_LaufendeApp_GesperrteExe_NichtsGeloescht()
    {
        var service = _box.CreateService();
        var dir = _box.Paths.DefaultInstallDirectory;
        service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None);

        using (new FileStream(Path.Combine(dir, "Isolarium.exe"), FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var ex = Assert.Throws<InstallException>(() => service.Uninstall(new UninstallOptions { InstallDirectory = dir }, null, CancellationToken.None));
            Assert.Equal(InstallErrorKind.AppRunning, ex.Kind);
        }
        Assert.NotNull(InstallService.TryReadManifest(dir));
        Assert.NotEmpty(_box.Shortcuts.Existing);
    }

    [Fact]
    public void GesperrteDateien_NurBeiFremdemSchreibschutz()
    {
        var file = Path.Combine(_box.Root, "probe.dll");
        File.WriteAllText(file, "x");
        Assert.Empty(InstallService.FindLockedFiles([file]));

        // Ein Leser, der Schreiben erlaubt (wie ein Virenscanner), sperrt nicht
        using (new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            Assert.Empty(InstallService.FindLockedFiles([file]));

        using (new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
            Assert.Single(InstallService.FindLockedFiles([file]));
    }

    [Fact]
    public void Verknuepfungen_UmbenennenNebenInstallationFuerAlle()
    {
        var dir = _box.Paths.DefaultInstallDirectory;
        var menu = Path.Combine(_box.Root, "Startmenue");
        Directory.CreateDirectory(menu);
        var service = new InstallService(_box.Paths, _box.Payload, new WindowsShortcutStub(menu), _box.Processes, _box.Entry, _box.Deleter);
        service.Install(new InstallOptions { InstallDirectory = dir, CreateDesktopShortcut = false }, null, CancellationToken.None);

        service.RenameShortcuts(service.FindExistingInstallation()!, "Isolarium (nur: für mich)");

        var manifest = InstallService.TryReadManifest(dir)!;
        Assert.Equal([Path.Combine(menu, "Isolarium (nur  für mich).lnk")], manifest.Shortcuts);
        Assert.True(File.Exists(manifest.Shortcuts[0]));
        Assert.False(File.Exists(Path.Combine(menu, "Isolarium.lnk")));
    }

    // ------------------------------------------------------------ Stille Installation

    [Theory]
    [InlineData(new[] { "--silent" }, false, false, true, true, null)]
    [InlineData(new[] { "--SILENT", "--all-users", "--no-desktop-shortcut" }, false, true, true, false, null)]
    [InlineData(new[] { "--silent", "--language", "FR" }, false, false, true, true, "fr")]
    [InlineData(new[] { "--silent", "--language", "zh-CN" }, false, false, true, true, "zh")]
    [InlineData(new[] { "--uninstall", "--silent", "--all-users" }, true, true, true, true, null)]
    [InlineData(new[] { "--silent", "--no-start-menu-shortcut", "--log", @"C:\Logs\isolarium.log" }, false, false, false, true, null)]
    public void Still_GueltigeOptionen(string[] args, bool uninstall, bool allUsers, bool menu, bool desktop, string? language)
    {
        var request = SilentSetup.Parse(args, Languages);
        Assert.NotNull(request);
        Assert.Equal(uninstall, request!.Uninstall);
        Assert.Equal(allUsers, request.AllUsers);
        Assert.Equal(menu, request.MenuShortcut);
        Assert.Equal(desktop, request.DesktopShortcut);
        Assert.Equal(language, request.Language);
    }

    [Theory]
    [InlineData("--all-users")]                                   // ohne --silent
    [InlineData("--silent|--silent")]
    [InlineData("--silent|--unbekannt")]
    [InlineData("--silent|--language")]
    [InlineData("--silent|--language|xx")]
    [InlineData("--silent|--all-users|--language|de")]           // Sprache nur für das eigene Konto
    [InlineData("--uninstall|--silent|--language|de")]
    [InlineData("--uninstall|--silent|--no-desktop-shortcut")]
    [InlineData("--silent|--log")]
    [InlineData("--silent|--log|--all-users")]
    [InlineData(@"--silent|C:\Ordner")]
    public void Still_UngueltigeOptionen(string joined)
    {
        Assert.Null(SilentSetup.Parse(joined.Split('|'), Languages));
    }

    [Fact]
    public void Still_UngueltigeOptionen_Code87_UndProtokoll()
    {
        var log = Path.Combine(_box.Root, "setup.log");
        Assert.Equal(SetupExitCodes.InvalidArguments,
            SilentSetup.Run(["--silent", "--unbekannt", "--log", log], typeof(AllUsersSetupTests).Assembly, Languages));
        Assert.Contains(" 87 ", File.ReadAllText(log));
    }

    [Fact]
    public void Rueckgabecodes_EindeutigUndBeschrieben()
    {
        var codes = typeof(SetupExitCodes).GetFields().Where(f => f.IsLiteral).Select(f => (int)f.GetRawConstantValue()!).ToList();
        Assert.Equal(codes.Count, codes.Distinct().Count());
        foreach (var kind in Enum.GetValues<InstallErrorKind>())
            Assert.Contains(SetupExitCodes.FromError(kind), codes);
        foreach (var code in codes.Where(c => c != SetupExitCodes.Success))
            Assert.False(string.IsNullOrWhiteSpace(SetupExitCodes.Describe(code)));
    }

    [Fact]
    public void Handbuch_NenntAlleRueckgabecodes_UndOptionen()
    {
        // Abschnitt für Administratoren (Kapitel Installation) – erst prüfen, wenn es ihn gibt
        var chapter = Path.Combine(RepositoryRoot.Path, "docs", "handbuch", "de", "04-installation.md");
        var text = File.ReadAllText(chapter);
        if (!text.Contains(SilentSetup.SilentSwitch, StringComparison.Ordinal))
            return;
        foreach (var code in typeof(SetupExitCodes).GetFields().Where(f => f.IsLiteral).Select(f => (int)f.GetRawConstantValue()!))
            Assert.Contains($"`{code}`", text);
        foreach (var option in new[] { SilentSetup.AllUsersSwitch, SilentSetup.NoMenuSwitch, SilentSetup.NoDesktopSwitch, SilentSetup.LanguageSwitch, SilentSetup.LogSwitch })
            Assert.Contains(option, text);
    }

    [Fact]
    public void RechteFenster_NenntFuerAlleBenutzer_InJederSprache_WieImSetup()
    {
        // Der Hinweis im Rechte-Fenster (App) muss die Option genau so nennen, wie das Setup sie zeigt
        var setupDir = Path.Combine(RepositoryRoot.Path, "src", "Isolarium.Setup.Core", "Resources");
        var appDir = Path.Combine(RepositoryRoot.Path, "src", "Isolarium.App", "Resources");
        var files = Directory.GetFiles(setupDir, "SetupStrings*.resx");
        Assert.Equal(25, files.Length);
        foreach (var setupFile in files)
        {
            var suffix = Path.GetFileName(setupFile)["SetupStrings".Length..];
            var option = ResxValue(setupFile, "Scope_AllUsers");
            var hint = ResxValue(Path.Combine(appDir, "AppStrings" + suffix), "Privilege_FolderWritable");
            Assert.True(hint.Contains(option, StringComparison.Ordinal), $"{suffix}: „{option}“ fehlt in Privilege_FolderWritable");
            Assert.Contains(ResxValue(setupFile, "Shortcut_PersonalName"), ResxValue(setupFile, "Options_PersonalKept"));
            Assert.Equal(WindowsShortcutService.SafeFileName(ResxValue(setupFile, "Shortcut_PersonalName")), ResxValue(setupFile, "Shortcut_PersonalName"));
        }
    }

    private static string ResxValue(string file, string key) =>
        System.Xml.Linq.XDocument.Load(file).Root!.Elements("data")
            .Single(d => (string?)d.Attribute("name") == key).Element("value")!.Value;

    // ------------------------------------------------------------ Erhöhter Start ohne DLLs aus Benutzerordnern

    private const string ZeroHash = "0000000000000000000000000000000000000000000000000000000000000000";

    [Fact]
    public void ErhoehterStart_Skript_KopiertInGesperrtenOrdnerUndEntpacktDort()
    {
        var script = ElevatedSetupLauncher.BuildScript(@"C:\Users\O'Brien\Downloads\Isolarium-Setup.exe", "--alle-benutzer installieren --startmenue", ZeroHash);

        Assert.Contains(@"$src = 'C:\Users\O''Brien\Downloads\Isolarium-Setup.exe'", script);
        Assert.Contains("$arguments = '--alle-benutzer installieren --startmenue'", script);
        Assert.Contains($"$expected = '{ZeroHash}'", script);
        Assert.Contains($"'{ElevatedSetupLauncher.StageFolderPrefix}'", script);
        Assert.Contains("Combine([Environment]::GetFolderPath('ProgramFiles')", script);
        Assert.Contains("SetAccessRuleProtection($true, $false)", script);   // keine geerbten Rechte
        Assert.Contains("foreach ($sid in 'S-1-5-32-544', 'S-1-5-18')", script);   // nur Administratoren und SYSTEM
        Assert.Contains("DOTNET_BUNDLE_EXTRACT_BASE_DIR", script);
        Assert.Contains("[IO.Directory]::Delete($dir, $true)", script);
        Assert.Contains($"$code = {SetupExitCodes.SetupFileChanged}", script);
        Assert.DoesNotContain("__", script);                                  // alle Platzhalter ersetzt
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("zz00000000000000000000000000000000000000000000000000000000000000")]
    public void ErhoehterStart_OhneGueltigePruefsumme_WirdNichtGebaut(string hash) =>
        Assert.Throws<ArgumentException>(() => ElevatedSetupLauncher.BuildScript(@"C:\D\Isolarium-Setup.exe", "--x", hash));

    [Fact]
    public void ErhoehterStart_PowerShellAusSystem32_SkriptNurInDerBefehlszeile()
    {
        var args = ElevatedSetupLauncher.BuildPowerShellArguments(@"C:\D\Isolarium-Setup.exe", "--hyperv-gruppe S-1-5-21-1-2-3-1001", ZeroHash);

        Assert.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.System), ElevatedSetupLauncher.PowerShellPath, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("-NoProfile", args);
        Assert.Equal("-EncodedCommand", args[^2]);
        var script = Encoding.Unicode.GetString(Convert.FromBase64String(args[^1]));
        Assert.Equal(ElevatedSetupLauncher.BuildScript(@"C:\D\Isolarium-Setup.exe", "--hyperv-gruppe S-1-5-21-1-2-3-1001", ZeroHash), script);
    }

    [Fact]
    public void ErhoehterStart_TestlaufIstKeinEinzeldateiBundle()
    {
        // Im Testlauf (und im installierten Deinstallationsprogramm) haben die Assemblies einen Pfad: direkter Start
        Assert.False(ElevatedSetupLauncher.IsSingleFileBundle);
    }

    /// <summary>
    /// Assembly.Location ist im Einzeldatei-Bundle leer. Er darf deshalb nur für die Erkennung „Einzeldatei ja/nein“
    /// dienen; Pfad und Prüfsumme der eigenen Datei kommen aus Environment.ProcessPath.
    /// </summary>
    [Fact]
    public void ErhoehterStart_EigenerPfadAusProcessPath_LocationNurFuerBundleErkennung()
    {
        var src = Path.Combine(RepositoryRoot.Path, "src");
        var fundstellen = Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .SelectMany(f => File.ReadLines(f).Select(l => (Datei: Path.GetFileName(f), Zeile: l.Trim())))
            .Where(x => x.Zeile.Contains(".Location") && x.Zeile.Contains("Assembly"))
            .ToList();
        var einzige = Assert.Single(fundstellen);
        Assert.Equal("ElevatedSetupLauncher.cs", einzige.Datei);
        Assert.StartsWith("public static bool IsSingleFileBundle", einzige.Zeile);

        var setupCore = Path.Combine(src, "Isolarium.Setup.Core");
        foreach (var datei in new[] { "AllUsersHelper.cs", "HyperVAdminGroup.cs" })
        {
            var text = File.ReadAllText(Path.Combine(setupCore, datei));
            Assert.Contains("executablePath ?? Environment.ProcessPath", text);
            Assert.Contains("ElevatedSetupLauncher.Run(exe,", text);
        }

        // Die Prüfsumme wird von genau der Datei gebildet, die gestartet werden soll
        var launcher = File.ReadAllText(Path.Combine(setupCore, "ElevatedSetupLauncher.cs"));
        Assert.Contains("BuildPowerShellArguments(setupExe, arguments, ComputeSha256(setupExe))", launcher);
    }

    [Fact]
    public void ErhoehterStart_PruefsummeDerUebergebenenDatei()
    {
        var datei = Path.Combine(Path.GetTempPath(), $"isolarium-hash-{Guid.NewGuid():N}.bin");
        try
        {
            File.WriteAllBytes(datei, "abc"u8.ToArray());
            Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD",
                ElevatedSetupLauncher.ComputeSha256(datei));
        }
        finally
        {
            File.Delete(datei);
        }
    }

    /// <summary>
    /// Echter Lauf des Skripts mit Windows PowerShell, ohne Administratorrechte: Arbeitsordner im Testordner statt unter
    /// Program Files, das eigene Konto bekommt zusätzlich Zugriff. Als „Setup“ dient eine Kopie von cmd.exe.
    /// </summary>
    private (int Code, string Stage) RunLauncherScript(string expectedHash, string fakeSetup)
    {
        var stage = Path.Combine(_box.Root, "Stage");
        Directory.CreateDirectory(stage);
        var sid = System.Security.Principal.WindowsIdentity.GetCurrent().User!.Value;
        var args = ElevatedSetupLauncher.BuildPowerShellArguments(fakeSetup, "/c exit 7", expectedHash, stage, sid);
        var psi = new System.Diagnostics.ProcessStartInfo(ElevatedSetupLauncher.PowerShellPath) { UseShellExecute = false, CreateNoWindow = true };
        foreach (var a in args)
            psi.ArgumentList.Add(a);
        using var p = System.Diagnostics.Process.Start(psi)!;
        Assert.True(p.WaitForExit(120_000));
        return (p.ExitCode, stage);
    }

    private string FakeSetup()
    {
        var fake = Path.Combine(_box.Root, "Downloads", "Isolarium-Setup.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(fake)!);
        File.Copy(Path.Combine(Environment.SystemDirectory, "cmd.exe"), fake);
        return fake;
    }

    [Fact]
    public void ErhoehterStart_PruefsummePasst_StartetKopieUndRaeumtAuf()
    {
        var fake = FakeSetup();

        var (code, stage) = RunLauncherScript(ElevatedSetupLauncher.ComputeSha256(fake), fake);

        Assert.Equal(7, code);                                   // Rückgabecode der Kopie kommt durch
        Assert.Empty(Directory.GetFileSystemEntries(stage));     // Arbeitsordner samt Kopie entfernt
    }

    [Fact]
    public void ErhoehterStart_DateiNachDerPruefsummeAusgetauscht_BrichtAbUndRaeumtAuf()
    {
        var fake = FakeSetup();
        var hash = ElevatedSetupLauncher.ComputeSha256(fake);
        File.AppendAllText(fake, "verändert");                  // Austausch zwischen Abfrage und Kopie

        var (code, stage) = RunLauncherScript(hash, fake);

        Assert.Equal(SetupExitCodes.SetupFileChanged, code);     // nicht gestartet (sonst 7)
        Assert.Empty(Directory.GetFileSystemEntries(stage));
    }

    [Fact]
    public void Rueckgabecode_SetupDateiVeraendert_HatEigeneMeldung() =>
        Assert.Equal(Isolarium.Setup.Core.Resources.SetupStrings.Error_SetupFileChanged, SetupExitCodes.Describe(SetupExitCodes.SetupFileChanged));

    // ------------------------------------------------------------ Löschen nach dem Ende (erhöht)

    [Fact]
    public void ErhoehtesLoeschskript_OhneDatei_WartetAufProzesseImOrdner()
    {
        var script = ElevatedDeferredDeleter.BuildScript(@"C:\Program Files\Isolarium");

        Assert.Contains(@"$dir = 'C:\Program Files\Isolarium'", script);
        Assert.Contains($"'{ElevatedDeferredDeleter.RemovalListName}'", script);
        Assert.Contains("StartsWith($prefix", script);
        Assert.Contains("Contains('..')", script);                // nichts außerhalb des Ordners
        Assert.Contains("MoveFileEx", script);
        Assert.DoesNotContain("PSCommandPath", script);            // keine Skriptdatei
        Assert.DoesNotContain("MessageBox", script);

        // Auch mit sehr vielen Dateien bleibt die Befehlszeile kurz – die Liste liegt im Programmordner
        var encoded = ElevatedDeferredDeleter.Encode(script);
        Assert.Equal(script, Encoding.Unicode.GetString(Convert.FromBase64String(encoded)));
        Assert.True(encoded.Length < 8000);
    }

    [Fact]
    public void ErhoehtesLoeschen_SchreibtRelativeListeInDenOrdner()
    {
        var dir = Path.Combine(_box.Root, "Programme");
        Directory.CreateDirectory(dir);
        var files = Enumerable.Range(0, 400).Select(i => Path.Combine(dir, "runtimes", $"Datei-{i}.dll"))
            .Append(Path.Combine(_box.Root, "Fremd", "a.dll")).ToList();

        ElevatedDeferredDeleter.WriteRemovalList(files, dir);

        var lines = File.ReadAllLines(Path.Combine(dir, ElevatedDeferredDeleter.RemovalListName));
        Assert.Equal(400, lines.Length);                                   // der Pfad außerhalb fehlt
        Assert.All(lines, l => Assert.StartsWith(@"runtimes\Datei-", l));
    }

    [Fact]
    public void ErhoehtesLoeschskript_TypografischeApostrophe_SindMaskiert()
    {
        var script = ElevatedDeferredDeleter.BuildScript(@"C:\P\O’Brien");
        Assert.Contains("O’’Brien", script);
    }

    [Fact]
    public void Deinstallation_AusDemEigenenOrdner_LoeschtProgrammdateienErstNachDemEnde()
    {
        var service = _box.CreateService();
        var dir = _box.Paths.DefaultInstallDirectory;
        service.Install(new InstallOptions { InstallDirectory = dir }, null, CancellationToken.None);
        var files = InstallService.TryReadManifest(dir)!.Files;
        _box.Processes.CurrentExecutablePath = Path.Combine(dir, "Isolarium.Setup.exe");

        service.Uninstall(new UninstallOptions { InstallDirectory = dir }, null, CancellationToken.None);

        // Alles bleibt liegen, bis das laufende Deinstallationsprogramm beendet ist (es lädt noch Laufzeitdateien nach)
        Assert.All(files, f => Assert.True(File.Exists(Path.Combine(dir, f.Replace('/', '\\')))));
        Assert.Equal(files.Count, _box.Deleter.Scheduled.Count);
        Assert.Null(InstallService.TryReadManifest(dir));
        Assert.Empty(_box.Shortcuts.Existing);
        Assert.Null(_box.Entry.Location);
    }

    [Fact]
    public void Verknuepfungsname_UnzulaessigeZeichen_WerdenErsetzt()
    {
        Assert.Equal("Isolarium (仅为我)", WindowsShortcutService.SafeFileName("Isolarium (仅为我)"));
        Assert.Equal("Isolarium  a b", WindowsShortcutService.SafeFileName("Isolarium: a/b"));
        Assert.Equal("Isolarium", WindowsShortcutService.SafeFileName("<>|"));
    }

    // ------------------------------------------------------------ Hilfen

    private static Dictionary<string, string> Snapshot(string dir) =>
        Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories)
            .ToDictionary(f => Path.GetRelativePath(dir, f), File.ReadAllText);

    /// <summary>Legt Verknüpfungen als leere Dateien an (echte Dateien für das Umbenennen).</summary>
    private sealed class WindowsShortcutStub(string menu) : IShortcutService
    {
        public IReadOnlyList<string> CreateShortcuts(ShortcutRequest request)
        {
            var path = Path.Combine(menu, (request.Name ?? "Isolarium") + ".lnk");
            File.WriteAllText(path, "");
            return request.CreateMenuShortcut ? [path] : [];
        }

        public void RemoveShortcuts(IEnumerable<string> shortcutPaths)
        {
            foreach (var p in shortcutPaths) File.Delete(p);
        }
    }
}
