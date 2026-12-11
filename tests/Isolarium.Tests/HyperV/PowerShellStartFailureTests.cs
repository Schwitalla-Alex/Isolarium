using System.Management.Automation.Runspaces;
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
