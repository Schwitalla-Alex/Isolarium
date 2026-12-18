using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Speichereinheiten je Sprache wie im Windows der Sprache (Microsoft-Seiten „Windows 11 – Systemanforderungen“,
/// Dezember 2026): in der formatierten Größe, in allen .resx-Texten und im Handbuch dieselben.
/// </summary>
public class ByteUnitsTests
{
    private const string Ar = "ميغابايت|غيغابايت|تيرابايت";

    /// <summary>Erwartung, unabhängig von <see cref="ByteUnits"/> notiert: MB|GB|TB je Sprache.</summary>
    private static readonly Dictionary<string, string> Expected = new(StringComparer.OrdinalIgnoreCase)
    {
        ["de"] = "MB|GB|TB", ["en"] = "MB|GB|TB", ["zh"] = "MB|GB|TB", ["ja"] = "MB|GB|TB", ["es"] = "MB|GB|TB",
        ["it"] = "MB|GB|TB", ["pt"] = "MB|GB|TB", ["nl"] = "MB|GB|TB", ["pl"] = "MB|GB|TB", ["sv"] = "MB|GB|TB",
        ["da"] = "MB|GB|TB", ["nb"] = "MB|GB|TB", ["cs"] = "MB|GB|TB", ["sk"] = "MB|GB|TB", ["hu"] = "MB|GB|TB",
        ["ro"] = "MB|GB|TB", ["el"] = "MB|GB|TB", ["hr"] = "MB|GB|TB", ["sl"] = "MB|GB|TB",
        ["fr"] = "Mo|Go|To",
        ["fi"] = "Mt|Gt|Tt",
        ["bg"] = "МБ|ГБ|ТБ", ["uk"] = "МБ|ГБ|ТБ", ["ru"] = "МБ|ГБ|ТБ",
        ["ar"] = Ar,
    };

    private static readonly string[] AllUnits = Expected.Values.SelectMany(v => v.Split('|')).Distinct().ToArray();

    public static TheoryData<string> AlleSprachen()
    {
        var data = new TheoryData<string>();
        foreach (var c in UiLanguage.AvailableCultures(AppContext.BaseDirectory, "Isolarium"))
            data.Add(c);
        return data;
    }

    private static string[] UnitsOf(string culture) => Expected[CultureInfo.GetCultureInfo(culture).TwoLetterISOLanguageName].Split('|');

    [Fact]
    public void JedeSpracheHatEineErwartung()
    {
        var cultures = UiLanguage.AvailableCultures(AppContext.BaseDirectory, "Isolarium");
        Assert.Equal(25, cultures.Count);
        foreach (var c in cultures)
            Assert.True(Expected.ContainsKey(CultureInfo.GetCultureInfo(c).TwoLetterISOLanguageName), c);
    }

    [Theory]
    [MemberData(nameof(AlleSprachen))]
    public void Groesse_MitEinheitDerSprache(string culture)
    {
        using var _ = new CultureScope(culture);
        var units = UnitsOf(culture);
        Assert.EndsWith("\u00A0" + units[0], DisplayFormat.Bytes(512L << 20));
        Assert.EndsWith("\u00A0" + units[1], DisplayFormat.Bytes(4L << 30));
        Assert.EndsWith("\u00A0" + units[2], DisplayFormat.Bytes(2L << 40));
    }

    private static int Count(string text, string unit) =>
        Regex.Matches(text, $@"(?<![\p{{L}}\d]){Regex.Escape(unit)}(?![\p{{L}}\d])").Count;

    /// <summary>
    /// Jeder Text mit Einheiten (Schlüssel, deren deutscher Text MB/GB/TB enthält) hat in jeder Sprache gleich viele
    /// Einheiten – die der Sprache, keine anderen („Mémoire (Mo)“, „Памет (МБ)“).
    /// </summary>
    [Theory]
    [MemberData(nameof(AlleSprachen))]
    public void ResxTexte_MitEinheitenDerSprache(string culture)
    {
        var units = UnitsOf(culture);
        var foreign = AllUnits.Except(units).Where(u => u.Length > 2 || !char.IsAsciiLetter(u[0]) || u.EndsWith('B')).ToArray();
        var problems = new List<string>();
        var checkedTexts = 0;
        foreach (var neutral in Directory.GetFiles(Path.Combine(RepositoryRoot.Path, "src"), "*Strings.resx", SearchOption.AllDirectories))
        {
            if (neutral.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
                continue;
            var file = neutral[..^".resx".Length] + (culture == "de" ? "" : "." + culture) + ".resx";
            if (!File.Exists(file))
                continue;
            var source = Values(neutral);
            var translated = Values(file);
            foreach (var (key, german) in source)
            {
                int mb = Count(german, "MB"), gb = Count(german, "GB"), tb = Count(german, "TB");
                if (mb + gb + tb == 0 || !translated.TryGetValue(key, out var text))
                    continue;
                checkedTexts++;
                if (Count(text, units[0]) != mb || Count(text, units[1]) != gb || Count(text, units[2]) != tb)
                    problems.Add($"{Path.GetFileName(file)} {key}: erwartet {mb}×{units[0]}, {gb}×{units[1]}, {tb}×{units[2]}: {text}");
                foreach (var u in foreign.Where(u => Count(text, u) > 0))
                    problems.Add($"{Path.GetFileName(file)} {key}: fremde Einheit „{u}“: {text}");
            }
        }
        Assert.True(checkedTexts >= 15, $"nur {checkedTexts} Texte mit Einheiten gefunden");
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    /// <summary>Im Handbuch (Fließtext, ohne Code) nach einer Zahl oder in Klammern nur die Einheiten der Sprache.</summary>
    [Theory]
    [MemberData(nameof(AlleSprachen))]
    public void Handbuch_MitEinheitenDerSprache(string culture)
    {
        var lang = CultureInfo.GetCultureInfo(culture).TwoLetterISOLanguageName;
        var dir = Path.Combine(RepositoryRoot.Path, "docs", "handbuch", lang);
        if (!Directory.Exists(dir))
            return;   // Sprache noch ohne Handbuch
        var units = UnitsOf(culture);
        var pattern = $@"(?:(?<=\d[ \u00A0])|(?<=\())({string.Join('|', AllUnits.Select(Regex.Escape))})(?![\p{{L}}\d])";
        var problems = new List<string>();
        foreach (var md in Directory.GetFiles(dir, "*.md"))
        {
            var text = Regex.Replace(File.ReadAllText(md), @"(?ms)^\s*```.*?^\s*```|`[^`]*`", " ");
            foreach (Match m in Regex.Matches(text, pattern))
                if (!units.Contains(m.Value))
                    problems.Add($"{Path.GetFileName(md)}: „{m.Value}“ statt {string.Join('/', units)}");
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    private static Dictionary<string, string> Values(string resx) =>
        XDocument.Load(resx).Root!.Elements("data")
            .Where(d => d.Attribute("type") == null)
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? "");
}
