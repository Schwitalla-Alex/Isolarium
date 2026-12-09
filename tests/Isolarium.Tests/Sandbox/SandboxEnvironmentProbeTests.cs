using System.Collections.Concurrent;
using System.Diagnostics;
using Isolarium.Sandbox;

namespace Isolarium.Tests.Sandbox;

/// <summary>Attrappen für Laufwerke, Geräte, Richtlinien, Speicher und Pfade.</summary>
internal sealed class FakeDriveInfoProvider : IDriveInfoProvider
{
    public List<DriveEntry> Drives { get; set; } = [];
    public int Calls { get; private set; }

    public IReadOnlyList<DriveEntry> GetDrives() { Calls++; return Drives.ToList(); }

    public Task<IReadOnlyList<DriveEntry>> GetDetailedDrivesAsync(TimeSpan networkTimeout, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<DriveEntry>>(Drives.ToList());
}

internal sealed class FakeDeviceInfoProvider : IDeviceInfoProvider
{
    public DeviceInfo Devices { get; set; } = DeviceInfo.All;
    public int Calls { get; private set; }
    public DeviceInfo GetDevices() { Calls++; return Devices; }
}

internal sealed class FakePolicyReader : ISandboxPolicyReader
{
    public SandboxPolicy Policy { get; set; } = SandboxPolicy.AllowAll;
    public SandboxPolicy Read() => Policy;
}

internal sealed class FakeMemoryInfo : IMemoryInfo
{
    public long Total { get; set; } = 32L * 1024 * 1024 * 1024;
    public long Free { get; set; } = 16L * 1024 * 1024 * 1024;
    public (long TotalBytes, long FreeBytes) Read() => (Total, Free);
}

/// <summary>Pfade: vorhanden, fehlend oder hängend (blockiert, bis <see cref="Release"/>).</summary>
internal sealed class FakePathProbe : IPathProbe
{
    private readonly ManualResetEventSlim _release = new(false);
    public HashSet<string> Directories { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> Files { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> Hanging { get; } = new(StringComparer.OrdinalIgnoreCase);
    public ConcurrentQueue<string> Calls { get; } = new();

    public bool DirectoryExists(string path)
    {
        Calls.Enqueue(path);
        if (Hanging.Contains(path))
            _release.Wait(TimeSpan.FromSeconds(10));
        return Directories.Contains(path);
    }

    public bool FileExists(string path) => Files.Contains(path);

    public void Release() => _release.Set();
}

public class SandboxEnvironmentProbeTests
{
    private readonly FakeSandboxService _sandbox = new();
    private readonly FakeDriveInfoProvider _drives = new();
    private readonly FakeDeviceInfoProvider _devices = new();
    private readonly FakePolicyReader _policy = new();
    private readonly FakeMemoryInfo _memory = new();
    private readonly FakePathProbe _paths = new();
    private DateTimeOffset _now = new(2026, 12, 8, 12, 0, 0, TimeSpan.Zero);

    private static readonly DriveEntry NetS = new('S', DriveKind.Network, "Team", null, true, false, @"\\fileserver\Team");
    private static readonly SandboxShare ShareS = new() { Path = @"S:\Projekte", DriveKind = DriveKind.Network, NetworkPath = @"\\fileserver\Team\Projekte" };

    /// <param name="networkTimeout">Kurz nur für Tests mit hängendem Pfad, sonst großzügig (siehe <see cref="TestTimeouts"/>).</param>
    private SandboxEnvironmentProbe Create(TimeSpan? networkTimeout = null) =>
        new(_sandbox, _drives, _devices, _policy, _memory, _paths, () => _now)
        {
            NetworkTimeout = networkTimeout ?? TestTimeouts.Generous,
        };

    [Fact]
    public async Task Netzlaufwerk_WirdUeberUncPfadGeprueft()
    {
        _drives.Drives = [NetS];
        _paths.Directories.Add(@"\\fileserver\Team\Projekte");

        var env = await Create().ProbeAsync(new SandboxSettings { Shares = [ShareS] });

        Assert.Equal(PathState.Exists, env.GetPathState(ShareS));
        Assert.Contains(@"\\fileserver\Team\Projekte", _paths.Calls);
    }

    [Fact]
    public async Task OrdnerFehlt_ServerAntwortet_Missing()
    {
        _drives.Drives = [NetS];
        _paths.Directories.Add(@"\\fileserver\Team");

        var env = await Create().ProbeAsync(new SandboxSettings { Shares = [ShareS] });
        Assert.Equal(PathState.Missing, env.GetPathState(ShareS));
    }

    [Fact]
    public async Task ServerAntwortetNicht_Unreachable()
    {
        _drives.Drives = [NetS];

        var env = await Create().ProbeAsync(new SandboxSettings { Shares = [ShareS] });
        Assert.Equal(PathState.Unreachable, env.GetPathState(ShareS));
    }

    [Fact]
    public async Task HaengenderServer_ZeitlimitGreift_KeinEinfrieren()
    {
        _drives.Drives = [NetS];
        _paths.Hanging.Add(@"\\fileserver\Team\Projekte");
        var probe = Create(TestTimeouts.Hanging);

        try
        {
            var sw = Stopwatch.StartNew();
            var env = await probe.ProbeAsync(new SandboxSettings { Shares = [ShareS] });
            sw.Stop();

            Assert.Equal(PathState.Unreachable, env.GetPathState(ShareS));
            Assert.True(sw.Elapsed < TimeSpan.FromSeconds(3), $"Dauer {sw.Elapsed}");

            // Die erste Abfrage hängt noch: Auch „Erneut prüfen“ startet keine zweite.
            await probe.ProbeAsync(new SandboxSettings { Shares = [ShareS] }, force: true);
            Assert.Single(_paths.Calls, p => p == @"\\fileserver\Team\Projekte");
        }
        finally
        {
            _paths.Release(); // auch bei Fehlschlag: sonst blockiert der Pool-Thread bis zu 10 s
        }
    }

    [Fact]
    public async Task NichtErreichbar_ErstNach30SekundenWiederAbfragen_OderMitErneutPruefen()
    {
        _drives.Drives = [NetS];
        var probe = Create();
        var settings = new SandboxSettings { Shares = [ShareS] };

        await probe.ProbeAsync(settings);
        int Count() => _paths.Calls.Count(p => p == @"\\fileserver\Team\Projekte");
        Assert.Equal(1, Count());

        _now = _now.AddSeconds(10);
        Assert.Equal(PathState.Unreachable, (await probe.ProbeAsync(settings)).GetPathState(ShareS));
        Assert.Equal(1, Count()); // nicht erneut gefragt

        await probe.ProbeAsync(settings, force: true);
        Assert.Equal(2, Count()); // „Erneut prüfen“ fragt sofort

        _now = _now.AddSeconds(31);
        _paths.Directories.Add(@"\\fileserver\Team\Projekte");
        Assert.Equal(PathState.Exists, (await probe.ProbeAsync(settings)).GetPathState(ShareS));
        Assert.Equal(3, Count());
    }

    [Fact]
    public async Task ErreichbareNetzpfade_WerdenJedesMalGeprueft()
    {
        _drives.Drives = [NetS];
        _paths.Directories.Add(@"\\fileserver\Team\Projekte");
        var probe = Create();
        var settings = new SandboxSettings { Shares = [ShareS] };

        await probe.ProbeAsync(settings);
        await probe.ProbeAsync(settings);
        Assert.Equal(2, _paths.Calls.Count(p => p == @"\\fileserver\Team\Projekte"));
    }

    [Fact]
    public async Task FehlendesLaufwerk_KeinePfadabfrage()
    {
        var usb = new SandboxShare { Path = @"E:\", Kind = ShareKind.Drive, DriveKind = DriveKind.Usb };
        var env = await Create().ProbeAsync(new SandboxSettings { Shares = [usb] });

        Assert.Equal(PathState.Missing, env.GetPathState(usb));
        Assert.Empty(_paths.Calls);
    }

    [Fact]
    public async Task Geraete_WerdenZwischengespeichert_BisGeraetemeldung()
    {
        var probe = Create();
        await probe.ProbeAsync(new SandboxSettings());
        await probe.ProbeAsync(new SandboxSettings());
        Assert.Equal(1, _devices.Calls);

        _devices.Devices = new DeviceInfo(false, true, true, true);
        probe.InvalidateDevices();
        var env = await probe.ProbeAsync(new SandboxSettings());
        Assert.Equal(2, _devices.Calls);
        Assert.False(env.Devices.HasMicrophone);
    }

    [Theory]
    [InlineData(nameof(SandboxSettings.Microphone))]
    [InlineData(nameof(SandboxSettings.Camera))]
    [InlineData(nameof(SandboxSettings.Printer))]
    [InlineData(nameof(SandboxSettings.VGpu))]
    public async Task AngehaktesGeraetFehlt_WirdBeiJederPruefungNeuGelesen(string device)
    {
        _devices.Devices = new DeviceInfo(false, false, false, false);
        var settings = device switch
        {
            nameof(SandboxSettings.Microphone) => new SandboxSettings { Microphone = true },
            nameof(SandboxSettings.Camera) => new SandboxSettings { Camera = true },
            nameof(SandboxSettings.Printer) => new SandboxSettings { Printer = true },
            _ => new SandboxSettings { VGpu = true },
        };
        var probe = Create();
        await probe.ProbeAsync(settings);

        // Gerät angeschlossen – ohne Gerätemeldung (z. B. Netzwerkdrucker).
        _devices.Devices = DeviceInfo.All;
        var env = await probe.ProbeAsync(settings);

        Assert.Equal(2, _devices.Calls);
        Assert.Equal(DeviceInfo.All, env.Devices);

        // Jetzt vorhanden: wieder aus dem Zwischenspeicher.
        await probe.ProbeAsync(settings);
        Assert.Equal(2, _devices.Calls);
    }

    [Fact]
    public async Task GeraetFehlt_AberNichtAngehakt_BleibtZwischengespeichert()
    {
        _devices.Devices = new DeviceInfo(false, false, false, false);
        var probe = Create();
        await probe.ProbeAsync(new SandboxSettings { Clipboard = true });
        await probe.ProbeAsync(new SandboxSettings { Clipboard = true });
        Assert.Equal(1, _devices.Calls);
    }

    [Fact]
    public async Task UebernimmtRichtlinienSpeicherUndSandboxstatus()
    {
        _policy.Policy = new SandboxPolicy { Printer = false };
        _memory.Free = 1234;
        _sandbox.Status = new SandboxStatus(true, "x", true);

        var env = await Create().ProbeAsync(new SandboxSettings());

        Assert.False(env.Policy.Printer);
        Assert.Equal(1234, env.FreeMemoryBytes);
        Assert.True(env.SandboxRunning);
    }

    [Fact]
    public async Task Startbefehl_DateiWirdGeprueft()
    {
        _drives.Drives = [new DriveEntry('D', DriveKind.Fixed, "Daten", null, true, false)];
        _paths.Directories.Add(@"D:\Tools");
        _paths.Files.Add(@"D:\Tools\setup.exe");
        var settings = new SandboxSettings
        {
            Shares = [new SandboxShare { Path = @"D:\Tools" }],
            LogonCommand = @"C:\Users\WDAGUtilityAccount\Desktop\Tools\setup.exe",
        };

        var env = await Create().ProbeAsync(settings);

        Assert.Contains(@"D:\Tools\setup.exe", env.ExistingFiles);
        Assert.Empty(SandboxChecker.Check(settings, env));
    }

    [Theory]
    [InlineData(@"\\srv\freigabe\a\b", @"\\srv\freigabe")]
    [InlineData(@"\\srv\freigabe", @"\\srv\freigabe")]
    [InlineData(@"D:\a", null)]
    public void UncRoot(string path, string? expected) => Assert.Equal(expected, SandboxEnvironmentProbe.UncRoot(path));
}
