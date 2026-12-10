using System.Diagnostics;
using System.Text;
using Isolarium.Core.Localization;
using Isolarium.Migration.Resources;

namespace Isolarium.Migration;

/// <summary>Ergebnis eines Programmaufrufs.</summary>
public sealed record ToolResult(int ExitCode, string Output, string Error)
{
    public string Combined => string.Join(Environment.NewLine, new[] { Output.Trim(), Error.Trim() }.Where(s => s.Length > 0));
}

/// <summary>Startet Hilfsprogramme (tar, qemu-img, PowerShell); in Tests durch eine Attrappe ersetzt.</summary>
public interface IToolRunner
{
    /// <summary>
    /// Führt ein Programm aus. <paramref name="onLine"/> bekommt jede Ausgabezeile sofort – auch Zeilen,
    /// die nur mit „\r“ enden (Fortschrittsanzeigen). Bei Abbruch wird der Prozess beendet und
    /// <see cref="OperationCanceledException"/> geworfen, erst nachdem er wirklich beendet ist.
    /// </summary>
    Task<ToolResult> RunAsync(string fileName, IReadOnlyList<string> arguments, Action<string>? onLine = null,
        CancellationToken cancellationToken = default);
}

/// <summary>Echte Umsetzung von <see cref="IToolRunner"/>.</summary>
public sealed class ToolRunner : IToolRunner
{
    public async Task<ToolResult> RunAsync(string fileName, IReadOnlyList<string> arguments, Action<string>? onLine = null,
        CancellationToken cancellationToken = default)
    {
        var startInfo = new ProcessStartInfo(fileName)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (var argument in arguments)
            startInfo.ArgumentList.Add(argument);

        using var process = Process.Start(startInfo)
                            ?? throw new InvalidOperationException(Loc.Format(MigrationStrings.Tool_StartFailed, ("file", fileName)));
        var output = ReadLinesAsync(process.StandardOutput, onLine);
        var error = ReadLinesAsync(process.StandardError, onLine);
        try
        {
            await process.WaitForExitAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
                // schon beendet
            }

            // Warten, bis der Prozess die Zieldatei wirklich freigegeben hat (danach wird sie gelöscht).
            await process.WaitForExitAsync(CancellationToken.None);
            throw;
        }

        return new ToolResult(process.ExitCode, await output, await error);
    }

    /// <summary>Liest zeichenweise und meldet Zeilen bei „\r“ oder „\n“.</summary>
    private static async Task<string> ReadLinesAsync(StreamReader reader, Action<string>? onLine)
    {
        var all = new StringBuilder();
        var line = new StringBuilder();
        var buffer = new char[256];
        int read;
        while ((read = await reader.ReadAsync(buffer, CancellationToken.None)) > 0)
        {
            for (var i = 0; i < read; i++)
            {
                var c = buffer[i];
                all.Append(c);
                if (c is '\r' or '\n')
                {
                    if (line.Length > 0)
                        onLine?.Invoke(line.ToString());
                    line.Clear();
                }
                else
                {
                    line.Append(c);
                }
            }
        }

        if (line.Length > 0)
            onLine?.Invoke(line.ToString());
        return all.ToString();
    }
}
