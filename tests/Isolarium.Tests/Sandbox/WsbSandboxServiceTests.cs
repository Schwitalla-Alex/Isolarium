using Isolarium.Sandbox;

namespace Isolarium.Tests.Sandbox;

public class WsbSandboxServiceTests
{
    private readonly FakeProcessRunner _runner = new();
    private static readonly SandboxSettings Settings = new() { Shares = [new SandboxShare { Path = @"D:\Test" }] };

    [Fact]
    public async Task Start_FragtVorherAb_StartetUndOeffnetFenster()
    {
        var svc = new WsbSandboxService(_runner);

        await svc.StartAsync(Settings);

        Assert.Equal(["list", "start", "connect"], _runner.Calls.Select(c => c[0]));
        var start = _runner.Calls[1];
        Assert.Equal(["start", "--raw", "--config"], start.Take(3));
        Assert.Contains(@"<HostFolder>D:\Test</HostFolder>", start[3]);
        Assert.Equal(["connect", "--id", "e415c805-45d1-48e0-b23f-ed7e02eeecfe"], _runner.Calls[2]);
    }

    [Fact]
    public async Task Start_WennSchonEineLaeuft_VerstaendlicheMeldung_OhneStartversuch()
    {
        _runner.SetRunning("abc");
        var svc = new WsbSandboxService(_runner);

        var ex = await Assert.ThrowsAsync<SandboxException>(() => svc.StartAsync(Settings));

        Assert.Equal(WsbSandboxService.AlreadyRunningMessage, ex.Message);
        Assert.DoesNotContain(_runner.Calls, c => c[0] == "start");
    }

    [Fact]
    public async Task Start_WsbMeldetEinzelinstanz_WirdAlsLaeuftBereitsGemeldet()
    {
        _runner.Responses["start"] = new(246, "Anwendung kann nicht mehrfach ausgeführt werden. (0x800401F6 (CO_E_APPSINGLEUSE))", "");
        var svc = new WsbSandboxService(_runner);

        var ex = await Assert.ThrowsAsync<SandboxException>(() => svc.StartAsync(Settings));

        Assert.Equal(WsbSandboxService.AlreadyRunningMessage, ex.Message);
    }

    [Fact]
    public async Task Start_AndererFehler_MitDetails()
    {
        _runner.Responses["start"] = new(64, "Die Konfigurationsdatei war ungültig.", "");
        var svc = new WsbSandboxService(_runner);

        var ex = await Assert.ThrowsAsync<SandboxException>(() => svc.StartAsync(Settings));

        Assert.Equal("Die Windows Sandbox konnte nicht gestartet werden.", ex.Message);
        Assert.Contains("Exitcode 64", ex.TechnicalDetails);
        Assert.Contains("ungültig", ex.TechnicalDetails);
    }

    [Fact]
    public async Task Status_LaeuftMitUndOhneFenster()
    {
        var svc = new WsbSandboxService(_runner);
        Assert.False((await svc.GetStatusAsync()).IsRunning);

        _runner.SetRunning("abc");
        var ohneFenster = await svc.GetStatusAsync();
        Assert.True(ohneFenster.IsRunning);
        Assert.Equal("abc", ohneFenster.Id);
        Assert.False(ohneFenster.IsWindowOpen);

        _runner.RunningProcesses.Add(WsbSandboxService.WindowProcess);
        Assert.True((await svc.GetStatusAsync()).IsWindowOpen);
    }

    [Fact]
    public async Task Beenden_UndFensterOeffnen_UeberDieId()
    {
        var svc = new WsbSandboxService(_runner);

        await svc.StopAsync("abc");
        await svc.ConnectAsync("abc");

        Assert.Equal(["stop", "--id", "abc"], _runner.Calls[0]);
        Assert.Equal(["connect", "--id", "abc"], _runner.Calls[1]);
    }

    [Fact]
    public async Task OhneWsb_ErsatzwegUeberWsbDatei()
    {
        _runner.Executables.Clear();
        _runner.Executables.Add("WindowsSandbox.exe");
        var svc = new WsbSandboxService(_runner);
        Assert.Equal(SandboxAvailability.WsbFileOnly, svc.Availability);

        await svc.StartAsync(Settings);

        Assert.Empty(_runner.Calls);
        var file = Assert.Single(_runner.OpenedFiles);
        Assert.EndsWith(".wsb", file);
        Assert.Contains(@"<HostFolder>D:\Test</HostFolder>", _runner.TempFiles[file]);
    }

    [Fact]
    public async Task OhneWsb_LaufendeSandboxUeberProzessErkannt()
    {
        _runner.Executables.Clear();
        _runner.Executables.Add("WindowsSandbox.exe");
        _runner.RunningProcesses.Add(WsbSandboxService.RunningProcess);
        var svc = new WsbSandboxService(_runner);

        var status = await svc.GetStatusAsync();
        Assert.True(status.IsRunning);
        await Assert.ThrowsAsync<SandboxException>(() => svc.StartAsync(Settings));
        Assert.Empty(_runner.OpenedFiles);
    }

    [Fact]
    public async Task NichtInstalliert_VerstaendlicheMeldung()
    {
        _runner.Executables.Clear();
        var svc = new WsbSandboxService(_runner);

        Assert.Equal(SandboxAvailability.NotInstalled, svc.Availability);
        var ex = await Assert.ThrowsAsync<SandboxException>(() => svc.StartAsync(Settings));
        Assert.Contains("nicht installiert", ex.Message);
    }

    [Theory]
    [InlineData("""{ "WindowsSandboxEnvironments": [] }""", 0)]
    [InlineData("""{ "WindowsSandboxEnvironments": [ { "Id": "a" }, { "Id": "b" } ] }""", 2)]
    [InlineData("kein JSON", 0)]
    public void Liste_WirdGelesen(string json, int count) =>
        Assert.Equal(count, WsbSandboxService.ParseListIds(json).Count);
}
