using Isolarium.Core.Services;

namespace Isolarium.Tests.Core;

/// <summary>Attrappe des Dateisystems: kennt nur die ausdrücklich angelegten Pfade.</summary>
internal sealed class FakeFileSystem : IFileSystem
{
    public HashSet<string> Files { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> Directories { get; } = new(StringComparer.OrdinalIgnoreCase) { @"C:\", @"D:\" };

    public bool FileExists(string path) => Files.Contains(path);
    public bool DirectoryExists(string path) => Directories.Contains(path);

    /// <summary>Ordner (und deren Unterordner), in denen der Benutzer nicht schreiben darf.</summary>
    public HashSet<string> ReadOnlyFolders { get; } = new(StringComparer.OrdinalIgnoreCase);

    public bool CanWriteTo(string folder) =>
        !ReadOnlyFolders.Any(r => folder.StartsWith(r, StringComparison.OrdinalIgnoreCase));
}
