namespace Isolarium.Core;

/// <summary>
/// Feste Anzeigewerte für die Bildschirmfotos des Handbuchs: Uhrzeit, Datum und Versionsnummer wechseln sonst bei
/// jeder Aufnahme bzw. jeder Version, und jedes Bild mit einer solchen Angabe gälte als geändert (der Pixelvergleich
/// von <c>scripts\New-HandbuchBilder.ps1</c> behält unveränderte Bilder, damit das Repository nicht wächst).
/// <para>
/// Aktiv in der App mit <c>--screenshot</c> (<see cref="Enable"/>) und – für Setup und Deinstallation, die keinen
/// Screenshot-Modus haben – mit der Umgebungsvariablen <see cref="EnvironmentVariable"/> = <c>1</c>. Betrifft nur
/// angezeigte Texte, nie Vergleiche, Dateien oder Protokolle.
/// </para>
/// </summary>
public static class ScreenshotValues
{
    public const string EnvironmentVariable = "ISOLARIUM_SCREENSHOT";

    /// <summary>Angezeigter Zeitpunkt (jede Uhrzeit und jedes Datum der Oberfläche).</summary>
    public static readonly DateTime FixedTime = new(2026, 3, 2, 9, 30, 0);

    /// <summary>Angezeigte Versionsnummer – ein erkennbarer Platzhalter statt einer erfundenen Version.</summary>
    public const string FixedVersion = "x.y.z";

    private static bool _enabled;

    /// <summary>In der App beim Start mit <c>--screenshot</c> aufrufen.</summary>
    public static void Enable() => _enabled = true;

    public static bool IsActive =>
        _enabled || Environment.GetEnvironmentVariable(EnvironmentVariable) == "1";

    /// <summary>Zeitpunkt für die Anzeige.</summary>
    public static DateTime Time(DateTime real) => Time(real, IsActive);

    /// <summary>Versionsnummer für die Anzeige.</summary>
    public static string Version(string? real) => Version(real, IsActive);

    public static DateTime Time(DateTime real, bool active) => active ? FixedTime : real;

    public static string Version(string? real, bool active) => active ? FixedVersion : real ?? string.Empty;
}
