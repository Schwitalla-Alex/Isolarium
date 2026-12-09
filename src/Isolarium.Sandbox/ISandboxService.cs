namespace Isolarium.Sandbox;

/// <summary>Wie Windows Sandbox auf diesem Rechner gesteuert werden kann.</summary>
public enum SandboxAvailability
{
    /// <summary>Neue Version mit Befehlszeile wsb.exe: Starten, Status, Beenden.</summary>
    Wsb,

    /// <summary>Nur das klassische Windows Sandbox (Start über eine .wsb-Datei, Status eingeschränkt).</summary>
    WsbFileOnly,

    /// <summary>Windows Sandbox ist nicht installiert.</summary>
    NotInstalled,
}

/// <summary>Zustand der Windows Sandbox.</summary>
/// <param name="Id">ID der laufenden Sandbox (null, wenn keine läuft oder ohne wsb.exe nicht ermittelbar).</param>
/// <param name="IsRunning">True, wenn eine Sandbox läuft.</param>
/// <param name="IsWindowOpen">True, wenn das Fenster der Sandbox offen ist.</param>
public sealed record SandboxStatus(bool IsRunning, string? Id, bool IsWindowOpen)
{
    public static SandboxStatus NotRunning { get; } = new(false, null, false);
}

/// <summary>Steuert die Windows Sandbox.</summary>
public interface ISandboxService
{
    SandboxAvailability Availability { get; }

    /// <summary>Fragt ab, ob gerade eine Sandbox läuft.</summary>
    Task<SandboxStatus> GetStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Startet eine Sandbox und öffnet ihr Fenster. Läuft schon eine, gibt es eine verständliche
    /// <see cref="SandboxException"/> – es geht nur eine gleichzeitig.
    /// </summary>
    Task StartAsync(SandboxSettings settings, CancellationToken cancellationToken = default);

    /// <summary>Öffnet das Fenster einer laufenden Sandbox wieder.</summary>
    Task ConnectAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>Beendet die Sandbox; alle Änderungen darin gehen verloren.</summary>
    Task StopAsync(string id, CancellationToken cancellationToken = default);
}
