using System.IO;
using System.Text.RegularExpressions;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Knöpfe mit Symbol und Text (StackPanel als Inhalt) haben für Bildschirmleser und UI Automation keinen Namen – WPF
/// nimmt den Namen nur aus Text als Inhalt. Solche Knöpfe brauchen <c>AutomationProperties.Name</c> (so fehlten
/// „Erneut prüfen“ im Systemabbild und die Checkpoint-Knöpfe).
/// </summary>
public class AccessibleButtonNameTests
{
    private static readonly Regex ButtonWithPanel = new(@"<Button\b(?<attrs>[^>]*)>\s*<StackPanel\b", RegexOptions.Compiled);

    [Fact]
    public void KnoepfeMitSymbolUndText_HabenEinenNamen()
    {
        var src = Path.Combine(RepositoryRoot.Path, "src");
        var missing = (
            from file in Directory.EnumerateFiles(src, "*.xaml", SearchOption.AllDirectories)
            where !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                  && !file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
            let text = File.ReadAllText(file)
            from Match m in ButtonWithPanel.Matches(text)
            where !m.Groups["attrs"].Value.Contains("AutomationProperties.Name")
            select $"{Path.GetRelativePath(src, file)}:{text[..m.Index].Count(c => c == '\n') + 1}").ToList();

        Assert.True(missing.Count == 0, "Knopf ohne AutomationProperties.Name:\n" + string.Join("\n", missing));
    }
}
