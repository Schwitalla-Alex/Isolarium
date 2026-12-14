using System.IO;
using System.Text.RegularExpressions;
using Isolarium.Setup.Core;

namespace Isolarium.Tests.Setup;

/// <summary>Systemprüfung des Setups (Attrappe statt echtem System) und Helfer für die Gruppe „Hyper-V-Administratoren“.</summary>
public sealed class SystemCheckTests
{
    private static SystemCheckItem Item(SystemCheckResult r, int index) => r.Items[index];

    [Fact]
    public void AllesVorhanden_NurOk()
    {
        var result = SystemChecker.Evaluate(new FakeProbe());
        Assert.All(result.Items, i => Assert.Equal(CheckState.Ok, i.State));
        Assert.False(result.CanJoinGroup);
        Assert.False(result.NeedsRelogon);
        Assert.Contains("Windows Pro", Item(result, 0).Text);
    }

    [Theory]
    [InlineData("Core")]
    [InlineData("CoreSingleLanguage")]
    [InlineData("CoreN")]
    public void Home_IstWarnung(string edition)
    {
        var result = SystemChecker.Evaluate(new FakeProbe { EditionId = edition });
        Assert.Equal(CheckState.Warning, Item(result, 0).State);
    }

    [Theory]
    [InlineData("Enterprise", "Windows Enterprise")]
    [InlineData("Education", "Windows Education")]
    [InlineData("ProfessionalWorkstation", "Windows Pro for Workstations")]
    public void UnterstuetzteEditionen_SindOk(string edition, string name)
    {
        var result = SystemChecker.Evaluate(new FakeProbe { EditionId = edition });
        Assert.Equal(CheckState.Ok, Item(result, 0).State);
        Assert.Contains(name, Item(result, 0).Text);
    }

    [Fact]
    public void Server_IstHinweis()
    {
        var result = SystemChecker.Evaluate(new FakeProbe { IsServer = true, EditionId = "ServerDatacenter" });
        Assert.Equal(CheckState.Info, Item(result, 0).State);
    }

    [Theory]
    [InlineData(ServiceState.Missing)]
    [InlineData(ServiceState.Stopped)]
    public void HyperVFehlt_IstWarnung_InstallationBleibtMoeglich(ServiceState state)
    {
        var result = SystemChecker.Evaluate(new FakeProbe { HyperVService = state });
        Assert.Equal(CheckState.Warning, Item(result, 1).State);
    }

    [Fact]
    public void NurSandbox_OhneHyperV_ErklaertDieGruppe()
    {
        var result = SystemChecker.Evaluate(new FakeProbe
        {
            HyperVService = ServiceState.Missing, HyperVGroupExists = false, IsGroupMemberInToken = false, IsGroupMemberInAccount = false,
        });
        Assert.Equal(CheckState.Ok, Item(result, 2).State);
        Assert.Equal(CheckState.Info, Item(result, 3).State);
        Assert.False(result.CanJoinGroup);
    }

    [Fact]
    public void SandboxOhneWsb_IstHinweis_OhneSandbox_IstWarnung()
    {
        Assert.Equal(CheckState.Info, Item(SystemChecker.Evaluate(new FakeProbe { WsbAvailable = false }), 2).State);
        Assert.Equal(CheckState.Warning, Item(SystemChecker.Evaluate(new FakeProbe { SandboxInstalled = false }), 2).State);
    }

    [Fact]
    public void KeinGruppenmitglied_BietetAufnahmeAn()
    {
        var result = SystemChecker.Evaluate(new FakeProbe { IsGroupMemberInToken = false, IsGroupMemberInAccount = false });
        Assert.Equal(CheckState.Warning, Item(result, 3).State);
        Assert.True(result.CanJoinGroup);
    }

    [Fact]
    public void MitgliedOhneNeueAnmeldung_BrauchtAbmelden()
    {
        var result = SystemChecker.Evaluate(new FakeProbe { IsGroupMemberInToken = false, IsGroupMemberInAccount = true });
        Assert.Equal(CheckState.Info, Item(result, 3).State);
        Assert.True(result.NeedsRelogon);
        Assert.False(result.CanJoinGroup);
    }

    // ------------------------------------------------------------ Helfer für die Gruppe

    [Theory]
    [InlineData("S-1-5-21-1111111111-2222222222-3333333333-1001", true)]
    [InlineData("S-1-5-21-1-2-3-500", true)]
    [InlineData("S-1-5-32-545", false)]   // Gruppe „Benutzer“
    [InlineData("S-1-1-0", false)]        // „Jeder“
    [InlineData("S-1-5-21-1-2-3", false)]
    [InlineData("S-1-5-21-1-2-3-4 --x", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void NurBenutzerkonten_DuerfenInDieGruppe(string? sid, bool valid)
    {
        Assert.Equal(valid, HyperVAdminGroup.IsValidUserSid(sid));
    }

    [Fact]
    public void HelferArgumente_GenauSchalterUndSid()
    {
        const string sid = "S-1-5-21-1-2-3-1001";
        Assert.Equal(sid, HyperVAdminGroup.ParseHelperArguments(["--hyperv-gruppe", sid]));
        Assert.Null(HyperVAdminGroup.ParseHelperArguments(["--hyperv-gruppe"]));
        Assert.Null(HyperVAdminGroup.ParseHelperArguments(["--hyperv-gruppe", sid, "--uninstall"]));
        Assert.Null(HyperVAdminGroup.ParseHelperArguments(["--uninstall", sid]));
        Assert.Null(HyperVAdminGroup.ParseHelperArguments(["--hyperv-gruppe", "S-1-5-32-545"]));
    }

    [Fact]
    public void Gruppenhelfer_NimmtUngueltigeSidGarNichtErst()
    {
        Assert.Equal(HyperVAdminGroup.ExitInvalidArguments, HyperVAdminGroup.AddMember("S-1-1-0"));
    }

    // ------------------------------------------------------------ Nachträgliches Löschen

    [Fact]
    public void LoeschSkript_WartetAufDenProzess_UndMaskiertPfade()
    {
        var script = DeferredDeleter.BuildScript(4711, [@"C:\Users\O'Brien\Programs\Isolarium\Isolarium.Setup.exe"], @"C:\Users\O'Brien\Programs\Isolarium", @"C:\Temp\Isolarium-Deinstallation.log");

        Assert.Contains("Wait-Process -Id 4711", script);
        Assert.Contains(@"'C:\Users\O''Brien\Programs\Isolarium\Isolarium.Setup.exe'", script);
        Assert.Contains(@"$dir = 'C:\Users\O''Brien\Programs\Isolarium'", script);
        Assert.Contains("Remove-Item -LiteralPath $PSCommandPath", script);
        // Nur ausdrücklich genannte Dateien, nie ein rekursives Löschen des ganzen Ordners
        Assert.DoesNotMatch(new Regex(@"Remove-Item[^\r\n]*-Recurse"), script);
    }

    [Fact]
    public void LoeschSkript_MeldetUebrigeDateien_StattSieStillLiegenZuLassen()
    {
        var script = DeferredDeleter.BuildScript(1, [@"C:\P\a.dll"], @"C:\P", @"C:\Temp\Isolarium-Deinstallation.log");

        Assert.Contains("$left = @($files | Where-Object { Test-Path -LiteralPath $_ })", script);
        Assert.Contains(@"$log = 'C:\Temp\Isolarium-Deinstallation.log'", script);
        Assert.Contains("[System.Windows.MessageBox]::Show('Einige Dateien von Isolarium ließen sich nicht entfernen.", script);
        // Hinweis vor dem Selbstlöschen des Skripts
        Assert.True(script.IndexOf("MessageBox", StringComparison.Ordinal) < script.IndexOf("$PSCommandPath", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("C:\\O\u2019Brien", "'C:\\O\u2019\u2019Brien'")]
    [InlineData("C:\\a\u2018\u201A\u201Bb'", "'C:\\a\u2018\u2018\u201A\u201A\u201B\u201Bb'''")]
    public void LoeschSkript_VerdoppeltAuchTypografischeApostrophe(string value, string expected) =>
        Assert.Equal(expected, DeferredDeleter.Quote(value));
}
