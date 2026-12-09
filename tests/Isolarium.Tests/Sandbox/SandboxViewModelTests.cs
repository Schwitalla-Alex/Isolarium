using Isolarium.App.Features.Sandbox.Services;
using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.Sandbox;
using Isolarium.Tests.Core;
using Isolarium.Tests.Fakes;

namespace Isolarium.Tests.Sandbox;

/// <summary>Attrappe des Sandbox-Dienstes.</summary>
internal sealed class FakeSandboxService : ISandboxService
{
    public SandboxAvailability Availability { get; set; } = SandboxAvailability.Wsb;
    public SandboxStatus Status { get; set; } = SandboxStatus.NotRunning;
    public SandboxSettings? Started { get; private set; }
    public List<string> Stopped { get; } = [];
    public List<string> Connected { get; } = [];
    public SandboxException? StartError { get; set; }

    public Task<SandboxStatus> GetStatusAsync(CancellationToken cancellationToken = default) => Task.FromResult(Status);

    public Task StartAsync(SandboxSettings settings, CancellationToken cancellationToken = default)
    {
        if (StartError is not null) throw StartError;
        Started = settings;
        Status = new SandboxStatus(true, "id-1", true);
        return Task.CompletedTask;
    }

    public Task ConnectAsync(string id, CancellationToken cancellationToken = default)
    {
        Connected.Add(id);
        Status = Status with { IsWindowOpen = true };
        return Task.CompletedTask;
    }

    public Task StopAsync(string id, CancellationToken cancellationToken = default)
    {
        Stopped.Add(id);
        Status = SandboxStatus.NotRunning;
        return Task.CompletedTask;
    }
}

/// <summary>Attrappe des Profil-Dialogs: gibt zurück, was <see cref="Show"/> liefert (null = Abbrechen).</summary>
internal sealed class FakeSandboxDialogService : ISandboxDialogService
{
    public List<string?> Shown { get; } = [];
    public Func<string?, string?> Show { get; set; } = _ => null;
    public string? ShowProfileDialog(string? profileName) { Shown.Add(profileName); return Show(profileName); }
    public Func<string?> AddExisting { get; set; } = () => null;
    public string? AddExistingProfile() => AddExisting();
}

public class SandboxStatusViewModelTests
{
    private readonly FakeSandboxService _sandbox = new();
    private readonly FakeDialogService _dialogs = new();

    private SandboxStatusViewModel Create() => new(_sandbox, _dialogs);

    [Fact]
    public async Task Status_LaeuftOhneFenster_ZeigtHinweisUndFensterOeffnen()
    {
        _sandbox.Status = new SandboxStatus(true, "id-1", IsWindowOpen: false);
        var vm = Create();

        await vm.RefreshAsync();

        Assert.Equal("Windows Sandbox läuft im Hintergrund weiter – Fenster geschlossen", vm.StatusText);
        Assert.Contains("läuft im Hintergrund weiter", vm.HintText);
        Assert.True(vm.CanReopenWindow);
        Assert.True(vm.StopCommand.CanExecute(null));

        await vm.OpenWindowCommand.ExecuteAsync(null);
        Assert.Equal(["id-1"], _sandbox.Connected);
        Assert.Equal("Windows Sandbox läuft", vm.StatusText);
        Assert.Null(vm.HintText);
    }

    [Fact]
    public async Task KeineSandbox_NichtsAnzeigen_BeendenGesperrt()
    {
        var vm = Create();
        await vm.RefreshAsync();
        Assert.False(vm.Status.IsRunning);
        Assert.Equal("", vm.StatusText);
        Assert.False(vm.StopCommand.CanExecute(null));
    }

    [Fact]
    public async Task Beenden_NachRueckfrage()
    {
        _sandbox.Status = new SandboxStatus(true, "id-1", true);
        var vm = Create();
        await vm.RefreshAsync();

        _dialogs.ConfirmAnswer = false;
        await vm.StopCommand.ExecuteAsync(null);
        Assert.Empty(_sandbox.Stopped);

        _dialogs.ConfirmAnswer = true;
        await vm.StopCommand.ExecuteAsync(null);
        Assert.Equal(["id-1"], _sandbox.Stopped);
        Assert.False(vm.Status.IsRunning);
    }
}
