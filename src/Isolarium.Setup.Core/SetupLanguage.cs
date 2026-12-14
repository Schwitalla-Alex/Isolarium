using System.Globalization;
using Isolarium.Core.Localization;
using Isolarium.Setup.Core.Resources;

namespace Isolarium.Setup.Core;

/// <summary>
/// Sprache des Installationsprogramms: dieselben Sprachen wie die App, vorbelegt nach der Windows-Sprache
/// (<see cref="UiLanguage.Resolve"/>), im Assistenten änderbar. Anders als die App findet das Setup die Sprachen nicht
/// über Ordner neben der exe – in der Einzeldatei stecken die Satellitenassemblies im Bündel. Geprüft wird daher, ob
/// sich die Satellitenassembly einer Kultur laden lässt (wie in StudyScope).
/// </summary>
public static class SetupLanguage
{
    /// <summary>
    /// Sprachen der Oberfläche (wie SatelliteResourceLanguages in Directory.Build.props; geprüft in den Tests).
    /// </summary>
    public static readonly IReadOnlyList<string> Cultures =
    [
        "de", "en", "ar", "bg", "cs", "da", "el", "es", "fi", "fr", "hr", "hu", "it",
        "ja", "nb", "nl", "pl", "pt", "ro", "ru", "sk", "sl", "sv", "uk", "zh",
    ];

    /// <summary>Vorhandene Sprachen des Setups (Deutsch immer, weitere mit Satellitenassembly).</summary>
    public static IReadOnlyList<string> Available(Func<CultureInfo, bool>? hasTexts = null)
    {
        hasTexts ??= HasTexts;
        return Cultures.Where(c => c == UiLanguage.NeutralLanguage || hasTexts(CultureInfo.GetCultureInfo(c))).ToList();
    }

    /// <summary>
    /// Sprache beim Start: Vorgabe (Umgebungsvariable ISOLARIUM_UI_CULTURE oder Einstellung der App), sonst die
    /// Windows-Sprache, sonst Englisch.
    /// </summary>
    public static CultureInfo Resolve(string? setting, CultureInfo installed, IReadOnlyCollection<string> available) =>
        UiLanguage.Resolve(setting, installed, available);

    /// <summary>Gibt es Übersetzungen genau für diese Kultur? (Satellitenassembly, auch im Einzeldatei-Bündel.)</summary>
    public static bool HasTexts(CultureInfo culture)
    {
        if (string.IsNullOrEmpty(culture.Name))
            return false;
        try
        {
            return typeof(SetupStrings).Assembly.GetSatelliteAssembly(culture) != null;
        }
        catch (Exception ex) when (ex is FileNotFoundException or FileLoadException or BadImageFormatException)
        {
            return false;
        }
    }

    /// <summary>Schreibrichtung: Arabisch von rechts nach links.</summary>
    public static bool IsRightToLeft(CultureInfo culture) => culture.TextInfo.IsRightToLeft;
}

/// <summary>Eintrag der Sprachauswahl: Kulturname und Name der Sprache in ihr selbst.</summary>
public sealed record LanguageOption(string Culture, string NativeName)
{
    public override string ToString() => NativeName;
}
