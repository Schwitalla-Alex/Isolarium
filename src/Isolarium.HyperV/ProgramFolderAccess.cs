using System.Security.AccessControl;
using System.Security.Principal;

namespace Isolarium.HyperV;

/// <summary>
/// Kann der angemeldete Benutzer (ohne Administratorrechte) im Programmordner Dateien anlegen oder ändern? Ausgewertet
/// werden die Zugriffsregeln des Ordners: Jede erlaubende Regel mit Schreibrechten für das Konto oder eine seiner Gruppen
/// zählt – auch eine, die nur an Dateien im Ordner vererbt wird. Administratoren, SYSTEM, TrustedInstaller und
/// „Ersteller-Besitzer“ zählen nicht (in einem nicht erhöhten Prozess wirkt die Gruppe Administratoren nicht).
/// </summary>
public static class ProgramFolderAccess
{
    private static readonly HashSet<string> PrivilegedSids =
    [
        "S-1-5-32-544",  // Administratoren
        "S-1-5-18",      // SYSTEM
        "S-1-3-0",       // Ersteller-Besitzer
        "S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464", // TrustedInstaller
    ];

    private const FileSystemRights WriteRights =
        FileSystemRights.WriteData | FileSystemRights.AppendData | FileSystemRights.DeleteSubdirectoriesAndFiles
        | FileSystemRights.Delete | FileSystemRights.ChangePermissions | FileSystemRights.TakeOwnership;

    /// <summary>GENERIC_WRITE und GENERIC_ALL (stehen in vererbbaren Regeln als Rohwert).</summary>
    private const int GenericWriteOrAll = 0x40000000 | 0x10000000;

    /// <summary>Konto und Gruppen des Benutzers (ohne die Gruppen, die nur in einem erhöhten Prozess wirken).</summary>
    public static IReadOnlyCollection<SecurityIdentifier> SidsOf(WindowsIdentity identity)
    {
        var sids = new List<SecurityIdentifier>();
        if (identity.User is { } user)
            sids.Add(user);
        if (identity.Groups is { } groups)
            sids.AddRange(groups.OfType<SecurityIdentifier>());
        return sids;
    }

    public static bool IsWritableBy(IEnumerable<FileSystemAccessRule> rules, IReadOnlyCollection<SecurityIdentifier> userSids)
    {
        var mine = userSids.Select(s => s.Value).Where(s => !PrivilegedSids.Contains(s)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return rules.Any(rule =>
            rule.AccessControlType == AccessControlType.Allow
            && rule.IdentityReference is SecurityIdentifier sid
            && mine.Contains(sid.Value)
            && ((rule.FileSystemRights & WriteRights) != 0 || ((int)rule.FileSystemRights & GenericWriteOrAll) != 0));
    }
}
