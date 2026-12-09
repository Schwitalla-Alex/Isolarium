using System.IO;
using System.Text;

namespace Isolarium.App.Services;

/// <summary>
/// Schreibt unerwartete Fehler in eine Protokolldatei pro Tag
/// (%LOCALAPPDATA%\Isolarium\Logs\fehler-JJJJ-MM-TT.log). Wirft selbst nie eine Ausnahme –
/// sie läuft genau dann, wenn ohnehin schon etwas schiefgegangen ist.
/// </summary>
public sealed class ErrorLog(string folder, Func<DateTime>? now = null)
{
    private static readonly object Gate = new();
    private readonly Func<DateTime> _now = now ?? (() => DateTime.Now);

    /// <summary>So lange bleiben alte Protokolldateien liegen.</summary>
    public static readonly TimeSpan KeepFor = TimeSpan.FromDays(30);

    public static string DefaultFolder => Path.Combine(
        global::Isolarium.Core.AppDataPaths.Root, "Logs");

    public string Folder { get; } = folder;

    /// <summary>Protokolliert den Fehler. Gibt den Dateipfad zurück oder null, wenn das Schreiben nicht ging.</summary>
    /// <param name="source">Woher der Fehler kam (z. B. „Oberfläche“, „Hintergrund-Thread“).</param>
    public string? Write(string source, Exception exception)
    {
        try
        {
            var time = _now();
            var file = Path.Combine(Folder, $"fehler-{time:yyyy-MM-dd}.log");
            var text = new StringBuilder()
                .AppendLine($"===== {time:yyyy-MM-dd HH:mm:ss.fff} · {source} · Version {typeof(ErrorLog).Assembly.GetName().Version}")
                .AppendLine(exception.ToString())
                .AppendLine()
                .ToString();

            lock (Gate)
            {
                Directory.CreateDirectory(Folder);
                File.AppendAllText(file, text, Encoding.UTF8);
            }

            return file;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>Löscht Protokolldateien, die älter als <see cref="KeepFor"/> sind.</summary>
    public void DeleteOld()
    {
        try
        {
            if (!Directory.Exists(Folder))
                return;
            var limit = _now() - KeepFor;
            foreach (var file in Directory.EnumerateFiles(Folder, "fehler-*.log"))
            {
                if (File.GetLastWriteTime(file) < limit)
                    File.Delete(file);
            }
        }
        catch (Exception)
        {
            // Aufräumen ist nur eine Annehmlichkeit.
        }
    }

    /// <summary>Text für die Fehlermeldung an den Benutzer.</summary>
    public static string UserMessage(Exception exception, string? logFile, bool mustExit)
    {
        var text = new StringBuilder("Es ist ein unerwarteter Fehler aufgetreten:\n\n")
            .Append(exception.GetBaseException().Message);
        text.Append(logFile is null
            ? "\n\nDer Fehler konnte nicht protokolliert werden."
            : $"\n\nDie technischen Details stehen in der Protokolldatei:\n{logFile}");
        if (mustExit)
            text.Append("\n\nDie App muss deshalb beendet werden. Bitte neu starten.");
        return text.ToString();
    }
}
