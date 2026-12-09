namespace Isolarium.Sandbox;

/// <summary>Zustand eines freigegebenen Pfads.</summary>
public enum PathState
{
    Exists,

    /// <summary>Der Pfad fehlt (Laufwerk bzw. Server ist aber erreichbar).</summary>
    Missing,

    /// <summary>Server antwortet nicht oder Zeitlimit überschritten.</summary>
    Unreachable,
}

/// <summary>
/// Sandbox-Gruppenrichtlinien (HKLM\SOFTWARE\Policies\Microsoft\Windows\Sandbox). True = erlaubt
/// (auch, wenn die Richtlinie nicht gesetzt ist); False = von der IT gesperrt.
/// </summary>
public sealed record SandboxPolicy
{
    public static SandboxPolicy AllowAll { get; } = new();

    public bool Networking { get; init; } = true;
    public bool MappedFolders { get; init; } = true;
    public bool WriteToMappedFolders { get; init; } = true;
    public bool Clipboard { get; init; } = true;
    public bool Printer { get; init; } = true;
    public bool AudioInput { get; init; } = true;
    public bool VideoInput { get; init; } = true;
    public bool VGpu { get; init; } = true;
}

/// <summary>Geräte dieses Rechners.</summary>
/// <param name="VGpuSupported">Null, wenn das nicht ermittelt werden kann (dann keine Meldung).</param>
public sealed record DeviceInfo(bool HasMicrophone, bool HasCamera, bool HasPrinter, bool? VGpuSupported)
{
    public static DeviceInfo All { get; } = new(true, true, true, true);
}

/// <summary>Alles, was die Prüfungen über den Rechner wissen müssen (in Tests frei vorgebbar).</summary>
public sealed record SandboxEnvironment
{
    public SandboxAvailability Availability { get; init; } = SandboxAvailability.Wsb;

    public bool SandboxRunning { get; init; }

    public IReadOnlyList<DriveEntry> Drives { get; init; } = [];

    /// <summary>Zustand je Freigabe, Schlüssel ist <see cref="SandboxShare.Path"/>. Fehlt ein Eintrag, gilt der Pfad als vorhanden.</summary>
    public IReadOnlyDictionary<string, PathState> Paths { get; init; } = new Dictionary<string, PathState>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Dateien des Startbefehls (Pfade auf diesem Rechner), die es gibt.</summary>
    public IReadOnlySet<string> ExistingFiles { get; init; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public DeviceInfo Devices { get; init; } = DeviceInfo.All;

    public SandboxPolicy Policy { get; init; } = SandboxPolicy.AllowAll;

    public long TotalMemoryBytes { get; init; }

    public long FreeMemoryBytes { get; init; }

    /// <summary>Zeitlimit je Netzlaufwerk (für den Meldungstext).</summary>
    public TimeSpan NetworkTimeout { get; init; } = TimeSpan.FromSeconds(3);

    public PathState GetPathState(SandboxShare share) =>
        Paths.TryGetValue(share.Path, out var state) ? state : PathState.Exists;
}

public enum CheckSeverity
{
    /// <summary>Start möglich, Hinweis bleibt sichtbar.</summary>
    Warning,

    /// <summary>Start gesperrt, bis der Fehler behoben ist.</summary>
    Error,
}

/// <summary>Wozu eine Meldung gehört (dort wird sie im Dialog zusätzlich angezeigt).</summary>
public enum CheckArea
{
    General,
    Shares,
    Networking,
    Memory,
    Clipboard,
    Printer,
    Microphone,
    Camera,
    VGpu,
    LogonCommand,
}

/// <summary>Eine Meldung der Prüfung.</summary>
/// <param name="ShareIndex">Index der betroffenen Freigabe; -1, wenn sie nicht zu einer Freigabe gehört.</param>
public sealed record SandboxCheck(CheckSeverity Severity, CheckArea Area, string Text, int ShareIndex = -1)
{
    public bool IsError => Severity == CheckSeverity.Error;
}
