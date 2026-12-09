using System.Reflection;
using System.Text.RegularExpressions;
using Isolarium.HyperV;

namespace Isolarium.Tests.HyperV;

/// <summary>Statische Prüfungen der PowerShell-Skripte (ohne sie auszuführen).</summary>
public sealed partial class HyperVScriptsTests
{
    /// <summary>HyperVScripts ist internal – per Reflection lesen.</summary>
    private static readonly Type ScriptsType = typeof(PowerShellHyperVService).Assembly.GetType("Isolarium.HyperV.HyperVScripts", throwOnError: true)!;

    public static TheoryData<string> Scripts()
    {
        var data = new TheoryData<string>();
        foreach (var field in ScriptsType.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)
                     .Where(f => f.IsLiteral && f.FieldType == typeof(string)))
            data.Add(field.Name);
        return data;
    }

    [GeneratedRegex(@"param\s*\((?<body>[^)]*)\)", RegexOptions.IgnoreCase)]
    private static partial Regex ParamBlock();

    [GeneratedRegex(@"\$(?<name>\w+)")]
    private static partial Regex Variable();

    /// <summary>
    /// PowerShell unterscheidet bei Variablen keine Groß-/Kleinschreibung: Eine Zuweisung an
    /// <c>$adapters</c> überschreibt den Parameter <c>$Adapters</c> (so geschehen beim Import).
    /// </summary>
    [Theory]
    [MemberData(nameof(Scripts))]
    public void KeineZuweisungUeberschreibtEinenParameter(string scriptName)
    {
        var script = (string)ScriptsType.GetField(scriptName, BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
        var match = ParamBlock().Match(script);
        if (!match.Success)
            return;
        var parameters = Variable().Matches(match.Groups["body"].Value).Select(m => m.Groups["name"].Value).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var body = script[(match.Index + match.Length)..];

        foreach (Match assignment in Regex.Matches(body, @"\$(?<name>\w+)\s*=[^=]"))
            Assert.False(parameters.Contains(assignment.Groups["name"].Value),
                $"{scriptName}: ${assignment.Groups["name"].Value} überschreibt einen Parameter (PowerShell unterscheidet keine Groß-/Kleinschreibung).");
    }

    [Theory]
    [InlineData("Fehler beim Ausführen des Vorgangs, da bereits ein virtueller Computer mit diesem Bezeichner vorhanden ist.", true)]
    [InlineData("The operation failed because a virtual machine with the same identifier already exists.", true)]
    [InlineData("Der Ethernet-Switch wurde nicht gefunden.", false)]
    public void DoppelteIdWirdErkannt(string message, bool expected) =>
        Assert.Equal(expected, Isolarium.App.Features.Migration.ViewModels.ImportVmViewModel.IsDuplicateIdError(message));
}
