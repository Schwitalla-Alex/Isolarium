namespace Isolarium.Core.Checks;

/// <summary>Ergebnis einer Prüfung (wie in scripts\Test-HyperV.ps1).</summary>
public enum CheckStatus
{
    Ok,
    Info,
    Warning,
    Error,
}

/// <summary>Eine Zeile einer Prüfliste (Systemabbild, Sandbox-Profil, VM-Übernahme).</summary>
/// <param name="Title">Was geprüft wurde.</param>
/// <param name="Details">Ergebnis in einem Satz.</param>
/// <param name="Action">Was der Benutzer tun kann (optional).</param>
public sealed record CheckResult(string Title, CheckStatus Status, string Details, string? Action = null);
