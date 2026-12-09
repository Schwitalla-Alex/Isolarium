namespace Isolarium.Core.Models;

/// <summary>Momentaufnahme einer virtuellen Maschine.</summary>
public sealed record VirtualMachineInfo
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public VmState State { get; init; }
    public int Generation { get; init; }
    public int ProcessorCount { get; init; }

    /// <summary>Aktuell zugewiesener Arbeitsspeicher in Bytes (0, wenn die VM aus ist).</summary>
    public long MemoryAssignedBytes { get; init; }

    /// <summary>Arbeitsspeicher beim Start in Bytes.</summary>
    public long MemoryStartupBytes { get; init; }
    public bool DynamicMemoryEnabled { get; init; }
    public long MemoryMinimumBytes { get; init; }
    public long MemoryMaximumBytes { get; init; }
    public TimeSpan Uptime { get; init; }

    /// <summary>CPU-Auslastung in Prozent.</summary>
    public int CpuUsagePercent { get; init; }
    public string? Path { get; init; }
    public string? ConfigurationVersion { get; init; }
    public string? Notes { get; init; }

    /// <summary>Id des Checkpoints, auf dem der aktuelle Zustand aufbaut ("Jetzt"-Position).</summary>
    public Guid? ParentCheckpointId { get; init; }
}
