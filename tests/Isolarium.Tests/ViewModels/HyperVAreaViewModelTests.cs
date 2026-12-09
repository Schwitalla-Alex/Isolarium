using Isolarium.App.Features.HyperV.Services;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.Core;
using Isolarium.Core.Models;
using Isolarium.Tests.Fakes;

namespace Isolarium.Tests.ViewModels;

public sealed class HyperVAreaViewModelTests : IDisposable
{
    private readonly OverviewTestContext _context = new();
    private readonly FakeHyperVService _hyperV;
    private readonly FakeDialogService _dialogs;
    private readonly FakeHyperVDialogService _hyperVDialogs;
    private readonly FakeConsoleLauncher _console;
    private readonly HyperVAreaViewModel _vm;

    public HyperVAreaViewModelTests()
    {
        _hyperV = _context.HyperV;
        _dialogs = _context.Dialogs;
        _hyperVDialogs = _context.HyperVDialogs;
        _console = _context.Console;
        _vm = _context.Vm;
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task VmAusSystemabbild_OeffnetNeueVmMitPfad_UndWaehltSieAus()
    {
        await _vm.ActivateAsync();
        _hyperVDialogs.NewVmName = "PC01-2026-12-08";

        await _vm.CreateVmFromSystemImageAsync(@"E:\Abbilder\PC01-2026-12-08.vhdx");

        Assert.Equal(@"E:\Abbilder\PC01-2026-12-08.vhdx", _hyperVDialogs.ShownSystemImagePath);
        Assert.Equal("PC01-2026-12-08", _vm.SelectedVm?.Name);
    }

    private async Task<VmItemViewModel> LoadAndSelect(string name)
    {
        await _vm.RefreshCommand.ExecuteAsync(null);
        var item = _vm.VirtualMachines.Single(v => v.Name == name);
        _vm.SelectedVm = item;
        await Task.Yield();
        return item;
    }

    [Fact]
    public async Task Aktualisieren_LaedtVmsSortiertNachName()
    {
        _hyperV.AddVm("TEST-B");
        _hyperV.AddVm("TEST-A");

        await _vm.RefreshCommand.ExecuteAsync(null);

        Assert.Equal(["TEST-A", "TEST-B"], _vm.VirtualMachines.Select(v => v.Name));
        Assert.False(_vm.ShowEmptyHint);
        Assert.NotNull(_vm.Host);
    }

    [Fact]
    public async Task Aktualisieren_BehaeltAuswahlUndUebernimmtNeuenStatus()
    {
        var info = _hyperV.AddVm("TEST-A");
        var item = await LoadAndSelect("TEST-A");

        _hyperV.SetState(info.Id, VmState.Running);
        await _vm.RefreshCommand.ExecuteAsync(null);

        Assert.Same(item, _vm.SelectedVm);
        Assert.Equal(VmState.Running, _vm.SelectedVm!.State);
    }

    [Fact]
    public async Task Aktualisieren_EntferntGeloeschteVmsUndHebtAuswahlAuf()
    {
        var info = _hyperV.AddVm("TEST-A");
        await LoadAndSelect("TEST-A");

        _hyperV.Vms.Remove(info);
        await _vm.RefreshCommand.ExecuteAsync(null);

        Assert.Empty(_vm.VirtualMachines);
        Assert.Null(_vm.SelectedVm);
        Assert.True(_vm.ShowEmptyHint);
    }

    [Fact]
    public async Task Fehler_WirdAlsHinweisAngezeigt()
    {
        _hyperV.NextError = new HyperVException("Zugriff verweigert.") { TechnicalDetails = "Details" };
        await _vm.RefreshCommand.ExecuteAsync(null);

        Assert.True(_vm.HasError);
        Assert.Equal("Zugriff verweigert.", _vm.ErrorMessage);
        Assert.Equal("Details", _vm.ErrorDetails);

        _vm.DismissErrorCommand.Execute(null);
        Assert.False(_vm.HasError);
        Assert.Null(_vm.ErrorDetails);
    }

    [Fact]
    public async Task Aktionen_SindJeNachStatusFreigegeben()
    {
        _hyperV.AddVm("TEST-Aus", VmState.Off);
        _hyperV.AddVm("TEST-An", VmState.Running);
        _hyperV.AddVm("TEST-Pause", VmState.Paused);

        await LoadAndSelect("TEST-Aus");
        Assert.True(_vm.StartCommand.CanExecute(null));
        Assert.False(_vm.ShutDownCommand.CanExecute(null));
        Assert.False(_vm.TurnOffCommand.CanExecute(null));
        Assert.False(_vm.PauseCommand.CanExecute(null));

        _vm.SelectedVm = _vm.VirtualMachines.Single(v => v.Name == "TEST-An");
        Assert.False(_vm.StartCommand.CanExecute(null));
        Assert.True(_vm.ShutDownCommand.CanExecute(null));
        Assert.True(_vm.TurnOffCommand.CanExecute(null));
        Assert.True(_vm.PauseCommand.CanExecute(null));
        Assert.False(_vm.ResumeCommand.CanExecute(null));

        _vm.SelectedVm = _vm.VirtualMachines.Single(v => v.Name == "TEST-Pause");
        Assert.True(_vm.ResumeCommand.CanExecute(null));
        Assert.False(_vm.PauseCommand.CanExecute(null));
    }

    [Fact]
    public void OhneAuswahl_SindVmAktionenGesperrt()
    {
        Assert.False(_vm.StartCommand.CanExecute(null));
        Assert.False(_vm.ConnectCommand.CanExecute(null));
        Assert.False(_vm.DeleteCommand.CanExecute(null));
        Assert.False(_vm.CreateCheckpointCommand.CanExecute(null));
    }

    [Fact]
    public async Task Starten_RuftDienstAufUndAktualisiertStatus()
    {
        var info = _hyperV.AddVm("TEST-A");
        await LoadAndSelect("TEST-A");

        await _vm.StartCommand.ExecuteAsync(null);

        Assert.Contains($"Start:{info.Id}", _hyperV.Calls);
        Assert.Equal(VmState.Running, _vm.SelectedVm!.State);
        Assert.False(_vm.SelectedVm.IsBusy);
    }

    [Fact]
    public async Task Starten_FehlerWirdAngezeigt()
    {
        _hyperV.AddVm("TEST-A");
        await LoadAndSelect("TEST-A");
        _hyperV.NextError = new HyperVException("Die VM konnte nicht gestartet werden. Nicht genügend Arbeitsspeicher.");

        await _vm.StartCommand.ExecuteAsync(null);

        Assert.StartsWith("Die VM konnte nicht gestartet werden.", _vm.ErrorMessage);
        Assert.False(_vm.SelectedVm!.IsBusy);
    }

    [Fact]
    public async Task Ausschalten_FragtNachUndTutNichtsBeiAbbruch()
    {
        var info = _hyperV.AddVm("TEST-A", VmState.Running);
        await LoadAndSelect("TEST-A");
        _dialogs.ConfirmAnswer = false;

        await _vm.TurnOffCommand.ExecuteAsync(null);

        Assert.Single(_dialogs.Confirmations);
        Assert.DoesNotContain($"TurnOff:{info.Id}", _hyperV.Calls);
    }

    [Fact]
    public async Task Verbinden_OeffnetKonsoleUeberVmId()
    {
        var info = _hyperV.AddVm("TEST-A");
        await LoadAndSelect("TEST-A");

        _vm.ConnectCommand.Execute(null);

        Assert.Equal([info.Id], _console.ConnectedIds);
    }

    [Fact]
    public void Bedienungshilfe_SinnvolleNamen()
    {
        var info = _hyperV.AddVm("TEST-A", VmState.Running);
        var item = new VmItemViewModel(info);
        Assert.Equal("TEST-A, Wird ausgeführt", item.AccessibleName);
        Assert.Equal(item.AccessibleName, item.ToString());

        var cp = new CheckpointInfo { Id = Guid.NewGuid(), Name = "Vorher", VmId = info.Id, CreationTime = new DateTime(2026, 12, 8, 11, 44, 0) };
        var cpItem = new CheckpointItemViewModel(cp, 0, isCurrent: true);
        Assert.StartsWith("Checkpoint Vorher, erstellt ", cpItem.AccessibleName);
        Assert.EndsWith("aktueller Stand der VM basiert hierauf", cpItem.AccessibleName);
        Assert.DoesNotContain("ViewModel", cpItem.ToString());
    }

    [Fact]
    public async Task Loeschen_OhneHaekchen_LoeschtKeineFestplatten()
    {
        var info = _hyperV.AddVm("TEST-A");
        _hyperV.DiskFiles[info.Id] = [@"D:\Hyper-V\TEST-A\Virtual Hard Disks\TEST-A.vhdx"];
        await LoadAndSelect("TEST-A");

        await _vm.DeleteCommand.ExecuteAsync(null);

        Assert.Contains($"Delete:{info.Id}:False", _hyperV.Calls);
        Assert.Equal(_hyperV.DiskFiles[info.Id], _hyperVDialogs.ShownDiskFiles);
        Assert.Empty(_vm.VirtualMachines);
    }

    [Fact]
    public async Task Loeschen_MitHaekchen_LoeschtFestplatten()
    {
        var info = _hyperV.AddVm("TEST-A");
        _hyperVDialogs.DeleteAnswer = new DeleteVmAnswer(DeleteDiskFiles: true);
        await LoadAndSelect("TEST-A");

        await _vm.DeleteCommand.ExecuteAsync(null);

        Assert.Contains($"Delete:{info.Id}:True", _hyperV.Calls);
    }

    [Fact]
    public async Task Loeschen_Abbrechen_LoeschtNichts()
    {
        var info = _hyperV.AddVm("TEST-A", VmState.Running);
        _hyperVDialogs.DeleteAnswer = null;
        await LoadAndSelect("TEST-A");

        await _vm.DeleteCommand.ExecuteAsync(null);

        Assert.True(_hyperVDialogs.ShownIsRunning);
        Assert.DoesNotContain(_hyperV.Calls, c => c.StartsWith("Delete:"));
        Assert.Single(_vm.VirtualMachines);
    }

    [Fact]
    public async Task NeueVm_WirdNachDemAnlegenAusgewaehlt()
    {
        _hyperVDialogs.NewVmName = "TEST-Neu";

        await _vm.NewVmCommand.ExecuteAsync(null);

        Assert.Equal("TEST-Neu", _vm.SelectedVm?.Name);
    }

    [Fact]
    public async Task Checkpoints_WerdenZurAuswahlGeladen()
    {
        var info = _hyperV.AddVm("TEST-A");
        _hyperV.Checkpoints.Add(new CheckpointInfo { Id = Guid.NewGuid(), Name = "Vorher", VmId = info.Id });
        await LoadAndSelect("TEST-A");

        Assert.Equal(["Vorher"], _vm.Checkpoints.Select(c => c.Name));
    }

    [Fact]
    public async Task Checkpoint_Erstellen_MitEingegebenemNamen()
    {
        var info = _hyperV.AddVm("TEST-A");
        await LoadAndSelect("TEST-A");
        _dialogs.TextAnswer = "  Vor Update  ";

        await _vm.CreateCheckpointCommand.ExecuteAsync(null);

        Assert.Contains($"CreateCheckpoint:{info.Id}:Vor Update", _hyperV.Calls);
        Assert.Equal(["Vor Update"], _vm.Checkpoints.Select(c => c.Name));
    }

    [Fact]
    public async Task Checkpoint_Erstellen_AbbruchTutNichts()
    {
        _hyperV.AddVm("TEST-A");
        await LoadAndSelect("TEST-A");
        _dialogs.TextAnswer = null;

        await _vm.CreateCheckpointCommand.ExecuteAsync(null);

        Assert.DoesNotContain(_hyperV.Calls, c => c.StartsWith("CreateCheckpoint"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Checkpoint_Anwenden_NurNachBestaetigung(bool confirmed)
    {
        var info = _hyperV.AddVm("TEST-A");
        var cp = new CheckpointInfo { Id = Guid.NewGuid(), Name = "Vorher", VmId = info.Id };
        _hyperV.Checkpoints.Add(cp);
        await LoadAndSelect("TEST-A");
        _vm.SelectedCheckpoint = _vm.Checkpoints.Single();
        _dialogs.ConfirmAnswer = confirmed;

        await _vm.ApplyCheckpointCommand.ExecuteAsync(null);

        Assert.Single(_dialogs.Confirmations);
        Assert.Equal(confirmed, _hyperV.Calls.Contains($"ApplyCheckpoint:{info.Id}:{cp.Id}"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Checkpoint_Loeschen_NurNachBestaetigung(bool confirmed)
    {
        var info = _hyperV.AddVm("TEST-A");
        var cp = new CheckpointInfo { Id = Guid.NewGuid(), Name = "Vorher", VmId = info.Id };
        _hyperV.Checkpoints.Add(cp);
        await LoadAndSelect("TEST-A");
        _vm.SelectedCheckpoint = _vm.Checkpoints.Single();
        _dialogs.ConfirmAnswer = confirmed;

        await _vm.DeleteCheckpointCommand.ExecuteAsync(null);

        Assert.Equal(confirmed, _hyperV.Calls.Contains($"DeleteCheckpoint:{info.Id}:{cp.Id}"));
        Assert.Equal(confirmed ? 0 : 1, _vm.Checkpoints.Count);
    }

    [Fact]
    public void CheckpointBaum_OrdnetKinderUnterEltern()
    {
        var vmId = Guid.NewGuid();
        var root = new CheckpointInfo { Id = Guid.NewGuid(), Name = "A", VmId = vmId, CreationTime = new DateTime(2026, 1, 1) };
        var child = new CheckpointInfo { Id = Guid.NewGuid(), Name = "B", VmId = vmId, ParentCheckpointId = root.Id, CreationTime = new DateTime(2026, 1, 2) };
        var other = new CheckpointInfo { Id = Guid.NewGuid(), Name = "C", VmId = vmId, CreationTime = new DateTime(2026, 1, 3) };

        var tree = CheckpointItemViewModel.BuildTree([other, child, root], currentId: child.Id);

        Assert.Equal(["A", "B", "C"], tree.Select(t => t.Name));
        Assert.Equal([0, 1, 0], tree.Select(t => t.Depth));
        Assert.True(tree[1].IsCurrent);
    }
}
