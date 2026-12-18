using Isolarium.Core;
using Isolarium.Tests.Localization;
using Isolarium.Tests.ViewModels;

namespace Isolarium.Tests.Core;

/// <summary>Startparameter --screenshot: Platzhalter statt Rechner- und Benutzername.</summary>
public sealed class DisplayIdentityTests
{
    [Theory]
    [InlineData(new string[0], false)]
    [InlineData(new[] { "--screenshot" }, true)]
    [InlineData(new[] { "--SCREENSHOT" }, true)]
    [InlineData(new[] { "--systemabbild-helfer", "x" }, false)]
    public void FromArgs_ErkenntSchalter(string[] args, bool expected) =>
        Assert.Equal(expected, DisplayIdentity.FromArgs(args).UsePlaceholders);

    [Fact]
    public void Normalfall_EchteNamen()
    {
        Assert.Equal("MEINPC", DisplayIdentity.Real.ComputerName("MEINPC"));
        Assert.Equal(@"DOMAENE\ich", DisplayIdentity.Real.UserName(@"DOMAENE\ich"));
    }

    [Fact]
    public void ScreenshotModus_Platzhalter()
    {
        var identity = new DisplayIdentity(true);

        Assert.Equal("PC01", identity.ComputerName("MEINPC"));
        Assert.Equal("Benutzer", identity.UserName(@"DOMAENE\ich"));
    }

    [Fact]
    public async Task Uebersicht_ZeigtImScreenshotModusPlatzhalterAlsRechnername()
    {
        using var normal = new OverviewTestContext();
        using var screenshot = new OverviewTestContext(new DisplayIdentity(true));

        await normal.RefreshAsync();
        await screenshot.RefreshAsync();

        Assert.Equal("TESTHOST", normal.Vm.HostDisplayName);
        Assert.Equal("PC01", screenshot.Vm.HostDisplayName);
    }

    /// <summary>Screenshot-Modus: Standardordner von Hyper-V neutral, auch verschachtelt; Eingabefelder bekommen den echten.</summary>
    [Fact]
    public void ScreenshotModus_StandardordnerNeutral_UndZurueck()
    {
        using var scope = new CultureScope("de-DE");
        var identity = new DisplayIdentity(true);
        identity.UseHostFolders(@"C:\Hyper-V", @"C:\Hyper-V\Festplatten");

        Assert.Equal(@"C:\Hyper-V\Virtual Hard Disks\TEST-Windows11.vhdx", identity.Mask(@"C:\Hyper-V\Festplatten\TEST-Windows11.vhdx"));
        Assert.Equal(@"Ordner „C:\Hyper-V\Virtual Machines“.", identity.Mask(@"Ordner „C:\Hyper-V“."));
        Assert.Equal(@"C:\Hyper-V-Alt", identity.Mask(@"C:\Hyper-V-Alt"));
        Assert.Equal(@"C:\Hyper-V\Festplatten\x", identity.UnmaskPath(@"C:\Hyper-V\Virtual Hard Disks\x"));
        // Arabische Oberfläche: Loc.Format setzt Richtungsmarken um den Pfad
        Assert.Equal("«\u200F\u200EC:\\Hyper-V\\Virtual Hard Disks\u200E\u200F»",
            identity.Mask("«\u200F\u200EC:\\Hyper-V\\Festplatten\u200E\u200F»"));
        Assert.Equal(@"C:\Hyper-V", identity.UnmaskPath(@"C:\Hyper-V\Virtual Machines"));
    }

    [Fact]
    public void Normalfall_StandardordnerUnveraendert()
    {
        var identity = new DisplayIdentity(false);
        identity.UseHostFolders(@"C:\Hyper-V", @"C:\Hyper-V\Festplatten");

        Assert.Equal(@"C:\Hyper-V\Festplatten\a.vhdx", identity.Mask(@"C:\Hyper-V\Festplatten\a.vhdx"));
    }
}
