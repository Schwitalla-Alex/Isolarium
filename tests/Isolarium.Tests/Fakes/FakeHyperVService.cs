using System.IO;
using Isolarium.Core;
using Isolarium.Core.Models;
using Isolarium.Core.Services;

namespace Isolarium.Tests.Fakes;

/// <summary>
/// Attrappe von <see cref="IHyperVService"/>: hält VMs und Checkpoints im Speicher und
/// protokolliert alle Aufrufe. Greift nie auf das echte Hyper-V zu.
/// </summary>
internal sealed class FakeHyperVService : IHyperVService
{
    public List<VirtualMachineInfo> Vms { get; } = [];
    public List<CheckpointInfo> Checkpoints { get; } = [];
    public List<VirtualSwitchInfo> Switches { get; } = [new(Guid.NewGuid(), "Default Switch", "Internal")];
    public Dictionary<Guid, List<string>> DiskFiles { get; } = [];
    public List<string> Calls { get; } = [];

    /// <summary>Wenn gesetzt, wirft der nächste Aufruf diese Ausnahme.</summary>
    public HyperVException? NextError { get; set; }

    public HostInfo Host { get; set; } = new()
    {
        ComputerName = "TESTHOST",
        VirtualMachinePath = @"D:\Hyper-V",
        VirtualHardDiskPath = @"D:\Hyper-V\Disks",
        LogicalProcessorCount = 8,
        MemoryCapacityBytes = 32L * 1024 * 1024 * 1024,
    };

    public VirtualMachineInfo AddVm(string name, VmState state = VmState.Off)
    {
        var vm = new VirtualMachineInfo { Id = Guid.NewGuid(), Name = name, State = state, Generation = 2, ProcessorCount = 2 };
        Vms.Add(vm);
        return vm;
    }

    public void SetState(Guid id, VmState state)
    {
        var i = Vms.FindIndex(v => v.Id == id);
        Vms[i] = Vms[i] with { State = state };
    }

    private Task Do(string call, Action? effect = null)
    {
        Calls.Add(call);
        if (NextError is { } error)
        {
            NextError = null;
            return Task.FromException(error);
        }
        effect?.Invoke();
        return Task.CompletedTask;
    }

    private async Task<T> Get<T>(string call, Func<T> value)
    {
        await Do(call);
        return value();
    }

    public Task<HostInfo> GetHostInfoAsync(CancellationToken ct = default) => Get("GetHostInfo", () => Host);

    public Task<IReadOnlyList<VirtualMachineInfo>> GetVirtualMachinesAsync(CancellationToken ct = default) =>
        Get<IReadOnlyList<VirtualMachineInfo>>("GetVirtualMachines", () => Vms.OrderBy(v => v.Name).ToList());

    public Task<IReadOnlyList<VirtualSwitchInfo>> GetSwitchesAsync(CancellationToken ct = default) =>
        Get<IReadOnlyList<VirtualSwitchInfo>>("GetSwitches", () => Switches.ToList());

    public Task StartAsync(Guid vmId, CancellationToken ct = default) => Do($"Start:{vmId}", () => SetState(vmId, VmState.Running));
    public Task ShutDownAsync(Guid vmId, CancellationToken ct = default) => Do($"ShutDown:{vmId}", () => SetState(vmId, VmState.Off));
    public Task TurnOffAsync(Guid vmId, CancellationToken ct = default) => Do($"TurnOff:{vmId}", () => SetState(vmId, VmState.Off));
    public Task PauseAsync(Guid vmId, CancellationToken ct = default) => Do($"Pause:{vmId}", () => SetState(vmId, VmState.Paused));
    public Task ResumeAsync(Guid vmId, CancellationToken ct = default) => Do($"Resume:{vmId}", () => SetState(vmId, VmState.Running));

    public NewVmRequest? LastCreateRequest { get; private set; }

    public async Task<VirtualMachineInfo> CreateVirtualMachineAsync(NewVmRequest request, CancellationToken ct = default)
    {
        LastCreateRequest = request;
        await Do($"Create:{request.Name}");
        return AddVm(request.Name);
    }

    public Task<IReadOnlyList<string>> GetDiskFilesAsync(Guid vmId, CancellationToken ct = default) =>
        Get<IReadOnlyList<string>>($"GetDiskFiles:{vmId}", () => DiskFiles.GetValueOrDefault(vmId) ?? []);

    public async Task<DeleteVmResult> DeleteVirtualMachineAsync(Guid vmId, bool deleteDiskFiles, CancellationToken ct = default)
    {
        await Do($"Delete:{vmId}:{deleteDiskFiles}", () => Vms.RemoveAll(v => v.Id == vmId));
        return deleteDiskFiles ? new DeleteVmResult(DiskFiles.GetValueOrDefault(vmId) ?? [], []) : DeleteVmResult.Empty;
    }

    public Task<IReadOnlyList<CheckpointInfo>> GetCheckpointsAsync(Guid vmId, CancellationToken ct = default) =>
        Get<IReadOnlyList<CheckpointInfo>>($"GetCheckpoints:{vmId}", () => Checkpoints.Where(c => c.VmId == vmId).ToList());

    public Task CreateCheckpointAsync(Guid vmId, string name, CancellationToken ct = default) =>
        Do($"CreateCheckpoint:{vmId}:{name}", () => Checkpoints.Add(new CheckpointInfo { Id = Guid.NewGuid(), Name = name, VmId = vmId, CreationTime = DateTime.Now }));

    public Task ApplyCheckpointAsync(Guid vmId, Guid checkpointId, CancellationToken ct = default) =>
        Do($"ApplyCheckpoint:{vmId}:{checkpointId}");

    public Task DeleteCheckpointAsync(Guid vmId, Guid checkpointId, CancellationToken ct = default) =>
        Do($"DeleteCheckpoint:{vmId}:{checkpointId}", () => Checkpoints.RemoveAll(c => c.Id == checkpointId));

    // ---------------------------------------------------------------- Umwandeln und Importieren

    /// <summary>Was „Convert-VHD“ tun soll (Standard: kleine Zieldatei anlegen).</summary>
    public Func<string, string, CancellationToken, Task> ConvertVhd { get; set; } = (_, target, _) =>
    {
        File.WriteAllBytes(target, [1, 2, 3]);
        return Task.CompletedTask;
    };

    public async Task ConvertVhdAsync(string sourcePath, string targetPath, CancellationToken ct = default)
    {
        await Do($"ConvertVhd:{sourcePath}->{targetPath}");
        await ConvertVhd(sourcePath, targetPath, ct);
    }

    public ImportPreview Preview { get; set; } = new() { Name = "TEST-Export", Id = Guid.NewGuid(), Generation = 2 };
    public List<ImportVmRequest> ImportRequests { get; } = [];

    public Task<ImportPreview> CompareImportAsync(ImportVmRequest request, CancellationToken ct = default)
    {
        ImportRequests.Add(request);
        return Get($"CompareImport:{request.Mode}", () => Preview);
    }

    public async Task<VirtualMachineInfo> ImportVirtualMachineAsync(ImportVmRequest request, CancellationToken ct = default)
    {
        ImportRequests.Add(request);
        await Do($"Import:{request.Mode}");
        return AddVm(request.NewName ?? Preview.Name);
    }
}
