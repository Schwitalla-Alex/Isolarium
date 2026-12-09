namespace Isolarium.Core.Models;

/// <summary>Rechte des aktuellen Prozesses für die Hyper-V-Verwaltung.</summary>
public sealed record PrivilegeStatus(bool IsElevated, bool IsHyperVAdministrator)
{
    /// <summary>True, wenn Hyper-V bedient werden kann.</summary>
    public bool CanManageHyperV => IsElevated || IsHyperVAdministrator;
}
