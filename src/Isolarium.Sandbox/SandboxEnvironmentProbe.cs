namespace Isolarium.Sandbox;

/// <summary>Dateisystem-Abfragen, die bei Netzlaufwerken hängen können (in Tests durch eine Attrappe ersetzt).</summary>
public interface IPathProbe
{
    bool DirectoryExists(string path);
    bool FileExists(string path);
}

/// <summary>Geräte dieses Rechners (Mikrofon, Kamera, Drucker, vGPU).</summary>
public interface IDeviceInfoProvider
{
    DeviceInfo GetDevices();
}

/// <summary>Liest die Sandbox-Gruppenrichtlinien.</summary>
public interface ISandboxPolicyReader
{
    SandboxPolicy Read();
}

/// <summary>Arbeitsspeicher dieses Rechners.</summary>
public interface IMemoryInfo
{
    (long TotalBytes, long FreeBytes) Read();
}

/// <summary>
/// Ermittelt alles für <see cref="SandboxChecker"/>, ohne den Aufrufer zu blockieren:
/// <list type="bullet">
/// <item>jede Pfadabfrage läuft im Hintergrund mit Zeitlimit (<see cref="NetworkTimeout"/>);
/// bei Überschreitung gilt der Pfad als „nicht erreichbar“,</item>
/// <item>hängt eine Abfrage noch, wird für denselben Pfad keine neue gestartet,</item>
/// <item>nicht erreichbare Netzwerkpfade werden erst nach <see cref="RetryUnreachableAfter"/>
/// erneut abgefragt – sofort nur mit <c>force</c> („Erneut prüfen“),</item>
/// <item>Geräte werden nur nach einer Gerätemeldung (<see cref="InvalidateDevices"/>) oder
/// nach <see cref="DeviceCacheTime"/> neu gelesen.</item>
/// </list>
/// </summary>
public sealed class SandboxEnvironmentProbe
{
    private readonly ISandboxService _sandbox;
    private readonly IDriveInfoProvider _drives;
    private readonly IDeviceInfoProvider _devices;
    private readonly ISandboxPolicyReader _policy;
    private readonly IMemoryInfo _memory;
    private readonly IPathProbe _paths;
    private readonly Func<DateTimeOffset> _now;

    private readonly Dictionary<string, PathEntry> _pathCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _lock = new();
    private DeviceInfo? _deviceCache;
    private DateTimeOffset _deviceTime;

    public SandboxEnvironmentProbe(ISandboxService sandbox, IDriveInfoProvider drives, IDeviceInfoProvider devices,
        ISandboxPolicyReader policy, IMemoryInfo memory, IPathProbe paths, Func<DateTimeOffset>? now = null)
    {
        _sandbox = sandbox;
        _drives = drives;
        _devices = devices;
        _policy = policy;
        _memory = memory;
        _paths = paths;
        _now = now ?? (() => DateTimeOffset.UtcNow);
    }

    public TimeSpan NetworkTimeout { get; init; } = TimeSpan.FromSeconds(3);

    public TimeSpan RetryUnreachableAfter { get; init; } = TimeSpan.FromSeconds(30);

    public TimeSpan DeviceCacheTime { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>Nach einer Gerätemeldung von Windows: Geräte beim nächsten Durchlauf neu lesen.</summary>
    public void InvalidateDevices()
    {
        lock (_lock)
            _deviceCache = null;
    }

    /// <param name="force">„Erneut prüfen“: auch nicht erreichbare Netzwerkpfade sofort neu abfragen.</param>
    public async Task<SandboxEnvironment> ProbeAsync(SandboxSettings settings, bool force = false, CancellationToken cancellationToken = default)
    {
        var drivesTask = Task.Run(_drives.GetDrives, cancellationToken);
        var devicesTask = GetDevicesAsync(settings, force, cancellationToken);
        var statusTask = GetSandboxRunningAsync(cancellationToken);
        var policy = _policy.Read();
        var (total, free) = _memory.Read();

        var drives = await drivesTask;

        // Pfade gleichzeitig prüfen – jeder mit eigenem Zeitlimit.
        var shares = settings.Shares;
        var states = await Task.WhenAll(shares.Select(s => GetPathStateAsync(s, drives, force, cancellationToken)));
        var paths = new Dictionary<string, PathState>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < shares.Count; i++)
            paths[shares[i].Path] = states[i];

        // Dateien des Startbefehls – nur in erreichbaren Freigaben.
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var reference in SandboxChecker.GetLogonFileReferences(settings))
        {
            if (reference.HostPath is not { } host || reference.ShareIndex < 0 || states[reference.ShareIndex] != PathState.Exists)
                continue;
            var share = shares[reference.ShareIndex];
            var check = ResolveForHost(share, host, drives);
            var exists = await RunWithTimeout(() => _paths.FileExists(check) || _paths.DirectoryExists(check), cancellationToken);
            if (exists == true)
                existing.Add(host);
        }

        return new SandboxEnvironment
        {
            Availability = _sandbox.Availability,
            SandboxRunning = await statusTask,
            Drives = drives,
            Paths = paths,
            ExistingFiles = existing,
            Devices = await devicesTask,
            Policy = policy,
            TotalMemoryBytes = total,
            FreeMemoryBytes = free,
            NetworkTimeout = NetworkTimeout,
        };
    }

    /// <summary>
    /// Pfad, unter dem dieser Rechner (bzw. Windows Sandbox) die Freigabe erreicht: bei Netzlaufwerken der
    /// aktuelle UNC-Pfad des Laufwerksbuchstabens, sonst der Pfad selbst.
    /// </summary>
    public static string ResolveHostFolder(SandboxShare share, IReadOnlyList<DriveEntry> drives)
    {
        if (share.DriveLetter is { } letter && drives.FirstOrDefault(d => d.Letter == letter) is { Kind: DriveKind.Network, NetworkPath: { } unc })
            return SandboxShare.ToNetworkPath(share.Path, unc);
        return share.HostFolder;
    }

    private static string ResolveForHost(SandboxShare share, string hostPath, IReadOnlyList<DriveEntry> drives)
    {
        if (share.DriveLetter is { } letter && drives.FirstOrDefault(d => d.Letter == letter) is { Kind: DriveKind.Network, NetworkPath: { } unc })
            return SandboxShare.ToNetworkPath(hostPath, unc);
        return hostPath;
    }

    private async Task<PathState> GetPathStateAsync(SandboxShare share, IReadOnlyList<DriveEntry> drives, bool force, CancellationToken cancellationToken)
    {
        var drive = share.DriveLetter is { } letter ? drives.FirstOrDefault(d => d.Letter == letter) : null;
        if (share.DriveLetter is not null && (drive is null || !drive.IsReady))
            return PathState.Missing; // Die Meldung dazu kommt aus der Laufwerksliste.

        var isNetwork = share.IsOnNetwork || drive?.Kind == DriveKind.Network;
        var path = ResolveHostFolder(share, drives);
        var root = isNetwork ? UncRoot(path) : null;

        Task<PathState> task;
        lock (_lock)
        {
            _pathCache.TryGetValue(path, out var entry);
            if (entry?.Pending is { IsCompleted: false })
                return PathState.Unreachable; // Vorige Abfrage hängt noch – keine weitere starten.

            if (isNetwork && !force && entry is { State: PathState.Unreachable } && _now() - entry.CheckedAt < RetryUnreachableAfter)
                return PathState.Unreachable; // Nicht erreichbare Server nur selten erneut abfragen.

            task = Task.Run(() =>
                _paths.DirectoryExists(path) ? PathState.Exists
                : root is not null && !_paths.DirectoryExists(root) ? PathState.Unreachable
                : PathState.Missing, CancellationToken.None);
            _pathCache[path] = new PathEntry(entry?.State ?? PathState.Exists, entry?.CheckedAt ?? default, task);
        }

        PathState state;
        try
        {
            state = await task.WaitAsync(NetworkTimeout, cancellationToken);
        }
        catch (TimeoutException)
        {
            state = PathState.Unreachable;
        }

        lock (_lock)
            _pathCache[path] = new PathEntry(state, _now(), task);
        return state;
    }

    /// <summary>„\\server\freigabe\a\b“ → „\\server\freigabe“.</summary>
    public static string? UncRoot(string path)
    {
        if (!SandboxShare.IsUncPath(path))
            return null;
        var parts = path.Trim().TrimStart('\\').Split('\\', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 2 ? $@"\\{parts[0]}\{parts[1]}" : null;
    }

    private async Task<bool?> RunWithTimeout(Func<bool> read, CancellationToken cancellationToken)
    {
        try
        {
            return await Task.Run(read, CancellationToken.None).WaitAsync(NetworkTimeout, cancellationToken);
        }
        catch (TimeoutException)
        {
            return null;
        }
    }

    private async Task<DeviceInfo> GetDevicesAsync(SandboxSettings settings, bool force, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            if (!force && _deviceCache is not null && _now() - _deviceTime < DeviceCacheTime
                && !LacksRequestedDevice(settings, _deviceCache))
                return _deviceCache;
        }

        var devices = await Task.Run(_devices.GetDevices, cancellationToken);
        lock (_lock)
        {
            _deviceCache = devices;
            _deviceTime = _now();
        }

        return devices;
    }

    /// <summary>
    /// Ein angehaktes Gerät fehlt (das sperrt den Start). Dann nicht aus dem Zwischenspeicher
    /// antworten, sondern bei jeder Prüfung neu lesen – sonst verschwindet der Fehler nach dem
    /// Anschließen erst nach <see cref="DeviceCacheTime"/>. Nicht jedes Gerät (z. B. ein neu
    /// eingerichteter Netzwerkdrucker) löst eine Gerätemeldung aus.
    /// </summary>
    private static bool LacksRequestedDevice(SandboxSettings settings, DeviceInfo devices) =>
        (settings.Microphone && !devices.HasMicrophone)
        || (settings.Camera && !devices.HasCamera)
        || (settings.Printer && !devices.HasPrinter)
        || (settings.VGpu && devices.VGpuSupported == false);

    private async Task<bool> GetSandboxRunningAsync(CancellationToken cancellationToken)
    {
        try
        {
            var status = await _sandbox.GetStatusAsync(cancellationToken).WaitAsync(TimeSpan.FromSeconds(10), cancellationToken);
            return status.IsRunning;
        }
        catch (Exception ex) when (ex is SandboxException or TimeoutException)
        {
            return false; // Beim Start wird ohnehin noch einmal geprüft.
        }
    }

    private sealed record PathEntry(PathState State, DateTimeOffset CheckedAt, Task<PathState>? Pending);
}
