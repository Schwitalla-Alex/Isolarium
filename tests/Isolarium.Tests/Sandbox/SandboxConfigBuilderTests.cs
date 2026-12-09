using System.Xml.Linq;
using Isolarium.Sandbox;

namespace Isolarium.Tests.Sandbox;

public class SandboxConfigBuilderTests
{
    private static XElement Build(SandboxSettings s) => XElement.Parse(SandboxConfigBuilder.BuildXml(s));

    private static SandboxShare Folder(string path, bool write = false) => new() { Path = path, AllowWrite = write };

    [Fact]
    public void Vorgaben_NurLesen_MitInternet_4096MB_SichereGeraeteVorgaben()
    {
        var x = Build(new SandboxSettings { Shares = [Folder(@"D:\Projekte\Test")] });

        var folder = x.Element("MappedFolders")!.Element("MappedFolder")!;
        Assert.Equal(@"D:\Projekte\Test", folder.Element("HostFolder")!.Value);
        Assert.Equal(@"C:\Users\WDAGUtilityAccount\Desktop\Test", folder.Element("SandboxFolder")!.Value);
        Assert.Equal("true", folder.Element("ReadOnly")!.Value);
        Assert.Equal("Enable", x.Element("Networking")!.Value);
        Assert.Equal("4096", x.Element("MemoryInMB")!.Value);
        Assert.Equal("Enable", x.Element("ClipboardRedirection")!.Value);
        Assert.Equal("Disable", x.Element("PrinterRedirection")!.Value);
        Assert.Equal("Disable", x.Element("AudioInput")!.Value);
        Assert.Equal("Disable", x.Element("VideoInput")!.Value);
        Assert.Equal("Disable", x.Element("VGpu")!.Value);
        Assert.Equal(@"explorer.exe ""C:\Users\WDAGUtilityAccount\Desktop\Test""",
            x.Element("LogonCommand")!.Element("Command")!.Value);
    }

    [Fact]
    public void NeueFreigabe_IstImmerNurLesbar()
    {
        var share = new SandboxShare { Path = @"E:\", Kind = ShareKind.Drive, DriveKind = DriveKind.Usb };
        Assert.False(share.AllowWrite);
        Assert.Equal("true", Build(new SandboxSettings { Shares = [share] }).Descendants("ReadOnly").Single().Value);
    }

    [Fact]
    public void Erweitert_UndSchreibzugriff_WerdenUebernommen()
    {
        var x = Build(new SandboxSettings
        {
            Shares = [Folder(@"D:\Daten\", write: true)],
            Networking = false,
            MemoryMB = 8192,
            Clipboard = false,
            Printer = true,
            Microphone = true,
            Camera = true,
            VGpu = true,
            LogonCommand = @"C:\Users\WDAGUtilityAccount\Desktop\Daten\setup.exe /quiet",
        });

        Assert.Equal("false", x.Descendants("ReadOnly").Single().Value);
        Assert.Equal("Disable", x.Element("Networking")!.Value);
        Assert.Equal("8192", x.Element("MemoryInMB")!.Value);
        Assert.Equal("Disable", x.Element("ClipboardRedirection")!.Value);
        Assert.Equal("Enable", x.Element("PrinterRedirection")!.Value);
        Assert.Equal("Enable", x.Element("AudioInput")!.Value);
        Assert.Equal("Enable", x.Element("VideoInput")!.Value);
        Assert.Equal("Enable", x.Element("VGpu")!.Value);
        Assert.Equal(@"C:\Users\WDAGUtilityAccount\Desktop\Daten", x.Descendants("SandboxFolder").Single().Value);
        Assert.Equal(@"C:\Users\WDAGUtilityAccount\Desktop\Daten\setup.exe /quiet", x.Descendants("Command").Single().Value);
    }

    [Fact]
    public void OhneFreigaben_KeineMappedFolders_UndKeinStartbefehl()
    {
        var x = Build(new SandboxSettings());
        Assert.Null(x.Element("MappedFolders"));
        Assert.Null(x.Element("LogonCommand"));
    }

    [Fact]
    public void GanzeLaufwerke_AlsOrdnerAufDemDesktop_NieAlsLaufwerkswurzel()
    {
        var x = Build(new SandboxSettings
        {
            Shares =
            [
                new SandboxShare { Path = @"D:\", Kind = ShareKind.Drive, DriveKind = DriveKind.Fixed, Label = "Daten" },
                new SandboxShare { Path = @"E:\", Kind = ShareKind.Drive, DriveKind = DriveKind.Usb, Label = "Stick" },
            ],
        });

        var folders = x.Descendants("MappedFolder").ToList();
        Assert.Equal(@"D:\", folders[0].Element("HostFolder")!.Value);
        Assert.Equal(@"C:\Users\WDAGUtilityAccount\Desktop\Laufwerk D (Daten)", folders[0].Element("SandboxFolder")!.Value);
        Assert.Equal(@"C:\Users\WDAGUtilityAccount\Desktop\USB E (Stick)", folders[1].Element("SandboxFolder")!.Value);
        Assert.All(folders, f => Assert.StartsWith(SandboxConfigBuilder.SandboxDesktop + @"\", f.Element("SandboxFolder")!.Value));
    }

    [Fact]
    public void Netzlaufwerk_WirdAlsUncPfadFreigegeben()
    {
        var share = new SandboxShare
        {
            Path = @"S:\",
            Kind = ShareKind.Drive,
            DriveKind = DriveKind.Network,
            Label = "Team",
            NetworkPath = @"\\fileserver\Team",
        };
        var x = Build(new SandboxSettings { Shares = [share] });

        Assert.Equal(@"\\fileserver\Team", x.Descendants("HostFolder").Single().Value);
        Assert.Equal(@"C:\Users\WDAGUtilityAccount\Desktop\Netzlaufwerk S (Team)", x.Descendants("SandboxFolder").Single().Value);
    }

    [Theory]
    [InlineData(@"S:\", @"\\srv\Team", @"\\srv\Team")]
    [InlineData(@"S:\Projekte\A", @"\\srv\Team\", @"\\srv\Team\Projekte\A")]
    [InlineData(@"s:", @"\\srv\Team", @"\\srv\Team")]
    public void Laufwerksbuchstabe_ZuUncPfad(string path, string unc, string expected) =>
        Assert.Equal(expected, SandboxShare.ToNetworkPath(path, unc));

    [Fact]
    public void DoppelteNamen_BekommenNummer()
    {
        var names = SandboxConfigBuilder.GetDesktopNames([Folder(@"D:\A\Test"), Folder(@"E:\B\test"), Folder(@"F:\Test")]);
        Assert.Equal(["Test", "test (2)", "Test (3)"], names);
    }

    [Fact]
    public void Sonderzeichen_WerdenKorrektMaskiert()
    {
        var xml = SandboxConfigBuilder.BuildXml(new SandboxSettings { Shares = [Folder(@"D:\A & B <Test> „Ä“")] });

        Assert.Contains("&amp;", xml);
        Assert.Equal(@"D:\A & B <Test> „Ä“", XElement.Parse(xml).Descendants("HostFolder").Single().Value);
    }

    [Theory]
    [InlineData(@"D:\", "Laufwerk D")]
    [InlineData(@"e:", "Laufwerk E")]
    [InlineData(@"\\server\freigabe\Ordner", "Ordner")]
    [InlineData(@"C:\Users\Ich\Downloads\", "Downloads")]
    public void Ordnername_AufDemDesktop(string hostFolder, string expected) =>
        Assert.Equal(expected, SandboxConfigBuilder.GetFolderName(hostFolder));

    [Theory]
    [InlineData(DriveKind.Fixed, "Daten", "Laufwerk D (Daten)")]
    [InlineData(DriveKind.Usb, "Stick", "USB D (Stick)")]
    [InlineData(DriveKind.Network, "Team", "Netzlaufwerk D (Team)")]
    [InlineData(DriveKind.Optical, "", "CD-DVD D")]
    [InlineData(DriveKind.Fixed, "A/B:C", "Laufwerk D (A_B_C)")]
    public void Laufwerksname_AufDemDesktop(DriveKind kind, string label, string expected) =>
        Assert.Equal(expected, SandboxConfigBuilder.GetDesktopName(
            new SandboxShare { Path = @"D:\", Kind = ShareKind.Drive, DriveKind = kind, Label = label }));
}
