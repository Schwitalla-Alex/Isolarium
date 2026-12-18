using System.Globalization;
using System.Text.RegularExpressions;
using Isolarium.Core;
using Isolarium.Core.Localization;
using Isolarium.Core.Services;
using Isolarium.Migration.Resources;

namespace Isolarium.Migration;

/// <summary>Fortschritt der Umwandlung.</summary>
/// <param name="DiskIndex">Nummer der Platte (ab 1).</param>
/// <param name="Percent">Gesamtfortschritt 0–100 (nach belegter Größe gewichtet).</param>
public sealed record ConversionProgress(int DiskIndex, int DiskCount, string DiskName, double Percent);

/// <summary>
/// Wandelt die Platten der Quelle in dynamisch wachsende VHDX um: VDI/VMDK mit qemu-img, VHD mit
/// Convert-VHD. Die Quelldateien werden nur gelesen. Bei Abbruch oder Fehler werden alle in diesem
/// Lauf angelegten Zieldateien gelöscht – es bleibt keine halbe VM zurück.
/// </summary>
public sealed partial class DiskConversionRunner(IToolRunner tools, IQemuImgLocator locator, IHyperVService hyperV,
    IAsciiPathBridge? bridge = null)
{
    private readonly IAsciiPathBridge _bridge = bridge ?? new AsciiPathBridge();

    /// <summary>Abstand der Größenabfrage bei Convert-VHD (liefert selbst keinen Fortschritt).</summary>
    public TimeSpan PollInterval { get; init; } = TimeSpan.FromMilliseconds(500);

    /// <summary>So lange wird versucht, eine noch gesperrte Zieldatei nach dem Abbruch zu löschen.</summary>
    public TimeSpan DeleteRetryTime { get; init; } = TimeSpan.FromSeconds(15);

    /// <summary>Gibt die Pfade der angelegten VHDX-Dateien in Plattenreihenfolge zurück.</summary>
    public async Task<IReadOnlyList<string>> ConvertAsync(ForeignVmInfo info, ForeignVmRequest request,
        IProgress<ConversionProgress>? progress, CancellationToken cancellationToken)
    {
        var targets = request.TargetPaths(info.Disks.Count);
        var weights = info.Disks.Select(d => (double)Math.Max(1, d.FileSizeBytes ?? d.CapacityBytes ?? 1)).ToList();
        var total = weights.Sum();
        var created = new List<string>();

        try
        {
            Directory.CreateDirectory(request.TargetFolder.Trim());
            var done = 0.0;
            for (var i = 0; i < info.Disks.Count; i++)
            {
                var disk = info.Disks[i];
                var target = targets[i];
                if (File.Exists(target))
                    throw new MigrationException(Loc.Format(MigrationStrings.Convert_TargetExists, ("path", target)));

                var start = done;
                var index = i + 1;
                void Report(double diskPercent) =>
                    progress?.Report(new ConversionProgress(index, info.Disks.Count, disk.FileName,
                        Math.Clamp((start + weights[index - 1] * diskPercent / 100) / total * 100, 0, 100)));

                Report(0);
                created.Add(target);
                if (disk.Format == DiskFormat.Vhd)
                    await ConvertVhdAsync(disk, target, Report, cancellationToken);
                else
                    await ConvertWithQemuAsync(disk, target, created, Report, cancellationToken);
                done += weights[i];
                Report(100);
            }

            return targets;
        }
        catch (Exception ex)
        {
            // Was sich nicht löschen ließ, nennt die App – nie still liegen lassen und „gelöscht“ melden.
            var left = await DeleteAllAsync(created);
            if (left.Count > 0)
                ex.Data[LeftoverFilesKey] = left;
            throw;
        }
    }

    /// <summary>Format-Name für „qemu-img -f“ (ausdrücklich, damit nichts als Rohdaten erkannt wird).</summary>
    internal static string QemuFormat(DiskFormat format) => format switch
    {
        DiskFormat.Vdi => "vdi",
        DiskFormat.Vmdk => "vmdk",
        DiskFormat.Vhd => "vpc",
        DiskFormat.Vhdx => "vhdx",
        _ => throw new MigrationException(MigrationStrings.Convert_UnknownFormat),
    };

    internal static IReadOnlyList<string> QemuArguments(ForeignDisk disk, string target) =>
        ["convert", "-p", "-f", QemuFormat(disk.Format), "-O", "vhdx", "-o", "subformat=dynamic", disk.Path, target];

    /// <summary>Fortschrittszeile von „qemu-img convert -p“: „    (42.17/100%)“.</summary>
    internal static double? ParseQemuProgress(string line) =>
        QemuProgress().Match(line) is { Success: true } m
            ? double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)
            : null;

    private async Task ConvertWithQemuAsync(ForeignDisk disk, string target, List<string> created, Action<double> report,
        CancellationToken cancellationToken)
    {
        var qemu = locator.Find() ?? throw new MigrationException(MigrationStrings.Convert_QemuNotFound);
        // Pfade mit Zeichen außerhalb der ANSI-Codepage über ASCII-Verknüpfungen (qemu-img liest ANSI); räumt immer auf.
        using var paths = _bridge.Prepare(disk.Path, target, disk.Format);
        if (!string.Equals(paths.WrittenFile, target, StringComparison.OrdinalIgnoreCase))
            created.Add(paths.WrittenFile);
        paths.Verify();
        var result = await tools.RunAsync(qemu, QemuArguments(disk with { Path = paths.Source }, paths.Target), line =>
        {
            if (ParseQemuProgress(line) is { } percent)
                report(percent);
        }, cancellationToken);
        if (result.ExitCode != 0)
            throw new MigrationException(Loc.Format(MigrationStrings.Convert_QemuFailed,
                ("file", disk.FileName), ("code", result.ExitCode.ToString(CultureInfo.InvariantCulture))))
            {
                TechnicalDetails = result.Combined,
            };
        paths.Complete();
    }

    /// <summary>Convert-VHD liefert keinen Fortschritt: Größe der wachsenden Zieldatei im Verhältnis zur Quelle.</summary>
    private async Task ConvertVhdAsync(ForeignDisk disk, string target, Action<double> report, CancellationToken cancellationToken)
    {
        using var polling = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var expected = Math.Max(1, disk.FileSizeBytes ?? disk.CapacityBytes ?? 1);
        var poll = Task.Run(async () =>
        {
            while (!polling.IsCancellationRequested)
            {
                try
                {
                    if (File.Exists(target))
                        report(Math.Min(99, new FileInfo(target).Length * 100.0 / expected));
                    await Task.Delay(PollInterval, polling.Token);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (IOException)
                {
                    // Datei gerade gesperrt – beim nächsten Mal.
                }
            }
        }, CancellationToken.None);

        try
        {
            await hyperV.ConvertVhdAsync(disk.Path, target, cancellationToken);
        }
        catch (HyperVException ex)
        {
            throw new MigrationException(Loc.Format(MigrationStrings.Convert_Failed, ("file", disk.FileName), ("reason", ex.Message)), ex)
            {
                TechnicalDetails = ex.TechnicalDetails,
            };
        }
        finally
        {
            await polling.CancelAsync();
            await poll;
        }
    }

    /// <summary>Schlüssel in <see cref="Exception.Data"/>: Zieldateien, die nach einem Fehler oder Abbruch liegen blieben.</summary>
    public const string LeftoverFilesKey = "Isolarium.LeftoverFiles";

    /// <summary>Zieldateien, die sich nach einem Fehler oder Abbruch nicht löschen ließen (Datei und Grund).</summary>
    public static IReadOnlyList<LeftoverFile> GetLeftoverFiles(Exception exception) =>
        exception.Data[LeftoverFilesKey] as IReadOnlyList<LeftoverFile> ?? [];

    /// <summary>Löscht die angelegten Zieldateien; wartet, bis eine noch gesperrte Datei frei ist. Gibt zurück, was blieb.</summary>
    private async Task<List<LeftoverFile>> DeleteAllAsync(IEnumerable<string> files)
    {
        var left = new List<LeftoverFile>();
        foreach (var file in files)
        {
            var until = DateTime.UtcNow + DeleteRetryTime;
            while (true)
            {
                try
                {
                    if (File.Exists(file))
                        File.Delete(file);
                    break;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    if (DateTime.UtcNow > until)
                    {
                        left.Add(new LeftoverFile(file, ex.Message));
                        break;
                    }

                    await Task.Delay(250, CancellationToken.None);
                }
            }
        }

        return left;
    }

    [GeneratedRegex(@"\((\d+(?:\.\d+)?)/100%\)")]
    private static partial Regex QemuProgress();
}

/// <summary>Eine Zieldatei, die sich nicht löschen ließ, mit dem Grund.</summary>
public sealed record LeftoverFile(string Path, string Reason);
