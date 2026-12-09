using Isolarium.Core;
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
}
