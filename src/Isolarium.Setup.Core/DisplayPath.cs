using Isolarium.Core;
using Isolarium.Core.Localization;

namespace Isolarium.Setup.Core;

/// <summary>
/// Pfade für die Anzeige in Sätzen der Oberflächensprache. WPF ermittelt die Schreibrichtung je Zeile: Bricht ein langer
/// Pfad in einem arabischen Satz vor einem „\“ um, beginnt die Folgezeile mit dem neutralen „\“, und der wandert an das
/// rechte Ende („Isolarium\»“ statt „\Isolarium»“). Deshalb steht bei rechts-nach-links-Sprachen vor jedem „\“ ein
/// WORD JOINER (kein Umbruch davor), dahinter eine LRM (hält den „\“ am Zeilenende beim Pfad) und ein ZERO WIDTH SPACE
/// (Umbruchstelle nach dem „\“). So beginnt jede Zeile mit einem Buchstaben. Nur für Anzeigen – nie für Dateizugriffe.
/// </summary>
public static class DisplayPath
{
    public const char WordJoiner = '⁠';
    public const char ZeroWidthSpace = '​';

    public static string Format(string? path) => Format(path, BidiText.IsRightToLeftUi, ScreenshotValues.IsActive);

    public static string Format(string? path, bool rightToLeft) => Format(path, rightToLeft, screenshot: false);

    /// <param name="screenshot">Screenshot-Modus (<c>ISOLARIUM_SCREENSHOT=1</c>): Profilpfad, Benutzer- und Rechnername
    /// werden wie in der App durch Platzhalter ersetzt – in der Windows Sandbox stand sonst „C:\Users\WDAGUtilityAccount“ in
    /// den Bildern des Handbuchs.</param>
    public static string Format(string? path, bool rightToLeft, bool screenshot)
    {
        if (screenshot)
            path = new DisplayIdentity(usePlaceholders: true).Mask(path);
        if (string.IsNullOrEmpty(path) || !rightToLeft)
            return path ?? string.Empty;
        return path.Replace("\\", $"{WordJoiner}\\{BidiText.Lrm}{ZeroWidthSpace}");
    }

    /// <summary>Entfernt die Anzeigezeichen wieder (z. B. für Vergleiche in Tests).</summary>
    public static string RemoveMarks(string? text) =>
        BidiText.RemoveMarks(text).Replace(WordJoiner.ToString(), "").Replace(ZeroWidthSpace.ToString(), "");
}
