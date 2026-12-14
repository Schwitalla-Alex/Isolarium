namespace Isolarium.Core;

/// <summary>Design der Oberfläche: wie Windows (Standard), hell oder dunkel.</summary>
public enum UiThemeChoice
{
    System,
    Light,
    Dark,
}

/// <summary>
/// Entwickler-Schalter für das Design: Die Umgebungsvariable <c>ISOLARIUM_THEME</c> (<c>Light</c> oder <c>Dark</c>)
/// erzwingt in App und Setup ein Design, unabhängig von der Windows-Einstellung – für einheitliche Bildschirmfotos
/// (Handbuch) und Prüfungen. Kein Eintrag in der Oberfläche, keine gespeicherte Einstellung (wie
/// <c>ISOLARIUM_UI_CULTURE</c>).
/// </summary>
public static class UiTheme
{
    public const string OverrideVariable = "ISOLARIUM_THEME";

    /// <summary>„Light“/„Dark“ (Groß-/Kleinschreibung egal, Leerzeichen erlaubt); alles andere heißt „wie Windows“.</summary>
    public static UiThemeChoice Parse(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "light" => UiThemeChoice.Light,
        "dark" => UiThemeChoice.Dark,
        _ => UiThemeChoice.System,
    };

    public static UiThemeChoice FromEnvironment() => Parse(Environment.GetEnvironmentVariable(OverrideVariable));
}
