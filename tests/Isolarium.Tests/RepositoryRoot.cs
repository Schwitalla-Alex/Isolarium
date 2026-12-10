using System.IO;
namespace Isolarium.Tests;

/// <summary>Wurzel des Repositorys (Ordner mit Isolarium.slnx) für Tests, die Projektdateien nur lesen.</summary>
internal static class RepositoryRoot
{
    public static string Path { get; } = Find();

    private static string Find()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (File.Exists(System.IO.Path.Combine(dir.FullName, "Isolarium.slnx")))
                return dir.FullName;
        throw new InvalidOperationException("Isolarium.slnx nicht gefunden.");
    }
}
