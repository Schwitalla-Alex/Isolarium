namespace Isolarium.Core;

/// <summary>
/// Zentrale Ordnernamen der Anwendung. Der Name „Isolarium“ steht nur hier, damit Datenordner
/// und Temp-Ordner nicht auseinanderlaufen.
/// </summary>
public static class AppDataPaths
{
    /// <summary>Name der Anwendung und ihrer Ordner.</summary>
    public const string AppName = "Isolarium";

    private static string LocalAppData =>
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    /// <summary>Datenordner: %LOCALAPPDATA%\Isolarium.</summary>
    public static string Root => Path.Combine(LocalAppData, AppName);

    /// <summary>Temporärer Ordner: %TEMP%\Isolarium.</summary>
    public static string TempRoot => Path.Combine(Path.GetTempPath(), AppName);

    /// <summary>Pfad unterhalb des Datenordners.</summary>
    public static string In(params string[] parts) => Path.Combine([Root, .. parts]);
}
