using System.Globalization;
using System.Xml.Linq;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Resources;
using Isolarium.Sandbox;

namespace Isolarium.Tests.Localization;

/// <summary>
/// Vorschlagsnamen (neue VM, Checkpoint) und Ordnernamen auf dem Desktop der Sandbox folgen der Oberflächensprache;
/// der Standard-Startbefehl wird in allen Sprachen erkannt.
/// </summary>
public class LocalizedNamesTests
{
    private static readonly CultureInfo De = CultureInfo.GetCultureInfo("de-DE");
    private static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");

    // ---------- neue VM ----------

    [Theory]
    [InlineData("de-DE", "Neue virtuelle Maschine")]
    [InlineData("en-US", "New virtual machine")]
    [InlineData("en-GB", "New virtual machine")]
    public void NeueVm_Vorschlag(string culture, string expected)
    {
        using var _ = new CultureScope(culture);
        Assert.Equal(expected, AppStrings.NewVm_DefaultName);
    }

    // ---------- Checkpoint ----------

    [Theory]
    [InlineData("de-DE", "Web - ({date} - {time})")]
    [InlineData("en-US", "Web - ({date} - {time})")]
    [InlineData("en-GB", "Web - ({date} - {time})")]
    // Datum und Uhrzeit im Format der Kultur selbst (nicht als fester Text – die ICU-Daten ändern sich, z. B. U+202F vor „PM“).
    public void Checkpoint_Vorschlag_JeSprache(string culture, string expected)
    {
        using var _ = new CultureScope(culture);
        var when = new DateTime(2026, 12, 9, 14, 5, 9);
        FormatText.Equal(expected.Replace("{date}", FormatText.Date(when)).Replace("{time}", FormatText.Time(when)),
            HyperVAreaViewModel.SuggestCheckpointName("Web", when));
    }

    [Fact]
    public void Checkpoint_Vorschlag_VmNameMitSonderzeichenBleibtUnveraendert() =>
        Assert.StartsWith("A {b} 'c' # - (", HyperVAreaViewModel.SuggestCheckpointName("A {b} 'c' #", new DateTime(2026, 1, 2, 3, 4, 5)));

    // ---------- Ordnernamen in der Sandbox ----------

    private static SandboxShare Drive(char letter, DriveKind kind, string? label = null) =>
        new() { Path = $@"{letter}:\", Kind = ShareKind.Drive, DriveKind = kind, Label = label };

    [Theory]
    [InlineData(DriveKind.Fixed, null, "Laufwerk D", "Drive D")]
    [InlineData(DriveKind.Fixed, "Daten", "Laufwerk D (Daten)", "Drive D (Daten)")]
    [InlineData(DriveKind.Usb, "Stick", "USB D (Stick)", "USB D (Stick)")]
    [InlineData(DriveKind.Network, "Team", "Netzlaufwerk D (Team)", "Network drive D (Team)")]
    [InlineData(DriveKind.Optical, null, "CD-DVD D", "CD-DVD D")]
    public void Laufwerksname_JeSprache(DriveKind kind, string? label, string german, string english)
    {
        Assert.Equal(german, SandboxConfigBuilder.GetDesktopName(Drive('D', kind, label), De));
        Assert.Equal(english, SandboxConfigBuilder.GetDesktopName(Drive('D', kind, label), En));
    }

    [Fact]
    public void Laufwerksname_FolgtDerOberflaechensprache()
    {
        using (new CultureScope("en-US"))
            Assert.Equal("Drive E", SandboxConfigBuilder.GetFolderName(@"E:\"));
        Assert.Equal("Laufwerk E", SandboxConfigBuilder.GetFolderName(@"E:\"));
    }

    /// <summary>
    /// Arabische Oberfläche: Namen, die in Hyper-V bzw. als Ordner in der Sandbox landen, enthalten keine Richtungsmarken
    /// (Loc.FormatName) – sonst trüge der Checkpoint oder der Ordner unsichtbare Zeichen im Namen.
    /// </summary>
    [Fact]
    public void Arabisch_NamenAusserhalbDerApp_OhneRichtungsmarken()
    {
        using var _ = new CultureScope("ar");
        static bool HasMarks(string s) => s.Any(c => c is '\u200E' or '\u200F' || c is >= '\u2066' and <= '\u2069');
        Assert.False(HasMarks(HyperVAreaViewModel.SuggestCheckpointName("Web", new DateTime(2026, 12, 9, 14, 5, 9))));
        Assert.StartsWith("Web", HyperVAreaViewModel.SuggestCheckpointName("Web", new DateTime(2026, 12, 9, 14, 5, 9)));
        Assert.False(HasMarks(SandboxConfigBuilder.GetFolderName(@"E:\")));
        Assert.False(HasMarks(SandboxConfigBuilder.GetDesktopName(Drive('D', DriveKind.Fixed, "Daten"), CultureInfo.GetCultureInfo("ar"))));
        Assert.False(HasMarks(AppStrings.NewVm_DefaultName));
    }

    [Fact]
    public void Freigabename_JeSprache()
    {
        Assert.Equal("Freigabe", SandboxConfigBuilder.GetFolderName(@"\\server\", De));
        Assert.Equal("Share", SandboxConfigBuilder.GetFolderName(@"\\server\", En));
    }

    [Fact]
    public void Ordner_BehaltenIhrenNamen_InJederSprache()
    {
        Assert.Equal("Projekte", SandboxConfigBuilder.GetFolderName(@"D:\Projekte", De));
        Assert.Equal("Projekte", SandboxConfigBuilder.GetFolderName(@"D:\Projekte", En));
    }

    [Fact]
    public void Laufwerksname_UnzulaessigeZeichenAusDerBezeichnungWerdenErsetzt() =>
        Assert.Equal("Drive D (A_B_C)", SandboxConfigBuilder.GetDesktopName(Drive('D', DriveKind.Fixed, "A/B:C"), En));

    // ---------- Standard-Startbefehl in allen Sprachen ----------

    [Fact]
    public void BekannteSprachen_EnthaltenMindestensDeutschUndEnglisch()
    {
        var names = SandboxConfigBuilder.KnownNameCultures.Select(c => c.Name).ToList();
        Assert.Contains("de", names);
        Assert.Contains("en", names);
        Assert.Contains("fr", names);
        Assert.Contains("pl", names);
    }

    [Theory]
    [InlineData(@"explorer.exe ""C:\Users\WDAGUtilityAccount\Desktop\Laufwerk D""", true)]
    [InlineData(@"explorer.exe ""C:\Users\WDAGUtilityAccount\Desktop\Drive D""", true)]
    [InlineData(@"EXPLORER.EXE ""C:\Users\WDAGUtilityAccount\Desktop\drive d""", true)]
    [InlineData(@"explorer.exe ""C:\Users\WDAGUtilityAccount\Desktop\Lecteur D""", true)]
    [InlineData(@"explorer.exe ""C:\Users\WDAGUtilityAccount\Desktop\Dysk D""", true)]
    [InlineData(@"explorer.exe ""C:\Users\WDAGUtilityAccount\Desktop\Sürücü D""", false)]
    [InlineData(@"cmd.exe /c start ""C:\Users\WDAGUtilityAccount\Desktop\Drive D""", false)]
    [InlineData("", false)]
    public void StandardStartbefehl_InAllenSprachenErkannt(string command, bool expected) =>
        Assert.Equal(expected, SandboxConfigBuilder.IsDefaultLogonCommand(command, [Drive('D', DriveKind.Fixed)]));

    [Theory]
    [InlineData("de-DE")]
    [InlineData("en-US")]
    public void ProfilAusAndererSprache_HatKeinenEigenenBefehl(string savedIn)
    {
        // Profil unter einer Sprache speichern, unter der anderen wieder einlesen.
        var settings = new SandboxSettings { Shares = [Drive('E', DriveKind.Usb, "Stick")] };
        string xml;
        using (new CultureScope(savedIn))
            xml = SandboxConfigBuilder.BuildXml(settings);

        var other = savedIn.StartsWith("de", StringComparison.Ordinal) ? "en-US" : "de-DE";
        using (new CultureScope(other))
        {
            var read = SandboxProfileStore.FromElementsOf(XElement.Parse(xml));
            Assert.Null(read.LogonCommand);
        }
    }

    [Fact]
    public void EigenerBefehl_BleibtErhalten()
    {
        var settings = new SandboxSettings { Shares = [Drive('E', DriveKind.Usb)], LogonCommand = "notepad.exe" };
        var read = SandboxProfileStore.FromElementsOf(XElement.Parse(SandboxConfigBuilder.BuildXml(settings)));
        Assert.Equal("notepad.exe", read.LogonCommand);
    }

    [Fact]
    public void NeueKonfiguration_NutztDieOberflaechensprache()
    {
        var settings = new SandboxSettings { Shares = [Drive('D', DriveKind.Network, "Team")] };
        using (new CultureScope("en-US"))
            Assert.Contains(@"Desktop\Network drive D (Team)", SandboxConfigBuilder.BuildXml(settings));
        Assert.Contains(@"Desktop\Netzlaufwerk D (Team)", SandboxConfigBuilder.BuildXml(settings));
    }

    // ---------- Uhrzeit „Aktualisiert um …“ ----------

    [Theory]
    [InlineData("de-DE", "Aktualisiert um {time}")]
    [InlineData("en-US", "Updated at {time}")]
    [InlineData("en-GB", "Updated at {time}")]
    public void AktualisiertUm_FolgtDerSprache(string culture, string expected)
    {
        using var _ = new CultureScope(culture);
        var time = new DateTime(2026, 12, 9, 14, 5, 9).ToString("T", CultureInfo.CurrentCulture);
        FormatText.Equal(expected.Replace("{time}", time), Isolarium.Core.Localization.Loc.Format(AppStrings.Overview_LastRefresh, ("time", time)));
    }
}
