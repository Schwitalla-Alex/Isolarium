namespace Isolarium.Core.Models;

/// <summary>Eckdaten des Hyper-V-Hosts, u. a. für die Vorgaben im Dialog "Neue VM".</summary>
public sealed record HostInfo
{
    public required string ComputerName { get; init; }
    public required string VirtualMachinePath { get; init; }
    public required string VirtualHardDiskPath { get; init; }
    public int LogicalProcessorCount { get; init; }
    public long MemoryCapacityBytes { get; init; }
}
