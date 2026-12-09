namespace Isolarium.Core.Models;

/// <summary>Ein Checkpoint (Snapshot) einer virtuellen Maschine.</summary>
public sealed record CheckpointInfo
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required Guid VmId { get; init; }
    public DateTime CreationTime { get; init; }
    public Guid? ParentCheckpointId { get; init; }

    /// <summary>"Standard", "Production" o. Ä.</summary>
    public string? CheckpointType { get; init; }
}
