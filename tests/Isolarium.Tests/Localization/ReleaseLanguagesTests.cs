using System.IO;
using System.Text.RegularExpressions;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Sprachen im Release-Paket: SatelliteResourceLanguages in Directory.Build.props muss genau die Sprachen der Oberfläche
/// nennen – sonst fehlen WPF-eigene Texte einer Sprache bzw. kommen unnötige Sprachen aus Paketen mit.
/// </summary>
public sealed class ReleaseLanguagesTests
{
    [Fact]
    public void SatelliteResourceLanguages_SindGenauDieSprachenDerOberflaeche()
    {
        var props = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "Directory.Build.props"));
        var match = Regex.Match(props, "<SatelliteResourceLanguages>(?<list>[^<]*)</SatelliteResourceLanguages>");
        Assert.True(match.Success, "SatelliteResourceLanguages fehlt in Directory.Build.props.");
        var listed = match.Groups["list"].Value.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Order(StringComparer.Ordinal).ToList();

        var translations = Directory.GetFiles(Path.Combine(RepositoryRoot.Path, "src", "Isolarium.App", "Resources"), "AppStrings.*.resx")
            .Select(f => Regex.Match(Path.GetFileName(f), @"^AppStrings\.(?<c>.+)\.resx$").Groups["c"].Value);
        var expected = translations.Append("de").Order(StringComparer.Ordinal).ToList();

        Assert.Equal(expected, listed);
    }

    [Fact]
    public void ReleaseSkript_PrueftJedeUebersetzungUndDiePseudosprache()
    {
        var script = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "scripts", "Publish-Release.ps1"));
        Assert.Contains("AppStrings.*.resx", script);
        Assert.Contains("qps-ploc", script);
        Assert.Contains("--self-contained true", script);
    }
}
