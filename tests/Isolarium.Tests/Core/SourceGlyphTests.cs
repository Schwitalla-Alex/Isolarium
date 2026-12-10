using System.IO;
using System.Linq;

namespace Isolarium.Tests.Core;

/// <summary>
/// Symbole der Schrift Segoe Fluent Icons liegen im Unicode-Bereich für private Nutzung (U+E000–U+F8FF) und sind im
/// Editor unsichtbar. Im Quelltext stehen sie deshalb immer als Escape (C# <c>"\uE719"</c>, XAML <c>&amp;#xE719;</c>) –
/// sonst lassen sie sich weder lesen noch prüfen, und Werkzeuge verlieren sie beim Bearbeiten (siehe CLAUDE.md).
/// </summary>
public class SourceGlyphTests
{
    [Fact]
    public void Quelltext_EnthaeltSymboleNurAlsEscape()
    {
        var root = RepositoryRoot.Path;
        var funde = new[] { "src", "tests" }
            .SelectMany(dir => Directory.EnumerateFiles(Path.Combine(root, dir), "*", SearchOption.AllDirectories))
            .Where(f => f.EndsWith(".cs") || f.EndsWith(".xaml") || f.EndsWith(".resx"))
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                        && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
            .SelectMany(f => File.ReadAllLines(f).Select((zeile, i) => (f, i, zeile)))
            .Where(t => t.zeile.Any(c => c is >= '\uE000' and <= '\uF8FF'))
            .Select(t => $"{Path.GetRelativePath(root, t.f)}:{t.i + 1}")
            .ToList();

        Assert.True(funde.Count == 0, "Symbol als Zeichen statt als Escape:\n" + string.Join("\n", funde));
    }
}
