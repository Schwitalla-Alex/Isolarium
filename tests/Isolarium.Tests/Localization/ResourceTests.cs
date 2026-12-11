using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Isolarium.Core.Localization;
using Jeffijoe.MessageFormat;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Übersetzungen vollständig und passend halten (wie in StudyScope). Gilt automatisch für jeden Ressourcensatz
/// (<c>*.resx</c> unter <c>src</c>) und jede Sprache (<c>*.&lt;kultur&gt;.resx</c>), auch für künftige: Deutsch (neutral)
/// und Englisch vollständig mit genau denselben Schlüsseln; weitere Sprachen dürfen Lücken haben (beim Build aus
/// Englisch ergänzt, siehe <c>Directory.Build.targets</c>), aber keine überzähligen Schlüssel; keine leeren Texte, gleiche
/// Platzhalter, gültiges ICU-Format mit „other“ und den CLDR-Kategorien der Sprache in jeder Mehrzahl. Außerdem der
/// Code: <c>Loc.Format</c> übergibt genau die Platzhalter, und ein Text mit Platzhaltern wird nie ohne <c>Format</c>
/// ausgegeben – weder im C#-Code noch über <c>x:Static</c> in XAML (sonst stünde „{count}“ auf dem Bildschirm).
/// </summary>
public class ResourceTests
{
    private static readonly Regex ResourceRef = new(@"\b(\w+Strings)\.(\w+)\b", RegexOptions.Compiled);
    private static readonly Regex FormatCall = new(@"\bLoc\.Format(?:Name)?\(", RegexOptions.Compiled);
    private static readonly Regex TupleName = new(@"^\(\s*""(\w+)""\s*,", RegexOptions.Compiled);
    private static readonly double[] SampleNumbers = [0, 1, 2, 3, 4, 5, 6, 11, 12, 21, 22, 100, 101, 1000000, 1.5];
    // Vollständig übersetzt (fehlende Schlüssel = Fehler): Englisch, Welle 1, 2, 3 und 4. Spätere Sprachen dürfen Lücken haben (Englisch als Rückfall).
    private static readonly string[] CompleteLanguages =
    [
        "en", "fr", "es", "it", "pt", "nl", "pl",
        "sv", "da", "nb", "fi", "cs", "sk", "hu", "ro", "el", "bg", "hr", "sl", "uk", "ru",
        "ar", "zh", "ja",
    ];
    private static readonly string[] PluralKeywords = ["zero", "one", "two", "few", "many", "other"];
    private const string NeutralLanguage = "de";

    private sealed record ResourceSet(string Name, string NeutralPath, Dictionary<string, string> CulturePaths);

    private static string Src => Path.Combine(RepositoryRoot.Path, "src");

    private static bool IsBuildOutput(string path) =>
        path.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Any(p => p is "bin" or "obj");

    private static List<ResourceSet> Sets()
    {
        var files = Directory.EnumerateFiles(Src, "*.resx", SearchOption.AllDirectories)
            .Where(f => !IsBuildOutput(Path.GetRelativePath(Src, f)))
            .ToList();
        var sets = new List<ResourceSet>();
        foreach (var neutral in files)
        {
            var name = Path.GetFileNameWithoutExtension(neutral);
            if (CultureOf(name) != null) continue;
            var cultures = files
                .Where(f => Path.GetDirectoryName(f) == Path.GetDirectoryName(neutral))
                .Select(f => (File: f, Stem: Path.GetFileNameWithoutExtension(f)))
                .Where(x => x.Stem.StartsWith(name + ".", StringComparison.Ordinal) && CultureOf(x.Stem) is not null)
                .ToDictionary(x => CultureOf(x.Stem)!, x => x.File);
            sets.Add(new ResourceSet(name, neutral, cultures));
        }
        return sets;
    }

    /// <summary>„AppStrings.en“ → „en“, „AppStrings“ → null.</summary>
    private static string? CultureOf(string stem)
    {
        var dot = stem.LastIndexOf('.');
        if (dot < 0) return null;
        try
        {
            var culture = CultureInfo.GetCultureInfo(stem[(dot + 1)..], predefinedOnly: true);
            return string.IsNullOrEmpty(culture.Name) ? null : culture.Name;
        }
        catch (CultureNotFoundException)
        {
            return null;
        }
    }

    private static Dictionary<string, string> Read(string path) =>
        XDocument.Load(path).Root!.Elements("data")
            .Where(d => d.Attribute("type") == null)
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty);

    [Fact]
    public void ResourceSets_AreFound()
    {
        var names = Sets().Select(s => s.Name).ToList();
        Assert.Contains("AppStrings", names);
        Assert.Contains("CoreStrings", names);
    }

    [Fact]
    public void EveryLanguage_ExistsForEveryResourceSet()
    {
        var sets = Sets();
        var cultures = sets.SelectMany(s => s.CulturePaths.Keys).ToHashSet();
        var missing = sets.SelectMany(s => cultures.Where(c => !s.CulturePaths.ContainsKey(c)).Select(c => $"{s.Name}.{c}.resx fehlt")).ToList();
        Assert.True(missing.Count == 0, string.Join("\n", missing));
    }

    /// <summary>Jede maschinell übersetzte Sprache hat ihr Glossar unter docs/i18n-glossar/ (Begriffe und Sprachregeln).</summary>
    [Fact]
    public void EveryMachineTranslatedLanguage_HasAGlossary()
    {
        var glossaries = Path.Combine(RepositoryRoot.Path, "docs", "i18n-glossar");
        var missing = Sets().SelectMany(s => s.CulturePaths.Keys).Distinct()
            .Where(UiLanguage.IsMachineTranslated)
            .Where(c => !File.Exists(Path.Combine(glossaries, c + ".md")))
            .Select(c => $"docs/i18n-glossar/{c}.md fehlt").ToList();
        Assert.True(missing.Count == 0, string.Join("\n", missing));
    }

    [Theory]
    [InlineData("de", false)]
    [InlineData("de-AT", false)]
    [InlineData("en", false)]
    [InlineData("en-GB", false)]
    [InlineData("qps-ploc", false)]
    [InlineData("system", false)]
    [InlineData("fr", true)]
    [InlineData("pt", true)]
    [InlineData("pl-PL", true)]
    [InlineData("ar", true)]
    [InlineData("zh", true)]
    [InlineData("ja", true)]
    public void MachineTranslated_IsEveryLanguageExceptGermanAndEnglish(string culture, bool expected) =>
        Assert.Equal(expected, UiLanguage.IsMachineTranslated(culture));

    [Fact]
    public void Translations_HaveTheNeutralKeys_AndNoEmptyTexts()
    {
        var problems = new List<string>();
        foreach (var set in Sets())
        {
            var neutral = Read(set.NeutralPath);
            problems.AddRange(neutral.Where(e => string.IsNullOrWhiteSpace(e.Value) && e.Key != "Common_ListSeparator")
                .Select(e => $"{set.Name}: „{e.Key}“ ist leer"));
            foreach (var (culture, path) in set.CulturePaths)
            {
                var translated = Read(path);
                if (CompleteLanguages.Contains(culture, StringComparer.OrdinalIgnoreCase))
                    problems.AddRange(neutral.Keys.Except(translated.Keys).Select(k => $"{set.Name}.{culture}: „{k}“ fehlt"));
                problems.AddRange(translated.Keys.Except(neutral.Keys).Select(k => $"{set.Name}.{culture}: „{k}“ ist überzählig"));
                problems.AddRange(translated.Where(e => string.IsNullOrWhiteSpace(e.Value) && e.Key != "Common_ListSeparator")
                    .Select(e => $"{set.Name}.{culture}: „{e.Key}“ ist leer"));
            }
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    [Fact]
    public void Translations_UseTheSamePlaceholders_AndValidIcuFormat()
    {
        var problems = new List<string>();
        foreach (var set in Sets())
        {
            var neutral = Read(set.NeutralPath);
            var files = new List<(string Culture, Dictionary<string, string> Texts)> { (NeutralLanguage, neutral) };
            files.AddRange(set.CulturePaths.Select(c => (c.Key, Read(c.Value))));

            foreach (var (culture, texts) in files)
            {
                foreach (var (key, value) in texts)
                {
                    var label = $"{set.Name}.{culture}: „{key}“";
                    IcuPattern pattern;
                    try { pattern = IcuPattern.Parse(value); }
                    catch (FormatException ex) { problems.Add($"{label}: {ex.Message}"); continue; }

                    if (neutral.TryGetValue(key, out var original) && !ReferenceEquals(texts, neutral))
                    {
                        var expected = IcuPattern.Parse(original).Arguments;
                        if (!pattern.Arguments.SetEquals(expected))
                            problems.Add($"{label}: Platzhalter {Names(pattern.Arguments)} statt {Names(expected)}");
                    }

                    foreach (var (name, type, selectors) in pattern.Choices)
                        if (!selectors.Contains("other"))
                            problems.Add($"{label}: {type}-Auswahl „{name}“ ohne „other“");

                    if (pattern.Arguments.Count > 0)
                        problems.AddRange(TryFormat(label, value, pattern, culture));
                }
            }
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    /// <summary>
    /// Mehrzahl-Kategorien einer Sprache nach CLDR, ermittelt über die Bibliothek selbst: ein Muster mit allen sechs
    /// Kategorien wird mit vielen Zahlen formatiert, jede getroffene Kategorie gehört zur Sprache (fr: one, many, other).
    /// </summary>
    internal static HashSet<string> PluralCategories(string culture)
    {
        var formatter = new MessageFormatter(culture: CultureInfo.GetCultureInfo(culture));
        var pattern = "{n, plural, " + string.Join(" ", PluralKeywords.Select(k => $"{k} {{{k}}}")) + "}";
        var numbers = Enumerable.Range(0, 1001).Select(i => (double)i).Concat([1000000d, 2000000d, 0.5, 1.5, 2.5, 0.1, 1.1, 21.5]);
        return numbers.Select(n => formatter.FormatMessage(pattern, new Dictionary<string, object?> { ["n"] = n }))
            .ToHashSet(StringComparer.Ordinal);
    }

    [Theory]
    [InlineData("de", "one,other")]
    [InlineData("en", "one,other")]
    [InlineData("fr", "one,many,other")]
    [InlineData("pl", "one,few,many,other")]
    [InlineData("ar", "zero,one,two,few,many,other")]
    [InlineData("zh", "other")]
    [InlineData("ja", "other")]
    public void PluralCategories_FollowCldr(string culture, string expected)
    {
        Assert.Equal(expected.Split(',').OrderBy(x => x), PluralCategories(culture).OrderBy(x => x));
    }

    /// <summary>Jede Mehrzahl einer Sprache nennt genau die CLDR-Kategorien dieser Sprache; „=0“ u. Ä. zusätzlich erlaubt.</summary>
    [Fact]
    public void EveryPlural_UsesExactlyTheCategoriesOfItsLanguage()
    {
        var problems = new List<string>();
        foreach (var set in Sets())
        {
            var files = new List<(string Culture, string Path)> { (NeutralLanguage, set.NeutralPath) };
            files.AddRange(set.CulturePaths.Select(c => (c.Key, c.Value)));
            foreach (var (culture, path) in files)
            {
                var required = PluralCategories(culture);
                foreach (var (key, value) in Read(path))
                {
                    IcuPattern pattern;
                    try { pattern = IcuPattern.Parse(value); }
                    catch (FormatException) { continue; }  // meldet Translations_UseTheSamePlaceholders_AndValidIcuFormat
                    foreach (var (name, _, selectors) in pattern.Choices.Where(c => c.Type == "plural"))
                    {
                        var used = selectors.Where(s => PluralKeywords.Contains(s)).ToHashSet();
                        var missing = required.Except(used).ToList();
                        var unused = used.Except(required).ToList();
                        if (missing.Count > 0)
                            problems.Add($"{set.Name}.{culture}: „{key}“ ({name}) ohne {string.Join(", ", missing)}");
                        if (unused.Count > 0)
                            problems.Add($"{set.Name}.{culture}: „{key}“ ({name}) mit {string.Join(", ", unused)}, die es in dieser Sprache nicht gibt");
                    }
                }
            }
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    /// <summary>Mit Beispielzahlen in der jeweiligen Sprache formatieren: findet Fehler, die der Leser nicht sieht.</summary>
    private static IEnumerable<string> TryFormat(string label, string value, IcuPattern pattern, string culture)
    {
        var formatter = new MessageFormatter(culture: CultureInfo.GetCultureInfo(culture));
        var selectArgs = pattern.Choices.Where(c => c.Type == "select").Select(c => c.Name).ToHashSet();
        foreach (var number in SampleNumbers)
        {
            var args = pattern.Arguments.ToDictionary(a => a, a => selectArgs.Contains(a) ? (object?)"other" : number);
            string? error = null;
            try { formatter.FormatMessage(value, args); }
            catch (Exception ex) { error = $"{label}: Formatieren mit {number} schlägt fehl ({ex.Message})"; }
            if (error != null)
            {
                yield return error;
                yield break;
            }
        }
    }

    private static string Names(IEnumerable<string> names) => "{" + string.Join(", ", names.OrderBy(n => n)) + "}";

    private Dictionary<string, Dictionary<string, HashSet<string>>> Placeholders() =>
        Sets().ToDictionary(s => s.Name, s => Read(s.NeutralPath).ToDictionary(e => e.Key, e => IcuPattern.Parse(e.Value).Arguments));

    [Fact]
    public void Code_PassesExactlyThePlaceholders_AndNeverShowsAPatternUnformatted()
    {
        var placeholders = Placeholders();
        var problems = new List<string>();

        foreach (var file in SourceFiles("*.cs"))
        {
            var code = File.ReadAllText(file);
            var rel = Path.GetRelativePath(RepositoryRoot.Path, file);
            var formatted = new List<(int Start, int End)>();

            foreach (Match call in FormatCall.Matches(code))
            {
                var open = call.Index + call.Length - 1;
                var args = SplitArguments(code, open);
                if (args.Count == 0) continue;
                formatted.Add((open, open + 1 + args[0].Length));
                var passed = args.Skip(1).Select(a => TupleName.Match(a.Trim())).Where(m => m.Success).Select(m => m.Groups[1].Value).ToHashSet();
                foreach (Match r in ResourceRef.Matches(args[0]))
                {
                    if (!placeholders.TryGetValue(r.Groups[1].Value, out var keys)) continue;
                    if (!keys.TryGetValue(r.Groups[2].Value, out var expected))
                    {
                        problems.Add($"{rel}: {r.Value} gibt es nicht");
                        continue;
                    }
                    if (!expected.SetEquals(passed))
                        problems.Add($"{rel}: {r.Value} erwartet {Names(expected)}, übergeben {Names(passed)}");
                }
            }

            foreach (Match r in ResourceRef.Matches(code))
            {
                if (!placeholders.TryGetValue(r.Groups[1].Value, out var keys)) continue;
                if (!keys.TryGetValue(r.Groups[2].Value, out var expected) || expected.Count == 0) continue;
                if (!formatted.Any(f => r.Index > f.Start && r.Index < f.End))
                    problems.Add($"{rel}: {r.Value} hat Platzhalter {Names(expected)}, wird aber ohne Loc.Format ausgegeben");
            }
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    // Namen, die außerhalb der App landen (Hyper-V, Dateinamen, .wsb): ohne Steuerzeichen, siehe Loc.FormatName.
    private static readonly string[] NameKeys = ["NewVm_DefaultName", "Checkpoint_DefaultName"];

    private static bool IsNameKey(string key) => NameKeys.Contains(key) || key.StartsWith("Desktop_", StringComparison.Ordinal);

    /// <summary>
    /// Rechts-nach-links-Sprachen: Lateinische Ausdrücke, die mit einem neutralen Zeichen beginnen oder enden („.wsb“,
    /// „C:\“), tragen eine LRM-Marke (<see cref="RtlLatinRuns"/>). Ausgenommen sind Dateifilter („|“) und Namen, die
    /// außerhalb der App landen – diese dürfen gar keine Steuerzeichen enthalten.
    /// </summary>
    [Fact]
    public void RightToLeftTexts_MarkLatinRunsThatStartOrEndWithNeutrals()
    {
        var problems = new List<string>();
        foreach (var set in Sets())
            foreach (var (culture, path) in set.CulturePaths)
            {
                if (!CultureInfo.GetCultureInfo(culture).TextInfo.IsRightToLeft) continue;
                foreach (var (key, value) in Read(path))
                {
                    if (IsNameKey(key))
                    {
                        if (value.Any(c => c is '\u200E' or '\u200F' || c is >= '\u2066' and <= '\u2069'))
                            problems.Add($"{set.Name}.{culture}: „{key}“ enthält Steuerzeichen (Name außerhalb der App)");
                        continue;
                    }
                    if (value.Contains('|')) continue;
                    var marked = RtlLatinRuns.Mark(value);
                    if (marked != value)
                        problems.Add($"{set.Name}.{culture}: „{key}“ braucht LRM-Marken: {marked.Replace("\u200E", "‹LRM›")}");
                }
            }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    /// <summary>Keine Sprache verwendet die Isolates U+2066…U+2069 in ihren Texten: WPF wertet sie nicht aus.</summary>
    [Fact]
    public void NoTranslation_UsesUnicodeIsolates()
    {
        var problems = Sets().SelectMany(s => s.CulturePaths.SelectMany(c => Read(c.Value)
                .Where(e => e.Value.Any(ch => ch is >= '\u2066' and <= '\u2069'))
                .Select(e => $"{s.Name}.{c.Key}: „{e.Key}“"))).ToList();
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    [Fact]
    public void Xaml_ShowsOnlyTextsWithoutPlaceholders()
    {
        var placeholders = Placeholders();
        var problems = new List<string>();
        foreach (var file in SourceFiles("*.xaml"))
        {
            var rel = Path.GetRelativePath(RepositoryRoot.Path, file);
            foreach (Match r in ResourceRef.Matches(File.ReadAllText(file)))
            {
                if (!placeholders.TryGetValue(r.Groups[1].Value, out var keys)) continue;
                if (!keys.TryGetValue(r.Groups[2].Value, out var expected))
                    problems.Add($"{rel}: {r.Value} gibt es nicht");
                else if (expected.Count > 0)
                    problems.Add($"{rel}: {r.Value} hat Platzhalter {Names(expected)} – in XAML nicht formatierbar");
            }
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    private static IEnumerable<string> SourceFiles(string pattern) =>
        Directory.EnumerateFiles(Src, pattern, SearchOption.AllDirectories)
            .Where(f => !IsBuildOutput(Path.GetRelativePath(Src, f)));

    /// <summary>Argumente eines Aufrufs ab der öffnenden Klammer, auf oberster Ebene an Kommas getrennt (Zeichenketten werden übersprungen).</summary>
    private static List<string> SplitArguments(string code, int open)
    {
        var args = new List<string>();
        var depth = 0;
        var start = open + 1;
        for (var i = open; i < code.Length; i++)
        {
            var c = code[i];
            if (c == '"')
            {
                var verbatim = i > 0 && (code[i - 1] == '@' || (code[i - 1] == '$' && i > 1 && code[i - 2] == '@'));
                i++;
                while (i < code.Length)
                {
                    if (!verbatim && code[i] == '\\') { i += 2; continue; }
                    if (code[i] == '"')
                    {
                        if (verbatim && i + 1 < code.Length && code[i + 1] == '"') { i += 2; continue; }
                        break;
                    }
                    i++;
                }
                continue;
            }
            if (c == '\'' && i + 2 < code.Length && (code[i + 2] == '\'' || code[i + 1] == '\\'))
            {
                i = code.IndexOf('\'', i + 2);
                continue;
            }
            if (c is '(' or '[' or '{') depth++;
            else if (c is ')' or ']' or '}')
            {
                depth--;
                if (depth == 0)
                {
                    args.Add(code[start..i]);
                    return args;
                }
            }
            else if (c == ',' && depth == 1)
            {
                args.Add(code[start..i]);
                start = i + 1;
            }
        }
        return args;
    }
}
