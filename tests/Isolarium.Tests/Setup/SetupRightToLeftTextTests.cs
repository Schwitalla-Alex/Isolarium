using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Isolarium.Core.Localization;
using Isolarium.Setup.Core;
using Isolarium.Setup.Core.Resources;
using Isolarium.Tests.Localization;
using Xunit;

namespace Isolarium.Tests.Setup;

/// <summary>
/// Pfade in Texten, die von rechts nach links laufen (Arabisch): Ein Satzzeichen direkt hinter einem Pfad steht nach dem
/// Bidi-Algorithmus am linken Rand des Pfads und sieht dann aus wie ein Teil davon („.C:\Users\…“). Eine Richtungsmarke,
/// die den Punkt an den Pfad heftet, setzte ihn mitten in den arabischen Satz. Deshalb steht jeder Pfad in «…» (Regel des
/// arabischen Glossars): Satzzeichen folgen dann auf », getrennt vom Pfad.
/// </summary>
public sealed class SetupRightToLeftTextTests
{
    private static readonly string[] PathPlaceholders = ["folder", "path", "file", "example"];

    public static TheoryData<string> RightToLeftCultures()
    {
        var data = new TheoryData<string>();
        foreach (var culture in Isolarium.Setup.Core.SetupLanguage.Cultures)
            if (CultureInfo.GetCultureInfo(culture).TextInfo.IsRightToLeft)
                data.Add(culture);
        return data;
    }

    [Theory]
    [MemberData(nameof(RightToLeftCultures))]
    public void PfadPlatzhalter_StehenInAnfuehrungszeichen(string culture)
    {
        var file = System.IO.Path.Combine(RepositoryRoot.Path, "src", "Isolarium.Setup.Core", "Resources", $"SetupStrings.{culture}.resx");
        var texts = XDocument.Load(file).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? "");

        var problems = new List<string>();
        foreach (var (key, text) in texts)
            foreach (var name in PathPlaceholders)
                foreach (Match m in Regex.Matches(text, $@"\{{{name}\}}"))
                {
                    var before = m.Index > 0 ? text[m.Index - 1] : '\0';
                    var after = m.Index + m.Length < text.Length ? text[m.Index + m.Length] : '\0';
                    if (before != '«' || after != '»')
                        problems.Add($"{key}: {{{name}}} ohne «…»");
                }

        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    [Fact]
    public void Arabisch_FertigSeite_PunktFolgtNichtDirektAufDenPfad()
    {
        using var scope = new CultureScope("ar");
        var text = Loc.Format(SetupStrings.Finish_InstallText,
            ("version", "0.2.0"), ("folder", @"C:\Users\Test\AppData\Local\Programs\Isolarium"));

        var path = text.IndexOf(@"C:\", StringComparison.Ordinal);
        var end = text.IndexOf("Isolarium", path, StringComparison.Ordinal) + "Isolarium".Length;
        var rest = BidiText.RemoveMarks(text[end..]);
        Assert.Equal("».", rest);
    }

    [Fact]
    public void DisplayPath_RechtsNachLinks_KeinUmbruchVorBackslashUndMarkeDahinter()
    {
        var shown = DisplayPath.Format(@"C:\Users\Test", rightToLeft: true);

        Assert.Equal("C:\u2060\\\u200E\u200BUsers\u2060\\\u200E\u200BTest", shown);
        Assert.Equal(@"C:\Users\Test", DisplayPath.RemoveMarks(shown));
    }

    /// <summary>Screenshot-Modus des Setups: der Profilpfad (in der Sandbox C:\Users\WDAGUtilityAccount) wird zum Platzhalter.</summary>
    [Theory]
    [InlineData("de-DE", "Benutzer")]
    [InlineData("en-US", "User")]
    public void DisplayPath_ImScreenshotModus_ProfilpfadMitPlatzhalter(string culture, string placeholder)
    {
        using var scope = new CultureScope(culture);
        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var path = System.IO.Path.Combine(profile, @"AppData\Local\Programs\Isolarium");

        Assert.Equal($@"C:\Users\{placeholder}\AppData\Local\Programs\Isolarium",
            DisplayPath.Format(path, rightToLeft: false, screenshot: true));
        Assert.Equal(path, DisplayPath.Format(path, rightToLeft: false, screenshot: false));
    }

    [Fact]
    public void DisplayPath_LinksNachRechts_Unveraendert() =>
        Assert.Equal(@"C:\Users\Test", DisplayPath.Format(@"C:\Users\Test", rightToLeft: false));

    [Fact]
    public void Arabisch_FertigSeite_PfadBleibtNachEntfernenDerMarkenGleich()
    {
        using var scope = new CultureScope("ar");
        const string folder = @"C:\Users\Test\AppData\Local\Programs\Isolarium";
        var text = Loc.Format(SetupStrings.Finish_InstallText, ("version", "0.2.0"), ("folder", DisplayPath.Format(folder)));

        Assert.Contains($"«{folder}».", DisplayPath.RemoveMarks(text));
    }
}
