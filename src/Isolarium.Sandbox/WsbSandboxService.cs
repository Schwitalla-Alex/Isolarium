using System.Text.Json;

namespace Isolarium.Sandbox;

/// <summary>
/// Steuert Windows Sandbox über die Befehlszeile wsb.exe. Fehlt wsb.exe, wird ersatzweise eine
/// temporäre .wsb-Datei geöffnet (dann ist der Status nur über die Prozesse erkennbar).
/// </summary>
public sealed class WsbSandboxService : ISandboxService
{
    /// <summary>Prozess des Sandbox-Fensters (Remotesitzung).</summary>
    public const string WindowProcess = "WindowsSandboxRemoteSession";

    /// <summary>Arbeitsspeicher-Prozess einer laufenden Sandbox.</summary>
    public const string RunningProcess = "vmmemWindowsSandbox";

    public const string AlreadyRunningMessage =
        "Es läuft bereits eine Windows Sandbox. Es kann immer nur eine gleichzeitig laufen – " +
        "bitte beenden Sie zuerst die laufende Sandbox.";

    /// <summary>Fehlercode von wsb.exe, wenn schon eine Sandbox läuft (CO_E_APPSINGLEUSE).</summary>
    private const string SingleUseCode = "0x800401F6";

    private readonly IProcessRunner _runner;
    private readonly string? _wsbPath;
    private readonly string? _legacyPath;

    public WsbSandboxService(IProcessRunner runner)
    {
        _runner = runner;
        _wsbPath = runner.FindExecutable("wsb.exe");
        _legacyPath = runner.FindExecutable("WindowsSandbox.exe");
    }

    public SandboxAvailability Availability =>
        _wsbPath is not null ? SandboxAvailability.Wsb
        : _legacyPath is not null ? SandboxAvailability.WsbFileOnly
        : SandboxAvailability.NotInstalled;

    public async Task<SandboxStatus> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var windowOpen = _runner.IsAnyProcessRunning(WindowProcess);
        if (_wsbPath is null)
        {
            var running = windowOpen || _runner.IsAnyProcessRunning(RunningProcess);
            return running ? new SandboxStatus(true, null, windowOpen) : SandboxStatus.NotRunning;
        }

        var result = await RunWsbAsync(["list", "--raw"], "Der Zustand der Windows Sandbox konnte nicht abgefragt werden.", cancellationToken);
        var id = ParseListIds(result.Output).FirstOrDefault();
        return id is null ? SandboxStatus.NotRunning : new SandboxStatus(true, id, windowOpen);
    }

    public async Task StartAsync(SandboxSettings settings, CancellationToken cancellationToken = default)
    {
        if (Availability == SandboxAvailability.NotInstalled)
            throw new SandboxException(
                "Windows Sandbox ist auf diesem Rechner nicht installiert. Sie lässt sich unter " +
                "„Windows-Features aktivieren oder deaktivieren“ einschalten.");

        var status = await GetStatusAsync(cancellationToken);
        if (status.IsRunning)
            throw new SandboxException(AlreadyRunningMessage);

        var config = SandboxConfigBuilder.BuildXml(settings);

        if (_wsbPath is null)
        {
            // Ersatzweg: klassische .wsb-Datei öffnen; Windows Sandbox liest sie beim Start.
            var file = _runner.WriteTempFile("Sandbox.wsb", config);
            _runner.OpenWithShell(file);
            return;
        }

        var result = await _runner.RunAsync(_wsbPath, ["start", "--raw", "--config", config], cancellationToken);
        if (result.ExitCode != 0)
        {
            if (result.Combined.Contains(SingleUseCode, StringComparison.OrdinalIgnoreCase))
                throw new SandboxException(AlreadyRunningMessage) { TechnicalDetails = result.Combined };
            throw new SandboxException(StartErrorMessage(result.Combined))
            {
                TechnicalDetails = $"wsb start – Exitcode {result.ExitCode}{Environment.NewLine}{result.Combined}{Environment.NewLine}{Environment.NewLine}Konfiguration:{Environment.NewLine}{config}",
            };
        }

        var id = ParseStartId(result.Output)
                 ?? throw new SandboxException("Die Windows Sandbox wurde gestartet, ihre ID ist aber unbekannt.")
                 {
                     TechnicalDetails = result.Combined,
                 };

        // „wsb start“ startet die Sandbox ohne Fenster – das Fenster öffnet „wsb connect“.
        await ConnectAsync(id, cancellationToken);
    }

    public async Task ConnectAsync(string id, CancellationToken cancellationToken = default)
    {
        if (_wsbPath is null)
            throw new SandboxException("Ohne wsb.exe lässt sich das Fenster der Sandbox nicht wieder öffnen.");
        await RunWsbAsync(["connect", "--id", id], "Das Fenster der Windows Sandbox konnte nicht geöffnet werden.", cancellationToken);
    }

    public async Task StopAsync(string id, CancellationToken cancellationToken = default)
    {
        if (_wsbPath is null)
            throw new SandboxException("Ohne wsb.exe lässt sich die Sandbox nur über ihr eigenes Fenster beenden.");
        await RunWsbAsync(["stop", "--id", id], "Die Windows Sandbox konnte nicht beendet werden.", cancellationToken);
    }

    private async Task<ProcessResult> RunWsbAsync(string[] arguments, string message, CancellationToken cancellationToken)
    {
        ProcessResult result;
        try
        {
            result = await _runner.RunAsync(_wsbPath!, arguments, cancellationToken);
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            throw new SandboxException(message, ex) { TechnicalDetails = ex.Message };
        }

        if (result.ExitCode != 0)
            throw new SandboxException(message)
            {
                TechnicalDetails = $"wsb {string.Join(' ', arguments)} – Exitcode {result.ExitCode}{Environment.NewLine}{result.Combined}",
            };
        return result;
    }

    /// <summary>Verständliche Meldung zu bekannten Fehlercodes von „wsb start“.</summary>
    public static string StartErrorMessage(string output)
    {
        if (output.Contains("0x80070005", StringComparison.OrdinalIgnoreCase))
            return "Die Windows Sandbox konnte nicht gestartet werden, weil sie auf eine Freigabe nicht zugreifen darf " +
                   "(z. B. ein virtuelles Laufwerk wie Google Drive). So beheben: diese Freigabe entfernen.";
        if (output.Contains("0x80070003", StringComparison.OrdinalIgnoreCase) || output.Contains("0x80070002", StringComparison.OrdinalIgnoreCase))
            return "Die Windows Sandbox konnte nicht gestartet werden, weil eine Freigabe nicht gefunden wurde. " +
                   "So beheben: „Erneut prüfen“ und die gemeldete Freigabe korrigieren.";
        return "Die Windows Sandbox konnte nicht gestartet werden.";
    }

    /// <summary>Liest die IDs aus „wsb list --raw“ ({"WindowsSandboxEnvironments":[{"Id":"…"}]}).</summary>
    public static IReadOnlyList<string> ParseListIds(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("WindowsSandboxEnvironments", out var list) || list.ValueKind != JsonValueKind.Array)
                return [];
            return list.EnumerateArray()
                .Select(e => e.TryGetProperty("Id", out var id) ? id.GetString() : null)
                .OfType<string>()
                .Where(s => s.Length > 0)
                .ToList();
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Liest die ID aus „wsb start --raw“ ({"Id":"…"}).</summary>
    public static string? ParseStartId(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("Id", out var id) ? id.GetString() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
