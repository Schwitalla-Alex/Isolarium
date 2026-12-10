using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Isolarium.Sandbox;

/// <summary>Echte Umsetzung von <see cref="IProcessRunner"/>.</summary>
public sealed class ProcessRunner : IProcessRunner
{
    static ProcessRunner() => Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

    /// <summary>So lange wird nach dem Prozessende noch auf restliche Ausgaben gewartet.</summary>
    private static readonly TimeSpan OutputGracePeriod = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Konsolenprogramme wie wsb.exe schreiben in der OEM-Codepage des Systems (z. B. 850). Bewusst nicht über
    /// <see cref="CultureInfo.CurrentCulture"/>: Die folgt der gewählten Oberflächensprache, die Codepage aber nicht.
    /// </summary>
    private static Encoding ConsoleEncoding => Encoding.GetEncoding((int)GetOEMCP());

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern uint GetOEMCP();

    public async Task<ProcessResult> RunAsync(string fileName, IReadOnlyList<string> arguments, CancellationToken cancellationToken = default)
    {
        var startInfo = new ProcessStartInfo(fileName)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = ConsoleEncoding,
            StandardErrorEncoding = ConsoleEncoding,
        };
        foreach (var argument in arguments)
            startInfo.ArgumentList.Add(argument);

        using var process = Process.Start(startInfo)
                            ?? throw new InvalidOperationException(
                          Isolarium.Core.Localization.Loc.Format(Resources.SandboxStrings.Process_StartFailed, ("file", fileName)));
        var output = process.StandardOutput.ReadToEndAsync(CancellationToken.None);
        var error = process.StandardError.ReadToEndAsync(CancellationToken.None);
        try
        {
            await process.WaitForExitAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
            throw;
        }

        // Wichtig: Nicht auf das Ende der Ausgabe warten, sondern auf das Prozessende. Startet das
        // Programm seinerseits einen Prozess (z. B. „wsb connect“ das Sandbox-Fenster), erbt dieser
        // die Ausgabe-Handles – das Ende der Ausgabe käme dann erst mit dem Schließen des Fensters.
        return new ProcessResult(process.ExitCode, await ReadRestAsync(output), await ReadRestAsync(error));
    }

    private static async Task<string> ReadRestAsync(Task<string> reading)
    {
        var finished = await Task.WhenAny(reading, Task.Delay(OutputGracePeriod));
        return finished == reading ? await reading : "";
    }

    public void OpenWithShell(string path) => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true })?.Dispose();

    public bool IsAnyProcessRunning(params string[] processNames)
    {
        foreach (var name in processNames)
        {
            var processes = Process.GetProcessesByName(name);
            var found = processes.Length > 0;
            foreach (var p in processes) p.Dispose();
            if (found) return true;
        }

        return false;
    }

    public string? FindExecutable(string fileName)
    {
        var candidates = new List<string>
        {
            // App-Ausführungsalias aus dem Microsoft Store (so wird wsb.exe installiert).
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "WindowsApps", fileName),
            Path.Combine(Environment.SystemDirectory, fileName),
        };
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        candidates.AddRange(path.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(dir => Path.Combine(dir, fileName)));

        // Ein App-Alias ist eine Reparse-Datei der Größe 0 – File.Exists erkennt sie trotzdem.
        return candidates.FirstOrDefault(File.Exists);
    }

    public string WriteTempFile(string fileName, string content)
    {
        var folder = global::Isolarium.Core.AppDataPaths.TempRoot;
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, fileName);
        File.WriteAllText(file, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        return file;
    }
}
