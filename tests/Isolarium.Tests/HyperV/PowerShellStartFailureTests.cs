using System.IO;
using System.Management.Automation.Runspaces;
using Isolarium.Core;
using Isolarium.HyperV;
using Microsoft.PowerShell;

namespace Isolarium.Tests.HyperV;

/// <summary>
/// Ohne Hyper-V (z. B. in der Windows Sandbox) scheitert schon das Laden des Hyper-V-Moduls beim Öffnen des
/// Runspace-Pools. Die Meldung muss das sagen, nicht „Die eingebettete PowerShell konnte nicht gestartet werden“.
/// </summary>
public sealed class PowerShellStartFailureTests
{
    private const string Context = "Die Liste der virtuellen Maschinen konnte nicht gelesen werden.";

    [Fact]
    public void FehlendesModul_BeimOeffnen_WirdErkannt()
    {
        // Gleicher Aufbau wie im PowerShellRunner (ErrorActionPreference = Stop macht den Modulfehler erst
        // abbrechend), nur mit einem Modul, das es sicher nicht gibt – läuft also ohne Hyper-V.
        var state = InitialSessionState.CreateDefault2();
        state.ExecutionPolicy = ExecutionPolicy.Bypass;
        state.ImportPSModule("Isolarium-Test-ModulGibtEsNicht");
        state.Variables.Add(new SessionStateVariableEntry("ErrorActionPreference", System.Management.Automation.ActionPreference.Stop, ""));
        using var pool = RunspaceFactory.CreateRunspacePool(state);

        var ex = Record.Exception(pool.Open);

        Assert.NotNull(ex);
        var failure = PowerShellRunner.StartFailure(Context, ex);
        Assert.Contains(HyperVErrorTranslator.ModuleMissing, failure.Message);
        Assert.StartsWith(Context, failure.Message);
    }

    /// <summary>
    /// Echter Runner ohne Modul: verständliche Meldung, und Entsorgen klappt. Dass dabei kein Runspace-Thread übrig
    /// bleibt (die App lief sonst nach dem Schließen weiter), prüft der UI-Smoke-Test auf dem CI-Runner ohne Hyper-V –
    /// im Test ist der Thread nicht zuverlässig zu sehen.
    /// </summary>
    [Fact]
    public async Task Runner_OhneModul_MeldetModulFehltUndLaesstSichEntsorgen()
    {
        using var runner = new PowerShellRunner(module: "Isolarium-Test-ModulGibtEsNicht");

        var ex = await Assert.ThrowsAsync<HyperVException>(() => runner.InvokeAsync("1", null, Context));

        Assert.Contains(HyperVErrorTranslator.ModuleMissing, ex.Message);
    }

    [Fact]
    public void ModulPruefung_FindetModulImPSModulePath_UndMeldetFehlendes()
    {
        var root = Path.Combine(Path.GetTempPath(), "IsolariumTests-Module-" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(Path.Combine(root, "Isolarium-Test-Modul"));
        var old = Environment.GetEnvironmentVariable("PSModulePath");
        try
        {
            Environment.SetEnvironmentVariable("PSModulePath", root + ";" + old);
            Assert.True(PowerShellRunner.IsModuleInstalled("Isolarium-Test-Modul"));
            Assert.False(PowerShellRunner.IsModuleInstalled("Isolarium-Test-ModulGibtEsNicht"));
        }
        finally
        {
            Environment.SetEnvironmentVariable("PSModulePath", old);
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void FehlendesModul_AuchAlsInnereAusnahme_WirdErkannt()
    {
        var ex = new InvalidOperationException("außen", new RunspaceOpenModuleLoadException("Hyper-V"));

        Assert.Contains(HyperVErrorTranslator.ModuleMissing, PowerShellRunner.StartFailure(Context, ex).Message);
    }

    [Fact]
    public void AndererFehler_BleibtBeiPowerShellStart()
    {
        var failure = PowerShellRunner.StartFailure(Context, new InvalidOperationException("kaputt"));

        Assert.DoesNotContain(HyperVErrorTranslator.ModuleMissing, failure.Message);
        Assert.StartsWith(Context, failure.Message);
        Assert.Equal("kaputt", failure.TechnicalDetails);
    }
}
