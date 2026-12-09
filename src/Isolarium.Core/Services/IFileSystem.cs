namespace Isolarium.Core.Services;

/// <summary>Minimaler Dateisystemzugriff, damit die Validierung testbar bleibt.</summary>
public interface IFileSystem
{
    bool FileExists(string path);
    bool DirectoryExists(string path);

    /// <summary>
    /// True, wenn der aktuelle Benutzer im Ordner (bzw. im nächsten vorhandenen übergeordneten
    /// Ordner) Dateien anlegen darf.
    /// </summary>
    bool CanWriteTo(string folder);
}

/// <summary>Echtes Dateisystem.</summary>
public sealed class PhysicalFileSystem : IFileSystem
{
    public bool FileExists(string path) => File.Exists(path);
    public bool DirectoryExists(string path) => Directory.Exists(path);

    private readonly Dictionary<string, (bool Result, DateTime Time)> _writeCache = new(StringComparer.OrdinalIgnoreCase);

    public bool CanWriteTo(string folder)
    {
        // Nächsten vorhandenen Ordner suchen – Hyper-V legt fehlende Unterordner selbst an.
        var dir = folder;
        while (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            dir = Path.GetDirectoryName(dir);
        if (string.IsNullOrEmpty(dir))
            return false;

        lock (_writeCache)
        {
            if (_writeCache.TryGetValue(dir, out var cached) && DateTime.UtcNow - cached.Time < TimeSpan.FromSeconds(10))
                return cached.Result;
        }

        bool result;
        try
        {
            // Probedatei anlegen; sie wird beim Schließen sofort wieder gelöscht.
            using (new FileStream(Path.Combine(dir, $".hvm-schreibtest-{Guid.NewGuid():N}.tmp"),
                       FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose))
            {
            }
            result = true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or System.Security.SecurityException)
        {
            result = false;
        }

        lock (_writeCache)
            _writeCache[dir] = (result, DateTime.UtcNow);
        return result;
    }
}
