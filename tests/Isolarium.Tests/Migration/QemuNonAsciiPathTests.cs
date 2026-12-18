using System.IO;
using Isolarium.Core.Models;
using Isolarium.Migration;
using Isolarium.Tests.Fakes;

namespace Isolarium.Tests.Migration;

/// <summary>
/// Echter Lauf von qemu-img mit 64-MB-TEST-Platten in Ordnern mit arabischen, chinesischen, japanischen und kyrillischen
/// Namen (Quelle und Ziel), nur unter %TEMP%. LÃ¤uft nur mit ISOLARIUM_QEMU_TEST=1 und installiertem qemu-img â sonst
/// (z. B. in der CI) wird nichts geprÃ¼ft.
/// </summary>
public sealed class QemuNonAsciiPathTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "IsolariumTests-Qemu-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly string? _qemu = Environment.GetEnvironmentVariable("ISOLARIUM_QEMU_TEST") == "1" ? new QemuImgLocator().Find() : null;

    public QemuNonAsciiPathTests()
    {
        // Mit gesetzter Variable muss qemu-img da sein – sonst wäre „grün“ nur ein übersprungener Test.
        if (Environment.GetEnvironmentVariable("ISOLARIUM_QEMU_TEST") == "1")
            Assert.True(_qemu != null, "ISOLARIUM_QEMU_TEST=1, aber qemu-img wurde nicht gefunden.");
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    public static TheoryData<string, string, string, string> Cases => new()
    {
        { "ÙØ¬ÙØ¯-Ø§ÙÙØµØ¯Ø±", "ÙØ±Øµ.vdi", "Ø§ÙÙØ¯Ù", "vdi" },
        { "æµè¯æº", "ç£ç.vdi", "æµè¯ç®æ ", "vdi" },
        { "ãã¹ãå", "ãã£ã¹ã¯.vmdk", "ãã¹ãå", "vmdk" },
        { "ÐÑÑÐ¾ÑÐ½Ð¸Ðº", "Ð´Ð¸ÑÐº.vdi", "Ð¦ÐµÐ»Ñ", "vdi" },
        { "ascii-quelle", "disk.vmdk", "Ziel-æ¥æ¬", "vmdk" },
    };

    /// <summary>Gegenprobe: Ohne BrÃ¼cke scheitert qemu-img an einem chinesischen Ordnernamen (ANSI-Codepage 1252).</summary>
    [Fact]
    public async Task OhneBruecke_ScheitertQemuImgAnNichtAsciiPfad()
    {
        if (_qemu == null || AsciiPathBridge.IsAnsiRepresentable("æµè¯"))
            return;
        var folder = Path.Combine(_root, "æµè¯");
        Directory.CreateDirectory(folder);

        var result = await new ToolRunner().RunAsync(_qemu, ["create", "-f", "vdi", Path.Combine(folder, "disk.vdi"), "64M"]);

        Assert.False(result.ExitCode == 0 && File.Exists(Path.Combine(folder, "disk.vdi")), result.Combined);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Umwandlung_MitNichtAsciiQuelleUndZiel_Gelingt(string sourceFolderName, string fileName, string targetFolderName, string format)
    {
        if (_qemu == null)
            return;
        var sourceFolder = Path.Combine(_root, sourceFolderName);
        var targetFolder = Path.Combine(_root, targetFolderName);
        Directory.CreateDirectory(sourceFolder);
        var source = Path.Combine(sourceFolder, fileName);
        var tools = new ToolRunner();

        // TEST-Platte Ã¼ber die BrÃ¼cke anlegen (qemu-img create hat dasselbe ANSI-Problem)
        var bridge = new AsciiPathBridge();
        var dummy = Path.Combine(_root, "dummy.vdi");
        File.WriteAllText(dummy, "");
        using (var create = bridge.Prepare(dummy, Path.Combine(sourceFolder, "neu." + format), DiskFormat.Vdi))
        {
            var made = await tools.RunAsync(_qemu, ["create", "-f", format, create.Target, "64M"]);
            Assert.True(made.ExitCode == 0, made.Combined);
        }

        File.Move(Path.Combine(sourceFolder, "neu." + format), source);
        var disk = new ForeignDisk(source, format == "vmdk" ? DiskFormat.Vmdk : DiskFormat.Vdi) { FileSizeBytes = new FileInfo(source).Length };
        var info = new ForeignVmInfo
        {
            Kind = ForeignSourceKind.DiskOnly,
            SourceFile = source,
            ConfigFile = source,
            Name = "TEST-Ãbernahme",
            MemoryMB = 512,
            ProcessorCount = 1,
            Firmware = FirmwareType.Efi,
            GuestOs = GuestOsFamily.Linux,
            Disks = [disk],
        };
        var request = new ForeignVmRequest("TEST-" + targetFolderName, targetFolder, 2);

        var targets = await new DiskConversionRunner(tools, new QemuImgLocator(), new FakeHyperVService(), bridge)
            .ConvertAsync(info, request, null, CancellationToken.None);

        var target = Assert.Single(targets);
        Assert.True(File.Exists(target), target);
        Assert.Equal([target], Directory.GetFiles(targetFolder));
        Assert.True(File.Exists(source));
        using var check = bridge.Prepare(target, Path.Combine(targetFolder, "x.vhdx"), DiskFormat.Vhdx);
        var info2 = await tools.RunAsync(_qemu, ["info", check.Source]);
        Assert.True(info2.ExitCode == 0, info2.Combined);
        Assert.Contains("vhdx", info2.Output);
    }
}
