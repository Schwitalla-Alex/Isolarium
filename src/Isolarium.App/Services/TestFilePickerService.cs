using System.IO;

namespace Isolarium.App.Services;

/// <summary>
/// Testzugang für Oberflächenprüfungen (nur in Debug-Builds registriert): Dialoge, die mit einer Datei- oder
/// Ordnerauswahl beginnen (Import, Übernahme), lassen sich ohne den Windows-Dateidialog öffnen – der zeigt die echten,
/// privaten Ordner des Benutzers. Ist <see cref="FileVariable"/> oder <see cref="FolderVariable"/> gesetzt, öffnet die
/// App keinen Dateidialog mehr: Die Auswahl liefert den vorgegebenen Pfad, wenn er unter %TEMP% liegt und existiert,
/// sonst „abgebrochen“ (null).
/// </summary>
public sealed class TestFilePickerService(string? file, string? folder, string tempRoot) : IFilePickerService
{
    public const string FileVariable = "ISOLARIUM_TEST_PICK_FILE";
    public const string FolderVariable = "ISOLARIUM_TEST_PICK_FOLDER";

    /// <summary>Testzugang aus den Umgebungsvariablen, null wenn keine gesetzt ist.</summary>
    public static TestFilePickerService? FromEnvironment()
    {
        var file = Environment.GetEnvironmentVariable(FileVariable);
        var folder = Environment.GetEnvironmentVariable(FolderVariable);
        return string.IsNullOrWhiteSpace(file) && string.IsNullOrWhiteSpace(folder)
            ? null
            : new TestFilePickerService(file, folder, Path.GetTempPath());
    }

    public string? PickFile(string title, string filter, string? initialPath) => Allowed(file, File.Exists);

    public string? PickFolder(string title, string? initialFolder) => Allowed(folder, Directory.Exists);

    /// <summary>Nur Pfade unter %TEMP%, die es gibt – nie echte Laufwerke oder Benutzerordner.</summary>
    private string? Allowed(string? path, Func<string, bool> exists)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;
        var full = Path.GetFullPath(path);
        var root = Path.GetFullPath(tempRoot).TrimEnd('\\') + '\\';
        return full.StartsWith(root, StringComparison.OrdinalIgnoreCase) && exists(full) ? full : null;
    }
}
