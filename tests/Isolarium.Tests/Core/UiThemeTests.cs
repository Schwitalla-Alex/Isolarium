using System.IO;
using System.Windows;
using Isolarium.Core;
using Xunit;

namespace Isolarium.Tests.Core;

/// <summary>Entwickler-Schalter ISOLARIUM_THEME: Auslegung, WPF-Design der App und Einbindung in App und Setup.</summary>
public class UiThemeTests
{
    [Theory]
    [InlineData("Light", UiThemeChoice.Light)]
    [InlineData("light", UiThemeChoice.Light)]
    [InlineData(" LIGHT ", UiThemeChoice.Light)]
    [InlineData("Dark", UiThemeChoice.Dark)]
    [InlineData("dark", UiThemeChoice.Dark)]
    [InlineData(null, UiThemeChoice.System)]
    [InlineData("", UiThemeChoice.System)]
    [InlineData("System", UiThemeChoice.System)]
    [InlineData("hell", UiThemeChoice.System)]
    public void Parse_versteht_Light_und_Dark(string? value, UiThemeChoice expected) =>
        Assert.Equal(expected, UiTheme.Parse(value));

    [Fact]
    public void App_setzt_das_passende_WPF_Design()
    {
#pragma warning disable WPF0001 // ThemeMode ist in WPF noch als experimentell markiert
        Assert.Equal(ThemeMode.Light, Isolarium.App.App.ThemeFor(UiThemeChoice.Light));
        Assert.Equal(ThemeMode.Dark, Isolarium.App.App.ThemeFor(UiThemeChoice.Dark));
#pragma warning restore WPF0001
        Assert.Null(Isolarium.App.App.ThemeFor(UiThemeChoice.System));
    }

    [Theory]
    [InlineData("Isolarium.App")]
    [InlineData("Isolarium.Setup")]
    public void App_und_Setup_lesen_den_Schalter_beim_Start(string project)
    {
        var source = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "src", project, "App.xaml.cs"));
        Assert.Contains("UiTheme.FromEnvironment()", source);
    }

    [Fact]
    public void Variable_heisst_ISOLARIUM_THEME() => Assert.Equal("ISOLARIUM_THEME", UiTheme.OverrideVariable);
}
