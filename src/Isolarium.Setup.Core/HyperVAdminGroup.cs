using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text.RegularExpressions;

namespace Isolarium.Setup.Core;

/// <summary>
/// Lokale Gruppe „Hyper-V-Administratoren“ (bekannte SID S-1-5-32-578, Name je nach Windows-Sprache): Mitgliedschaft
/// lesen und – nur im Helferprozess mit Administratorrechten – das eigene Konto aufnehmen. Ohne PowerShell, über die
/// Netzwerk-API von Windows (NetLocalGroup*), damit es in jeder Sprache und ohne Ausführungsrichtlinie funktioniert.
/// </summary>
public static partial class HyperVAdminGroup
{
    public const string GroupSid = "S-1-5-32-578";

    /// <summary>Schalter des Helferprozesses: <c>Isolarium.Setup.exe --hyperv-gruppe &lt;SID&gt;</c>.</summary>
    public const string HelperSwitch = "--hyperv-gruppe";

    public const int ExitJoined = 0;
    public const int ExitInvalidArguments = 1;
    public const int ExitGroupMissing = 2;
    public const int ExitFailed = 3;

    private const int ErrorMemberInAlias = 1378;   // schon Mitglied
    private const int NerrGroupNotFound = 2220;
    private const int ErrorNoSuchAlias = 1376;

    /// <summary>
    /// Nur Benutzerkonten (lokal, Domäne, Microsoft-Konto): S-1-5-21-x-y-z-RID. Bekannte Gruppen wie „Jeder“ oder
    /// „Benutzer“ lassen sich so nicht über den Helfer in die Gruppe schleusen.
    /// </summary>
    [GeneratedRegex(@"^S-1-5-21(-\d{1,10}){4}$", RegexOptions.CultureInvariant)]
    private static partial Regex UserSidPattern();

    public static bool IsValidUserSid(string? sid)
    {
        if (string.IsNullOrWhiteSpace(sid) || !UserSidPattern().IsMatch(sid))
            return false;
        try
        {
            return new SecurityIdentifier(sid).IsAccountSid();
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    /// <summary>Liest die SID aus den Argumenten des Helfers (genau: Schalter und SID). null = ungültig.</summary>
    public static string? ParseHelperArguments(IReadOnlyList<string> args)
    {
        if (args.Count != 2 || !string.Equals(args[0], HelperSwitch, StringComparison.OrdinalIgnoreCase))
            return null;
        return IsValidUserSid(args[1]) ? args[1] : null;
    }

    public static string? CurrentUserSid()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return identity.User?.Value;
    }

    /// <summary>Name der Gruppe in der Sprache des Systems, null wenn es sie nicht gibt (Hyper-V nicht aktiviert).</summary>
    public static string? TryGetGroupName()
    {
        try
        {
            var account = (NTAccount)new SecurityIdentifier(GroupSid).Translate(typeof(NTAccount));
            var value = account.Value;
            var slash = value.IndexOf('\\');
            return slash >= 0 ? value[(slash + 1)..] : value;
        }
        catch (Exception ex) when (ex is IdentityNotMappedException or SystemException)
        {
            return null;
        }
    }

    /// <summary>Steht das Konto direkt in der Gruppe? (Unabhängig davon, ob die Anmeldung es schon kennt.)</summary>
    public static bool IsDirectMember(string groupName, string userSid)
    {
        var status = NetLocalGroupGetMembers(null, groupName, 0, out var buffer, -1, out var read, out _, IntPtr.Zero);
        if (status != 0)
            return false;
        try
        {
            var size = Marshal.SizeOf<LocalGroupMembersInfo0>();
            for (var i = 0; i < read; i++)
            {
                var info = Marshal.PtrToStructure<LocalGroupMembersInfo0>(buffer + i * size);
                if (new SecurityIdentifier(info.Sid).Value.Equals(userSid, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
        finally
        {
            NetApiBufferFree(buffer);
        }
    }

    /// <summary>
    /// Nimmt das Konto in die Gruppe auf (braucht Administratorrechte). Läuft nur im Helferprozess. Rückgabe: Exitcode.
    /// </summary>
    public static int AddMember(string userSid)
    {
        if (!IsValidUserSid(userSid))
            return ExitInvalidArguments;
        if (TryGetGroupName() is not { } groupName)
            return ExitGroupMissing;

        var sid = new SecurityIdentifier(userSid);
        var bytes = new byte[sid.BinaryLength];
        sid.GetBinaryForm(bytes, 0);
        var pinned = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        try
        {
            var info = new LocalGroupMembersInfo0 { Sid = pinned.AddrOfPinnedObject() };
            var status = NetLocalGroupAddMembers(null, groupName, 0, ref info, 1);
            return status switch
            {
                0 or ErrorMemberInAlias => ExitJoined,
                NerrGroupNotFound or ErrorNoSuchAlias => ExitGroupMissing,
                _ => ExitFailed,
            };
        }
        finally
        {
            pinned.Free();
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct LocalGroupMembersInfo0
    {
        public IntPtr Sid;
    }

    [DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
    private static extern int NetLocalGroupGetMembers(string? serverName, string localGroupName, int level,
        out IntPtr buffer, int prefMaxLen, out int entriesRead, out int totalEntries, IntPtr resumeHandle);

    [DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
    private static extern int NetLocalGroupAddMembers(string? serverName, string groupName, int level,
        ref LocalGroupMembersInfo0 buffer, int totalEntries);

    [DllImport("netapi32.dll")]
    private static extern int NetApiBufferFree(IntPtr buffer);
}

/// <summary>
/// Startet das Setup selbst als Helfer mit Administratorrechten (UAC-Abfrage). Übergeben wird die SID des angemeldeten
/// Kontos – so landet das richtige Konto in der Gruppe, auch wenn ein anderes Konto die Abfrage bestätigt.
/// </summary>
public sealed class ElevationService(string? executablePath = null) : IElevationService
{
    private const int ErrorCancelled = 1223;

    public GroupJoinOutcome JoinHyperVAdministrators(string userSid)
    {
        var exe = executablePath ?? Environment.ProcessPath;
        if (exe == null || !HyperVAdminGroup.IsValidUserSid(userSid))
            return GroupJoinOutcome.Failed;

        try
        {
            using var process = Process.Start(new ProcessStartInfo(exe)
            {
                UseShellExecute = true,
                Verb = "runas",
                // Die SID ist geprüft (nur Ziffern und Bindestriche) – Anführungszeichen sind nicht nötig
                Arguments = HyperVAdminGroup.HelperSwitch + " " + userSid,
                WindowStyle = ProcessWindowStyle.Hidden,
            });
            if (process == null)
                return GroupJoinOutcome.Failed;
            process.WaitForExit();
            return process.ExitCode == HyperVAdminGroup.ExitJoined ? GroupJoinOutcome.Joined : GroupJoinOutcome.Failed;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled)
        {
            return GroupJoinOutcome.Cancelled;
        }
        catch (Win32Exception)
        {
            return GroupJoinOutcome.Failed;
        }
    }
}
