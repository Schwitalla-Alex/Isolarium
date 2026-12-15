using Isolarium.Core;

namespace Isolarium.Tests.Core;

/// <summary>
/// Feste Anzeigewerte für die Handbuch-Bilder: Mit aktivem Screenshot-Modus zeigen Uhrzeit, Datum und Version immer
/// dasselbe, ohne ihn die echten Werte. Geprüft über die Überladungen mit ausdrücklichem Schalter – der globale
/// Zustand (Umgebungsvariable, <see cref="ScreenshotValues.Enable"/>) bleibt in Tests unberührt.
/// </summary>
public class ScreenshotValuesTests
{
    private static readonly DateTime Real = new(2027, 11, 5, 17, 42, 13);

    [Fact]
    public void Aktiv_ZeigtImmerDenFestenZeitpunkt()
    {
        Assert.Equal(ScreenshotValues.FixedTime, ScreenshotValues.Time(Real, active: true));
        Assert.Equal(ScreenshotValues.FixedTime, ScreenshotValues.Time(DateTime.Today, active: true));
    }

    [Fact]
    public void Inaktiv_ZeigtDieEchteZeit() =>
        Assert.Equal(Real, ScreenshotValues.Time(Real, active: false));

    [Fact]
    public void Aktiv_ZeigtDenPlatzhalterStattDerVersion()
    {
        Assert.Equal("x.y.z", ScreenshotValues.Version("0.2.2", active: true));
        Assert.Equal("x.y.z", ScreenshotValues.Version(null, active: true));
    }

    [Fact]
    public void Inaktiv_ZeigtDieEchteVersion()
    {
        Assert.Equal("0.2.2", ScreenshotValues.Version("0.2.2", active: false));
        Assert.Equal("", ScreenshotValues.Version(null, active: false));
    }

    [Fact]
    public void OhneUmgebungsvariable_InTestsNichtAktiv() =>
        Assert.NotEqual("1", Environment.GetEnvironmentVariable(ScreenshotValues.EnvironmentVariable));
}
