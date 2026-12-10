using System.ComponentModel;
using System.Diagnostics;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.HyperV.Resources;
using Isolarium.Core.Services;

namespace Isolarium.HyperV;

/// <summary>Öffnet die Konsole einer VM mit vmconnect.exe.</summary>
public sealed class VmConnectLauncher : IVmConsoleLauncher
{
    public void Connect(Guid vmId, string vmName)
    {
        var exe = Path.Combine(Environment.SystemDirectory, "vmconnect.exe");
        if (!File.Exists(exe))
            throw new HyperVException(HyperVStrings.Error_VmConnectMissing);

        var startInfo = new ProcessStartInfo(exe) { UseShellExecute = true };
        foreach (var argument in BuildArguments(vmId))
            startInfo.ArgumentList.Add(argument);

        try
        {
            Process.Start(startInfo);
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            // UAC-Abfrage abgebrochen – kein Fehler.
        }
        catch (Win32Exception ex)
        {
            throw new HyperVException(Loc.Format(HyperVStrings.Error_VmConnectFailed, ("name", vmName)), ex)
            {
                TechnicalDetails = ex.Message,
            };
        }
    }

    /// <summary>Aufrufparameter: „vmconnect localhost -G &lt;VM-ID&gt;“ (über die ID statt den Namen).</summary>
    public static IReadOnlyList<string> BuildArguments(Guid vmId) => ["localhost", "-G", vmId.ToString("D")];
}
