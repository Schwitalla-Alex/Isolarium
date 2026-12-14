using System.ComponentModel;
using System.Diagnostics;
using Isolarium.Core;

namespace Isolarium.SystemImage;

/// <summary>Fortschritt eines Laufs, wie die App ihn anzeigt.</summary>
/// <param name="State">Zustand laut Hilfsprozess (null: Hilfsprozess hat sich noch nicht gemeldet).</param>
/// <param name="WrittenBytes">Aktuelle Größe der Zieldatei.</param>
/// <param name="ExpectedBytes">Ungefähr erwartete Größe (belegter Platz der kopierten Volumes).</param>
/// <param name="IsFinished">True, wenn der Lauf vorbei ist (beendet, abgebrochen, Fehler).</param>
public sealed record SystemImageProgress(HelperState? State, long WrittenBytes, long ExpectedBytes, bool IsFinished, string? Message, int? ExitCode)
{
    /// <summary>Ungefährer Fortschritt 0–99 % (100 % erst, wenn Disk2vhd fertig ist); null, wenn unbekannt.</summary>
    public double? Percent => ExpectedBytes <= 0 ? null
        : IsFinished && State == HelperState.Exited ? 100
        : Math.Min(99, WrittenBytes * 100.0 / ExpectedBytes);
}

/// <summary>Startet den Hilfsprozess mit erhöhten Rechten (in Tests durch eine Attrappe ersetzt).</summary>
public interface IElevatedLauncher
{
    /// <summary>Startet das Programm mit UAC-Abfrage. Null, wenn der Benutzer die Abfrage abbricht.</summary>
    IStartedProcess? StartElevated(string fileName, IReadOnlyList<string> arguments);
}

/// <summary>Ein laufendes Systemabbild aus Sicht der App.</summary>
public interface ISystemImageRun
{
    string TargetPath { get; }
    SystemImageProgress GetProgress();

    /// <summary>Bittet den Hilfsprozess, Disk2vhd zu beenden und die unvollständige Datei zu löschen.</summary>
    void Cancel();
}

/// <summary>
/// Startet den Abbild-Vorgang: Mit Administratorrechten läuft nur die Windows PowerShell aus System32 mit dem festen
/// Skript <see cref="ElevatedHelperScript"/> – weder die App noch eine Datei aus ihrem Programmordner.
/// </summary>
public interface ISystemImageRunner
{
    /// <summary>Null, wenn die UAC-Abfrage abgebrochen wurde.</summary>
    ISystemImageRun? Start(string disk2VhdPath, string targetPath, long expectedBytes);
}

public sealed class SystemImageRunner(IElevatedLauncher launcher, string runsFolder) : ISystemImageRunner
{
    public ISystemImageRun? Start(string disk2VhdPath, string targetPath, long expectedBytes)
    {
        var runFolder = Path.Combine(runsFolder, DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N")[..6]);
        Directory.CreateDirectory(runFolder);

        IReadOnlyList<string> arguments;
        try
        {
            arguments = ElevatedHelperScript.BuildArguments(runFolder, disk2VhdPath, targetPath);
        }
        catch (ArgumentException ex)
        {
            TryDelete(runFolder);
            throw new HyperVException(SystemImageStrings.Runner_ElevationFailed, ex) { TechnicalDetails = ex.Message };
        }

        var process = launcher.StartElevated(ElevatedHelperScript.PowerShellPath, arguments);
        if (process is null)
        {
            TryDelete(runFolder);
            return null;
        }

        return new Run(process, runFolder, targetPath, expectedBytes);
    }

    private static void TryDelete(string folder)
    {
        try { Directory.Delete(folder, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private sealed class Run(IStartedProcess helper, string runFolder, string targetPath, long expectedBytes) : ISystemImageRun
    {
        public string TargetPath => targetPath;

        public SystemImageProgress GetProgress()
        {
            var status = HelperProtocol.ReadStatus(runFolder);
            var written = GetSize(targetPath);
            var finished = status?.State is HelperState.Exited or HelperState.Cancelled or HelperState.Failed;

            // Hilfsprozess beendet, ohne einen Endzustand zu melden (z. B. abgestürzt).
            if (!finished && helper.HasExited)
            {
                status = HelperProtocol.ReadStatus(runFolder);
                finished = true;
                if (status?.State is not (HelperState.Exited or HelperState.Cancelled or HelperState.Failed))
                    status = new HelperStatus(HelperState.Failed, Loc.Format(SystemImageStrings.Runner_HelperExited, ("code", helper.ExitCode)));
            }

            // Konnte das Skript seinen Zustand nicht (immer) melden, endet es mit Exitcode 5 und hinterlässt „fehler.log“.
            // Nach der letzten Meldung endet es sofort – kurz darauf warten, damit der Exitcode sicher bekannt ist.
            if (finished && (helper.HasExited || helper.WaitForExit(TimeSpan.FromSeconds(2)))
                && helper.ExitCode == ElevatedHelperScript.ExitStatusWriteFailed)
            {
                var message = Loc.Format(SystemImageStrings.Runner_StatusWriteFailed,
                    ("details", HelperProtocol.ReadLastErrorLogLine(runFolder) ?? Loc.Format(SystemImageStrings.Runner_HelperExited, ("code", helper.ExitCode))),
                    ("target", targetPath),
                    ("log", HelperProtocol.ErrorLogFile(runFolder)));
                // Ein fertiges Abbild bleibt fertig (die Meldung erscheint zusätzlich), sonst gilt der Lauf als fehlgeschlagen.
                status = status?.State == HelperState.Exited
                    ? status with { Message = message }
                    : new HelperStatus(HelperState.Failed, message);
            }

            return new SystemImageProgress(status?.State, written, expectedBytes, finished, status?.Describe(), status?.ExitCode);
        }

        public void Cancel()
        {
            try
            {
                File.WriteAllText(HelperProtocol.CancelFile(runFolder), DateTime.Now.ToString("O"));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new HyperVException(SystemImageStrings.Runner_CancelFailed, ex) { TechnicalDetails = ex.Message };
            }
        }

        private static long GetSize(string path)
        {
            try
            {
                var info = new FileInfo(path);
                return info.Exists ? info.Length : 0;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return 0;
            }
        }
    }
}

/// <summary>Echte Umsetzung: ShellExecute mit „runas“ – Windows zeigt die UAC-Abfrage.</summary>
public sealed class UacElevatedLauncher : IElevatedLauncher
{
    private const int ErrorCancelled = 1223;

    public IStartedProcess? StartElevated(string fileName, IReadOnlyList<string> arguments)
    {
        var startInfo = new ProcessStartInfo(fileName)
        {
            UseShellExecute = true,
            Verb = "runas",
            WindowStyle = ProcessWindowStyle.Hidden,
            WorkingDirectory = Path.GetDirectoryName(fileName),
        };
        foreach (var argument in arguments)
            startInfo.ArgumentList.Add(argument);

        try
        {
            var process = Process.Start(startInfo);
            return process is null ? null : new ShellProcess(process);
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled)
        {
            return null;
        }
        catch (Win32Exception ex)
        {
            throw new HyperVException(SystemImageStrings.Runner_ElevationFailed, ex)
            {
                TechnicalDetails = ex.Message,
            };
        }
    }

    private sealed class ShellProcess(Process process) : IStartedProcess
    {
        public bool HasExited => process.HasExited;
        public int ExitCode => process.ExitCode;

        /// <summary>Ein erhöhter Prozess lässt sich ohne Administratorrechte nicht beenden – dafür gibt es die Abbruch-Datei.</summary>
        public void Kill() => throw new NotSupportedException();

        public bool WaitForExit(TimeSpan timeout) => process.WaitForExit(timeout);
        public void Dispose() => process.Dispose();
    }
}
