using System.Diagnostics;

namespace Isolarium.SystemImage;

/// <summary>Ein gestarteter Prozess (in Tests durch eine Attrappe ersetzt).</summary>
public interface IStartedProcess : IDisposable
{
    bool HasExited { get; }
    int ExitCode { get; }
    void Kill();
    bool WaitForExit(TimeSpan timeout);
}

/// <summary>Startet Programme (in Tests durch eine Attrappe ersetzt).</summary>
public interface IProcessStarter
{
    IStartedProcess Start(string fileName);
}

/// <summary>
/// Läuft im Hilfsprozess mit Administratorrechten: prüft die Signatur von Disk2vhd, startet es
/// (Oberfläche, der Benutzer wählt dort die Volumes), meldet den Zustand über die Statusdatei und
/// reagiert auf die Abbruch-Datei der App. Dieser Prozess erstellt selbst kein Abbild.
/// </summary>
public sealed class Disk2VhdHelper(ISignatureVerifier signatures, IProcessStarter starter)
{
    public TimeSpan PollInterval { get; init; } = TimeSpan.FromMilliseconds(500);

    /// <summary>Exitcodes des Hilfsprozesses.</summary>
    public const int ExitOk = 0, ExitInvalidArguments = 1, ExitSignatureInvalid = 2, ExitStartFailed = 3, ExitCancelled = 4;

    public int Run(IReadOnlyList<string> args)
    {
        if (args.Count != 3 || !Directory.Exists(args[0]))
            return ExitInvalidArguments;

        var (runFolder, disk2Vhd, target) = (args[0], args[1], args[2]);
        HelperProtocol.WriteStatus(runFolder, new HelperStatus(HelperState.Checking));

        // Datei gegen Austausch sperren (Schreiben/Löschen verboten), solange geprüft und gestartet wird.
        FileStream? guard;
        try
        {
            guard = new FileStream(disk2Vhd, FileMode.Open, FileAccess.Read, FileShare.Read);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            HelperProtocol.WriteStatus(runFolder, new HelperStatus(HelperState.Failed, Loc.Format(SystemImageStrings.Helper_OpenFailed, ("error", ex.Message))));
            return ExitStartFailed;
        }

        IStartedProcess process;
        using (guard)
        {
            var signature = signatures.Verify(disk2Vhd);
            if (!signature.IsValidMicrosoftSignature)
            {
                HelperProtocol.WriteStatus(runFolder, new HelperStatus(HelperState.Failed,
                    Loc.Format(SystemImageStrings.Helper_SignatureInvalid, ("details", signature.Message))));
                return ExitSignatureInvalid;
            }

            try
            {
                process = starter.Start(disk2Vhd);
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                HelperProtocol.WriteStatus(runFolder, new HelperStatus(HelperState.Failed, Loc.Format(SystemImageStrings.Helper_StartFailed, ("error", ex.Message))));
                return ExitStartFailed;
            }
        }

        using (process)
        {
            var startTime = DateTime.Now;
            HelperProtocol.WriteStatus(runFolder, new HelperStatus(HelperState.Running));

            while (!process.WaitForExit(PollInterval))
            {
                if (!File.Exists(HelperProtocol.CancelFile(runFolder)))
                    continue;

                process.Kill();
                process.WaitForExit(TimeSpan.FromSeconds(30));
                var deleted = DeletePartialImage(target, startTime);
                HelperProtocol.WriteStatus(runFolder, new HelperStatus(HelperState.Cancelled,
                    deleted ? SystemImageStrings.Helper_CancelledDeleted : SystemImageStrings.Helper_Cancelled));
                return ExitCancelled;
            }

            HelperProtocol.WriteStatus(runFolder, new HelperStatus(HelperState.Exited, null, process.ExitCode));
            return ExitOk;
        }
    }

    /// <summary>Löscht die Zieldatei nur, wenn sie während dieses Laufs entstanden ist.</summary>
    private static bool DeletePartialImage(string target, DateTime startTime)
    {
        try
        {
            var info = new FileInfo(target);
            if (!info.Exists || info.CreationTime < startTime.AddSeconds(-5))
                return false;
            info.Delete();
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}

/// <summary>Echte Umsetzung: startet das Programm (im Hilfsprozess also ebenfalls mit Administratorrechten).</summary>
public sealed class ProcessStarter : IProcessStarter
{
    public IStartedProcess Start(string fileName)
    {
        var process = Process.Start(new ProcessStartInfo(fileName)
        {
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(fileName),
        }) ?? throw new InvalidOperationException(SystemImageStrings.Helper_ProcessNotStarted);
        return new StartedProcess(process);
    }

    private sealed class StartedProcess(Process process) : IStartedProcess
    {
        public bool HasExited => process.HasExited;
        public int ExitCode => process.ExitCode;

        public void Kill()
        {
            try { process.Kill(entireProcessTree: true); }
            catch (InvalidOperationException) { /* bereits beendet */ }
        }

        public bool WaitForExit(TimeSpan timeout) => process.WaitForExit(timeout);
        public void Dispose() => process.Dispose();
    }
}
