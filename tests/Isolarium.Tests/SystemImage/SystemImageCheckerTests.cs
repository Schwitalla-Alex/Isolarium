using System.IO;
using Isolarium.Core.Checks;
using Isolarium.SystemImage;

namespace Isolarium.Tests.SystemImage;

public class SystemImageCheckerTests
{
    private readonly FakeSystemInfo _system = new();
    private readonly FakeLocator _locator = new();
    private readonly FakeSignatureVerifier _signatures = new();

    private SystemImageChecker Checker => new(_system, _locator, _signatures);

    private SystemImageCheckReport Run(string folder = @"E:\Abbilder", string file = "PC01-2026-12-08.vhdx") =>
        Checker.Run(new SystemImageRequest(folder, file));

    private static CheckResult Check(SystemImageCheckReport r, string title) => r.Checks.Single(c => c.Title == title);

    [Fact]
    public void AllesInOrdnung_KeinFehler()
    {
        var r = Run();
        Assert.False(r.HasErrors, string.Join("\n", r.Checks.Where(c => c.Status == CheckStatus.Error).Select(c => c.Details)));
        Assert.Equal(@"C:\Tools\disk2vhd64.exe", r.Disk2VhdPath);
        Assert.Equal(CheckStatus.Info, Check(r, "Administratorrechte").Status);
    }

    [Fact]
    public void Dateiname_Vorgabe_ComputernameUndDatum() =>
        Assert.Equal("PC01-2026-12-08.vhdx", Checker.DefaultFileName(new DateTime(2026, 12, 8)));

    [Fact]
    public void Volumes_WindowsEfiUndRecoveryAnhaken_RestNicht()
    {
        var r = Run();
        var include = r.Volumes.Where(v => v.Include).Select(v => v.Volume.Label).ToList();
        var exclude = r.Volumes.Where(v => !v.Include).Select(v => v.Volume.Label).ToList();

        Assert.Equal(["Windows", "SYSTEM", ""], include);
        Assert.Equal(["SR_AED", "SR_IMAGE", "Extern", "Google Drive"], exclude);
        Assert.Equal(VolumeRole.Virtual, r.Volumes.Single(v => v.Volume.Label == "Google Drive").Role);
        Assert.Equal(VolumeRole.OtherDisk, r.Volumes.Single(v => v.Volume.Label == "Extern").Role);
        Assert.Contains("ohne Bezeichnung", r.Volumes.Single(v => v.Role == VolumeRole.Recovery).DisplayName);
    }

    [Fact]
    public void Volumes_MbrSystemReserviert_UndRecoveryTyp27()
    {
        var volumes = new List<VolumeInfo>
        {
            new() { Label = "System-reserviert", DiskNumber = 0, MbrType = 7, IsSystemPartition = true },
            new() { DriveLetter = "C:", DiskNumber = 0, MbrType = 7, IsBootPartition = true },
            new() { Label = "Recovery", DiskNumber = 0, MbrType = 0x27 },
        };
        var r = SystemImageChecker.ClassifyVolumes(volumes, "C:");
        Assert.All(r, v => Assert.True(v.Include));
    }

    [Fact]
    public void OhneEfiPartition_Warnung()
    {
        _system.Volumes.RemoveAll(v => v.Label == "SYSTEM");
        Assert.Equal(CheckStatus.Warning, Check(Run(), "Volumes für das Abbild").Status);
    }

    [Fact]
    public void Disk2vhdFehlt_Fehler_UndKeineSignaturpruefung()
    {
        _locator.Path = null;
        var r = Run();
        Assert.True(r.HasErrors);
        Assert.Equal(CheckStatus.Error, Check(r, "Disk2vhd vorhanden").Status);
        Assert.Contains("winget", Check(r, "Disk2vhd vorhanden").Action);
        Assert.DoesNotContain(r.Checks, c => c.Title == "Signatur von Disk2vhd");
        Assert.Empty(_signatures.Verified);
    }

    [Fact]
    public void FalscheSignatur_Fehler()
    {
        _signatures.Result = new(false, "Die Datei ist signiert, aber nicht von Microsoft (Signierer: Irgendwer).");
        var r = Run();
        Assert.True(r.HasErrors);
        var check = Check(r, "Signatur von Disk2vhd");
        Assert.Equal(CheckStatus.Error, check.Status);
        Assert.Contains("nicht von Microsoft", check.Details);
        Assert.Equal([@"C:\Tools\disk2vhd64.exe"], _signatures.Verified);
    }

    [Theory]
    [InlineData(BitLockerState.Off, CheckStatus.Ok)]
    [InlineData(BitLockerState.On, CheckStatus.Error)]
    [InlineData(BitLockerState.Suspended, CheckStatus.Error)]
    [InlineData(BitLockerState.Encrypting, CheckStatus.Error)]
    [InlineData(BitLockerState.Decrypting, CheckStatus.Error)]
    [InlineData(BitLockerState.Unknown, CheckStatus.Warning)]
    public void BitLocker_AufC(BitLockerState state, CheckStatus expected)
    {
        _system.BitLocker["C:"] = state;
        Assert.Equal(expected, Check(Run(), "BitLocker auf C:").Status);
    }

    [Fact]
    public void BitLocker_NurFuerZuKopierendeLaufwerke()
    {
        _system.BitLocker["E:"] = BitLockerState.On; // anderer Datenträger, wird nicht kopiert
        var r = Run();
        Assert.DoesNotContain(r.Checks, c => c.Title == "BitLocker auf E:");
        Assert.False(r.HasErrors);
    }

    [Fact]
    public void Platz_ZuWenig_Fehler_MitReserve()
    {
        // Kopiert werden C: (635 GB belegt), EFI (128 MB) und Recovery (512 MB).
        var used = 635 * FakeSystemInfo.GB + FakeSystemInfo.GB / 8 + FakeSystemInfo.GB / 2;
        var required = SystemImageChecker.RequiredWithReserve(used);
        Assert.Equal(used + used / 10 + 10 * FakeSystemInfo.GB, required);

        _system.Targets[@"E:\Abbilder"] = _system.Targets[@"E:\Abbilder"] with { FreeBytes = required - 1 };
        Assert.Equal(CheckStatus.Error, Check(Run(), "Freier Platz am Ziel").Status);

        _system.Targets[@"E:\Abbilder"] = _system.Targets[@"E:\Abbilder"] with { FreeBytes = required };
        Assert.Equal(CheckStatus.Ok, Check(Run(), "Freier Platz am Ziel").Status);
    }

    [Fact]
    public void ZielAufC_Warnung_UndZuWenigPlatz()
    {
        var r = Run(@"C:\Abbilder");
        Assert.Equal(CheckStatus.Warning, Check(r, "Ziel auf eigenem Laufwerk").Status);
        Assert.Equal(CheckStatus.Error, Check(r, "Freier Platz am Ziel").Status);
    }

    [Theory]
    [InlineData("NTFS", CheckStatus.Ok)]
    [InlineData("ReFS", CheckStatus.Ok)]
    [InlineData("exFAT", CheckStatus.Warning)]
    [InlineData("FAT32", CheckStatus.Error)]
    [InlineData("UDF", CheckStatus.Warning)]
    public void Dateisystem(string fs, CheckStatus expected)
    {
        _system.Targets[@"E:\Abbilder"] = _system.Targets[@"E:\Abbilder"] with { FileSystem = fs };
        Assert.Equal(expected, Check(Run(), "Dateisystem des Ziels").Status);
    }

    [Fact]
    public void VerbundenesNetzlaufwerk_Fehler_MitHinweisAufUnc()
    {
        _system.Targets[@"N:\Backup"] = new() { Root = @"N:\", Exists = true, IsMappedNetworkDrive = true, FileSystem = "NTFS", FreeBytes = 5000 * FakeSystemInfo.GB };
        var check = Check(Run(@"N:\Backup"), "Zielordner");
        Assert.Equal(CheckStatus.Error, check.Status);
        Assert.Contains("UNC", check.Action);
    }

    [Fact]
    public void UncPfad_Erlaubt()
    {
        _system.Targets[@"\\server\backup"] = new() { Root = @"\\server\backup\", Exists = true, IsUncPath = true, FileSystem = "NTFS", FreeBytes = 5000 * FakeSystemInfo.GB };
        Assert.False(Run(@"\\server\backup").HasErrors);
    }

    [Theory]
    [InlineData("", "Bitte wählen Sie einen Zielordner.")]
    [InlineData("Abbilder", "vollständigen Pfad")]
    [InlineData(@"F:\GibtsNicht", "Diesen Ordner gibt es nicht.")]
    public void Zielordner_Fehler(string folder, string expected)
    {
        var check = Check(Run(folder), "Zielordner");
        Assert.Equal(CheckStatus.Error, check.Status);
        Assert.Contains(expected, check.Details);
    }

    [Theory]
    [InlineData("", "Bitte geben Sie einen Dateinamen an.")]
    [InlineData("a|b.vhdx", "unzulässige Zeichen")]
    [InlineData("abbild.vhd", "„.vhdx“")]
    public void Dateiname_Fehler(string file, string expected)
    {
        var check = Check(Run(file: file), "Dateiname");
        Assert.Equal(CheckStatus.Error, check.Status);
        Assert.Contains(expected, check.Details);
    }

    [Fact]
    public void Dateiname_GibtEsSchon_Fehler()
    {
        _system.Files.Add(@"E:\Abbilder\PC01-2026-12-08.vhdx");
        Assert.Equal(CheckStatus.Error, Check(Run(), "Dateiname").Status);
    }

    [Theory]
    [InlineData(ElevationKind.AlreadyElevated, CheckStatus.Ok)]
    [InlineData(ElevationKind.ConsentPrompt, CheckStatus.Info)]
    [InlineData(ElevationKind.CredentialsPrompt, CheckStatus.Warning)]
    public void Administratorrechte(ElevationKind kind, CheckStatus expected)
    {
        _system.Elevation = kind;
        Assert.Equal(expected, Check(Run(), "Administratorrechte").Status);
    }

    [Theory]
    [InlineData(null, BitLockerState.Unknown)]
    [InlineData(0, BitLockerState.Off)]
    [InlineData(2, BitLockerState.Off)]
    [InlineData(1, BitLockerState.On)]
    [InlineData(3, BitLockerState.Encrypting)]
    [InlineData(4, BitLockerState.Decrypting)]
    [InlineData(5, BitLockerState.Suspended)]
    [InlineData(6, BitLockerState.On)]
    [InlineData(8, BitLockerState.On)]
    [InlineData(99, BitLockerState.Unknown)]
    public void BitLocker_WerteDerShell(int? value, BitLockerState expected) =>
        Assert.Equal(expected, WindowsSystemInfo.MapBitLocker(value));

    [Theory]
    [InlineData("CN=.NET, O=Microsoft Corporation, L=Redmond, S=Washington, C=US", "Microsoft Corporation")]
    [InlineData("CN=Johannes Schindelin, O=Johannes Schindelin, S=Nordrhein-Westfalen, C=DE", "Johannes Schindelin")]
    [InlineData("CN=Nur Name", null)]
    public void Signierer_Organisation(string subject, string? expected) =>
        Assert.Equal(expected, AuthenticodeVerifier.GetOrganization(subject));
}

public class Disk2VhdLocatorTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "IsolariumTests-" + Guid.NewGuid().ToString("N"));

    public Disk2VhdLocatorTests() => Directory.CreateDirectory(_dir);

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    [Fact]
    public void EigenerPfad_WirdGespeichertUndGefunden()
    {
        var exe = Path.Combine(_dir, "disk2vhd64.exe");
        File.WriteAllBytes(exe, [1, 2, 3]);
        var settings = Path.Combine(_dir, "einstellungen.json");

        new Disk2VhdLocator(settings) { CustomPath = exe }.Find();
        var again = new Disk2VhdLocator(settings);

        Assert.Equal(exe, again.CustomPath);
        Assert.Equal(exe, again.Find());
    }

    [Fact]
    public void LeereDatei_ZaehltNicht()
    {
        var exe = Path.Combine(_dir, "disk2vhd64.exe");
        File.WriteAllBytes(exe, []);
        var locator = new Disk2VhdLocator(Path.Combine(_dir, "e.json")) { CustomPath = exe };
        Assert.NotEqual(exe, locator.Find());
    }

    /// <summary>
    /// „3 Volumes, nicht 3“ las sich im Englischen wie ein Widerspruch – gemeint sind die übrigen Volumes; ohne übrige
    /// entfällt der Zusatz ganz.
    /// </summary>
    [Theory]
    [InlineData("de-DE", 3, 3, "3 Volumes anhaken, die 3 übrigen nicht – ")]
    [InlineData("de-DE", 3, 1, "3 Volumes anhaken, das übrige nicht – ")]
    [InlineData("de-DE", 1, 0, "1 Volume anhaken – ")]
    [InlineData("en-US", 3, 3, "Select 3 volumes, but not the other 3 – ")]
    [InlineData("en-US", 3, 1, "Select 3 volumes, but not the other one – ")]
    [InlineData("en-US", 1, 0, "Select 1 volume – ")]
    public void VolumesOk_NenntDieUebrigenVerstaendlich(string culture, int include, int exclude, string expectedStart)
    {
        using var _ = new Isolarium.Tests.Localization.CultureScope(culture);
        var text = Isolarium.Core.Localization.Loc.Format(Isolarium.SystemImage.Resources.SystemImageStrings.Check_Volumes_Ok,
            ("include", include), ("exclude", exclude));
        Assert.StartsWith(expectedStart, text);
    }
}
