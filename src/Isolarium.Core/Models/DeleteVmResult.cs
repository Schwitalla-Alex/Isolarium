namespace Isolarium.Core.Models;

/// <summary>Ergebnis des Löschens einer VM.</summary>
public sealed record DeleteVmResult(IReadOnlyList<string> DeletedFiles, IReadOnlyList<string> FailedFiles)
{
    public static DeleteVmResult Empty { get; } = new([], []);
}
