using System.Text.Json;
using Isolarium.Core.Localization;

namespace Isolarium.Core.Settings;

/// <summary>Allgemeine Einstellungen der App (heute nur die Oberflächensprache).</summary>
/// <param name="Language">„system“ (wie Windows) oder ein Kulturname wie „en“.</param>
public sealed record AppSettings(string Language = UiLanguage.SystemSetting);

/// <summary>
/// Speichert <see cref="AppSettings"/> in <c>%LOCALAPPDATA%\Isolarium\einstellungen.json</c>. Schreiben über eine
/// <c>.tmp</c>-Datei, damit ein Absturz nie eine halbe Datei hinterlässt; eine beschädigte Datei wird als
/// „.defekt“ beiseitegelegt (wie die Abbild-Liste), die App startet dann mit den Standardwerten.
/// </summary>
public sealed class AppSettingsStore(string file)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string DefaultFile => AppDataPaths.In("einstellungen.json");

    public string File { get; } = file;

    public AppSettings Load()
    {
        if (!System.IO.File.Exists(File))
            return new AppSettings();
        try
        {
            var settings = JsonSerializer.Deserialize<AppSettings>(System.IO.File.ReadAllText(File), JsonOptions);
            return settings is null || string.IsNullOrWhiteSpace(settings.Language)
                ? new AppSettings()
                : settings with { Language = settings.Language.Trim() };
        }
        catch (JsonException)
        {
            System.IO.File.Move(File, File + ".defekt", overwrite: true);
            return new AppSettings();
        }
        catch (IOException)
        {
            return new AppSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(File)!);
        var temp = File + ".tmp";
        System.IO.File.WriteAllText(temp, JsonSerializer.Serialize(settings, JsonOptions));
        System.IO.File.Move(temp, File, overwrite: true);
    }
}
