using System.Management.Automation;
using Isolarium.Core.Models;
using Isolarium.Core.Services;

namespace Isolarium.HyperV;

/// <summary>Hyper-V-Zugriff über die Hyper-V-Cmdlets im eingebetteten PowerShell 7.</summary>
public sealed class PowerShellHyperVService : IHyperVService, IDisposable
{
    private readonly PowerShellRunner _runner = new(HyperVScripts.Functions);

    /// <summary>Lädt PowerShell und das Hyper-V-Modul vorab im Hintergrund.</summary>
    public Task WarmUpAsync() => _runner.WarmUpAsync();

    public async Task<HostInfo> GetHostInfoAsync(CancellationToken cancellationToken = default)
    {
        var result = await RunAsync(HyperVScripts.GetHostInfo, null,
            "Die Angaben zum Hyper-V-Host konnten nicht gelesen werden.", cancellationToken);
        var host = result.FirstOrDefault() ?? throw new Core.HyperVException(
            "Die Angaben zum Hyper-V-Host konnten nicht gelesen werden. Hyper-V hat keine Daten geliefert.");

        return new HostInfo
        {
            ComputerName = host.GetString("ComputerName"),
            VirtualMachinePath = host.GetString("VirtualMachinePath"),
            VirtualHardDiskPath = host.GetString("VirtualHardDiskPath"),
            LogicalProcessorCount = host.Get<int>("LogicalProcessorCount"),
            MemoryCapacityBytes = host.Get<long>("MemoryCapacity"),
        };
    }

    public async Task<IReadOnlyList<VirtualMachineInfo>> GetVirtualMachinesAsync(CancellationToken cancellationToken = default)
    {
        var result = await RunAsync(HyperVScripts.GetVirtualMachines, null,
            "Die Liste der virtuellen Maschinen konnte nicht gelesen werden.", cancellationToken);
        return result.Select(ToVmInfo).OrderBy(v => v.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public async Task<IReadOnlyList<VirtualSwitchInfo>> GetSwitchesAsync(CancellationToken cancellationToken = default)
    {
        var result = await RunAsync(HyperVScripts.GetSwitches, null,
            "Die virtuellen Switches konnten nicht gelesen werden.", cancellationToken);
        return result
            .Select(s => new VirtualSwitchInfo(s.Get<Guid>("Id"), s.GetString("Name"), s.GetString("SwitchType")))
            .OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public Task StartAsync(Guid vmId, CancellationToken cancellationToken = default) =>
        RunForVmAsync(HyperVScripts.Start, vmId, "Die VM konnte nicht gestartet werden.", cancellationToken);

    public Task ShutDownAsync(Guid vmId, CancellationToken cancellationToken = default) =>
        RunForVmAsync(HyperVScripts.ShutDown, vmId, "Die VM konnte nicht heruntergefahren werden.", cancellationToken);

    public Task TurnOffAsync(Guid vmId, CancellationToken cancellationToken = default) =>
        RunForVmAsync(HyperVScripts.TurnOff, vmId, "Die VM konnte nicht ausgeschaltet werden.", cancellationToken);

    public Task PauseAsync(Guid vmId, CancellationToken cancellationToken = default) =>
        RunForVmAsync(HyperVScripts.Pause, vmId, "Die VM konnte nicht angehalten werden.", cancellationToken);

    public Task ResumeAsync(Guid vmId, CancellationToken cancellationToken = default) =>
        RunForVmAsync(HyperVScripts.Resume, vmId, "Die VM konnte nicht fortgesetzt werden.", cancellationToken);

    public async Task<VirtualMachineInfo> CreateVirtualMachineAsync(NewVmRequest request, CancellationToken cancellationToken = default)
    {
        var parameters = new Dictionary<string, object?>
        {
            ["Name"] = request.Name,
            ["Path"] = request.UseHostDefaultLocation ? null : request.Path,
            ["Generation"] = request.Generation,
            ["MemoryStartupBytes"] = request.MemoryStartupMB * NewVmRequest.MegaByte,
            ["DynamicMemory"] = request.DynamicMemory,
            ["MemoryMinimumBytes"] = request.MemoryMinimumMB * NewVmRequest.MegaByte,
            ["MemoryMaximumBytes"] = request.MemoryMaximumMB * NewVmRequest.MegaByte,
            ["ProcessorCount"] = request.ProcessorCount,
            ["DiskMode"] = request.DiskMode.ToString(),
            ["NewVhdPath"] = request.DiskMode == DiskMode.New ? request.GetNewDiskPath() : null,
            ["NewVhdSizeBytes"] = request.NewDiskSizeGB * NewVmRequest.GigaByte,
            ["ExistingVhdPath"] = request.ExistingDiskPath,
            ["SwitchName"] = request.NoNetworkAdapter ? null : request.SwitchName,
            ["NoNetworkAdapter"] = request.NoNetworkAdapter,
            ["IsoPath"] = request.InstallFromIso ? request.IsoPath : null,
            ["SecureBoot"] = request.SecureBoot,
            ["SecureBootTemplate"] = request.SecureBootTemplate switch
            {
                SecureBootTemplate.UefiCertificateAuthority => "MicrosoftUEFICertificateAuthority",
                _ => "MicrosoftWindows",
            },
            ["EnableTpm"] = request.Generation == 2 && request.EnableTpm,
            ["AutomaticCheckpoints"] = request.AutomaticCheckpoints,
            ["AdditionalVhdPaths"] = request.DiskMode == DiskMode.Existing ? request.AdditionalDiskPaths.ToArray() : Array.Empty<string>(),
        };

        var result = await RunAsync(HyperVScripts.CreateVm, parameters,
            $"Die VM „{request.Name}“ konnte nicht angelegt werden.", cancellationToken);
        return ToVmInfo(result.Last());
    }

    public async Task<IReadOnlyList<string>> GetDiskFilesAsync(Guid vmId, CancellationToken cancellationToken = default)
    {
        var result = await RunAsync(HyperVScripts.GetDiskFiles, new Dictionary<string, object?> { ["Id"] = vmId },
            "Die Festplatten der VM konnten nicht ermittelt werden.", cancellationToken);
        return result.Select(r => r.BaseObject?.ToString() ?? "").Where(p => p.Length > 0).ToList();
    }

    public async Task<DeleteVmResult> DeleteVirtualMachineAsync(Guid vmId, bool deleteDiskFiles, CancellationToken cancellationToken = default)
    {
        var parameters = new Dictionary<string, object?> { ["Id"] = vmId, ["DeleteDiskFiles"] = deleteDiskFiles };
        var result = await RunAsync(HyperVScripts.DeleteVm, parameters, "Die VM konnte nicht gelöscht werden.", cancellationToken);
        var summary = result.LastOrDefault();
        return summary is null
            ? DeleteVmResult.Empty
            : new DeleteVmResult(summary.GetStringList("Deleted"), summary.GetStringList("Failed"));
    }

    public async Task<IReadOnlyList<CheckpointInfo>> GetCheckpointsAsync(Guid vmId, CancellationToken cancellationToken = default)
    {
        var result = await RunAsync(HyperVScripts.GetCheckpoints, new Dictionary<string, object?> { ["Id"] = vmId },
            "Die Checkpoints konnten nicht gelesen werden.", cancellationToken);
        return result
            .Select(c => new CheckpointInfo
            {
                Id = c.Get<Guid>("Id"),
                Name = c.GetString("Name"),
                VmId = vmId,
                CreationTime = c.Get<DateTime>("CreationTime"),
                ParentCheckpointId = NullIfEmpty(c.Get<Guid?>("ParentSnapshotId")),
                CheckpointType = c.Get<string>("SnapshotType"),
            })
            .OrderBy(c => c.CreationTime)
            .ToList();
    }

    public Task CreateCheckpointAsync(Guid vmId, string name, CancellationToken cancellationToken = default) =>
        RunAsync(HyperVScripts.CreateCheckpoint, new Dictionary<string, object?> { ["Id"] = vmId, ["Name"] = name },
            $"Der Checkpoint „{name}“ konnte nicht erstellt werden.", cancellationToken);

    public Task ApplyCheckpointAsync(Guid vmId, Guid checkpointId, CancellationToken cancellationToken = default) =>
        RunAsync(HyperVScripts.ApplyCheckpoint, new Dictionary<string, object?> { ["Id"] = vmId, ["CheckpointId"] = checkpointId },
            "Der Checkpoint konnte nicht angewendet werden.", cancellationToken);

    public Task DeleteCheckpointAsync(Guid vmId, Guid checkpointId, CancellationToken cancellationToken = default) =>
        RunAsync(HyperVScripts.DeleteCheckpoint, new Dictionary<string, object?> { ["Id"] = vmId, ["CheckpointId"] = checkpointId },
            "Der Checkpoint konnte nicht gelöscht werden.", cancellationToken);

    public Task ConvertVhdAsync(string sourcePath, string targetPath, CancellationToken cancellationToken = default) =>
        RunAsync(HyperVScripts.ConvertVhd, new Dictionary<string, object?> { ["Path"] = sourcePath, ["DestinationPath"] = targetPath },
            $"„{System.IO.Path.GetFileName(sourcePath)}“ konnte nicht in eine VHDX umgewandelt werden.", cancellationToken);

    public async Task<ImportPreview> CompareImportAsync(ImportVmRequest request, CancellationToken cancellationToken = default)
    {
        var result = await RunAsync(HyperVScripts.CompareImport, ImportParameters(request),
            "Der Hyper-V-Export konnte nicht geprüft werden.", cancellationToken);
        var preview = result.LastOrDefault() ?? throw new Core.HyperVException("Compare-VM hat kein Ergebnis geliefert.");
        return new ImportPreview
        {
            Name = preview.GetString("Name"),
            Id = preview.Get<Guid>("Id"),
            Generation = preview.Get<int>("Generation"),
            Adapters = preview.GetObjects("Adapters")
                .Select(a => new ImportAdapter(a.Get<int>("Index"), a.GetString("Name"),
                    a.Get<string>("SwitchName") is { Length: > 0 } sw ? sw : null, a.Get<bool>("SwitchMissing")))
                .ToList(),
            Issues = preview.GetObjects("Issues")
                .Select(i => new ImportIssue(i.Get<long>("MessageId"), i.GetString("Message"), i.Get<int?>("AdapterIndex")))
                .ToList(),
        };
    }

    public async Task<VirtualMachineInfo> ImportVirtualMachineAsync(ImportVmRequest request, CancellationToken cancellationToken = default)
    {
        var parameters = ImportParameters(request);
        parameters["Adapters"] = request.Adapters.Select(a => a.ToToken()).ToArray();
        parameters["NewName"] = request.NewName;
        var result = await RunAsync(HyperVScripts.ImportVm, parameters, "Die VM konnte nicht importiert werden.", cancellationToken);
        return ToVmInfo(result.Last());
    }

    private static Dictionary<string, object?> ImportParameters(ImportVmRequest request) => new()
    {
        ["Path"] = request.ConfigPath,
        ["Mode"] = request.Mode.ToString(),
        ["VmPath"] = request.VirtualMachinePath,
        ["VhdPath"] = request.VhdDestinationPath,
    };

    public void Dispose() => _runner.Dispose();

    /// <summary>
    /// Führt ein Skript aus. Schlägt es fehl, werden die Hyper-V-Ereignisprotokolle seit Beginn
    /// des Aufrufs gelesen, denn dort steht oft die eigentliche Ursache.
    /// </summary>
    private async Task<IReadOnlyList<PSObject>> RunAsync(string script, IReadOnlyDictionary<string, object?>? parameters,
        string errorContext, CancellationToken cancellationToken)
    {
        // Etwas Vorlauf, falls die Uhren von Dienst und App minimal abweichen.
        var since = DateTime.Now.AddSeconds(-2);
        try
        {
            return await _runner.InvokeAsync(script, parameters, errorContext, cancellationToken);
        }
        catch (PowerShellHyperVException ex)
        {
            var events = await TryGetEventsAsync(since);
            throw HyperVErrorTranslator.Enrich(ex, events);
        }
    }

    private async Task<IReadOnlyList<HyperVEventEntry>> TryGetEventsAsync(DateTime since)
    {
        try
        {
            // Hyper-V schreibt die Ereignisse mit etwa einer Sekunde Verzögerung ins Protokoll.
            IReadOnlyList<PSObject> result = [];
            for (var attempt = 0; attempt < 6 && result.Count == 0; attempt++)
            {
                await Task.Delay(500);
                result = await _runner.InvokeAsync(HyperVScripts.GetRecentEvents,
                    new Dictionary<string, object?> { ["Since"] = since }, "Ereignisprotokoll", CancellationToken.None);
            }

            return result
                .Select(e => new HyperVEventEntry(e.Get<DateTime>("Time"), e.Get<int>("Id"), e.GetString("Level"),
                    e.GetString("LogName"), e.GetString("Message")))
                .ToList();
        }
        catch (Core.HyperVException)
        {
            return []; // Protokoll nicht lesbar – dann eben ohne Ereignisse.
        }
    }

    private Task RunForVmAsync(string script, Guid vmId, string errorContext, CancellationToken cancellationToken) =>
        RunAsync(script, new Dictionary<string, object?> { ["Id"] = vmId }, errorContext, cancellationToken);

    private static VirtualMachineInfo ToVmInfo(PSObject vm) => new()
    {
        Id = vm.Get<Guid>("Id"),
        Name = vm.GetString("Name"),
        State = VmStateExtensions.Parse(vm.Get<string>("State")),
        Generation = vm.Get<int>("Generation"),
        ProcessorCount = vm.Get<int>("ProcessorCount"),
        MemoryAssignedBytes = vm.Get<long>("MemoryAssigned"),
        MemoryStartupBytes = vm.Get<long>("MemoryStartup"),
        DynamicMemoryEnabled = vm.Get<bool>("DynamicMemoryEnabled"),
        MemoryMinimumBytes = vm.Get<long>("MemoryMinimum"),
        MemoryMaximumBytes = vm.Get<long>("MemoryMaximum"),
        Uptime = vm.Get<TimeSpan>("Uptime"),
        CpuUsagePercent = vm.Get<int>("CPUUsage"),
        Path = vm.Get<string>("Path"),
        ConfigurationVersion = vm.Get<string>("Version"),
        Notes = vm.Get<string>("Notes"),
        ParentCheckpointId = NullIfEmpty(vm.Get<Guid?>("ParentSnapshotId")),
    };

    private static Guid? NullIfEmpty(Guid? id) => id is null || id == Guid.Empty ? null : id;
}
