using System.ComponentModel;
using System.Diagnostics;
using System.Security.AccessControl;
using System.Security.Principal;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.HyperV.Resources;
using Isolarium.Core.Models;
using Isolarium.Core.Services;

namespace Isolarium.HyperV;

/// <summary>Prüft die Windows-Rechte des aktuellen Prozesses.</summary>
public sealed class WindowsPrivilegeService : IPrivilegeService
{
    /// <summary>Bekannte SID der lokalen Gruppe "Hyper-V-Administratoren" (unabhängig von der Sprache).</summary>
    public const string HyperVAdministratorsSid = "S-1-5-32-578";

    private const int ErrorCancelled = 1223;

    public PrivilegeStatus GetStatus()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);

        // Bei aktivierter Benutzerkontensteuerung ist "Administrator" nur in einem erhöhten
        // Prozess gesetzt. Die Gruppe Hyper-V-Administratoren wird dagegen nicht herausgefiltert.
        var isElevated = principal.IsInRole(WindowsBuiltInRole.Administrator);
        var isHyperVAdmin = principal.IsInRole(new SecurityIdentifier(HyperVAdministratorsSid));

        return new PrivilegeStatus(isElevated, isHyperVAdmin);
    }

    public bool IsProgramFolderWritableByUser()
    {
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            var rules = new DirectoryInfo(AppContext.BaseDirectory).GetAccessControl()
                .GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier));
            return ProgramFolderAccess.IsWritableBy(rules.Cast<FileSystemAccessRule>(), ProgramFolderAccess.SidsOf(identity));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException
                                       or System.Security.SecurityException)
        {
            // Rechte nicht lesbar: lieber zur Gruppe raten als zum Neustart als Administrator.
            return true;
        }
    }

    public bool TryRestartElevated()
    {
        var exe = Environment.ProcessPath
            ?? throw new HyperVException(HyperVStrings.Error_AppPathUnknown);

        var startInfo = new ProcessStartInfo(exe)
        {
            UseShellExecute = true,
            Verb = "runas",
            WorkingDirectory = AppContext.BaseDirectory,
        };

        try
        {
            Process.Start(startInfo);
            return true;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled)
        {
            // Benutzer hat die UAC-Abfrage abgebrochen.
            return false;
        }
        catch (Win32Exception ex)
        {
            throw new HyperVException(HyperVStrings.Error_RestartElevatedFailed, ex)
            {
                TechnicalDetails = ex.Message,
            };
        }
    }
}
