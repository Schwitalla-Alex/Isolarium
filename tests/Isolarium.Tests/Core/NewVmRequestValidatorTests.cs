using Isolarium.Core.Models;
using Isolarium.Core.Validation;

namespace Isolarium.Tests.Core;

public class NewVmRequestValidatorTests
{
    private readonly FakeFileSystem _fs = new();
    private readonly NewVmRequestValidator _validator;

    public NewVmRequestValidatorTests() => _validator = new NewVmRequestValidator(_fs);

    private static NewVmRequest Valid() => new()
    {
        Name = "TEST-Win11",
        Path = @"D:\Hyper-V",
        Generation = 2,
        MemoryStartupMB = 4096,
        ProcessorCount = 2,
        DiskMode = DiskMode.New,
        NewDiskSizeGB = 64,
    };

    private ValidationResult Validate(NewVmRequest r, params string[] existing) => _validator.Validate(r, existing, 8);

    [Fact]
    public void GueltigeEingaben_SindGueltig()
    {
        var result = Validate(Valid());
        Assert.True(result.IsValid, string.Join(Environment.NewLine, result.AllMessages));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" Leerzeichen")]
    [InlineData("Mit/Schrägstrich")]
    [InlineData("Frage?")]
    [InlineData("Punkt.")]
    public void UngueltigerName_WirdGemeldet(string name)
    {
        var result = Validate(Valid() with { Name = name });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.Name)));
    }

    [Fact]
    public void ZuLangerName_WirdGemeldet()
    {
        var result = Validate(Valid() with { Name = new string('a', 101) });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.Name)));
    }

    [Fact]
    public void DoppelterName_WirdOhneGrossKleinschreibungErkannt()
    {
        var result = Validate(Valid(), "test-win11");
        Assert.Contains(result.For(nameof(NewVmRequest.Name)), m => m.Contains("bereits"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(@"relativ\pfad")]
    [InlineData(@"X:\Gibt\Es\Nicht")]
    public void UngueltigerSpeicherort_WirdGemeldet(string path)
    {
        var result = Validate(Valid() with { Path = path });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.Path)));
    }

    [Theory]
    [InlineData(16)]
    [InlineData(2049)]
    public void UngueltigerArbeitsspeicher_WirdGemeldet(long mb)
    {
        var result = Validate(Valid() with { MemoryStartupMB = mb });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.MemoryStartupMB)));
    }

    [Fact]
    public void Speicher_MehrAlsDerRechnerHat_WirdGemeldet()
    {
        const long host = 16L * 1024 * 1024 * 1024; // 16 GB
        Assert.NotEmpty(_validator.Validate(Valid() with { MemoryStartupMB = 20000 }, [], 8, host)
            .For(nameof(NewVmRequest.MemoryStartupMB)));
        Assert.True(_validator.Validate(Valid() with { MemoryStartupMB = 16384 }, [], 8, host).IsValid);

        // Dynamisches Maximum darf über dem Hostspeicher liegen.
        Assert.True(_validator.Validate(Valid() with { DynamicMemory = true, MemoryStartupMB = 4096, MemoryMinimumMB = 512, MemoryMaximumMB = 65536 }, [], 8, host).IsValid);

        // Unbekannter Hostspeicher: keine Prüfung.
        Assert.True(_validator.Validate(Valid() with { MemoryStartupMB = 20000 }, [], 8).IsValid);
    }

    [Fact]
    public void DynamischerSpeicher_MinimumUeberStart_WirdGemeldet()
    {
        var result = Validate(Valid() with { DynamicMemory = true, MemoryStartupMB = 2048, MemoryMinimumMB = 4096, MemoryMaximumMB = 8192 });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.MemoryMinimumMB)));
    }

    [Fact]
    public void DynamischerSpeicher_MaximumUnterStart_WirdGemeldet()
    {
        var result = Validate(Valid() with { DynamicMemory = true, MemoryStartupMB = 4096, MemoryMinimumMB = 512, MemoryMaximumMB = 2048 });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.MemoryMaximumMB)));
    }

    [Fact]
    public void FesterSpeicher_IgnoriertMinimumUndMaximum()
    {
        var result = Validate(Valid() with { DynamicMemory = false, MemoryMinimumMB = 99999, MemoryMaximumMB = 1 });
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    public void ProzessorAnzahlAusserhalbDesHosts_WirdGemeldet(int cpus)
    {
        var result = Validate(Valid() with { ProcessorCount = cpus });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.ProcessorCount)));
    }

    [Fact]
    public void NeueFestplatte_DieSchonExistiert_WirdGemeldet()
    {
        var request = Valid();
        _fs.Files.Add(request.GetNewDiskPath());
        var result = Validate(request);
        Assert.NotEmpty(result.For(nameof(NewVmRequest.NewDiskSizeGB)));
    }

    [Fact]
    public void NeueFestplatte_PfadWirdAusSpeicherortUndNamenGebildet()
    {
        Assert.Equal(@"D:\Hyper-V\TEST-Win11\Virtual Hard Disks\TEST-Win11.vhdx", Valid().GetNewDiskPath());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(70000)]
    public void NeueFestplatte_UngueltigeGroesse_WirdGemeldet(int gb)
    {
        var result = Validate(Valid() with { NewDiskSizeGB = gb });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.NewDiskSizeGB)));
    }

    [Fact]
    public void VorhandeneFestplatte_MussExistieren()
    {
        var result = Validate(Valid() with { DiskMode = DiskMode.Existing, ExistingDiskPath = @"D:\fehlt.vhdx" });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.ExistingDiskPath)));
    }

    [Fact]
    public void VorhandeneFestplatte_VhdBeiGeneration2_WirdGemeldet()
    {
        _fs.Files.Add(@"D:\alt.vhd");
        var result = Validate(Valid() with { DiskMode = DiskMode.Existing, ExistingDiskPath = @"D:\alt.vhd" });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.ExistingDiskPath)));
    }

    [Fact]
    public void VorhandeneFestplatte_Gueltig()
    {
        _fs.Files.Add(@"D:\platte.vhdx");
        var result = Validate(Valid() with { DiskMode = DiskMode.Existing, ExistingDiskPath = @"D:\platte.vhdx" });
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Iso_MussIsoDateiSeinUndExistieren()
    {
        Assert.NotEmpty(Validate(Valid() with { InstallFromIso = true, IsoPath = @"D:\setup.exe" }).For(nameof(NewVmRequest.IsoPath)));
        Assert.NotEmpty(Validate(Valid() with { InstallFromIso = true, IsoPath = @"D:\fehlt.iso" }).For(nameof(NewVmRequest.IsoPath)));
        Assert.NotEmpty(Validate(Valid() with { InstallFromIso = true, IsoPath = null }).For(nameof(NewVmRequest.IsoPath)));

        _fs.Files.Add(@"D:\win11.iso");
        Assert.True(Validate(Valid() with { InstallFromIso = true, IsoPath = @"D:\win11.iso" }).IsValid);

        // Bewusst ohne Installationsmedium: ISO-Pfad wird nicht geprüft.
        Assert.True(Validate(Valid() with { InstallFromIso = false, IsoPath = @"D:\fehlt.iso" }).IsValid);
    }

    [Fact]
    public void EigenerSpeicherort_OhneSchreibrecht_WirdGemeldet()
    {
        _fs.ReadOnlyFolders.Add(@"C:\ProgramData\Microsoft\Windows\Hyper-V");
        var result = Validate(Valid() with { Path = @"C:\ProgramData\Microsoft\Windows\Hyper-V" });
        Assert.Contains(result.For(nameof(NewVmRequest.Path)), m => m.Contains("nichts anlegen"));
    }

    [Fact]
    public void Standardspeicherort_ProeftNurDenFestplattenordner()
    {
        // In den Hyper-V-Standardordner darf der Benutzer nicht schreiben – das ist beim
        // Standardspeicherort egal, weil Hyper-V die Konfiguration selbst ablegt.
        _fs.ReadOnlyFolders.Add(@"C:\ProgramData\Microsoft\Windows\Hyper-V");
        var request = Valid() with
        {
            Path = @"C:\ProgramData\Microsoft\Windows\Hyper-V",
            UseHostDefaultLocation = true,
            HostDiskFolder = @"C:\ProgramData\Microsoft\Windows\Virtual Hard Disks",
        };
        Assert.True(Validate(request).IsValid);

        _fs.ReadOnlyFolders.Add(@"C:\ProgramData\Microsoft\Windows\Virtual Hard Disks");
        Assert.NotEmpty(Validate(request).For(nameof(NewVmRequest.NewDiskSizeGB)));
    }

    [Fact]
    public void Standardspeicherort_FestplatteLiegtImHostOrdner()
    {
        var request = Valid() with { UseHostDefaultLocation = true, HostDiskFolder = @"C:\VHD" };
        Assert.Equal(@"C:\VHD\TEST-Win11.vhdx", request.GetNewDiskPath());

        _fs.Files.Add(@"C:\VHD\TEST-Win11.vhdx");
        Assert.NotEmpty(Validate(request).For(nameof(NewVmRequest.NewDiskSizeGB)));
    }

    [Theory]
    [InlineData(@"C:\ProgramData\Microsoft\Windows\Hyper-V", @"c:\programdata\microsoft\windows\hyper-v\", true)]
    [InlineData(@"D:\VMs", @"D:\VMs\Sub", false)]
    [InlineData("", @"D:\VMs", false)]
    public void IsSameFolder(string a, string b, bool expected) => Assert.Equal(expected, NewVmRequest.IsSameFolder(a, b));

    [Fact]
    public void Tpm_NurBeiGeneration2()
    {
        var result = Validate(Valid() with { Generation = 1, EnableTpm = true });
        Assert.NotEmpty(result.For(nameof(NewVmRequest.EnableTpm)));
    }
}
