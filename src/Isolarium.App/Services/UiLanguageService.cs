using System.Globalization;
using Isolarium.App.Resources;
using Isolarium.Core.Localization;
using Isolarium.Core.Settings;

namespace Isolarium.App.Services;

/// <summary>Eintrag der Sprachauswahl: gespeicherter Wert („system“, „en“ …) und Anzeigename.</summary>
public sealed record LanguageOption(string Setting, string DisplayName);

/// <summary>Oberflächensprache: lesen, umstellen und speichern.</summary>
public interface IUiLanguageService
{
    /// <summary>Gespeicherte Einstellung („system“ oder Kulturname).</summary>
    string Setting { get; }

    /// <summary>Sprache, in der die Oberfläche gerade erscheint.</summary>
    CultureInfo Current { get; }

    /// <summary>„Wie System (…)“ und jede vorhandene Sprache im eigenen Namen – in der aktuellen Sprache gebildet.</summary>
    IReadOnlyList<LanguageOption> Options { get; }

    /// <summary>Speichert die Einstellung und stellt sofort um; danach kommt <see cref="LanguageChanged"/>.</summary>
    void Change(string setting);

    event EventHandler? LanguageChanged;
}

/// <summary>
/// Umsetzung wie in StudyScope: beim Start <c>ISOLARIUM_UI_CULTURE</c> (Prüfungen) → Einstellung → Systemsprache →
/// Englisch (<see cref="UiLanguage.Resolve"/>). Die vorhandenen Sprachen ergeben sich aus den Satellitenordnern neben
/// der exe. Anders als in StudyScope setzt der Start die Kultur ausdrücklich (<see cref="UiLanguage.Apply"/>): Unter WPF trägt der
/// Ausführungskontext schon vor <c>OnStartup</c> eine fest gesetzte Kultur, eine bloße Vorgabe (<c>ApplyDefaults</c>) wirkte nie.
/// </summary>
public sealed class UiLanguageService : IUiLanguageService
{
    /// <summary>Name der App-Assembly; ihre Satellitenassemblies bestimmen die angebotenen Sprachen.</summary>
    public const string AppAssemblyName = "Isolarium";

    private readonly AppSettingsStore _store;
    private readonly IReadOnlyList<string> _available;
    private readonly CultureInfo _installed;
    private readonly Action<CultureInfo> _apply;

    /// <param name="apply">Setzt die Kultur (Standard <see cref="UiLanguage.Apply"/>; Tests ersetzen das, damit die Kultur
    /// anderer, gleichzeitig laufender Tests unberührt bleibt).</param>
    public UiLanguageService(AppSettingsStore store, IReadOnlyList<string> available, CultureInfo installed,
        Action<CultureInfo>? apply = null)
    {
        _store = store;
        _apply = apply ?? UiLanguage.Apply;
        _available = available;
        _installed = installed;
        Setting = store.Load().Language;
        Current = UiLanguage.Resolve(Setting, installed, available);
    }

    /// <summary>Dienst für die laufende App; setzt die Sprache, bevor irgendein Text gelesen wird.</summary>
    /// <param name="screenshotMode">Screenshot-Modus (<c>--screenshot</c>): „Wie System (…)“ nennt dann die erzwungene
    /// Sprache statt der echten Windows-Sprache, siehe <see cref="SystemLanguageFor"/>.</param>
    public static UiLanguageService CreateForApp(bool screenshotMode = false)
    {
        var available = UiLanguage.AvailableCultures(AppContext.BaseDirectory, AppAssemblyName);
        var forced = Environment.GetEnvironmentVariable(UiLanguage.OverrideVariable);
        var installed = SystemLanguageFor(forced, screenshotMode, CultureInfo.InstalledUICulture, available);
        var service = new UiLanguageService(new AppSettingsStore(AppSettingsStore.DefaultFile), available, installed);
        if (!string.IsNullOrWhiteSpace(forced))
            service.Current = UiLanguage.Resolve(forced, installed, available);
        UiLanguage.Apply(service.Current);
        return service;
    }

    /// <summary>
    /// Systemsprache für „Wie System (…)“. Im Screenshot-Modus mit erzwungener Sprache (<c>ISOLARIUM_UI_CULTURE</c>) gilt
    /// diese als Systemsprache: Sonst zeigte das englische Handbuch-Bild „As system (Deutsch)“ – die Windows-Sprache des
    /// Rechners, auf dem die Bilder entstanden. Sonst immer die echte Windows-Sprache.
    /// </summary>
    public static CultureInfo SystemLanguageFor(string? forced, bool screenshotMode, CultureInfo installed,
        IReadOnlyList<string> available) =>
        screenshotMode && !string.IsNullOrWhiteSpace(forced) ? UiLanguage.Resolve(forced, installed, available) : installed;

    public string Setting { get; private set; }

    public CultureInfo Current { get; private set; }

    public IReadOnlyList<LanguageOption> Options =>
    [
        new(UiLanguage.SystemSetting, Loc.Format(AppStrings.Language_System,
            ("language", UiLanguage.NativeName(LanguageOnly(UiLanguage.Resolve(null, _installed, _available)))))),
        .. _available.Select(c => new LanguageOption(c, UiLanguage.NativeName(c))),
    ];

    public event EventHandler? LanguageChanged;

    /// <summary>„de-DE“ → „de“: In „Wie System (…)“ steht nur die Sprache, nicht die Region.</summary>
    private static string LanguageOnly(CultureInfo culture) =>
        culture.IsNeutralCulture || string.IsNullOrEmpty(culture.Parent.Name) ? culture.Name : culture.Parent.Name;

    public void Change(string setting)
    {
        Setting = string.IsNullOrWhiteSpace(setting) ? UiLanguage.SystemSetting : setting.Trim();
        _store.Save(new AppSettings(Setting));
        Current = UiLanguage.Resolve(Setting, _installed, _available);
        _apply(Current);
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }
}
