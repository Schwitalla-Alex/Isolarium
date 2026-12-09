using System.IO;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Features.Sandbox.Services;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Sandbox;

namespace Isolarium.App.Features.HyperV.Services;

/// <summary>Eine gelesene Profildatei.</summary>
public sealed record SandboxProfileFile(string Name, string Path, SandboxSettings? Settings, string? LoadError);

/// <summary>
/// Aktionen für Sandbox-Profile in der Übersicht: Liste lesen, starten (mit Prüfung vorher),
/// bearbeiten, löschen. Es läuft immer höchstens eine Sandbox.
/// </summary>
public sealed class SandboxEntryActions(
    ISandboxService sandbox,
    SandboxProfileStore profiles,
    SandboxRunRegistry runs,
    SandboxEnvironmentProbe probe,
    ISandboxDialogService sandboxDialogs,
    IDialogService dialogs)
{
    public bool IsAvailable => sandbox.Availability != SandboxAvailability.NotInstalled;

    /// <summary>Alle Profile mit ihren Einstellungen (nicht lesbare mit Fehlertext).</summary>
    public IReadOnlyList<SandboxProfileFile> LoadProfiles()
    {
        IReadOnlyList<string> names;
        try
        {
            names = profiles.List();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }

        var result = new List<SandboxProfileFile>();
        foreach (var name in names)
        {
            try
            {
                result.Add(new(name, profiles.PathOf(name), profiles.Load(name), null));
            }
            catch (Exception ex) when (ex is SandboxException or IOException or UnauthorizedAccessException)
            {
                result.Add(new(name, profiles.PathOf(name), null, ex.Message));
            }
        }

        return result;
    }

    /// <summary>Profil der laufenden Sandbox; null, wenn keine läuft oder sie außerhalb der App gestartet wurde.</summary>
    public string? RunningProfile(SandboxStatus status)
    {
        try
        {
            return runs.RunningProfile(status);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Warum „Starten“ gesperrt ist, weil schon eine Sandbox läuft; null, wenn keine läuft.</summary>
    public static string? AlreadyRunningReason(SandboxStatus status, string? runningProfile) =>
        !status.IsRunning ? null
        : runningProfile is { } p ? $"Es läuft schon eine Sandbox („{p}“) – erst beenden."
        : "Es läuft schon eine Sandbox (außerhalb dieser App gestartet) – erst beenden.";

    /// <summary>„Neue Sandbox …“: Profil-Dialog; gibt den gespeicherten Namen zurück.</summary>
    public string? NewProfile()
    {
        if (!IsAvailable)
        {
            dialogs.ShowError("Windows Sandbox",
                "Windows Sandbox ist auf diesem Rechner nicht installiert. Sie lässt sich unter „Windows-Features aktivieren oder deaktivieren“ einschalten.");
            return null;
        }

        return sandboxDialogs.ShowProfileDialog(null);
    }

    /// <summary>„Vorhandenes Profil hinzufügen (.wsb) …“: gibt den Namen des neuen Profils zurück.</summary>
    public string? AddExisting() => sandboxDialogs.AddExistingProfile();

    /// <summary>„Bearbeiten“: Profil-Dialog im Modus Bearbeiten; gibt den (ggf. neuen) Namen zurück.</summary>
    public string? Edit(SandboxProfileItemViewModel item) => sandboxDialogs.ShowProfileDialog(item.Name);

    /// <summary>
    /// „Starten“ aus der Liste: erst prüfen. Fehler → Meldung mit „Bearbeiten“/„Schließen“;
    /// nur Warnungen → Rückfrage „Trotzdem starten“; sonst starten und Profil mit ID merken.
    /// True, wenn eine Sandbox gestartet wurde.
    /// </summary>
    public async Task<bool> StartAsync(SandboxProfileItemViewModel item)
    {
        const string title = "Sandbox starten";
        if (item.Settings is not { } settings)
        {
            dialogs.ShowError(title, $"Das Profil „{item.Name}“ lässt sich nicht lesen: {item.LoadError}");
            return false;
        }

        var env = await probe.ProbeAsync(settings, force: true);
        var checks = SandboxChecker.Check(settings, env);
        var errors = checks.Where(c => c.IsError).ToList();
        if (errors.Count > 0)
        {
            if (dialogs.ShowErrorWithChoice(title,
                    $"Die Sandbox „{item.Name}“ lässt sich so nicht starten:\n\n• " + string.Join("\n• ", errors.Select(c => c.Text)),
                    "Bearbeiten", "Schließen"))
                sandboxDialogs.ShowProfileDialog(item.Name);
            return false;
        }

        var warnings = checks.Where(c => !c.IsError).ToList();
        if (warnings.Count > 0 && !dialogs.Confirm(title,
                $"Hinweise zur Sandbox „{item.Name}“:\n\n• " + string.Join("\n• ", warnings.Select(c => c.Text)) + "\n\nTrotzdem starten?",
                "Trotzdem starten"))
            return false;

        // Netzlaufwerke mit dem aktuellen UNC-Pfad freigeben (wie im Profil-Dialog).
        var shares = settings.Shares
            .Select(s => s.DriveLetter is { } letter && env.Drives.FirstOrDefault(d => d.Letter == letter) is { Kind: DriveKind.Network }
                ? s with { NetworkPath = SandboxEnvironmentProbe.ResolveHostFolder(s, env.Drives) }
                : s)
            .ToList();

        try
        {
            await sandbox.StartAsync(settings with { Shares = shares });
        }
        catch (HyperVException ex)
        {
            dialogs.ShowError(title, ex.Message + (ex.TechnicalDetails is { } d ? "\n\nDetails:\n" + d : ""));
            return false;
        }

        try
        {
            var status = await sandbox.GetStatusAsync();
            runs.Remember(item.Name, status.Id, DateTime.Now);
            profiles.LastUsed = item.Name;
        }
        catch (Exception ex) when (ex is HyperVException or IOException or UnauthorizedAccessException)
        {
            // Nur für die Anzeige „läuft“ – kein Fehler für den Start.
        }

        return true;
    }

    /// <summary>„Ausschalten“: Sandbox beenden (mit Rückfrage). True, wenn beendet.</summary>
    public async Task<bool> StopAsync(SandboxProfileItemViewModel item)
    {
        if (item.SandboxId is not { } id || !dialogs.Confirm("Sandbox beenden",
                $"Die Windows Sandbox „{item.Name}“ wird beendet. Alle Programme und Änderungen in der Sandbox gehen dabei verloren.\n\n" +
                "Freigegebene Ordner auf diesem Rechner bleiben erhalten.",
                "Beenden", isDangerous: true))
            return false;
        try
        {
            await sandbox.StopAsync(id);
            runs.Forget();
            return true;
        }
        catch (HyperVException ex)
        {
            dialogs.ShowError("Sandbox beenden", ex.Message + (ex.TechnicalDetails is { } d ? "\n\nDetails:\n" + d : ""));
            return false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return true; // beendet, nur der Merkzettel ließ sich nicht löschen
        }
    }

    /// <summary>„Verbinden“: Fenster der laufenden Sandbox wieder öffnen.</summary>
    public async Task ConnectAsync(SandboxProfileItemViewModel item)
    {
        if (item.SandboxId is not { } id)
            return;
        try
        {
            await sandbox.ConnectAsync(id);
        }
        catch (HyperVException ex)
        {
            dialogs.ShowError("Windows Sandbox", ex.Message + (ex.TechnicalDetails is { } d ? "\n\nDetails:\n" + d : ""));
        }
    }

    /// <summary>„Löschen“: Profildatei löschen (mit Rückfrage). True, wenn gelöscht.</summary>
    public bool Delete(SandboxProfileItemViewModel item)
    {
        if (!dialogs.Confirm("Sandbox-Profil löschen",
                $"Das Profil „{item.Name}“ wird gelöscht:\n\n{item.FilePath}\n\nDas lässt sich nicht rückgängig machen.",
                "Löschen", isDangerous: true))
            return false;
        try
        {
            profiles.Delete(item.Name);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            dialogs.ShowError("Sandbox-Profil löschen", $"Das Profil „{item.Name}“ konnte nicht gelöscht werden: {ex.Message}");
            return false;
        }
    }
}
