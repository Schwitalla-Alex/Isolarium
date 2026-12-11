using System.IO;
using System.Management.Automation;
using System.Management.Automation.Language;
using System.Management.Automation.Runspaces;
using System.Reflection;
using Isolarium.HyperV;

namespace Isolarium.Tests.HyperV;

/// <summary>
/// Eingebaute Module des eingebetteten PowerShell 7: Das NuGet-Paket legt sie unter runtimes\win\lib\net10.0\Modules ab,
/// PowerShell sucht sie unter $PSHOME\Modules. Ohne Kopie fehlten Select-Object, Sort-Object, ConvertTo-Json und
/// Get-WinEvent („Neue VM“ der Generation 1 mit ISO brach ab). Die Tests öffnen Runspaces ohne das Hyper-V-Modul –
/// sie laufen also auch ohne Hyper-V (CI).
/// </summary>
public sealed class PowerShellModulesTests
{
    private static readonly Type ScriptsType = typeof(PowerShellHyperVService).Assembly.GetType("Isolarium.HyperV.HyperVScripts", throwOnError: true)!;

    [Theory]
    [InlineData("Microsoft.PowerShell.Utility")]
    [InlineData("Microsoft.PowerShell.Management")]
    [InlineData("Microsoft.PowerShell.Diagnostics")]
    [InlineData("Microsoft.PowerShell.Security")]
    [InlineData("CimCmdlets")]
    public void EingebauteModule_LiegenUnterPsHome(string module) =>
        Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, "Modules", module, module + ".psd1")),
            $"Modules\\{module}\\{module}.psd1 fehlt neben der Anwendung.");

    [Fact]
    public void BefehleDerEingebautenModule_Laufen()
    {
        var result = Run("""
            $sorted = 3, 1, 2 | Sort-Object | Select-Object -First 2
            ($sorted -join ',') + '|' + (@{ a = 1 } | ConvertTo-Json -Compress) + '|' + [bool](Get-Command Get-WinEvent)
            """);
        Assert.Equal("1,2|{\"a\":1}|True", result);
    }

    /// <summary>
    /// Jeder Befehl in den Skripten und Hilfsfunktionen muss im eingebetteten PowerShell auffindbar sein – außer den
    /// Hyper-V-Cmdlets (Substantiv beginnt mit „VM“ bzw. „VHD“; das Modul fehlt in der CI) und den eigenen Hvm-Funktionen.
    /// </summary>
    [Fact]
    public void AlleBefehleDerSkripte_SindAuffindbar()
    {
        var functions = ((IEnumerable<SessionStateFunctionEntry>)ScriptsType.GetProperty("Functions")!.GetValue(null)!).ToList();
        var ownNames = functions.Select(f => f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var sources = ScriptsType.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (f.Name, Text: (string)f.GetValue(null)!))
            .Concat(functions.Select(f => (f.Name, Text: f.Definition)));

        var commands = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, text) in sources)
        {
            var ast = Parser.ParseInput(text, out _, out var errors);
            Assert.True(errors.Length == 0, $"{name}: {string.Join("; ", errors.Select(e => e.Message))}");
            foreach (var function in ast.FindAll(a => a is FunctionDefinitionAst, searchNestedScriptBlocks: true).Cast<FunctionDefinitionAst>())
                ownNames.Add(function.Name);
            foreach (var command in ast.FindAll(a => a is CommandAst, searchNestedScriptBlocks: true).Cast<CommandAst>())
                if (command.GetCommandName() is { } commandName && !ownNames.Contains(commandName) && !IsHyperVCmdlet(commandName))
                    commands.Add(commandName);
        }

        Assert.NotEmpty(commands);
        var missing = Run("""
            param([string[]]$Names)
            ($Names | Where-Object { -not (Get-Command $_ -ErrorAction SilentlyContinue) }) -join ', '
            """, commands.ToArray());
        Assert.True(missing == "", $"Nicht auffindbar: {missing}");
    }

    private static bool IsHyperVCmdlet(string name)
    {
        var dash = name.IndexOf('-');
        if (dash < 0)
            return false;
        var noun = name[(dash + 1)..];
        return noun.StartsWith("VM", StringComparison.OrdinalIgnoreCase) || noun.StartsWith("VHD", StringComparison.OrdinalIgnoreCase);
    }

    private static string Run(string script, string[]? names = null)
    {
        // Wie PowerShellRunner: ohne Bypass lehnt die Ausführungsrichtlinie die .ps1xml-Dateien der Module ab.
        var state = InitialSessionState.CreateDefault2();
        state.ExecutionPolicy = Microsoft.PowerShell.ExecutionPolicy.Bypass;
        using var runspace = RunspaceFactory.CreateRunspace(state);
        runspace.Open();
        using var ps = PowerShell.Create();
        ps.Runspace = runspace;
        ps.AddScript(script);
        if (names != null)
            ps.AddParameter("Names", names);
        var output = ps.Invoke();
        Assert.True(ps.Streams.Error.Count == 0, string.Join(Environment.NewLine, ps.Streams.Error));
        return string.Concat(output.Select(o => o?.ToString()));
    }
}
