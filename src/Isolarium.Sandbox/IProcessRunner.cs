namespace Isolarium.Sandbox;

/// <summary>Ergebnis eines Programmaufrufs.</summary>
public sealed record ProcessResult(int ExitCode, string Output, string Error)
{
    /// <summary>Ausgabe und Fehlerausgabe zusammen (für Details).</summary>
    public string Combined => string.Join(Environment.NewLine, new[] { Output.Trim(), Error.Trim() }.Where(s => s.Length > 0));
}

/// <summary>Startet externe Programme; in Tests durch eine Attrappe ersetzt.</summary>
public interface IProcessRunner
{
    /// <summary>Führt ein Programm aus und wartet auf das Ende (Ausgaben werden gelesen).</summary>
    Task<ProcessResult> RunAsync(string fileName, IReadOnlyList<string> arguments, CancellationToken cancellationToken = default);

    /// <summary>Öffnet eine Datei mit dem zugeordneten Programm (ShellExecute) und wartet nicht.</summary>
    void OpenWithShell(string path);

    /// <summary>True, wenn ein Prozess mit einem der Namen (ohne .exe) läuft.</summary>
    bool IsAnyProcessRunning(params string[] processNames);

    /// <summary>Sucht eine Programmdatei; null, wenn nicht vorhanden.</summary>
    string? FindExecutable(string fileName);

    /// <summary>Schreibt eine temporäre Datei und gibt ihren Pfad zurück.</summary>
    string WriteTempFile(string fileName, string content);
}
