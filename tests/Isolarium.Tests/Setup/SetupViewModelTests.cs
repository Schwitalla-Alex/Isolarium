using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Isolarium.Setup.Core;
using Isolarium.Setup.Core.ViewModels;

namespace Isolarium.Tests.Setup;

/// <summary>Ablauf des Assistenten und der Deinstallation – ohne Fenster, mit Attrappen.</summary>
public sealed class SetupViewModelTests : IDisposable
{
    private readonly SetupSandbox _box = new();
    private readonly FakeProbe _probe = new();
    private readonly FakeElevation _elevation = new();
    private readonly List<string> _applied = [];
    private readonly FakeAllUsers _allUsers;

    public SetupViewModelTests() => _allUsers = new FakeAllUsers(_box.CreateAllUsersService());

    public void Dispose() => _box.Dispose();

    private SetupWizardViewModel Wizard(string startCulture = "de-DE")
    {
        var vm = new SetupWizardViewModel(_box.CreateService(), _box.Paths, _box.Payload, _box.Processes, _probe, _elevation,
            _allUsers, new FakeFolderPicker(), new FakeLicense(), SetupLanguage.Cultures, CultureInfo.GetCultureInfo(startCulture),
            c => _applied.Add(c.Name));
        vm.Initialize();
        return vm;
    }

    private Task InstallPersonal(string version = "0.2.5")
    {
        _box.Payload.Version = version;
        return _box.CreateService().InstallAsync(new InstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory });
    }

    private void InstallShared(string version = "0.2.5")
    {
        _box.Payload.Version = version;
        AllUsersHelper.Execute(_box.CreateAllUsersService(), new AllUsersRequest(Install: true, MenuShortcut: true));
    }

    private static async Task RunToEnd(SetupWizardViewModel vm)
    {
        while (vm.CurrentStep is not (WizardStep.Finished or WizardStep.Progress))
            await vm.NextCommand.ExecuteAsync(null);
    }

    [Fact]
    public async Task Ablauf_AlleSchritte_BisFertig()
    {
        var vm = Wizard();
        Assert.Equal(WizardStep.Welcome, vm.CurrentStep);
        Assert.Equal(6, vm.StepCount);

        await RunToEnd(vm);

        Assert.Equal(WizardStep.Finished, vm.CurrentStep);
        Assert.True(File.Exists(Path.Combine(_box.Paths.DefaultInstallDirectory, "Isolarium.exe")));
        Assert.Equal(GroupJoinOutcome.NotRequested, vm.GroupOutcome);
    }

    [Fact]
    public async Task Gruppe_OhneHaken_KeineUacAbfrage()
    {
        _probe.IsGroupMemberInToken = _probe.IsGroupMemberInAccount = false;
        var vm = Wizard();
        Assert.True(vm.CanJoinGroup);
        Assert.False(vm.JoinHyperVGroup);           // standardmäßig aus

        await RunToEnd(vm);

        Assert.Empty(_elevation.Calls);
    }

    [Fact]
    public async Task Gruppe_MitHaken_FragtNachDerInstallation_FuerDasEigeneKonto()
    {
        _probe.IsGroupMemberInToken = _probe.IsGroupMemberInAccount = false;
        var vm = Wizard();
        vm.JoinHyperVGroup = true;

        await RunToEnd(vm);

        Assert.Equal([_probe.UserSid!], _elevation.Calls);
        Assert.Equal(GroupJoinOutcome.Joined, vm.GroupOutcome);
        Assert.True(vm.HasGroupOutcome);
    }

    [Fact]
    public async Task Gruppe_HakenOhneMoeglichkeit_WirdIgnoriert()
    {
        var vm = Wizard();                              // schon Mitglied
        vm.JoinHyperVGroup = true;
        await RunToEnd(vm);
        Assert.Empty(_elevation.Calls);
    }

    [Fact]
    public async Task Gruppe_AbgebrochenerUac_InstallationTrotzdemFertig()
    {
        _probe.IsGroupMemberInToken = _probe.IsGroupMemberInAccount = false;
        _elevation.Result = GroupJoinOutcome.Cancelled;
        var vm = Wizard();
        vm.JoinHyperVGroup = true;

        await RunToEnd(vm);

        Assert.Equal(WizardStep.Finished, vm.CurrentStep);
        Assert.Equal(GroupJoinOutcome.Cancelled, vm.GroupOutcome);
    }

    [Fact]
    public void Sprache_VorbelegtNachWindows()
    {
        Assert.Equal("fr", Wizard("fr-CA").SelectedLanguage.Culture);
        Assert.Equal("ar", Wizard("ar-SA").SelectedLanguage.Culture);
        Assert.Equal(25, Wizard().Languages.Count);
    }

    [Fact]
    public async Task Sprache_NurBeiBewussterWahl_AnDieApp()
    {
        var vm = Wizard("de-DE");
        Assert.Null(vm.LanguageForApp);

        vm.SelectedLanguage = vm.Languages.Single(l => l.Culture == "ja");
        Assert.Equal("ja", vm.LanguageForApp);
        Assert.Contains("ja", _applied);

        await RunToEnd(vm);
        Assert.Contains("\"ja\"", File.ReadAllText(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json")));
    }

    [Fact]
    public async Task Update_ErkenntVorhandeneVersion_UndSperrtDenOrdner()
    {
        _box.Payload.Version = "0.1.0";
        await _box.CreateService().InstallAsync(new InstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory });
        _box.Payload.Version = "0.2.0";

        var vm = Wizard();

        Assert.True(vm.IsUpdate);
        Assert.False(vm.IsDowngrade);
        Assert.False(vm.CanChangeFolder);
        Assert.Equal("0.1.0", vm.InstalledVersion);
        await vm.NextCommand.ExecuteAsync(null);
        await vm.NextCommand.ExecuteAsync(null);
        await vm.NextCommand.ExecuteAsync(null);
        Assert.Equal(WizardStep.Options, vm.CurrentStep);
        Assert.Equal("Aktualisieren", vm.NextText);
    }

    [Fact]
    public async Task AeltereVersion_WirdAlsDowngradeAngezeigt()
    {
        _box.Payload.Version = "1.0.0";
        await _box.CreateService().InstallAsync(new InstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory });
        _box.Payload.Version = "0.9.0";

        Assert.True(Wizard().IsDowngrade);
    }

    [Fact]
    public async Task OhnePaket_GehtEsNichtWeiter()
    {
        _box.Payload.IsAvailable = false;
        var vm = Wizard();
        Assert.False(vm.NextCommand.CanExecute(null));
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Fehler_ZeigtMeldung_ZurueckUndErneutMoeglich()
    {
        _box.Processes.Running = true;
        var vm = Wizard();
        await RunToEnd(vm);

        Assert.Equal(WizardStep.Progress, vm.CurrentStep);
        Assert.True(vm.HasError);
        Assert.True(vm.BackCommand.CanExecute(null));

        _box.Processes.Running = false;
        await vm.RetryCommand.ExecuteAsync(null);
        Assert.Equal(WizardStep.Finished, vm.CurrentStep);
    }

    [Fact]
    public async Task FertigStellen_StartetIsolarium_NurAufWunsch()
    {
        var vm = Wizard();
        await RunToEnd(vm);
        vm.LaunchAfterFinish = false;
        vm.Finish();
        Assert.Empty(_box.Processes.Started);

        var vm2 = Wizard();
        await RunToEnd(vm2);
        vm2.Finish();
        Assert.Single(_box.Processes.Started);
    }

    // ------------------------------------------------------------ Für alle Benutzer

    [Fact]
    public void Installationsart_Standard_NurFuerMich()
    {
        var vm = Wizard();
        Assert.True(vm.IsCurrentUser);
        Assert.True(vm.CanChooseCurrentUser);
        Assert.Equal(_box.Paths.DefaultInstallDirectory, vm.InstallDirectory);
        Assert.False(vm.ShowRemovePersonal);
    }

    [Fact]
    public async Task FuerAlle_Neuinstallation_UeberDenHelfer_OrdnerFest()
    {
        var vm = Wizard("de-DE");
        vm.IsAllUsers = true;
        Assert.Equal(_box.AllUsersDirectory, vm.InstallDirectory);
        Assert.False(vm.CanChangeFolder);
        Assert.Null(vm.FolderError);

        vm.SelectedLanguage = vm.Languages.Single(l => l.Culture == "fr");
        await RunToEnd(vm);

        Assert.Equal(WizardStep.Finished, vm.CurrentStep);
        Assert.Equal([new AllUsersRequest(true, true, true)], _allUsers.Calls);
        Assert.True(File.Exists(Path.Combine(_box.AllUsersDirectory, "Isolarium.exe")));
        Assert.False(Directory.Exists(_box.Paths.DefaultInstallDirectory));
        // Die Sprache gilt für das eigene Konto – geschrieben ohne Administratorrechte
        Assert.Contains("\"fr\"", File.ReadAllText(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json")));
    }

    [Fact]
    public async Task FuerAlle_UacAbgelehnt_MeldungUndNichtsVeraendert()
    {
        await InstallPersonal();
        _allUsers.Code = SetupExitCodes.Cancelled;
        var vm = Wizard();
        vm.IsAllUsers = true;
        Assert.True(vm.ShowRemovePersonal);
        await RunToEnd(vm);

        Assert.True(vm.HasError);
        Assert.Contains("nicht erteilt", vm.ErrorMessage);
        Assert.NotNull(InstallService.TryReadManifest(_box.Paths.DefaultInstallDirectory));   // eigene bleibt
    }

    [Fact]
    public async Task FuerAlle_LaeuftBeiAnderemBenutzer_VerstaendlicheMeldung()
    {
        _allUsers.Code = SetupExitCodes.AppRunningOtherUser;
        var vm = Wizard();
        vm.IsAllUsers = true;
        await RunToEnd(vm);
        Assert.Contains("anderen angemeldeten Benutzerkonto", vm.ErrorMessage);
    }

    [Fact]
    public async Task Wechsel_VonNurFuerMich_AufFuerAlle_EntferntDieEigene_DatenBleiben()
    {
        await InstallPersonal();
        Directory.CreateDirectory(_box.Paths.UserDataDirectory);
        File.WriteAllText(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json"), "{\"Language\":\"de\"}");
        _box.Payload.Version = "0.3.0";

        var vm = Wizard();
        Assert.True(vm.IsCurrentUser);
        Assert.True(vm.IsUpdate);
        vm.IsAllUsers = true;
        Assert.False(vm.IsUpdate);                       // für alle ist es eine Neuinstallation
        Assert.True(vm.RemovePersonalInstallation);      // standardmäßig an
        await RunToEnd(vm);

        Assert.Equal(WizardStep.Finished, vm.CurrentStep);
        Assert.Null(InstallService.TryReadManifest(_box.Paths.DefaultInstallDirectory));
        Assert.False(File.Exists(Path.Combine(_box.Paths.DefaultInstallDirectory, "Isolarium.exe")));
        Assert.Equal("0.3.0", InstallService.TryReadManifest(_box.AllUsersDirectory)!.Version);
        Assert.True(File.Exists(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json")));
        Assert.False(vm.HasFinishNote);
    }

    [Fact]
    public async Task Wechsel_EigeneLaeuftNoch_KeineUacAbfrage()
    {
        await InstallPersonal();
        var vm = Wizard();
        vm.IsAllUsers = true;
        _box.Processes.Running = true;
        await RunToEnd(vm);

        Assert.True(vm.HasError);
        Assert.Empty(_allUsers.Calls);
    }

    [Fact]
    public void NurFuerAlleVorhanden_WirdAktualisiert_NurFuerMichNichtWaehlbar()
    {
        InstallShared();
        _box.Payload.Version = "0.3.0";
        var vm = Wizard();

        Assert.True(vm.IsAllUsers);
        Assert.True(vm.IsUpdate);
        Assert.False(vm.CanChooseCurrentUser);
        Assert.True(vm.ShowSharedOnlyHint);
        vm.IsCurrentUser = true;                          // wird ignoriert
        Assert.True(vm.IsAllUsers);
    }

    [Fact]
    public async Task BeideVorhanden_EigeneAktualisieren_ErhaeltEigenenNamen()
    {
        InstallShared();
        await InstallPersonal();
        _box.Payload.Version = "0.3.0";

        var vm = Wizard();
        Assert.True(vm.IsAllUsers);                       // Vorschlag: die für alle
        Assert.True(vm.CanChooseCurrentUser);
        vm.IsCurrentUser = true;
        Assert.True(vm.IsUpdate);
        Assert.Equal(_box.Paths.DefaultInstallDirectory, vm.InstallDirectory);
        await RunToEnd(vm);

        Assert.Empty(_allUsers.Calls);                    // nur eine Installation geändert
        var manifest = InstallService.TryReadManifest(_box.Paths.DefaultInstallDirectory)!;
        Assert.Equal("0.3.0", manifest.Version);
        Assert.All(manifest.Shortcuts, s => Assert.EndsWith("Isolarium (nur für mich).lnk", s));
        Assert.Equal("0.2.5", InstallService.TryReadManifest(_box.AllUsersDirectory)!.Version);
    }

    [Fact]
    public void NurFuerMich_OrdnerFuerAlle_WirdAbgelehnt()
    {
        var vm = Wizard();
        vm.InstallDirectory = Path.Combine(_box.AllUsersDirectory, "Unter");
        Assert.Contains("gehört zur Installation für alle Benutzer", vm.FolderError);
    }

    [Fact]
    public async Task Deinstallation_FuerAlle_ProgrammUeberHelfer_EigeneDatenOhne()
    {
        InstallShared();
        Directory.CreateDirectory(_box.Paths.UserDataDirectory);
        File.WriteAllText(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json"), "{}");

        var vm = new UninstallViewModel(_box.CreateService(), _box.Paths, _allUsers, forAllUsers: true);
        vm.Initialize();
        Assert.True(vm.IsAllUsers);
        Assert.True(vm.IsInstalled);
        Assert.Contains("für alle Benutzer", vm.ConfirmText);

        vm.DeleteUserData = true;
        await vm.UninstallCommand.ExecuteAsync(null);
        await vm.ConfirmDeleteCommand.ExecuteAsync(null);

        Assert.Equal(UninstallStep.Finished, vm.CurrentStep);
        Assert.Equal([new AllUsersRequest(false)], _allUsers.Calls);
        Assert.Null(InstallService.TryReadManifest(_box.AllUsersDirectory));
        Assert.False(File.Exists(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json")));
    }

    [Fact]
    public async Task Deinstallation_FuerAlle_UacAbgelehnt_BleibtStehen()
    {
        InstallShared();
        _allUsers.Code = SetupExitCodes.Cancelled;
        var vm = new UninstallViewModel(_box.CreateService(), _box.Paths, _allUsers, forAllUsers: true);
        vm.Initialize();
        await vm.UninstallCommand.ExecuteAsync(null);

        Assert.Equal(UninstallStep.Confirm, vm.CurrentStep);
        Assert.True(vm.HasError);
        Assert.NotNull(InstallService.TryReadManifest(_box.AllUsersDirectory));
    }

    // ------------------------------------------------------------ Deinstallation

    [Fact]
    public async Task Deinstallation_MitDaten_ErstNachSicherheitsabfrage()
    {
        await _box.CreateService().InstallAsync(new InstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory });
        Directory.CreateDirectory(_box.Paths.UserDataDirectory);
        File.WriteAllText(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json"), "{}");

        var vm = new UninstallViewModel(_box.CreateService(), _box.Paths);
        vm.Initialize();
        Assert.True(vm.IsInstalled);
        Assert.False(vm.DeleteUserData);

        vm.DeleteUserData = true;
        await vm.UninstallCommand.ExecuteAsync(null);
        Assert.True(vm.IsDeleteConfirmationVisible);
        Assert.Equal(UninstallStep.Confirm, vm.CurrentStep);
        Assert.True(File.Exists(Path.Combine(_box.Paths.DefaultInstallDirectory, "Isolarium.exe")));

        vm.CancelDeleteCommand.Execute(null);
        Assert.False(vm.IsDeleteConfirmationVisible);

        await vm.UninstallCommand.ExecuteAsync(null);
        await vm.ConfirmDeleteCommand.ExecuteAsync(null);
        Assert.Equal(UninstallStep.Finished, vm.CurrentStep);
        Assert.False(File.Exists(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json")));
    }

    [Fact]
    public async Task Deinstallation_OhneHaken_BehaeltDaten()
    {
        await _box.CreateService().InstallAsync(new InstallOptions { InstallDirectory = _box.Paths.DefaultInstallDirectory });
        Directory.CreateDirectory(_box.Paths.UserDataDirectory);
        File.WriteAllText(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json"), "{}");

        var vm = new UninstallViewModel(_box.CreateService(), _box.Paths);
        vm.Initialize();
        await vm.UninstallCommand.ExecuteAsync(null);

        Assert.Equal(UninstallStep.Finished, vm.CurrentStep);
        Assert.True(File.Exists(Path.Combine(_box.Paths.UserDataDirectory, "einstellungen.json")));
        Assert.False(vm.Result!.UserDataDeleted);
    }

    [Fact]
    public void Deinstallation_OhneInstallation_KeinKnopf()
    {
        var vm = new UninstallViewModel(_box.CreateService(), _box.Paths);
        vm.Initialize();
        Assert.False(vm.IsInstalled);
        Assert.False(vm.UninstallCommand.CanExecute(null));
    }

    // ------------------------------------------------------------ Sprachen

    [Fact]
    public void SetupSprachen_SindDieSprachenDerApp()
    {
        var props = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "Directory.Build.props"));
        var list = Regex.Match(props, "<SatelliteResourceLanguages>(?<l>[^<]*)</SatelliteResourceLanguages>").Groups["l"].Value
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Order(StringComparer.Ordinal);
        Assert.Equal(list, SetupLanguage.Cultures.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void JedeSetupSprache_HatEineUebersetzung()
    {
        var folder = Path.Combine(RepositoryRoot.Path, "src", "Isolarium.Setup.Core", "Resources");
        foreach (var culture in SetupLanguage.Cultures.Where(c => c != "de"))
            Assert.True(File.Exists(Path.Combine(folder, $"SetupStrings.{culture}.resx")), culture);
    }

    [Theory]
    [InlineData("de-AT", "de-AT")]
    [InlineData("fr-FR", "fr-FR")]
    [InlineData("ko-KR", "en")]
    [InlineData("zh-TW", "en")]
    public void SetupSprache_FolgtWindows_SonstEnglisch(string windows, string expected)
    {
        var culture = SetupLanguage.Resolve(null, CultureInfo.GetCultureInfo(windows), SetupLanguage.Cultures.ToList());
        Assert.Equal(expected, culture.Name);
    }
}
