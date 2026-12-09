using Isolarium.Sandbox;

namespace Isolarium.Tests.Sandbox;

public class SandboxCheckerTests
{
    private const long GB = 1024L * 1024 * 1024;

    private static readonly DriveEntry DriveC = new('C', DriveKind.Fixed, "Windows", 900 * GB, true, false);
    private static readonly DriveEntry DriveD = new('D', DriveKind.Fixed, "Daten", 500 * GB, true, false);
    private static readonly DriveEntry UsbE = new('E', DriveKind.Usb, "Stick", 32 * GB, true, false);
    private static readonly DriveEntry NetS = new('S', DriveKind.Network, "Team", null, true, false, @"\\fileserver\Team");

    private static SandboxEnvironment Env(params DriveEntry[] drives) => new()
    {
        Drives = drives.Length == 0 ? [DriveC, DriveD, UsbE, NetS] : drives,
        TotalMemoryBytes = 32 * GB,
        FreeMemoryBytes = 16 * GB,
    };

    private static SandboxShare Folder(string path, bool write = false, DriveKind kind = DriveKind.Fixed) =>
        new() { Path = path, AllowWrite = write, DriveKind = kind };

    private static SandboxShare Drive(char letter, DriveKind kind, string label, bool write = false, string? unc = null) =>
        new() { Path = $@"{letter}:\", Kind = ShareKind.Drive, DriveKind = kind, Label = label, AllowWrite = write, NetworkPath = unc };

    private static IReadOnlyList<SandboxCheck> Check(SandboxSettings s, SandboxEnvironment? env = null) =>
        SandboxChecker.Check(s, env ?? Env());

    private static SandboxCheck Single(IReadOnlyList<SandboxCheck> checks, CheckSeverity severity) =>
        Assert.Single(checks, c => c.Severity == severity);

    [Fact]
    public void AllesInOrdnung_KeineMeldung()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"D:\Projekte"), Drive('E', DriveKind.Usb, "Stick")] });
        Assert.Empty(checks);
    }

    [Fact]
    public void Meldungen_FolgenDemMuster()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"D:\Weg")] },
            Env() with { Paths = new Dictionary<string, PathState> { [@"D:\Weg"] = PathState.Missing } });

        var error = Single(checks, CheckSeverity.Error);
        Assert.Matches("^.+ geht nicht, weil .+\\. So beheben: .+\\.$", error.Text);
        Assert.Equal(0, error.ShareIndex);
        Assert.Equal(CheckArea.Shares, error.Area);
    }

    // ------------------------------------------------------------ Freigaben

    [Fact]
    public void PfadGibtEsNichtMehr_Fehler()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"D:\Weg")] },
            Env() with { Paths = new Dictionary<string, PathState> { [@"D:\Weg"] = PathState.Missing } });
        Assert.Contains(@"es „D:\Weg“ nicht mehr gibt", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void UsbNichtEingesteckt_Fehler()
    {
        var checks = Check(new SandboxSettings { Shares = [Drive('F', DriveKind.Usb, "Stick")] });
        var error = Single(checks, CheckSeverity.Error);
        Assert.StartsWith("USB-Laufwerk F: (Stick) geht nicht, weil der USB-Datenträger nicht eingesteckt ist.", error.Text);
    }

    [Fact]
    public void OrdnerAufUsbNichtEingesteckt_Fehler()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"F:\Fotos", kind: DriveKind.Usb)] });
        Assert.Contains("nicht eingesteckt", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void NetzlaufwerkNichtVerbunden_Fehler()
    {
        var z = new DriveEntry('Z', DriveKind.Network, "NAS", null, IsReady: false, false, @"\\nas\NAS");
        var checks = Check(new SandboxSettings { Shares = [Drive('Z', DriveKind.Network, "NAS")] }, Env(DriveC, z));
        Assert.Contains("das Netzlaufwerk Z: nicht verbunden ist", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void NetzlaufwerkGibtEsNicht_Fehler()
    {
        var checks = Check(new SandboxSettings { Shares = [Drive('Y', DriveKind.Network, "Benutzer")] });
        Assert.Contains("das Netzlaufwerk Y: nicht verbunden ist", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void NetzlaufwerkNichtErreichbar_FehlerMitServerUndZeitlimit()
    {
        var checks = Check(new SandboxSettings { Shares = [Drive('S', DriveKind.Network, "Team", unc: @"\\fileserver\Team")] },
            Env() with { Paths = new Dictionary<string, PathState> { [@"S:\"] = PathState.Unreachable } });
        Assert.Contains("der Server „fileserver“ nicht innerhalb von 3 Sekunden antwortet", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void UncPfadNichtErreichbar_Fehler()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"\\nas\daten", kind: DriveKind.Unknown)] },
            Env() with { Paths = new Dictionary<string, PathState> { [@"\\nas\daten"] = PathState.Unreachable } });
        Assert.Contains("„nas“", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void LeeresCdLaufwerk_Fehler()
    {
        var cd = new DriveEntry('R', DriveKind.Optical, null, null, IsReady: false, IsReadOnly: true);
        var checks = Check(new SandboxSettings { Shares = [Drive('R', DriveKind.Optical, "")] }, Env(DriveC, cd));
        Assert.Contains("kein Datenträger eingelegt", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void RelativerPfad_Fehler()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder("Daten")] });
        Assert.Contains("nicht vollständig", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void DoppelterPfad_Fehler()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"D:\Projekte"), Folder(@"d:\projekte\")] });
        var error = Single(checks, CheckSeverity.Error);
        Assert.Equal(1, error.ShareIndex);
        Assert.Contains("schon in der Liste", error.Text);
    }

    [Fact]
    public void VirtuellesLaufwerk_Warnung()
    {
        var g = new DriveEntry('G', DriveKind.Virtual, "Google Drive", 100 * GB, true, false);
        var checks = Check(new SandboxSettings { Shares = [Drive('G', DriveKind.Virtual, "Google Drive")] }, Env(DriveC, g));
        Assert.Contains("virtuelles Laufwerk", Single(checks, CheckSeverity.Warning).Text);
    }

    // ------------------------------------------------------------ Schreibzugriff

    [Fact]
    public void SchreibzugriffAufCd_Fehler()
    {
        var cd = new DriveEntry('R', DriveKind.Optical, "Setup", 700_000_000, true, IsReadOnly: true);
        var checks = Check(new SandboxSettings { Shares = [Drive('R', DriveKind.Optical, "Setup", write: true)] }, Env(DriveC, cd));
        Assert.Contains("nur gelesen werden kann", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void SchreibzugriffAufSchreibgeschuetztenStick_Fehler()
    {
        var stick = UsbE with { IsReadOnly = true };
        var checks = Check(new SandboxSettings { Shares = [Drive('E', DriveKind.Usb, "Stick", write: true)] }, Env(DriveC, stick));
        Assert.Contains("Schreibschutz", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void SchreibzugriffAufNetzlaufwerk_WarnungServer_KeinFehler()
    {
        var checks = Check(new SandboxSettings { Shares = [Drive('S', DriveKind.Network, "Team", write: true, unc: @"\\fileserver\Team")] });

        Assert.DoesNotContain(checks, c => c.IsError);
        var warning = Assert.Single(checks, c => c.ShareIndex == 0);
        Assert.Equal(CheckSeverity.Warning, warning.Severity);
        Assert.Contains("mit Ihren Rechten Dateien auf dem Server ändern oder löschen", warning.Text);
    }

    [Fact]
    public void SchreibzugriffAufUncOrdner_WarnungServer()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"\\fileserver\Team\Projekt", write: true, kind: DriveKind.Unknown)] });
        Assert.Contains("auf dem Server ändern oder löschen", Assert.Single(checks, c => c.ShareIndex == 0).Text);
    }

    [Fact]
    public void SchreibzugriffAufUsb_Warnung()
    {
        var checks = Check(new SandboxSettings { Shares = [Drive('E', DriveKind.Usb, "Stick", write: true)] });
        var warning = Assert.Single(checks, c => c.ShareIndex == 0);
        Assert.Equal(CheckSeverity.Warning, warning.Severity);
        Assert.Contains("Dateien auf dem USB-Datenträger ändern oder löschen", warning.Text);
    }

    [Fact]
    public void SchreibzugriffAufFestplatte_NurSammelwarnung()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"D:\Projekte", write: true)] });
        var warning = Single(checks, CheckSeverity.Warning);
        Assert.Equal(-1, warning.ShareIndex);
        Assert.StartsWith("1 Freigabe mit Schreibzugriff", warning.Text);
    }

    [Fact]
    public void MehrereFreigabenMitSchreibzugriff_Sammelwarnung()
    {
        var checks = Check(new SandboxSettings
        {
            Shares = [Folder(@"D:\A", write: true), Folder(@"D:\B"), Folder(@"C:\C", write: true)],
        });
        Assert.StartsWith("2 Freigaben mit Schreibzugriff", Single(checks, CheckSeverity.Warning).Text);
    }

    // ------------------------------------------------------------ Gruppenrichtlinien

    [Fact]
    public void Gruppenrichtlinie_FreigabenGesperrt()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"D:\A")] },
            Env() with { Policy = new SandboxPolicy { MappedFolders = false } });
        Assert.Contains("von Ihrer IT gesperrt", Single(checks, CheckSeverity.Error).Text);
    }

    [Fact]
    public void Gruppenrichtlinie_SchreibenGesperrt()
    {
        var checks = Check(new SandboxSettings { Shares = [Folder(@"D:\A", write: true)] },
            Env() with { Policy = new SandboxPolicy { WriteToMappedFolders = false } });
        var error = Single(checks, CheckSeverity.Error);
        Assert.StartsWith("Schreibzugriff auf die Freigabe „D:\\A“ geht nicht, weil das Schreiben in Freigaben von Ihrer IT gesperrt ist", error.Text);
    }

    [Theory]
    [InlineData(nameof(SandboxPolicy.Networking), "Internetzugang")]
    [InlineData(nameof(SandboxPolicy.Clipboard), "Zwischenablage")]
    [InlineData(nameof(SandboxPolicy.Printer), "Drucker")]
    [InlineData(nameof(SandboxPolicy.AudioInput), "Mikrofon")]
    [InlineData(nameof(SandboxPolicy.VideoInput), "Kamera")]
    [InlineData(nameof(SandboxPolicy.VGpu), "Grafikkarte (vGPU)")]
    public void Gruppenrichtlinie_EinstellungGesperrt(string policy, string what)
    {
        var p = policy switch
        {
            nameof(SandboxPolicy.Networking) => new SandboxPolicy { Networking = false },
            nameof(SandboxPolicy.Clipboard) => new SandboxPolicy { Clipboard = false },
            nameof(SandboxPolicy.Printer) => new SandboxPolicy { Printer = false },
            nameof(SandboxPolicy.AudioInput) => new SandboxPolicy { AudioInput = false },
            nameof(SandboxPolicy.VideoInput) => new SandboxPolicy { VideoInput = false },
            _ => new SandboxPolicy { VGpu = false },
        };
        var all = new SandboxSettings { Networking = true, Clipboard = true, Printer = true, Microphone = true, Camera = true, VGpu = true };

        var error = Single(Check(all, Env() with { Policy = p }), CheckSeverity.Error);
        Assert.StartsWith($"{what} geht nicht, weil", error.Text);
        Assert.Contains("von Ihrer IT gesperrt", error.Text);

        // Ausgeschaltet: keine Meldung.
        var off = new SandboxSettings { Networking = false, Clipboard = false };
        Assert.DoesNotContain(Check(off, Env() with { Policy = p }), c => c.IsError);
    }

    [Fact]
    public void Richtlinienwerte_NullHeisstGesperrt_FehlendHeisstErlaubt()
    {
        var values = new Dictionary<string, object> { ["AllowNetworking"] = 0, ["AllowClipboardRedirection"] = 1, ["AllowVGPU"] = 0 };
        var policy = RegistrySandboxPolicyReader.FromValues(n => values.GetValueOrDefault(n));

        Assert.False(policy.Networking);
        Assert.True(policy.Clipboard);
        Assert.False(policy.VGpu);
        Assert.True(policy.MappedFolders);
        Assert.True(policy.WriteToMappedFolders);
    }

    // ------------------------------------------------------------ Netzwerk, Speicher, Geräte

    [Fact]
    public void NetzlaufwerkOhneInternet_IstKeinFehler()
    {
        // Getestet: Die Freigabe bindet der Rechner ein, die Sandbox braucht dafür kein Netzwerk.
        var checks = Check(new SandboxSettings
        {
            Networking = false,
            Shares = [Drive('S', DriveKind.Network, "Team", unc: @"\\fileserver\Team")],
        });
        Assert.Empty(checks);
    }

    [Theory]
    [InlineData(512, CheckSeverity.Error, "mindestens 1024 MB")]
    [InlineData(40000, CheckSeverity.Error, "insgesamt nur")]
    [InlineData(20000, CheckSeverity.Warning, "gerade nur")]
    public void Arbeitsspeicher(int mb, CheckSeverity severity, string expected)
    {
        var check = Assert.Single(Check(new SandboxSettings { MemoryMB = mb }));
        Assert.Equal(severity, check.Severity);
        Assert.Equal(CheckArea.Memory, check.Area);
        Assert.Contains(expected, check.Text);
    }

    [Fact]
    public void GeraeteFehlen_Fehler()
    {
        var env = Env() with { Devices = new DeviceInfo(HasMicrophone: false, HasCamera: false, HasPrinter: false, VGpuSupported: false) };
        var checks = Check(new SandboxSettings { Microphone = true, Camera = true, Printer = true, VGpu = true }, env);

        Assert.Equal(4, checks.Count);
        Assert.All(checks, c => Assert.Equal(CheckSeverity.Error, c.Severity));
        Assert.All(checks, c => Assert.Matches(@"^.+ geht nicht, weil .+\. So beheben: .+\.$", c.Text));
        Assert.Contains(checks, c => c.Area == CheckArea.Microphone && c.Text.Contains("kein Mikrofon")
            && c.Text.Contains("Mikrofon anschließen") && c.Text.Contains("Häkchen „Mikrofon“ entfernen"));
        Assert.Contains(checks, c => c.Area == CheckArea.Camera && c.Text.Contains("keine Kamera")
            && c.Text.Contains("Häkchen „Kamera“ entfernen"));
        Assert.Contains(checks, c => c.Area == CheckArea.Printer && c.Text.Contains("kein Drucker")
            && c.Text.Contains("Häkchen „Drucker“ entfernen"));
        Assert.Contains(checks, c => c.Area == CheckArea.VGpu && c.Text.Contains("Software-Grafik"));
    }

    [Fact]
    public void GeraeteFehlen_AberAus_KeineMeldung()
    {
        var env = Env() with { Devices = new DeviceInfo(false, false, false, false) };
        Assert.Empty(Check(new SandboxSettings(), env));
    }

    [Fact]
    public void VGpuUnbekannt_KeineMeldung()
    {
        var env = Env() with { Devices = new DeviceInfo(true, true, true, VGpuSupported: null) };
        Assert.Empty(Check(new SandboxSettings { VGpu = true }, env));
    }

    // ------------------------------------------------------------ Sandbox

    [Fact]
    public void SandboxLaeuftBereits_Fehler()
    {
        var error = Single(Check(new SandboxSettings(), Env() with { SandboxRunning = true }), CheckSeverity.Error);
        Assert.Contains("bereits eine Windows Sandbox läuft", error.Text);
        Assert.Equal(CheckArea.General, error.Area);
    }

    [Fact]
    public void SandboxNichtInstalliert_Fehler()
    {
        var error = Single(Check(new SandboxSettings(), Env() with { Availability = SandboxAvailability.NotInstalled }), CheckSeverity.Error);
        Assert.Contains("nicht installiert", error.Text);
    }

    // ------------------------------------------------------------ Startbefehl

    private static SandboxSettings WithCommand(string command, params SandboxShare[] shares) =>
        new() { Shares = shares, LogonCommand = command };

    [Fact]
    public void Startbefehl_DateiInFreigabe_Ok()
    {
        var s = WithCommand(@"C:\Users\WDAGUtilityAccount\Desktop\Tools\setup.exe /quiet", Folder(@"D:\Tools"));
        var env = Env() with { ExistingFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { @"D:\Tools\setup.exe" } };
        Assert.Empty(Check(s, env));
    }

    [Fact]
    public void Startbefehl_DateiFehltInFreigabe_Fehler()
    {
        var s = WithCommand(@"""C:\Users\WDAGUtilityAccount\Desktop\Tools\setup.exe""", Folder(@"D:\Tools"));
        var error = Single(Check(s), CheckSeverity.Error);
        Assert.Equal(CheckArea.LogonCommand, error.Area);
        Assert.Contains(@"es die Datei „D:\Tools\setup.exe“ in der Freigabe nicht gibt", error.Text);
    }

    [Fact]
    public void Startbefehl_DesktopOrdnerOhneFreigabe_Fehler()
    {
        var s = WithCommand(@"C:\Users\WDAGUtilityAccount\Desktop\Fremd\a.cmd", Folder(@"D:\Tools"));
        Assert.Contains("in keiner Freigabe liegt", Single(Check(s), CheckSeverity.Error).Text);
    }

    [Fact]
    public void Startbefehl_PfadDiesesRechners_SchlaegtSandboxpfadVor()
    {
        var s = WithCommand(@"D:\Tools\setup.exe", Folder(@"D:\Tools"));
        var error = Single(Check(s), CheckSeverity.Error);
        Assert.Contains(@"„C:\Users\WDAGUtilityAccount\Desktop\Tools\setup.exe“ verwenden", error.Text);
    }

    [Fact]
    public void Startbefehl_DateiInKeinerFreigabe_Fehler()
    {
        var s = WithCommand(@"powershell.exe -File E:\Skripte\a.ps1", Folder(@"D:\Tools"));
        var error = Single(Check(s), CheckSeverity.Error);
        Assert.Contains(@"„E:\Skripte\a.ps1“ in keiner Freigabe liegt", error.Text);
    }

    [Fact]
    public void Startbefehl_ProgrammeDerSandbox_Ok()
    {
        Assert.Empty(Check(WithCommand(@"cmd.exe /c C:\Windows\System32\notepad.exe")));
        Assert.Empty(Check(WithCommand("explorer.exe")));
    }

    [Fact]
    public void Startbefehl_ZuLaufwerksfreigabe_MitDesktopName()
    {
        var s = WithCommand(@"""C:\Users\WDAGUtilityAccount\Desktop\USB E (Stick)\start.cmd""", Drive('E', DriveKind.Usb, "Stick"));
        var reference = Assert.Single(SandboxChecker.GetLogonFileReferences(s));
        Assert.Equal(0, reference.ShareIndex);
        Assert.Equal(@"E:\start.cmd", reference.HostPath);
    }
}
