using System.IO;
using System.Xml.Linq;
using Isolarium.Sandbox;

namespace Isolarium.Tests.Sandbox;

/// <summary>Profile in einem eigenen Testordner unter %TEMP% (wird danach gelöscht).</summary>
public sealed class SandboxProfileStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "IsolariumTests-" + Guid.NewGuid().ToString("N"));
    private readonly SandboxProfileStore _store;

    public SandboxProfileStoreTests() => _store = new SandboxProfileStore(_folder);

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    private static readonly SandboxSettings Full = new()
    {
        Shares =
        [
            new SandboxShare { Path = @"D:\Projekte--Alt", DriveKind = DriveKind.Fixed },
            new SandboxShare
            {
                Path = @"S:\", Kind = ShareKind.Drive, DriveKind = DriveKind.Network, Label = "Team",
                NetworkPath = @"\\fileserver\Team", AllowWrite = true,
            },
        ],
        Networking = false,
        MemoryMB = 6144,
        Clipboard = false,
        Printer = true,
        Microphone = true,
        Camera = true,
        VGpu = true,
        LogonCommand = @"cmd.exe /c echo ""--test--""",
    };

    [Fact]
    public void SpeichernUndLaden_AllesBleibtErhalten()
    {
        _store.Save("Arbeit", Full);

        Assert.Equal(["Arbeit"], _store.List());
        Assert.Equal(Full, _store.Load("Arbeit"));
    }

    [Fact]
    public void ProfilIstGueltigeWsbDatei_MitUncPfad()
    {
        _store.Save("Arbeit", Full);
        var xml = XElement.Parse(File.ReadAllText(_store.PathOf("Arbeit")));

        Assert.Equal("Configuration", xml.Name.LocalName);
        Assert.Equal(@"\\fileserver\Team", xml.Descendants("HostFolder").Last().Value);
        Assert.Equal("6144", xml.Element("MemoryInMB")!.Value);
    }

    [Fact]
    public void FremdeWsbDatei_OhneMetadaten_WirdGelesen()
    {
        const string wsb = """
            <Configuration>
              <MappedFolders>
                <MappedFolder><HostFolder>D:\Tools</HostFolder><ReadOnly>false</ReadOnly></MappedFolder>
                <MappedFolder><HostFolder>E:\</HostFolder></MappedFolder>
              </MappedFolders>
              <Networking>Disable</Networking>
              <VGpu>Enable</VGpu>
              <LogonCommand><Command>C:\Users\WDAGUtilityAccount\Desktop\Tools\a.cmd</Command></LogonCommand>
            </Configuration>
            """;

        var s = SandboxProfileStore.FromWsb(wsb);

        Assert.Equal(2, s.Shares.Count);
        Assert.True(s.Shares[0].AllowWrite);
        Assert.False(s.Shares[1].AllowWrite); // ohne ReadOnly-Angabe sicherheitshalber nur lesbar
        Assert.Equal(ShareKind.Drive, s.Shares[1].Kind);
        Assert.False(s.Networking);
        Assert.True(s.VGpu);
        Assert.True(s.Clipboard);
        Assert.False(s.Microphone);
        Assert.Equal(SandboxSettings.DefaultMemoryMB, s.MemoryMB);
        Assert.Equal(@"C:\Users\WDAGUtilityAccount\Desktop\Tools\a.cmd", s.LogonCommand);
    }

    [Fact]
    public void Standard_Startbefehl_WirdNichtAlsEigenerGelesen()
    {
        var settings = new SandboxSettings { Shares = [new SandboxShare { Path = @"D:\Tools" }] };
        var xml = SandboxConfigBuilder.BuildElement(settings).ToString(); // ohne Metadaten
        Assert.Null(SandboxProfileStore.FromWsb(xml).LogonCommand);
    }

    [Fact]
    public void ProfilMitSchreibzugriff_ErzeugtWarnung()
    {
        _store.Save("Mit Schreibzugriff", Full);
        var loaded = _store.Load("Mit Schreibzugriff");

        var env = new SandboxEnvironment
        {
            Drives = [new DriveEntry('D', DriveKind.Fixed, "Daten", null, true, false), new DriveEntry('S', DriveKind.Network, "Team", null, true, false, @"\\fileserver\Team")],
        };
        var checks = SandboxChecker.Check(loaded, env);

        Assert.Contains(checks, c => c.Severity == CheckSeverity.Warning && c.Text.StartsWith("1 Freigabe mit Schreibzugriff"));
    }

    [Fact]
    public void ZuletztBenutzt_UndLoeschen()
    {
        Assert.Null(_store.LastUsed);
        _store.Save("A", new SandboxSettings());
        _store.Save("B", new SandboxSettings());
        _store.LastUsed = "B";
        Assert.Equal("B", _store.LastUsed);
        Assert.Equal(["A", "B"], _store.List());

        _store.Delete("B");
        Assert.Null(_store.LastUsed);
        Assert.Equal(["A"], _store.List());
    }

    [Theory]
    [InlineData("", "Namen")]
    [InlineData("a/b", "Zeichen")]
    [InlineData("a?", "Zeichen")]
    [InlineData("Ende.", "Zeichen")]
    public void UngueltigeNamen(string name, string expected) =>
        Assert.Contains(expected, SandboxProfileStore.ValidateName(name));

    [Fact]
    public void BeschaedigtesProfil_VerstaendlicherFehler()
    {
        var ex = Assert.Throws<SandboxException>(() => SandboxProfileStore.FromWsb("<Configuration>"));
        Assert.Contains("beschädigt", ex.Message);
    }

    [Fact]
    public void Speichern_SchreibtKennungDerApp()
    {
        Assert.Contains("<!-- Isolarium-Profil: ", SandboxProfileStore.ToWsb(Full));
    }

    [Fact]
    public void KommentarMitFremderKennung_WirdIgnoriert_ElementeZaehlen()
    {
        // Nur die eigene Kennung zählt; sonst gelten die .wsb-Elemente (hier: Arbeitsspeicher 6144).
        var fremd = SandboxProfileStore.ToWsb(Full).Replace("Isolarium-Profil:", "Anderes-Programm:");

        var settings = SandboxProfileStore.FromWsb(fremd);

        Assert.Equal(6144, settings.MemoryMB);
        Assert.Null(settings.Shares[1].Label);
    }
}
