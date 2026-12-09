using System.Buffers.Binary;
using System.IO;
using System.Text;
using Isolarium.Core.Checks;
using Isolarium.Migration;
using Isolarium.Tests.Fakes;

namespace Isolarium.Tests.Migration;

/// <summary>Attrappe für Hilfsprogramme: <see cref="Handler"/> entscheidet je Aufruf.</summary>
internal sealed class FakeToolRunner : IToolRunner
{
    public List<(string File, IReadOnlyList<string> Args)> Calls { get; } = [];

    public Func<string, IReadOnlyList<string>, Action<string>?, CancellationToken, Task<ToolResult>> Handler { get; set; } =
        (_, _, _, _) => Task.FromResult(new ToolResult(0, "", ""));

    public Task<ToolResult> RunAsync(string fileName, IReadOnlyList<string> arguments, Action<string>? onLine = null,
        CancellationToken cancellationToken = default)
    {
        Calls.Add((fileName, arguments));
        return Handler(fileName, arguments, onLine, cancellationToken);
    }
}

internal sealed class FakeQemuLocator(string? path = @"C:\Programme\qemu\qemu-img.exe") : IQemuImgLocator
{
    public string? CustomPath { get; set; }
    public string? Find() => CustomPath ?? path;
}

/// <summary>Prüfliste (reine Logik).</summary>
public class ForeignVmCheckerTests
{
    private static readonly ForeignDisk Vdi = new(@"C:\VB\TEST.vdi", DiskFormat.Vdi, 20L << 30) { FileSizeBytes = 5L << 30, AllFiles = [@"C:\VB\TEST.vdi"] };

    private static ForeignVmInfo Info(params ForeignDisk[] disks) => new()
    {
        Kind = ForeignSourceKind.VirtualBox,
        SourceFile = @"C:\VB\TEST.vbox",
        ConfigFile = @"C:\VB\TEST.vbox",
        Name = "TEST",
        MemoryMB = 4096,
        ProcessorCount = 2,
        Firmware = FirmwareType.Efi,
        GuestOs = GuestOsFamily.Linux,
        Disks = disks.Length == 0 ? [Vdi] : disks,
    };

    private static readonly ForeignVmRequest Request = new("TEST", @"C:\Hyper-V\Festplatten", 2);

    private static readonly ForeignVmEnvironment Good = new()
    {
        QemuImgPath = @"C:\qemu\qemu-img.exe",
        FreeBytes = 500L << 30,
        TargetFolderExists = true,
        TargetWritable = true,
    };

    private static CheckResult Get(ForeignVmCheckReport report, string title) => Assert.Single(report.Checks, c => c.Title == title);

    [Fact]
    public void AllesInOrdnung_KeineFehler()
    {
        var report = ForeignVmChecker.Check(Info(), Request, Good);

        Assert.False(report.HasErrors);
        Assert.Equal(CheckStatus.Ok, Get(report, "Umwandlungswerkzeug").Status);
        Assert.Equal(CheckStatus.Ok, Get(report, "Generation").Status);
        Assert.Contains("Microsoft UEFI Certificate Authority", Get(report, "Gastsystem").Details);
    }

    [Fact]
    public void QemuFehlt_Fehler_NurVhd_BrauchtKeinQemu()
    {
        var missing = Good with { QemuImgPath = null };
        Assert.Equal(CheckStatus.Error, Get(ForeignVmChecker.Check(Info(), Request, missing), "Umwandlungswerkzeug").Status);

        var vhd = new ForeignDisk(@"C:\VB\TEST.vhd", DiskFormat.Vhd) { FileSizeBytes = 1L << 30 };
        var report = ForeignVmChecker.Check(Info(vhd), Request, missing);
        Assert.Contains("Convert-VHD", Get(report, "Umwandlungswerkzeug").Details);
        Assert.False(report.HasErrors);
    }

    [Fact]
    public void Snapshots_FehlerMitHinweisZusammenfuehren()
    {
        var info = Info(Vdi with { IsDifferencing = true, ParentHint = "TEST.vdi" }) with { SnapshotHints = ["Die VM hat einen Snapshot."] };

        var check = Get(ForeignVmChecker.Check(info, Request, Good), "Snapshots");

        Assert.Equal(CheckStatus.Error, check.Status);
        Assert.Contains("Elternplatte „TEST.vdi“", check.Details);
        Assert.Contains("aktuelle Stand", check.Details);
        Assert.Contains("VirtualBox", check.Action);
    }

    [Fact]
    public void GesperrteDateiOderLck_Fehler_GespeicherterZustand_Warnung()
    {
        Assert.Equal(CheckStatus.Error, Get(ForeignVmChecker.Check(Info(), Request, Good with { LockedFiles = [Vdi.Path] }), "Quell-VM").Status);
        Assert.Equal(CheckStatus.Error, Get(ForeignVmChecker.Check(Info(), Request, Good with { LockFolders = [@"C:\VB\TEST.vmx.lck"] }), "Quell-VM").Status);
        Assert.Equal(CheckStatus.Warning, Get(ForeignVmChecker.Check(Info() with { HasSavedState = true }, Request, Good), "Quell-VM").Status);
    }

    [Fact]
    public void Speicherplatz_ZuWenig_Fehler()
    {
        var report = ForeignVmChecker.Check(Info(), Request, Good with { FreeBytes = 6L << 30 }); // 5 GB + 10 % + 2 GB > 6 GB

        Assert.Equal(CheckStatus.Error, Get(report, "Speicherplatz").Status);
        Assert.Equal((5L << 30) + (5L << 30) / 10 + ForeignVmChecker.FixedReserveBytes, ForeignVmChecker.RequiredWithReserve(5L << 30));
    }

    [Fact]
    public void Ova_GepacktKnapp_Warnung()
    {
        var info = Info(Vdi with { Format = DiskFormat.Vmdk, FileSizeBytes = 1L << 30, CapacityBytes = 100L << 30 }) with { Kind = ForeignSourceKind.Ovf };

        Assert.Equal(CheckStatus.Warning, Get(ForeignVmChecker.Check(info, Request, Good with { FreeBytes = 50L << 30 }), "Speicherplatz").Status);
    }

    [Fact]
    public void FirmwareUnbekannt_WarnungMitErklaerung_GewaehlteAndereGeneration_Warnung()
    {
        var unknown = Info() with { Firmware = FirmwareType.Unknown };
        var check = Get(ForeignVmChecker.Check(unknown, Request with { Generation = null }, Good), "Generation");
        Assert.Equal(CheckStatus.Warning, check.Status);
        Assert.Contains("häufigste Grund", check.Details);

        var mismatch = Get(ForeignVmChecker.Check(Info(), Request with { Generation = 1 }, Good), "Generation");
        Assert.Equal(CheckStatus.Warning, mismatch.Status);
        Assert.Contains("passend wäre Generation 2", mismatch.Details);
    }

    [Fact]
    public void WindowsGast_WarnungGuestAdditionsUndAktivierung()
    {
        var check = Get(ForeignVmChecker.Check(Info() with { GuestOs = GuestOsFamily.Windows, GuestOsText = "Windows11_64" }, Request, Good), "Gastsystem");

        Assert.Equal(CheckStatus.Warning, check.Status);
        Assert.Contains("VirtualBox Guest Additions", check.Details);
        Assert.Contains("aktiviert", check.Details);
    }

    [Fact]
    public void ZieldateiVorhanden_Fehler_FehlendePlatte_Fehler_KeinePlatte_Fehler()
    {
        Assert.Equal(CheckStatus.Error, Get(ForeignVmChecker.Check(Info(), Request, Good with { ExistingTargets = [@"C:\Hyper-V\Festplatten\TEST.vhdx"] }), "Zieldatei").Status);
        Assert.Equal(CheckStatus.Error, Get(ForeignVmChecker.Check(Info(Vdi with { Exists = false }), Request, Good), "Festplatte fehlt").Status);
        Assert.True(ForeignVmChecker.Check(Info() with { Disks = [] }, Request, Good).HasErrors);
    }

    [Fact]
    public void Zielpfade_ErstePlatteName_WeitereMitNummer()
    {
        Assert.Equal([@"D:\Ziel\Neu.vhdx", @"D:\Ziel\Neu-2.vhdx", @"D:\Ziel\Neu-3.vhdx"],
            new ForeignVmRequest(" Neu ", @"D:\Ziel", 2).TargetPaths(3));
    }
}

/// <summary>Analyse mit echten, winzigen Testdateien in einem Ordner unter %TEMP% (wird gelöscht).</summary>
public sealed class ForeignVmAnalyzerTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "TEST-Uebernahme-" + Guid.NewGuid().ToString("N"));
    private readonly FakeToolRunner _tools = new();

    public ForeignVmAnalyzerTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private ForeignVmAnalyzer Create() => new(_tools, Path.Combine(_folder, "temp"));

    private string WriteVdi(string name, bool differencing = false)
    {
        var header = new byte[1024];
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(64), 0xBEDA107F);
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(76), differencing ? 4u : 1u);
        BinaryPrimitives.WriteUInt64LittleEndian(header.AsSpan(368), 64UL << 20);
        var path = Path.Combine(_folder, name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, header);
        return path;
    }

    [Fact]
    public async Task NurPlatte_FindetVboxImSelbenOrdner()
    {
        var vdi = WriteVdi("TEST-VM.vdi");
        File.WriteAllText(Path.Combine(_folder, "Andere.vbox"), "<VirtualBox><Machine name=\"Andere\"/></VirtualBox>");
        File.WriteAllText(Path.Combine(_folder, "TEST-VM.vbox"), """
            <VirtualBox><Machine name="TEST-VM" OSType="Debian_64">
              <MediaRegistry><HardDisks><HardDisk uuid="{e0000000-0000-0000-0000-000000000001}" location="TEST-VM.vdi" format="VDI"/></HardDisks></MediaRegistry>
              <Hardware><CPU count="2"/><Memory RAMSize="1024"/><Firmware type="EFI"/></Hardware>
              <StorageControllers><StorageController name="SATA">
                <AttachedDevice type="HardDisk" port="0" device="0"><Image uuid="{e0000000-0000-0000-0000-000000000001}"/></AttachedDevice>
              </StorageController></StorageControllers>
            </Machine></VirtualBox>
            """);

        using var analysis = await Create().AnalyzeAsync(vdi);

        Assert.Equal(ForeignSourceKind.VirtualBox, analysis.Info.Kind);
        Assert.Equal(vdi, analysis.Info.SourceFile);
        Assert.Equal(1024, analysis.Info.MemoryMB);
        Assert.Equal(FirmwareType.Efi, analysis.Info.Firmware);
        var disk = Assert.Single(analysis.Info.Disks);
        Assert.Equal(64L << 20, disk.CapacityBytes);
        Assert.Equal(1024, disk.FileSizeBytes);
        Assert.False(analysis.Info.HasSnapshots);
    }

    [Fact]
    public async Task NurPlatte_OhneKonfiguration_DiskOnly_SnapshotOrdnerWirdErkannt()
    {
        var vdi = WriteVdi("TEST-Einzeln.vdi");
        WriteVdi(Path.Combine("Snapshots", "{f0000000-0000-0000-0000-000000000001}.vdi"), differencing: true);

        using var analysis = await Create().AnalyzeAsync(vdi);

        Assert.Equal(ForeignSourceKind.DiskOnly, analysis.Info.Kind);
        Assert.Equal("TEST-Einzeln", analysis.Info.Name);
        Assert.Equal(FirmwareType.Unknown, analysis.Info.Firmware);
        Assert.True(analysis.Info.HasSnapshots);
        Assert.Contains("Snapshots", Assert.Single(analysis.Info.SnapshotHints));
    }

    [Fact]
    public async Task Vmx_MitVmsdUndSnapshotPlatte_Snapshots()
    {
        File.WriteAllText(Path.Combine(_folder, "TEST-VMw-000001.vmdk"), "# Disk DescriptorFile\nparentCID=1234abcd\nparentFileNameHint=\"TEST-VMw.vmdk\"\nRW 2048 SPARSE \"TEST-VMw-000001-s001.vmdk\"\n");
        File.WriteAllText(Path.Combine(_folder, "TEST-VMw.vmsd"), "snapshot.numSnapshots = \"1\"\n");
        var vmx = Path.Combine(_folder, "TEST-VMw.vmx");
        File.WriteAllText(vmx, "displayName = \"TEST-VMw\"\nscsi0:0.fileName = \"TEST-VMw-000001.vmdk\"\n");

        using var analysis = await Create().AnalyzeAsync(vmx);

        Assert.True(analysis.Info.HasSnapshots);
        var disk = Assert.Single(analysis.Info.Disks);
        Assert.True(disk.IsDifferencing);
        Assert.False(disk.Exists); // Extent „-s001“ fehlt
        Assert.Contains(analysis.Info.SnapshotHints, h => h.Contains("TEST-VMw.vmsd"));
    }

    [Fact]
    public async Task UnbekannteEndung_VerstaendlicherFehler()
    {
        var file = Path.Combine(_folder, "TEST.qcow2");
        File.WriteAllText(file, "x");
        var ex = await Assert.ThrowsAsync<MigrationException>(() => Create().AnalyzeAsync(file));
        Assert.Contains("nicht unterstützt", ex.Message);
    }

    [Fact]
    public async Task Ova_UnsichererPfad_WirdNichtEntpackt()
    {
        var ova = Path.Combine(_folder, "TEST.ova");
        File.WriteAllText(ova, "x");
        _tools.Handler = (_, args, _, _) => Task.FromResult(new ToolResult(0, "TEST.ovf\n../../boese.exe\n", ""));

        var ex = await Assert.ThrowsAsync<MigrationException>(() => Create().AnalyzeAsync(ova));

        Assert.Contains("unzulässigen Pfad", ex.Message);
        Assert.Single(_tools.Calls); // nur „tar -tf“, kein Entpacken
        Assert.False(Directory.Exists(Path.Combine(_folder, "temp")) && Directory.EnumerateDirectories(Path.Combine(_folder, "temp")).Any());
    }

    [Theory]
    [InlineData("TEST.ovf", true)]
    [InlineData("ordner/TEST-disk1.vmdk", true)]
    [InlineData("../boese", false)]
    [InlineData("/etc/passwd", false)]
    [InlineData(@"C:\Windows\x.dll", false)]
    [InlineData(@"a\..\..\b", false)]
    public void Ova_SichereEintraege(string entry, bool safe) => Assert.Equal(safe, ForeignVmAnalyzer.IsSafeEntry(entry));

    /// <summary>Echte .ova (mit tar.exe aus Windows gebaut und entpackt); der temporäre Ordner wird aufgeräumt.</summary>
    [Fact]
    public async Task Ova_Echt_EntpacktLiestUndRaeumtAuf()
    {
        var build = Path.Combine(_folder, "bau");
        Directory.CreateDirectory(build);
        File.WriteAllText(Path.Combine(build, "TEST-OVA.ovf"), """
            <Envelope xmlns="http://schemas.dmtf.org/ovf/envelope/1" xmlns:ovf="http://schemas.dmtf.org/ovf/envelope/1"
                      xmlns:rasd="http://schemas.dmtf.org/wbem/wscim/1/cim-schema/2/CIM_ResourceAllocationSettingData">
              <References><File ovf:id="f1" ovf:href="TEST-OVA-disk1.vmdk"/></References>
              <DiskSection><Disk ovf:diskId="d1" ovf:fileRef="f1" ovf:capacity="1048576"/></DiskSection>
              <VirtualSystem ovf:id="TEST-OVA"><Name>TEST-OVA</Name>
                <VirtualHardwareSection>
                  <Item><rasd:ResourceType>4</rasd:ResourceType><rasd:VirtualQuantity>512</rasd:VirtualQuantity></Item>
                  <Item><rasd:HostResource>ovf:/disk/d1</rasd:HostResource><rasd:ResourceType>17</rasd:ResourceType></Item>
                </VirtualHardwareSection>
              </VirtualSystem>
            </Envelope>
            """);
        File.WriteAllText(Path.Combine(build, "TEST-OVA-disk1.vmdk"), "# Disk DescriptorFile\nparentCID=ffffffff\nRW 2048 FLAT \"TEST-OVA-disk1.vmdk\" 0\n");
        var ova = Path.Combine(_folder, "TEST-OVA.ova");
        var tar = await new ToolRunner().RunAsync(ForeignVmAnalyzer.TarPath, ["-cf", ova, "-C", build, "TEST-OVA.ovf", "TEST-OVA-disk1.vmdk"]);
        Assert.Equal(0, tar.ExitCode);

        var analyzer = new ForeignVmAnalyzer(new ToolRunner(), Path.Combine(Path.GetTempPath(), "Isolarium-Test-" + Guid.NewGuid().ToString("N")));
        string? temp;
        using (var analysis = await analyzer.AnalyzeAsync(ova))
        {
            temp = analysis.TempFolder;
            Assert.True(Directory.Exists(temp));
            Assert.Equal("TEST-OVA", analysis.Info.Name);
            Assert.Equal(ova, analysis.Info.SourceFile);
            Assert.Equal(512, analysis.Info.MemoryMB);
            Assert.Equal(FirmwareType.Unknown, analysis.Info.Firmware);
            Assert.StartsWith(temp!, Assert.Single(analysis.Info.Disks).Path);
        }

        Assert.False(Directory.Exists(temp));
        Directory.Delete(Path.GetDirectoryName(temp)!, recursive: true);
    }
}

/// <summary>Umwandlung mit Attrappen: Fortschritt, Abbruch und Fehler räumen die Zieldateien auf.</summary>
public sealed class DiskConversionRunnerTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "TEST-Umwandlung-" + Guid.NewGuid().ToString("N"));
    private readonly FakeToolRunner _tools = new();
    private readonly FakeHyperVService _hyperV = new();

    public DiskConversionRunnerTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private DiskConversionRunner Create() => new(_tools, new FakeQemuLocator(), _hyperV) { PollInterval = TimeSpan.FromMilliseconds(20), DeleteRetryTime = TimeSpan.FromSeconds(1) };

    private static ForeignVmInfo Info(params ForeignDisk[] disks) => new()
    {
        Kind = ForeignSourceKind.DiskOnly,
        SourceFile = disks[0].Path,
        Disks = disks,
    };

    private ForeignVmRequest Request => new("TEST-Neu", Path.Combine(_folder, "Ziel"), 2);

    /// <summary>Simuliert qemu-img: legt die Zieldatei an und meldet Fortschritt.</summary>
    private Task<ToolResult> FakeQemu(IReadOnlyList<string> args, Action<string>? onLine)
    {
        File.WriteAllBytes(args[^1], [1]);
        onLine?.Invoke("    (0.00/100%)");
        onLine?.Invoke("    (50.00/100%)");
        onLine?.Invoke("    (100.00/100%)");
        return Task.FromResult(new ToolResult(0, "", ""));
    }

    [Fact]
    public async Task ZweiPlatten_QemuUndConvertVhd_FortschrittGewichtet()
    {
        _tools.Handler = (_, args, onLine, _) => FakeQemu(args, onLine);
        var info = Info(
            new ForeignDisk(@"C:\Quelle\TEST.vdi", DiskFormat.Vdi) { FileSizeBytes = 300 },
            new ForeignDisk(@"C:\Quelle\TEST-Daten.vhd", DiskFormat.Vhd) { FileSizeBytes = 100 });
        var reports = new List<ConversionProgress>();

        var result = await Create().ConvertAsync(info, Request, new SyncProgress<ConversionProgress>(reports.Add), CancellationToken.None);

        Assert.Equal([Path.Combine(_folder, "Ziel", "TEST-Neu.vhdx"), Path.Combine(_folder, "Ziel", "TEST-Neu-2.vhdx")], result);
        Assert.All(result, f => Assert.True(File.Exists(f)));
        var (file, args) = Assert.Single(_tools.Calls);
        Assert.Equal(@"C:\Programme\qemu\qemu-img.exe", file);
        Assert.Equal(["convert", "-p", "-f", "vdi", "-O", "vhdx", "-o", "subformat=dynamic", @"C:\Quelle\TEST.vdi", result[0]], args);
        Assert.Contains(_hyperV.Calls, c => c == $@"ConvertVhd:C:\Quelle\TEST-Daten.vhd->{result[1]}");
        Assert.Contains(reports, r => r is { DiskIndex: 1, Percent: 37.5 }); // 50 % von 300 / 400
        Assert.Equal(100, reports[^1].Percent);
    }

    [Fact]
    public async Task Abbruch_LoeschtAlleZieldateienDiesesLaufs()
    {
        using var cts = new CancellationTokenSource();
        _tools.Handler = async (_, args, onLine, ct) =>
        {
            if (args[^1].EndsWith("-2.vhdx", StringComparison.Ordinal))
            {
                File.WriteAllBytes(args[^1], [1, 2]); // halb geschrieben
                onLine?.Invoke("(10.00/100%)");
                await cts.CancelAsync();
                await Task.Delay(Timeout.Infinite, ct);
            }

            return await FakeQemu(args, onLine);
        };
        var info = Info(new ForeignDisk(@"C:\Q\a.vmdk", DiskFormat.Vmdk), new ForeignDisk(@"C:\Q\b.vmdk", DiskFormat.Vmdk));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Create().ConvertAsync(info, Request, null, cts.Token));

        Assert.Empty(Directory.GetFiles(Path.Combine(_folder, "Ziel")));
    }

    [Fact]
    public async Task QemuFehler_MeldungMitDetails_ZieldateiGeloescht()
    {
        _tools.Handler = (_, args, _, _) =>
        {
            File.WriteAllBytes(args[^1], [1]);
            return Task.FromResult(new ToolResult(1, "", "qemu-img: Could not open 'x': Invalid argument"));
        };

        var ex = await Assert.ThrowsAsync<MigrationException>(() =>
            Create().ConvertAsync(Info(new ForeignDisk(@"C:\Q\a.vdi", DiskFormat.Vdi)), Request, null, CancellationToken.None));

        Assert.Contains("ließ sich nicht umwandeln", ex.Message);
        Assert.Contains("Invalid argument", ex.TechnicalDetails);
        Assert.Empty(Directory.GetFiles(Path.Combine(_folder, "Ziel")));
    }

    [Fact]
    public async Task VorhandeneZieldatei_WirdNieUeberschrieben()
    {
        Directory.CreateDirectory(Path.Combine(_folder, "Ziel"));
        var existing = Path.Combine(_folder, "Ziel", "TEST-Neu.vhdx");
        File.WriteAllText(existing, "alt");

        await Assert.ThrowsAsync<MigrationException>(() =>
            Create().ConvertAsync(Info(new ForeignDisk(@"C:\Q\a.vdi", DiskFormat.Vdi)), Request, null, CancellationToken.None));

        Assert.Equal("alt", File.ReadAllText(existing));
        Assert.Empty(_tools.Calls);
    }

    [Fact]
    public async Task ConvertVhd_Abbruch_LoeschtZieldatei()
    {
        using var cts = new CancellationTokenSource();
        _hyperV.ConvertVhd = async (_, target, ct) =>
        {
            File.WriteAllBytes(target, new byte[50]);
            await cts.CancelAsync();
            await Task.Delay(Timeout.Infinite, ct);
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Create().ConvertAsync(Info(new ForeignDisk(@"C:\Q\a.vhd", DiskFormat.Vhd) { FileSizeBytes = 100 }), Request, null, cts.Token));

        Assert.Empty(Directory.GetFiles(Path.Combine(_folder, "Ziel")));
    }

    [Theory]
    [InlineData("    (42.17/100%)", 42.17)]
    [InlineData("(100.00/100%)", 100.0)]
    [InlineData("qemu-img: warning", null)]
    public void QemuFortschritt(string line, double? expected) => Assert.Equal(expected, DiskConversionRunner.ParseQemuProgress(line));

    /// <summary>IProgress ohne SynchronizationContext (Meldungen sofort, in Reihenfolge).</summary>
    private sealed class SyncProgress<T>(Action<T> report) : IProgress<T>
    {
        public void Report(T value) => report(value);
    }
}
