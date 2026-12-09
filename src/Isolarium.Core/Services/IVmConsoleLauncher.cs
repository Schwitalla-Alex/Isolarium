namespace Isolarium.Core.Services;

/// <summary>Öffnet die Konsole einer VM (vmconnect.exe).</summary>
public interface IVmConsoleLauncher
{
    /// <param name="vmId">ID der VM – eindeutig, auch wenn zwei VMs gleich heißen.</param>
    /// <param name="vmName">Name der VM, nur für Fehlermeldungen.</param>
    void Connect(Guid vmId, string vmName);
}
