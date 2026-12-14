using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Services;
using Isolarium.App.Shell;
using Isolarium.Core;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.Core.Models;
using Isolarium.Core.Services;
using Isolarium.Tests.ViewModels;
using Jeffijoe.MessageFormat;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Ergänzt <see cref="ResourceTests"/>: Mehrzahl mit 0, 1, 2 und vielen; Formate je Sprache; keine fest verdrahteten
/// Texte im Code; Sprachwechsel behält Auswahl und Filter; Pseudosprache (+40 %).
/// </summary>
public class LocalizationCoverageTests
{
    private static string Src => Path.Combine(RepositoryRoot.Path, "src");

    private static IEnumerable<string> SourceFiles(params string[] patterns) =>
        patterns.SelectMany(p => Directory.EnumerateFiles(Src, p, SearchOption.AllDirectories))
            .Where(f => !Path.GetRelativePath(Src, f).Split(Path.DirectorySeparatorChar).Any(s => s is "bin" or "obj"));

    /// <summary>Alle Texte aller Sätze: (Satz, Sprache, Schlüssel, Text) für Deutsch (neutral) und Englisch.</summary>
    private static IEnumerable<(string Set, string Culture, string Key, string Value)> GermanAndEnglishTexts()
    {
        foreach (var neutral in SourceFiles("*Strings.resx"))
        {
            var set = Path.GetFileNameWithoutExtension(neutral);
            var english = Path.Combine(Path.GetDirectoryName(neutral)!, set + ".en.resx");
            foreach (var (culture, path) in new[] { ("de", neutral), ("en", english) })
                foreach (var d in XDocument.Load(path).Root!.Elements("data").Where(d => d.Attribute("type") == null))
                    yield return (set, culture, (string)d.Attribute("name")!, (string?)d.Element("value") ?? "");
        }
    }

    // ------------------------------------------------------------ Mehrzahl 0, 1, 2, viele

    [Fact]
    public void JedeMehrzahl_FormatiertMit0_1_2_UndVielen()
    {
        var problems = new List<string>();
        var counted = 0;
        foreach (var (set, culture, key, value) in GermanAndEnglishTexts())
        {
            var pattern = IcuPattern.Parse(value);
            var plurals = pattern.Choices.Where(c => c.Type == "plural").Select(c => c.Name).ToHashSet();
            if (plurals.Count == 0) continue;
            counted++;

            var formatter = new MessageFormatter(culture: CultureInfo.GetCultureInfo(culture));
            var selects = pattern.Choices.Where(c => c.Type == "select").Select(c => c.Name).ToHashSet();
            var results = new Dictionary<double, string>();
            foreach (var n in new double[] { 0, 1, 2, 1000 })
            {
                var args = pattern.Arguments.ToDictionary(a => a, a => selects.Contains(a) ? (object?)"other" : plurals.Contains(a) ? n : "X");
                try
                {
                    var text = formatter.FormatMessage(value, args);
                    if (text.Contains('{') || text.Contains('}') || string.IsNullOrWhiteSpace(text))
                        problems.Add($"{set}.{culture} „{key}“ mit {n}: „{text}“");
                    results[n] = Regex.Replace(text, @"[\d.,\s\u00A0\u202F\u2009]", "");
                }
                catch (Exception ex)
                {
                    problems.Add($"{set}.{culture} „{key}“ mit {n}: {ex.Message}");
                }
            }

            // Deutsch und Englisch unterscheiden Einzahl und Mehrzahl: 1 und 2 dürfen nicht denselben Wortlaut ergeben
            // (sonst stünde „1 Dateien“ oder „2 Datei“ da). Gleich lautende Zweige („# Fehler“) sind gewollt.
            var sameWord = Regex.Matches(value, @"(?:one|=1)\s*\{([^{}]*)\}\s*other\s*\{([^{}]*)\}").Any(m => m.Groups[1].Value == m.Groups[2].Value);
            var hasOneBranch = !sameWord && pattern.Choices.Any(c => c.Type == "plural" && c.Selectors.Any(s => s is "one" or "=1"));
            if (hasOneBranch && results.TryGetValue(1, out var one) && results.TryGetValue(2, out var two) && one == two)
                problems.Add($"{set}.{culture} „{key}“: Einzahl und Mehrzahl ergeben denselben Text");
        }

        Assert.True(counted > 0, "Keine Mehrzahl-Texte gefunden");
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    // ------------------------------------------------------------ Formate je Sprache

    [Theory]
    [InlineData("de-DE", "4,0 GB", "512 MB", "09.12.2026 14:05:09", "14:05:09", "1.234.567")]
    [InlineData("en-US", "4.0 GB", "512 MB", "12/9/2026 2:05:09 PM", "2:05:09 PM", "1,234,567")]
    [InlineData("en-GB", "4.0 GB", "512 MB", "09/12/2026 14:05:09", "14:05:09", "1,234,567")]
    public void Formate_FolgenDerSprache(string culture, string gb, string mb, string dateTime, string time, string number)
    {
        using var _ = new CultureScope(culture);
        var when = new DateTime(2026, 12, 9, 14, 5, 9);
        // Erwartete Texte stammen aus den ICU-Sprachdaten: Leerzeichenarten (U+00A0, U+202F …) gelten als gleich.
        FormatText.Equal(gb, DisplayFormat.Bytes(4L << 30));
        FormatText.Equal(mb, DisplayFormat.Bytes(512L << 20));
        FormatText.Equal(dateTime, DisplayFormat.DateTime(when));
        FormatText.Equal(time, when.ToString("T", CultureInfo.CurrentCulture));
        FormatText.Equal(number, 1234567.ToString("N0", CultureInfo.CurrentCulture));
    }

    [Theory]
    [InlineData("de-DE", "3 Tg. 02:03:04")]
    [InlineData("en-US", "3 d 02:03:04")]
    public void Laufzeit_JeSprache(string culture, string expected)
    {
        using var scope = new CultureScope(culture);
        Assert.Equal(expected, DisplayFormat.Uptime(new TimeSpan(3, 2, 3, 4)));
    }

    // ------------------------------------------------------------ keine fest verdrahteten Texte

    private const string GermanWords =
        "und|oder|nicht|der|die|das|ein|eine|einen|Fehler|Datei|Ordner|wird|wurde|werden|keine|kein|bitte|Bitte|ist|sind|Sie|Ihr|Ihre|" +
        "mit|von|für|auf|kann|konnte|nur|noch|vorhanden|gefunden|Laufwerk|Freigabe|Neue|Neuer|Speicher|Abbrechen|Schließen|Löschen|" +
        "Starten|Weiter|Zurück|Fertig|Hinweis|Warnung|Unbekannt|Standard|Ja|Nein|Netzlaufwerk|Aktualisiert";

    private static readonly Regex GermanText = new($@"[äöüÄÖÜß]|\b({GermanWords})\b", RegexOptions.Compiled);
    private static readonly Regex CsString = new(@"""(?:[^""\\]|\\.)*""", RegexOptions.Compiled);
    private static readonly Regex XamlTextAttribute = new(
        @"\b(Text|Content|Header|ToolTip|Title|AutomationProperties\.Name|AutomationProperties\.HelpText|Watermark)=""([^""{]*)""",
        RegexOptions.Compiled);

    /// <summary>
    /// Begründete Ausnahmen: Datei (relativ zu src) und Text – oder „nach: …“ für einen Text in der Zeile nach einer
    /// Zeile mit diesem Inhalt. Alles andere, was im C#-Code nach Deutsch aussieht, und jeder feste Anzeigetext in XAML
    /// muss in eine .resx. Einträge, die es nicht mehr gibt, meldet <see cref="Ausnahmen_SindNochNoetig"/>.
    /// </summary>
    private static readonly (string File, string Text, string Reason)[] Exceptions =
    [
        (@"Isolarium.App\Features\HyperV\ViewModels\CheckpointItemViewModel.cs", "\"Standard\"",
            "Wert der Hyper-V-Eigenschaft CheckpointType (englischer Aufzählungswert), wird übersetzt angezeigt"),
        (@"Isolarium.App\Services\IFilePickerService.cs", "\"Neuer Ordner\"",
            "Rückfall beim Erkennen des Windows-Ordnernamens (deutsches Windows), siehe Entscheidungen"),
        (@"Isolarium.App\App.xaml.cs", "\"Oberfläche\"",
            "Herkunft im Fehlerprotokoll (Datei für Entwickler, nicht in der Oberfläche)"),
        (@"Isolarium.HyperV\HyperVErrorTranslator.cs", "\"Zugriff wurde verweigert\"",
            "Rückfall auf deutsche Meldungstexte von Windows, wo es keinen Code gibt"),
        (@"Isolarium.HyperV\HyperVErrorTranslator.cs", "\"nicht genügend Arbeitsspeicher\"", "wie oben"),
        (@"Isolarium.HyperV\HyperVErrorTranslator.cs", "\"nicht genügend Systemressourcen\"", "wie oben"),
        (@"Isolarium.HyperV\HyperVErrorTranslator.cs", "\"Nicht genügend Speicher\"", "wie oben"),
        (@"Isolarium.HyperV\HyperVErrorTranslator.cs", "\"bereits vorhanden\"", "wie oben"),
        (@"Isolarium.HyperV\PowerShellRunner.cs", "\"Fehler brechen ab\"",
            "Beschreibung einer Variablen der PowerShell-Sitzung, nie angezeigt"),
        (@"Isolarium.HyperV\PowerShellRunner.cs", "\"Keine Rückfragen\"", "wie oben"),
        (@"Isolarium.App\Shell\MainWindow.xaml", "Title=\"Isolarium\"", "Produktname"),
        (@"Isolarium.App\Shell\MainWindow.xaml", "AutomationProperties.Name=\"Windows Sandbox\"", "Produktname von Microsoft"),
        (@"Isolarium.App\Features\Help\Views\AboutWindow.xaml", "nach: AppStrings.About_Developer",
            "Angaben zum Entwickler (Ausnahme für persönliche Angaben laut CLAUDE.md)"),
        (@"Isolarium.App\Features\Help\Views\AboutWindow.xaml", "Text=\"&#x200F;&#x200E;.NET 10, WPF, MVVM, PowerShell SDK&#x200E;&#x200F;\"", "Namen von Techniken"),
    ];

    private static bool IsComment(string trimmed) =>
        trimmed.StartsWith("//", StringComparison.Ordinal) || trimmed.StartsWith('*') || trimmed.StartsWith("<!--", StringComparison.Ordinal)
        || trimmed.StartsWith('#');

    private sealed record Finding(string File, int Line, string Text, string PreviousLine);

    private static List<Finding> FindHardCodedTexts()
    {
        var found = new List<Finding>();
        foreach (var file in SourceFiles("*.cs", "*.xaml"))
        {
            var rel = Path.GetRelativePath(Src, file);
            var isXaml = file.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase);
            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                var trimmed = lines[i].Trim();
                if (IsComment(trimmed)) continue;
                var previous = i > 0 ? lines[i - 1] : "";
                if (isXaml)
                {
                    // Jeder feste Text in einem Anzeige-Attribut zählt (auch englischer), Symbole (&#x…;) nicht.
                    foreach (Match m in XamlTextAttribute.Matches(lines[i]))
                        if (Regex.IsMatch(Regex.Replace(m.Groups[2].Value, "&#x[0-9A-Fa-f]+;", ""), @"\p{L}{2}"))
                            found.Add(new(rel, i + 1, m.Value, previous));
                }
                else
                {
                    var code = Regex.Replace(trimmed, @"(?<![:""])//.*$", "");
                    foreach (Match m in CsString.Matches(code))
                        if (GermanText.IsMatch(m.Value))
                            found.Add(new(rel, i + 1, m.Value, previous));
                }
            }
        }
        return found;
    }

    private static bool Covers((string File, string Text, string Reason) e, Finding f) =>
        string.Equals(e.File, f.File, StringComparison.OrdinalIgnoreCase)
        && (e.Text.StartsWith("nach: ", StringComparison.Ordinal)
            ? f.PreviousLine.Contains(e.Text["nach: ".Length..], StringComparison.Ordinal)
            : f.Text.Contains(e.Text, StringComparison.Ordinal));

    [Fact]
    public void KeineFestVerdrahtetenTexte_AusserBegruendetenAusnahmen()
    {
        var problems = FindHardCodedTexts()
            .Where(f => !Exceptions.Any(e => Covers(e, f)))
            .Select(f => $"{f.File}:{f.Line}: {f.Text}")
            .ToList();
        Assert.True(problems.Count == 0, "Texte gehören in eine .resx (oder begründet in die Ausnahmeliste):\n" + string.Join("\n", problems));
    }

    [Fact]
    public void Ausnahmen_SindNochNoetig()
    {
        var found = FindHardCodedTexts();
        var stale = Exceptions.Where(e => !found.Any(f => Covers(e, f))).Select(e => $"{e.File}: {e.Text}").ToList();
        Assert.True(stale.Count == 0, "Nicht mehr benötigte Ausnahmen:\n" + string.Join("\n", stale));
        Assert.All(Exceptions, e => Assert.False(string.IsNullOrWhiteSpace(e.Reason)));
    }

    [Fact]
    public void Waechter_FindetEinenNeuenDeutschenText()
    {
        Assert.Matches(GermanText, "\"Die VM wird gestartet\"");
        Assert.Matches(GermanText, "\"Größe\"");
        Assert.DoesNotMatch(GermanText, "\"Get-VM\"");
        Assert.DoesNotMatch(GermanText, "\"Default Switch\"");
    }

    // ------------------------------------------------------------ Sprachwechsel

    private sealed class FakeLanguage : IUiLanguageService
    {
        public string Setting { get; private set; } = "de";
        public CultureInfo Current { get; private set; } = CultureInfo.GetCultureInfo("de-DE");
        public IReadOnlyList<LanguageOption> Options => [new("system", "System"), new("de", "Deutsch"), new("en", "English")];
        public event EventHandler? LanguageChanged;

        public void Change(string setting)
        {
            Setting = setting;
            Current = CultureInfo.GetCultureInfo(setting == "en" ? "en" : "de");
            CultureInfo.CurrentUICulture = Current;
            CultureInfo.CurrentCulture = Current;
            LanguageChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private sealed class FakePrivileges : IPrivilegeService
    {
        public PrivilegeStatus GetStatus() => new(false, true);
        public bool TryRestartElevated() => false;
        public bool IsProgramFolderWritableByUser() => false;
    }

    [Fact]
    public async Task Sprachwechsel_BehaeltAuswahlUndFilter_UndBildetTexteNeu()
    {
        using var restore = new CultureScope("de-DE");
        using var c = new OverviewTestContext();
        c.HyperV.AddVm("TEST-A", VmState.Running);
        c.HyperV.AddVm("TEST-B");
        c.Profiles.Save("TEST-Profil", new Isolarium.Sandbox.SandboxSettings());
        var language = new FakeLanguage();
        var main = new MainWindowViewModel([c.Vm], new FakePrivileges(), c.SandboxStatus, language);
        await c.RefreshAsync();

        c.Vm.Filter = EntryFilter.Vms;
        var selected = c.Select<VmItemViewModel>("TEST-A");
        Assert.StartsWith("Aktualisiert um", c.Vm.LastRefreshText);
        Assert.Equal("Wird ausgeführt", selected.StateText);

        main.ChangeLanguageCommand.Execute("en");
        main.RefreshTexts(); // wie App.RebuildMainWindow

        Assert.Same(c.Vm, main.SelectedArea);
        Assert.Equal(EntryFilter.Vms, c.Vm.Filter);
        Assert.Same(selected, c.Vm.SelectedEntry);
        Assert.Equal(["TEST-A", "TEST-B"], c.Vm.VisibleEntries.Select(e => e.Name));
        Assert.StartsWith("Updated at", c.Vm.LastRefreshText);
        Assert.Equal("Running", selected.StateText);
        Assert.Equal("English", main.LanguageText);
    }

    // ------------------------------------------------------------ Pseudosprache

    [Theory]
    [InlineData("New virtual machine")]
    [InlineData("Delete {name}?")]
    [InlineData("{count, plural, one {# checkpoint} other {# checkpoints}}")]
    [InlineData("{kind, select, usb {USB} network {Network drive} other {Drive}} {letter}")]
    [InlineData("Don't use '{'braces'}' here")]
    public void Pseudo_BehaeltPlatzhalterUndIstMindestens40ProzentLaenger(string english)
    {
        var pseudo = PseudoText.Transform(english);
        Assert.StartsWith("[", pseudo);
        Assert.EndsWith("]", pseudo);
        Assert.True(pseudo.Length >= english.Length * 1.4, $"„{pseudo}“ ist zu kurz");
        Assert.Equal(IcuPattern.Parse(english).Arguments, IcuPattern.Parse(pseudo).Arguments);
        Assert.Equal(IcuPattern.Parse(english).Choices.SelectMany(c => c.Selectors), IcuPattern.Parse(pseudo).Choices.SelectMany(c => c.Selectors));
    }

    [Fact]
    public void Pseudo_Beispiele()
    {
        Assert.StartsWith("[Ñéŵ ṽîŕţûåļ ɱåçĥîñé·", PseudoText.Transform("New virtual machine"));
        Assert.StartsWith("[{count, plural, one {# çĥéçķþöîñţ} other {# çĥéçķþöîñţš}}", PseudoText.Transform("{count, plural, one {# checkpoint} other {# checkpoints}}"));
        Assert.Equal(", ", PseudoText.Transform(", "));
        Assert.Equal("https://example.org", PseudoText.Transform("https://example.org"));
    }

    [Fact]
    public void Pseudo_JederEnglischeText_FormatiertMitDenselbenPlatzhaltern()
    {
        var formatter = new MessageFormatter(culture: CultureInfo.GetCultureInfo("en"));
        var problems = new List<string>();
        foreach (var (set, _, key, value) in GermanAndEnglishTexts().Where(t => t.Culture == "en"))
        {
            var pseudo = PseudoText.Transform(value);
            IcuPattern parsed;
            try { parsed = IcuPattern.Parse(pseudo); }
            catch (FormatException ex) { problems.Add($"{set} „{key}“: {ex.Message}"); continue; }
            var original = IcuPattern.Parse(value);
            if (!parsed.Arguments.SetEquals(original.Arguments))
                problems.Add($"{set} „{key}“: Platzhalter verändert");
            if (value.Any(char.IsLetter) && !value.Contains("://") && pseudo.Length < value.Length * 1.4)
                problems.Add($"{set} „{key}“: nur {pseudo.Length} statt mindestens {value.Length * 1.4:0} Zeichen");
            if (parsed.Arguments.Count > 0)
            {
                var selects = parsed.Choices.Where(c => c.Type == "select").Select(c => c.Name).ToHashSet();
                try
                {
                    formatter.FormatMessage(pseudo, parsed.Arguments.ToDictionary(a => a, a => selects.Contains(a) ? (object?)"other" : 2));
                }
                catch (Exception ex)
                {
                    problems.Add($"{set} „{key}“: {ex.Message}");
                }
            }
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    [Fact]
    public void Pseudo_IstAlsSpracheZugelassen_NurUnterEigenemNamen()
    {
        Assert.Equal("Pseudo (qps-ploc)", UiLanguage.NativeName(UiLanguage.PseudoLanguage));
        Assert.Equal(PseudoText.CultureName, UiLanguage.PseudoLanguage);
        Assert.Equal("qps-ploc", UiLanguage.Resolve("qps-ploc", CultureInfo.GetCultureInfo("de-DE"), ["de", "en", "qps-ploc"]).Name, ignoreCase: true);
        // Ohne Pseudo-Ordner (normaler Bau) fällt die Einstellung auf die Systemsprache zurück.
        Assert.Equal("de-DE", UiLanguage.Resolve("qps-ploc", CultureInfo.GetCultureInfo("de-DE"), ["de", "en"]).Name);
        Assert.Equal("en", Loc.PluralCulture(CultureInfo.GetCultureInfo("qps-ploc")).Name);
    }

    [Fact]
    public void Pseudo_NieImRelease()
    {
        var targets = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "Directory.Build.targets"));
        Assert.Contains("'$(IsolariumPseudo)' == 'true'", targets);
        Assert.Contains("Condition=\"'$(Configuration)' == 'Release'\"", targets);
    }
}
