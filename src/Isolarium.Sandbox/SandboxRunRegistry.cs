using System.Text.Json;

namespace Isolarium.Sandbox;

/// <summary>Welche Sandbox die App mit welchem Profil gestartet hat.</summary>
/// <param name="Profile">Name des Profils.</param>
/// <param name="Id">ID aus „wsb list“ (null ohne wsb.exe).</param>
public sealed record SandboxRun(string Profile, string? Id, DateTime StartedAt);

/// <summary>
/// Merkt sich, mit welchem Profil die laufende Sandbox gestartet wurde
/// (%LOCALAPPDATA%\Isolarium\Sandbox\laufend.json). „wsb list“ kennt nur die ID.
/// </summary>
public sealed class SandboxRunRegistry(string file)
{
    public static string DefaultFile => Path.Combine(
        global::Isolarium.Core.AppDataPaths.Root, "Sandbox", "laufend.json");

    public string File { get; } = file;

    public SandboxRun? Get()
    {
        try
        {
            return System.IO.File.Exists(File) ? JsonSerializer.Deserialize<SandboxRun>(System.IO.File.ReadAllText(File)) : null;
        }
        catch (JsonException)
        {
            Forget();
            return null;
        }
    }

    public void Remember(string profile, string? id, DateTime now)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(File)!);
        System.IO.File.WriteAllText(File, JsonSerializer.Serialize(new SandboxRun(profile, id, now)));
    }

    public void Forget()
    {
        if (System.IO.File.Exists(File))
            System.IO.File.Delete(File);
    }

    /// <summary>Profil wurde umbenannt: gemerkten Namen mitziehen.</summary>
    public void Rename(string oldName, string newName)
    {
        if (Get() is { } run && string.Equals(run.Profile, oldName, StringComparison.OrdinalIgnoreCase))
            System.IO.File.WriteAllText(File, JsonSerializer.Serialize(run with { Profile = newName }));
    }

    /// <summary>Kurz nach dem Start kann eine ältere Statusabfrage noch „läuft nicht“ melden.</summary>
    public static readonly TimeSpan StartGrace = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Profil der laufenden Sandbox – nur, wenn die gemerkte ID zur laufenden passt. Läuft keine
    /// oder eine andere (z. B. außerhalb der App gestartet), wird der Eintrag verworfen – außer in
    /// den ersten Sekunden nach dem Start, wenn der Status noch „läuft nicht“ sagt.
    /// </summary>
    public string? RunningProfile(SandboxStatus status, DateTime? now = null)
    {
        var run = Get();
        if (run is null)
            return null;
        if (status.IsRunning && string.Equals(run.Id, status.Id, StringComparison.OrdinalIgnoreCase))
            return run.Profile;

        if (!status.IsRunning && (now ?? DateTime.Now) - run.StartedAt < StartGrace)
            return null;

        Forget();
        return null;
    }
}
