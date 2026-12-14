using System.Security.AccessControl;
using System.Security.Principal;
using Isolarium.HyperV;

namespace Isolarium.Tests.HyperV;

/// <summary>Ist der Programmordner für den Benutzer beschreibbar? (Nur Zugriffsregeln im Speicher, kein echter Ordner.)</summary>
public class ProgramFolderAccessTests
{
    private static readonly SecurityIdentifier User = new("S-1-5-21-1000000000-1000000000-1000000000-1001");
    private static readonly SecurityIdentifier Users = new("S-1-5-32-545");
    private static readonly SecurityIdentifier Administrators = new("S-1-5-32-544");
    private static readonly SecurityIdentifier System = new("S-1-5-18");

    private static readonly IReadOnlyCollection<SecurityIdentifier> Me = [User, Users, Administrators];

    private static FileSystemAccessRule Allow(SecurityIdentifier sid, FileSystemRights rights,
        PropagationFlags propagation = PropagationFlags.None) =>
        new(sid, rights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, propagation, AccessControlType.Allow);

    /// <summary>Regeln wie von Windows gelesen (SDDL) – nur so kommen generische Rechte (GA, GW) vor.</summary>
    private static IEnumerable<FileSystemAccessRule> FromSddl(string sddl)
    {
        var security = new DirectorySecurity();
        security.SetSecurityDescriptorSddlForm(sddl);
        return security.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)).Cast<FileSystemAccessRule>();
    }

    [Fact]
    public void ProgramFiles_NurLesenFuerBenutzer_NichtBeschreibbar()
    {
        // Wie „C:\Program Files“: TrustedInstaller, SYSTEM und Administratoren schreiben, Benutzer lesen,
        // Ersteller-Besitzer erbt GENERIC_ALL.
        var rules = FromSddl(
            "D:PAI(A;;FA;;;S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464)(A;OICIIO;GA;;;SY)(A;;FA;;;SY)" +
            "(A;OICIIO;GA;;;BA)(A;;FA;;;BA)(A;OICI;0x1200a9;;;BU)(A;OICIIO;GA;;;CO)");

        Assert.False(ProgramFolderAccess.IsWritableBy(rules, Me));
    }

    [Fact]
    public void LocalAppData_EigenesKontoVollzugriff_Beschreibbar() =>
        Assert.True(ProgramFolderAccess.IsWritableBy([Allow(System, FileSystemRights.FullControl), Allow(User, FileSystemRights.FullControl)], Me));

    [Fact]
    public void BenutzerDuerfenDateienAnlegen_Beschreibbar() =>
        Assert.True(ProgramFolderAccess.IsWritableBy([Allow(Users, FileSystemRights.ReadAndExecute | FileSystemRights.CreateFiles)], Me));

    [Fact]
    public void NurAnDateienVererbtesSchreibrecht_ZaehltAuch() =>
        Assert.True(ProgramFolderAccess.IsWritableBy(FromSddl("D:(A;;0x1200a9;;;BU)(A;OIIO;GW;;;BU)"), Me));

    [Fact]
    public void SchreibrechtFuerFremdesKonto_ZaehltNicht() =>
        Assert.False(ProgramFolderAccess.IsWritableBy(
            [Allow(new SecurityIdentifier("S-1-5-21-1000000000-1000000000-1000000000-1002"), FileSystemRights.FullControl)], Me));

    [Fact]
    public void VerbietendeRegel_GiltNichtAlsSchreibrecht() =>
        Assert.False(ProgramFolderAccess.IsWritableBy(
            [new FileSystemAccessRule(User, FileSystemRights.Write, AccessControlType.Deny)], Me));
}
