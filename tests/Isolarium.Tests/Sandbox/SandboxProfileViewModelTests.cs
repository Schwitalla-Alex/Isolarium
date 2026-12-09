using System.IO;
using Isolarium.App.Features.Sandbox.Services;
using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.Sandbox;

namespace Isolarium.Tests.Sandbox;

/// <summary>Attrappe der kleinen Dialoge im Fenster „Sandbox starten“.</summary>
internal sealed class FakeProfileDialogs : ISandboxProfileDialogs
{
    public string? Folder { get; set; }
    public Func<IReadOnlyList<DriveEntry>, DriveEntry?> DriveChoice { get; set; } = _ => null;
    public IReadOnlyList<DriveEntry>? OfferedDrives { get; private set; }
    public bool ConfirmAnswer { get; set; } = true;
    public List<string> Errors { get; } = [];

    public string? PickFolder(string? initialFolder) => Folder;

    public DriveEntry? PickDrive(IReadOnlyList<DriveEntry> drives)
    {
        OfferedDrives = drives;
        return DriveChoice(drives);
    }

    public bool Confirm(string title, string message, string confirmText, bool isDangerous = false) => ConfirmAnswer;
    public void ShowError(string title, string message) => Errors.Add(message);
}

public sealed class SandboxProfileViewModelTests : IDisposable
{
    private static readonly DriveEntry DriveC = new('C', DriveKind.Fixed, "Windows", 900L << 30, true, false);
    private static readonly DriveEntry UsbE = new('E', DriveKind.Usb, "Stick", 32L << 30, true, false);
    private static readonly DriveEntry NetS = new('S', DriveKind.Network, "Team", null, true, false, @"\\fileserver\Team");

    private readonly FakeSandboxService _sandbox = new();
    private readonly FakeDriveInfoProvider _drives = new() { Drives = [DriveC, NetS] };
    private readonly FakeDeviceInfoProvider _devices = new();
    private readonly FakePolicyReader _policy = new();
    private readonly FakeMemoryInfo _memory = new();
    private readonly FakePathProbe _paths = new();
    private readonly FakeProfileDialogs _dialogs = new();
    private readonly string _profileFolder = Path.Combine(Path.GetTempPath(), "IsolariumTests-" + Guid.NewGuid().ToString("N"));
    private readonly SandboxProfileStore _profiles;
    private readonly SandboxRunRegistry _runs;

    public SandboxProfileViewModelTests()
    {
        _profiles = new SandboxProfileStore(_profileFolder);
        _runs = new SandboxRunRegistry(Path.Combine(_profileFolder, "laufend.json"));
        _paths.Directories.UnionWith([@"C:\", @"C:\Daten", @"E:\", @"\\fileserver\Team", @"\\fileserver\Team\Projekte"]);
    }

    public void Dispose()
    {
        if (Directory.Exists(_profileFolder))
            Directory.Delete(_profileFolder, recursive: true);
    }

    private SandboxProfileViewModel Create(string? profileName = null)
    {
        var probe = new SandboxEnvironmentProbe(_sandbox, _drives, _devices, _policy, _memory, _paths)
        {
            NetworkTimeout = TimeSpan.FromMilliseconds(300),
        };
        return new SandboxProfileViewModel(_sandbox, probe, _drives, _profiles, _dialogs, _runs, profileName);
    }

    /// <summary>Neues Profil (mit gültigem Namen „TEST-Profil“) bzw. vorhandenes zum Bearbeiten.</summary>
    private async Task<SandboxProfileViewModel> CreateInitializedAsync(string? profileName = null)
    {
        var vm = Create(profileName);
        await vm.InitializeAsync();
        if (profileName is null)
            vm.ProfileName = "TEST-Profil";
        return vm;
    }

    [Fact]
    public async Task Vorgaben_SichereEinstellungen_ErweitertEingeklappt_StartMoeglich()
    {
        var vm = await CreateInitializedAsync();

        Assert.Empty(vm.Shares);
        Assert.True(vm.Networking);
        Assert.Equal("4096", vm.MemoryMB);
        Assert.True(vm.Clipboard);
        Assert.False(vm.Printer || vm.Microphone || vm.Camera || vm.VGpu);
        Assert.Equal("", vm.LogonCommand);
        Assert.False(vm.IsAdvancedExpanded);
        Assert.True(vm.IsCheckCurrent);
        Assert.Equal("Alles geprüft – bereit zum Start.", vm.CheckSummary);
        Assert.True(vm.SaveAndStartCommand.CanExecute(null));
    }

    [Fact]
    public async Task OrdnerHinzufuegen_IstNurLesbar_MitDesktopName()
    {
        var vm = await CreateInitializedAsync();
        _dialogs.Folder = @"C:\Daten";

        vm.AddFolderCommand.Execute(null);
        await vm.CheckAsync();

        var item = Assert.Single(vm.Shares);
        Assert.False(item.AllowWrite);
        Assert.False(item.Share.AllowWrite);
        Assert.Equal("Daten", item.DesktopName);
        Assert.Equal(DriveKind.Fixed, item.Share.DriveKind);
        Assert.Contains("„Daten“", vm.LogonCommandHint);
    }

    [Fact]
    public async Task OrdnerAufNetzlaufwerk_BekommtUncPfad()
    {
        var vm = await CreateInitializedAsync();
        _dialogs.Folder = @"S:\Projekte";

        vm.AddFolderCommand.Execute(null);
        await vm.CheckAsync();

        var share = Assert.Single(vm.Shares).Share;
        Assert.Equal(@"\\fileserver\Team\Projekte", share.NetworkPath);
        Assert.False(share.AllowWrite);
        Assert.Empty(vm.Checks);
    }

    [Fact]
    public async Task LaufwerkHinzufuegen_NetzlaufwerkNurLesbar_AlsDesktopOrdner()
    {
        var vm = await CreateInitializedAsync();
        _dialogs.DriveChoice = drives => drives.Single(d => d.Letter == 'S');

        await vm.AddDriveCommand.ExecuteAsync(null);
        await vm.CheckAsync();

        Assert.NotNull(_dialogs.OfferedDrives);
        var item = Assert.Single(vm.Shares);
        Assert.Equal("Netzlaufwerk S (Team)", item.DesktopName);
        Assert.Equal(@"\\fileserver\Team", item.Share.HostFolder);
        Assert.False(item.AllowWrite);
        Assert.Equal("Netzlaufwerk · Team", item.KindText);
        Assert.Equal(@"S:\, Netzlaufwerk · Team, nur lesbar, in der Sandbox „Netzlaufwerk S (Team)“", item.ToString());
    }

    [Fact]
    public async Task SchreibzugriffAufNetzlaufwerk_WarnungAmEintrag_StartBleibtMoeglich()
    {
        var vm = await CreateInitializedAsync();
        _dialogs.DriveChoice = drives => drives.Single(d => d.Letter == 'S');
        await vm.AddDriveCommand.ExecuteAsync(null);

        vm.Shares[0].AllowWrite = true;
        await vm.CheckAsync();

        var item = vm.Shares[0];
        Assert.True(item.HasWarning);
        Assert.False(item.HasError);
        Assert.Contains(item.Messages, m => m.Text.Contains("mit Ihren Rechten Dateien auf dem Server ändern oder löschen"));
        Assert.Contains(vm.Checks, c => c.Text.StartsWith("1 Freigabe mit Schreibzugriff"));
        Assert.Equal(0, vm.ErrorCount);
        Assert.True(vm.SaveAndStartCommand.CanExecute(null));
    }

    [Fact]
    public async Task UsbStickFehlt_FehlerSperrtStart_Einstecken_GeraetemeldungGibtFrei()
    {
        var vm = await CreateInitializedAsync();
        vm.ApplySettings(new SandboxSettings
        {
            Shares = [new SandboxShare { Path = @"E:\", Kind = ShareKind.Drive, DriveKind = DriveKind.Usb, Label = "Stick" }],
        });
        await vm.CheckAsync();

        Assert.True(vm.Shares[0].HasError);
        Assert.Contains("nicht eingesteckt", vm.Shares[0].Messages.Single().Text);
        Assert.Equal(1, vm.ErrorCount);
        Assert.False(vm.SaveAndStartCommand.CanExecute(null));
        Assert.Contains("Start gesperrt", vm.CheckSummary);

        // Stick wird eingesteckt → Windows meldet ein neues Gerät.
        _drives.Drives = [DriveC, NetS, UsbE];
        vm.OnDevicesChanged();
        await vm.CheckAsync();

        Assert.False(vm.Shares[0].HasError);
        Assert.Equal(0, vm.ErrorCount);
        Assert.True(vm.SaveAndStartCommand.CanExecute(null));
    }

    [Fact]
    public async Task Aenderung_PrueftVonSelbstNeu()
    {
        var vm = await CreateInitializedAsync();

        vm.MemoryMB = "abc";
        await vm.CheckAsync();
        Assert.Contains("keine ganze Zahl", vm.MemoryCheck.Messages.Single().Text);
        Assert.False(vm.SaveAndStartCommand.CanExecute(null));

        vm.MemoryMB = "40000"; // mehr als vorhanden
        await vm.CheckAsync();
        Assert.Contains("insgesamt nur", vm.MemoryCheck.Messages.Single().Text);

        vm.MemoryMB = "20000"; // mehr als frei → nur Warnung
        await vm.CheckAsync();
        Assert.False(vm.MemoryCheck.Messages.Single().IsError);
        Assert.True(vm.SaveAndStartCommand.CanExecute(null));
    }

    [Fact]
    public async Task GeraetFehlt_FehlerSperrtStart_BisHaekchenWeg()
    {
        _devices.Devices = new DeviceInfo(HasMicrophone: false, true, true, true);
        var vm = await CreateInitializedAsync();

        vm.Microphone = true;
        await vm.CheckAsync();

        var message = vm.MicrophoneCheck.Messages.Single();
        Assert.True(message.IsError);
        Assert.Contains("kein Mikrofon", message.Text);
        Assert.False(vm.SaveAndStartCommand.CanExecute(null));

        vm.Microphone = false;
        await vm.CheckAsync();
        Assert.Empty(vm.MicrophoneCheck.Messages);
        Assert.True(vm.SaveAndStartCommand.CanExecute(null));
    }

    [Fact]
    public async Task GeraetAngeschlossen_FehlerVerschwindetBeiAutomatischerPruefung()
    {
        _devices.Devices = new DeviceInfo(true, HasCamera: false, true, true);
        var vm = await CreateInitializedAsync();
        vm.Camera = true;
        await vm.CheckAsync();
        Assert.False(vm.SaveAndStartCommand.CanExecute(null));

        // Kamera angeschlossen, ohne Gerätemeldung – nur die regelmäßige Prüfung läuft.
        _devices.Devices = DeviceInfo.All;
        vm.OnTimer();
        await vm.CheckAsync();

        Assert.Empty(vm.CameraCheck.Messages);
        Assert.True(vm.SaveAndStartCommand.CanExecute(null));
    }

    [Fact]
    public async Task VonItGesperrt_FehlerBeiDerEinstellung()
    {
        _policy.Policy = new SandboxPolicy { Clipboard = false };
        var vm = await CreateInitializedAsync();

        Assert.Contains("von Ihrer IT gesperrt", vm.ClipboardCheck.Messages.Single().Text);
        Assert.False(vm.SaveAndStartCommand.CanExecute(null));

        vm.Clipboard = false;
        await vm.CheckAsync();
        Assert.True(vm.SaveAndStartCommand.CanExecute(null));
    }

    [Fact]
    public async Task SandboxLaeuftSchon_StartGesperrt_ErneutPruefenGibtFrei()
    {
        _sandbox.Status = new SandboxStatus(true, "x", true);
        var vm = await CreateInitializedAsync();
        Assert.Contains(vm.Checks, c => c.Text.Contains("bereits eine Windows Sandbox läuft"));
        Assert.False(vm.SaveAndStartCommand.CanExecute(null));

        _sandbox.Status = SandboxStatus.NotRunning;
        vm.RecheckCommand.Execute(null);
        await vm.CheckAsync();
        Assert.True(vm.SaveAndStartCommand.CanExecute(null));
    }

    [Fact]
    public async Task Starten_UebergibtEinstellungen_MitUncPfad_UndSchliesst()
    {
        var vm = await CreateInitializedAsync();
        _dialogs.Folder = @"S:\Projekte";
        vm.AddFolderCommand.Execute(null);
        vm.Networking = false;
        vm.MemoryMB = "2048";
        vm.VGpu = true;
        await vm.CheckAsync();
        bool? closed = null;
        vm.CloseRequested += (_, r) => closed = r;

        await vm.SaveAndStartCommand.ExecuteAsync(null);

        var started = Assert.IsType<SandboxSettings>(_sandbox.Started);
        Assert.Equal(@"\\fileserver\Team\Projekte", Assert.Single(started.Shares).HostFolder);
        Assert.False(started.Shares[0].AllowWrite);
        Assert.False(started.Networking);
        Assert.Equal(2048, started.MemoryMB);
        Assert.True(started.VGpu);
        Assert.True(closed);
        Assert.False(vm.IsStarting);
    }

    [Fact]
    public async Task Starten_StickInzwischenGezogen_StartetNicht()
    {
        _drives.Drives = [DriveC, UsbE];
        var vm = await CreateInitializedAsync();
        vm.ApplySettings(new SandboxSettings
        {
            Shares = [new SandboxShare { Path = @"E:\", Kind = ShareKind.Drive, DriveKind = DriveKind.Usb, Label = "Stick" }],
        });
        await vm.CheckAsync();
        Assert.True(vm.SaveAndStartCommand.CanExecute(null));

        _drives.Drives = [DriveC]; // gezogen, noch ohne Gerätemeldung
        await vm.SaveAndStartCommand.ExecuteAsync(null);

        Assert.Null(_sandbox.Started);
        Assert.True(vm.Shares[0].HasError);
    }

    [Fact]
    public async Task Startfehler_BleibtImDialogSichtbar()
    {
        _sandbox.StartError = new SandboxException(WsbSandboxService.AlreadyRunningMessage) { TechnicalDetails = "0x800401F6" };
        var vm = await CreateInitializedAsync();
        bool? closed = null;
        vm.CloseRequested += (_, r) => closed = r;

        await vm.SaveAndStartCommand.ExecuteAsync(null);

        Assert.Equal(WsbSandboxService.AlreadyRunningMessage, vm.ErrorMessage);
        Assert.Equal("0x800401F6", vm.ErrorDetails);
        Assert.Null(closed);

        // Gespeichert ist das Profil trotzdem; erneutes Speichern meldet den Namen nicht als vergeben.
        Assert.Equal("TEST-Profil", vm.SavedName);
        Assert.Null(vm.NameError);
        Assert.True(vm.SaveCommand.CanExecute(null));
    }

    // ------------------------------------------------------------ Profilname, Speichern, Bearbeiten

    [Fact]
    public async Task Neu_NameIstPflicht_FehlerErstNachEingabe()
    {
        var vm = Create();
        await vm.InitializeAsync();

        Assert.False(vm.IsEditMode);
        Assert.Equal("Neue Sandbox", vm.WindowTitle);
        Assert.NotNull(vm.NameError);
        Assert.Null(vm.VisibleNameError); // nicht gleich beim Öffnen rot
        Assert.False(vm.SaveCommand.CanExecute(null));
        Assert.False(vm.SaveAndStartCommand.CanExecute(null));
        Assert.Contains("Profilnamen", vm.SaveAndStartHint);

        vm.ProfileName = "a/b";
        Assert.Contains("Zeichen", vm.VisibleNameError);
        Assert.False(vm.SaveCommand.CanExecute(null));

        vm.ProfileName = "TEST-Neu";
        Assert.Null(vm.VisibleNameError);
        Assert.True(vm.SaveCommand.CanExecute(null));
    }

    [Fact]
    public async Task NameSchonVergeben_Fehler()
    {
        _profiles.Save("TEST-A", new SandboxSettings());
        var vm = await CreateInitializedAsync();

        vm.ProfileName = "test-a";

        Assert.Contains("gibt es schon", vm.VisibleNameError);
        Assert.False(vm.SaveCommand.CanExecute(null));
    }

    [Fact]
    public async Task Speichern_TrotzPrueffehler_StartenGesperrt()
    {
        _devices.Devices = new DeviceInfo(HasMicrophone: false, true, true, true);
        var vm = await CreateInitializedAsync();
        vm.Microphone = true;
        await vm.CheckAsync();
        bool? closed = null;
        vm.CloseRequested += (_, r) => closed = r;

        Assert.Equal(1, vm.ErrorCount);
        Assert.False(vm.SaveAndStartCommand.CanExecute(null));
        Assert.Contains("Fehler", vm.SaveAndStartHint);
        Assert.True(vm.SaveCommand.CanExecute(null));

        vm.SaveCommand.Execute(null);

        Assert.True(closed);
        Assert.Equal("TEST-Profil", vm.SavedName);
        Assert.True(_profiles.Load("TEST-Profil").Microphone);
        Assert.Null(_sandbox.Started);
    }

    [Fact]
    public async Task Bearbeiten_LaedtProfil_UndUmbenennenVerschiebtDatei()
    {
        _profiles.Save("TEST-Alt", new SandboxSettings { MemoryMB = 2048, Networking = false, Printer = true });
        var vm = await CreateInitializedAsync("TEST-Alt");

        Assert.True(vm.IsEditMode);
        Assert.Contains("TEST-Alt", vm.WindowTitle);
        Assert.Equal("TEST-Alt", vm.ProfileName);
        Assert.Null(vm.NameError); // der eigene Name gilt nicht als „schon vergeben“
        Assert.Equal("2048", vm.MemoryMB);
        Assert.False(vm.Networking);
        Assert.True(vm.IsAdvancedExpanded);

        vm.ProfileName = "TEST-Neu";
        vm.SaveCommand.Execute(null);

        Assert.Equal("TEST-Neu", vm.SavedName);
        Assert.True(_profiles.Exists("TEST-Neu"));
        Assert.False(_profiles.Exists("TEST-Alt"));
        Assert.True(_profiles.Load("TEST-Neu").Printer);
    }

    [Fact]
    public async Task Bearbeiten_LaeuftGerade_UmbenennenGesperrt_SpeichernUnterGleichemNamenGeht()
    {
        _profiles.Save("TEST-Alt", new SandboxSettings());
        _runs.Remember("TEST-Alt", "x", DateTime.Now);
        _sandbox.Status = new SandboxStatus(true, "x", true);
        var vm = await CreateInitializedAsync("TEST-Alt");

        Assert.Equal("TEST-Alt", vm.RunningProfile);
        Assert.True(vm.IsRunningWithThisProfile);
        Assert.Contains("(„TEST-Alt“)", vm.SaveAndStartHint);

        vm.ProfileName = "TEST-Neu";
        Assert.Contains("Umbenennen geht nicht", vm.NameError);
        Assert.False(vm.SaveCommand.CanExecute(null));

        vm.ProfileName = "TEST-Alt";
        Assert.True(vm.SaveCommand.CanExecute(null));
    }

    [Fact]
    public async Task SpeichernUndStarten_MerktProfilUndId()
    {
        var vm = await CreateInitializedAsync();
        await vm.CheckAsync();
        bool? closed = null;
        vm.CloseRequested += (_, r) => closed = r;

        await vm.SaveAndStartCommand.ExecuteAsync(null);

        Assert.True(closed);
        Assert.True(vm.Started);
        Assert.True(_profiles.Exists("TEST-Profil"));
        Assert.NotNull(_sandbox.Started);
        var run = _runs.Get()!;
        Assert.Equal("TEST-Profil", run.Profile);
        Assert.Equal("id-1", run.Id);
    }

    [Fact]
    public async Task SpeichernUndStarten_AndereSandboxLaeuft_GesperrtMitGrund()
    {
        _sandbox.Status = new SandboxStatus(true, "fremd", true);
        var vm = await CreateInitializedAsync();

        Assert.False(vm.SaveAndStartCommand.CanExecute(null));
        Assert.Contains("außerhalb dieser App", vm.SaveAndStartHint);
        Assert.True(vm.SaveCommand.CanExecute(null));
    }

    [Fact]
    public void Startfehler_ZugriffVerweigert_Verstaendlich() =>
        Assert.Contains("nicht zugreifen", WsbSandboxService.StartErrorMessage("Zugriff verweigert (0x80070005 (E_ACCESSDENIED))"));
}