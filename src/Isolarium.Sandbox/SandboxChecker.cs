using System.Text.RegularExpressions;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.Sandbox.Resources;

namespace Isolarium.Sandbox;

/// <summary>
/// Prüft die Einstellungen vor dem Start. Reine Logik: Alles über den Rechner steht in
/// <see cref="SandboxEnvironment"/> (ermittelt von <see cref="SandboxEnvironmentProbe"/>).
/// Fehler sperren den Start, Warnungen nicht. Texte (in <see cref="SandboxStrings"/>) nach dem Muster
/// „&lt;Was&gt; geht nicht, weil &lt;Grund&gt;. So beheben: &lt;Maßnahme&gt;.“
/// </summary>
public static partial class SandboxChecker
{
    public const int MinimumMemoryMB = 1024;

    public static IReadOnlyList<SandboxCheck> Check(SandboxSettings settings, SandboxEnvironment env)
    {
        var checks = new List<SandboxCheck>();
        CheckGeneral(env, checks);
        CheckShares(settings, env, checks);
        CheckNetworking(settings, env, checks);
        CheckMemory(settings.MemoryMB, env, checks);
        CheckDevices(settings, env, checks);
        CheckLogonCommand(settings, env, checks);

        // Fehler zuerst, innerhalb gleicher Schwere in der Reihenfolge der Prüfungen.
        return checks.OrderByDescending(c => c.Severity).ToList();
    }

    private static void CheckGeneral(SandboxEnvironment env, List<SandboxCheck> checks)
    {
        if (env.Availability == SandboxAvailability.NotInstalled)
            checks.Add(new(CheckSeverity.Error, CheckArea.General, SandboxStrings.Check_NotInstalled));

        if (env.SandboxRunning)
            checks.Add(new(CheckSeverity.Error, CheckArea.General, SandboxStrings.Check_AlreadyRunning));
    }

    // ---------------------------------------------------------------- Freigaben

    /// <summary>
    /// Bezeichnung einer Freigabe in Meldungen, z. B. „USB-Laufwerk E: (Stick)“.
    /// <paramref name="inSentence"/>: Form im Satz („die Freigabe …“ statt „Die Freigabe …“).
    /// </summary>
    public static string Describe(SandboxShare share, bool inSentence = false)
    {
        if (share.Kind == ShareKind.Drive && share.DriveLetter is { } letter)
        {
            var drive = share.DriveKind switch
            {
                DriveKind.Usb => Loc.Format(SandboxStrings.Share_UsbDrive, ("letter", letter.ToString())),
                DriveKind.Network => Loc.Format(SandboxStrings.Share_NetworkDrive, ("letter", letter.ToString())),
                DriveKind.Optical => Loc.Format(SandboxStrings.Share_OpticalDrive, ("letter", letter.ToString())),
                _ => Loc.Format(SandboxStrings.Share_Drive, ("letter", letter.ToString())),
            };
            return string.IsNullOrWhiteSpace(share.Label)
                ? drive
                : Loc.Format(SandboxStrings.Share_WithLabel, ("drive", drive), ("label", share.Label.Trim()));
        }

        return Loc.Format(inSentence ? SandboxStrings.Share_FolderInline : SandboxStrings.Share_Folder, ("path", share.Path));
    }

    private static void CheckShares(SandboxSettings settings, SandboxEnvironment env, List<SandboxCheck> checks)
    {
        var shares = settings.Shares;
        if (shares.Count > 0 && !env.Policy.MappedFolders)
            checks.Add(new(CheckSeverity.Error, CheckArea.Shares, SandboxStrings.Check_SharesBlocked));

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < shares.Count; i++)
        {
            var share = shares[i];
            var what = Describe(share);
            void Add(CheckSeverity severity, string text) => checks.Add(new(severity, CheckArea.Shares, text, i));

            var path = share.Path.Trim();
            var isUnc = SandboxShare.IsUncPath(path);
            if (!isUnc && !Path.IsPathFullyQualified(path))
            {
                Add(CheckSeverity.Error, Loc.Format(SandboxStrings.Check_Share_PathNotFull, ("what", what)));
                continue;
            }

            if (!seen.Add(NormalizeForCompare(path)))
                Add(CheckSeverity.Error, Loc.Format(SandboxStrings.Check_Share_Duplicate, ("what", what)));

            var drive = share.DriveLetter is { } letter ? env.Drives.FirstOrDefault(d => d.Letter == letter) : null;
            var kind = drive?.Kind is { } k and not DriveKind.Unknown && share.DriveKind == DriveKind.Unknown ? k : share.DriveKind;
            var reachable = CheckShareReachable(share, what, drive, env, Add);

            if (share.AllowWrite)
                CheckWriteAccess(share, Describe(share, inSentence: true), kind, drive, reachable, env, Add);

            if (kind == DriveKind.Virtual)
                Add(CheckSeverity.Warning, Loc.Format(SandboxStrings.Check_Share_Virtual, ("what", what)));
        }

        var writable = shares.Count(s => s.AllowWrite);
        if (writable > 0)
            checks.Add(new(CheckSeverity.Warning, CheckArea.Shares, Loc.Format(SandboxStrings.Check_WritableShares, ("count", writable))));
    }

    /// <summary>True, wenn der Pfad erreichbar ist.</summary>
    private static bool CheckShareReachable(SandboxShare share, string what, DriveEntry? drive, SandboxEnvironment env,
        Action<CheckSeverity, string> add)
    {
        var state = env.GetPathState(share);
        var letter = share.DriveLetter;

        if (letter is not null && drive is null)
        {
            var text = share.DriveKind switch
            {
                DriveKind.Usb => Loc.Format(SandboxStrings.Check_Share_UsbMissing, ("what", what)),
                DriveKind.Network => Loc.Format(SandboxStrings.Check_Share_NetworkMissing, ("what", what), ("letter", letter.Value.ToString())),
                DriveKind.Optical => Loc.Format(SandboxStrings.Check_Share_OpticalMissing, ("what", what), ("letter", letter.Value.ToString())),
                _ => Loc.Format(SandboxStrings.Check_Share_DriveMissing, ("what", what), ("letter", letter.Value.ToString())),
            };
            add(CheckSeverity.Error, text);
            return false;
        }

        if (drive is { Kind: DriveKind.Network })
        {
            if (!drive.IsReady)
            {
                add(CheckSeverity.Error, Loc.Format(SandboxStrings.Check_Share_NetworkNotReady, ("what", what), ("letter", drive.Letter.ToString())));
                return false;
            }

            if (drive.NetworkPath is null)
            {
                add(CheckSeverity.Error, Loc.Format(SandboxStrings.Check_Share_NoServerPath, ("what", what), ("letter", drive.Letter.ToString())));
                return false;
            }
        }
        else if (drive is { IsReady: false })
        {
            add(CheckSeverity.Error, Loc.Format(SandboxStrings.Check_Share_NoMedia, ("what", what), ("letter", drive.Letter.ToString())));
            return false;
        }

        switch (state)
        {
            case PathState.Unreachable:
                var server = ServerName(share.NetworkPath ?? drive?.NetworkPath ?? share.Path);
                var seconds = (int)Math.Round(env.NetworkTimeout.TotalSeconds);
                add(CheckSeverity.Error, server is null
                    ? Loc.Format(SandboxStrings.Check_Share_Timeout, ("what", what), ("seconds", seconds))
                    : Loc.Format(SandboxStrings.Check_Share_ServerTimeout, ("what", what), ("server", server), ("seconds", seconds)));
                return false;
            case PathState.Missing:
                add(CheckSeverity.Error, Loc.Format(SandboxStrings.Check_Share_Missing, ("what", what), ("path", share.Path)));
                return false;
            default:
                return true;
        }
    }

    /// <param name="what">Bezeichnung der Freigabe in der Form im Satz (<see cref="Describe"/> mit <c>inSentence</c>).</param>
    private static void CheckWriteAccess(SandboxShare share, string what, DriveKind kind, DriveEntry? drive, bool reachable,
        SandboxEnvironment env, Action<CheckSeverity, string> add)
    {
        if (!env.Policy.WriteToMappedFolders)
            add(CheckSeverity.Error, Loc.Format(SandboxStrings.Check_Write_Blocked, ("what", what)));

        if (kind == DriveKind.Optical || (reachable && drive is { IsReadOnly: true }))
            add(CheckSeverity.Error, Loc.Format(SandboxStrings.Check_Write_ReadOnly, ("what", what)));
        else if (share.IsOnNetwork || kind == DriveKind.Network)
            add(CheckSeverity.Warning, Loc.Format(SandboxStrings.Check_Write_Network, ("what", what)));
        else if (kind == DriveKind.Usb)
            add(CheckSeverity.Warning, Loc.Format(SandboxStrings.Check_Write_Usb, ("what", what)));
    }

    /// <summary>Server aus einem UNC-Pfad („\\fileserver\Team“ → „fileserver“).</summary>
    public static string? ServerName(string path)
    {
        if (!SandboxShare.IsUncPath(path))
            return null;
        var parts = path.Trim().TrimStart('\\').Split('\\', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0] : null;
    }

    private static string NormalizeForCompare(string path)
    {
        var p = path.Trim().Replace('/', '\\');
        return p.Length > 3 ? p.TrimEnd('\\') : p;
    }

    // ---------------------------------------------------------------- Netzwerk, Speicher, Geräte

    private static void CheckNetworking(SandboxSettings settings, SandboxEnvironment env, List<SandboxCheck> checks)
    {
        // Netzlaufwerke brauchen KEINEN Internetzugang in der Sandbox: Die Freigabe bindet dieser
        // Rechner ein (getestet: UNC-Freigabe ist auch mit Networking=Disable lesbar).
        if (settings.Networking && !env.Policy.Networking)
            checks.Add(new(CheckSeverity.Error, CheckArea.Networking, SandboxStrings.Check_NetworkingBlocked));
    }

    private static void CheckMemory(int memoryMB, SandboxEnvironment env, List<SandboxCheck> checks)
    {
        var bytes = memoryMB * 1024L * 1024;
        if (memoryMB < MinimumMemoryMB)
            checks.Add(new(CheckSeverity.Error, CheckArea.Memory, Loc.Format(SandboxStrings.Check_Memory_BelowMinimum,
                ("memory", memoryMB), ("minimum", MinimumMemoryMB))));
        else if (env.TotalMemoryBytes > 0 && bytes > env.TotalMemoryBytes)
            checks.Add(new(CheckSeverity.Error, CheckArea.Memory, Loc.Format(SandboxStrings.Check_Memory_MoreThanTotal,
                ("memory", memoryMB), ("total", DisplayFormat.Bytes(env.TotalMemoryBytes)), ("maximum", env.TotalMemoryBytes / 1024 / 1024))));
        else if (env.FreeMemoryBytes > 0 && bytes > env.FreeMemoryBytes)
            checks.Add(new(CheckSeverity.Warning, CheckArea.Memory, Loc.Format(SandboxStrings.Check_Memory_Low,
                ("memory", memoryMB), ("free", DisplayFormat.Bytes(env.FreeMemoryBytes)))));
    }

    private static void CheckDevices(SandboxSettings settings, SandboxEnvironment env, List<SandboxCheck> checks)
    {
        void Blocked(bool on, bool allowed, CheckArea area, string device)
        {
            if (on && !allowed)
                checks.Add(new(CheckSeverity.Error, area, Loc.Format(SandboxStrings.Check_Device_Blocked, ("device", device))));
        }

        Blocked(settings.Clipboard, env.Policy.Clipboard, CheckArea.Clipboard, SandboxStrings.Device_Clipboard);
        Blocked(settings.Printer, env.Policy.Printer, CheckArea.Printer, SandboxStrings.Device_Printer);
        Blocked(settings.Microphone, env.Policy.AudioInput, CheckArea.Microphone, SandboxStrings.Device_Microphone);
        Blocked(settings.Camera, env.Policy.VideoInput, CheckArea.Camera, SandboxStrings.Device_Camera);
        Blocked(settings.VGpu, env.Policy.VGpu, CheckArea.VGpu, SandboxStrings.Device_VGpu);

        // Angehakt, aber nicht vorhanden: Fehler, damit „Sandbox starten“ gesperrt bleibt
        // (siehe docs\Entscheidungen.md). Wird das Gerät angeschlossen, verschwindet der Fehler
        // bei der nächsten automatischen Prüfung.
        void Missing(bool on, bool present, CheckArea area, string text)
        {
            if (on && !present)
                checks.Add(new(CheckSeverity.Error, area, text));
        }

        Missing(settings.Microphone, env.Devices.HasMicrophone, CheckArea.Microphone, SandboxStrings.Check_Microphone_Missing);
        Missing(settings.Camera, env.Devices.HasCamera, CheckArea.Camera, SandboxStrings.Check_Camera_Missing);
        Missing(settings.Printer, env.Devices.HasPrinter, CheckArea.Printer, SandboxStrings.Check_Printer_Missing);

        // Null = nicht abfragbar (z. B. ohne Rechte) – dann keine Meldung.
        if (settings.VGpu && env.Devices.VGpuSupported == false)
            checks.Add(new(CheckSeverity.Error, CheckArea.VGpu, SandboxStrings.Check_VGpu_NotSupported));
    }

    // ---------------------------------------------------------------- Startbefehl

    /// <summary>Ein Pfad im Startbefehl und – falls er in einer Freigabe liegt – die Datei auf diesem Rechner.</summary>
    /// <param name="CommandPath">Pfad, wie er im Befehl steht.</param>
    /// <param name="HostPath">Datei auf diesem Rechner, wenn der Pfad in einer Freigabe liegt.</param>
    /// <param name="ShareIndex">Index der Freigabe, -1 wenn keine.</param>
    public sealed record LogonFileReference(string CommandPath, string? HostPath, int ShareIndex);

    [GeneratedRegex("\"(?<p>[^\"]+)\"|(?<p>[^\\s\"]+)")]
    private static partial Regex TokenRegex();

    /// <summary>Alle Pfade im Startbefehl (in Anführungszeichen oder ohne Leerzeichen).</summary>
    public static IReadOnlyList<LogonFileReference> GetLogonFileReferences(SandboxSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.LogonCommand))
            return [];

        var names = SandboxConfigBuilder.GetDesktopNames(settings.Shares);
        var result = new List<LogonFileReference>();
        foreach (Match m in TokenRegex().Matches(settings.LogonCommand))
        {
            var token = m.Groups["p"].Value.Trim();
            if (!LooksLikePath(token))
                continue;

            var desktop = SandboxConfigBuilder.SandboxDesktop + "\\";
            if (token.StartsWith(desktop, StringComparison.OrdinalIgnoreCase))
            {
                var rest = token[desktop.Length..];
                var segment = rest.Split('\\', 2);
                var index = names.ToList().FindIndex(n => string.Equals(n, segment[0], StringComparison.OrdinalIgnoreCase));
                var host = index < 0 ? null
                    : segment.Length > 1 && segment[1].Length > 0 ? Path.Combine(settings.Shares[index].Path, segment[1])
                    : settings.Shares[index].Path;
                result.Add(new(token, host, index));
            }
            else
            {
                result.Add(new(token, null, -1));
            }
        }

        return result;
    }

    private static bool LooksLikePath(string token) =>
        SandboxShare.IsUncPath(token) || (token.Length >= 3 && char.IsAsciiLetter(token[0]) && token[1] == ':' && token[2] is '\\' or '/');

    /// <summary>Pfade, die es in der Sandbox selbst gibt (Windows, Programme, Benutzerprofil).</summary>
    private static readonly string[] SandboxOwnPaths =
    [
        @"C:\Windows", @"C:\Program Files", @"C:\Program Files (x86)", @"C:\ProgramData", @"C:\Users\WDAGUtilityAccount",
    ];

    private static void CheckLogonCommand(SandboxSettings settings, SandboxEnvironment env, List<SandboxCheck> checks)
    {
        void Add(string text) => checks.Add(new(CheckSeverity.Error, CheckArea.LogonCommand, text));

        var names = SandboxConfigBuilder.GetDesktopNames(settings.Shares);
        foreach (var reference in GetLogonFileReferences(settings))
        {
            var p = reference.CommandPath;
            if (p.StartsWith(SandboxConfigBuilder.SandboxDesktop + "\\", StringComparison.OrdinalIgnoreCase))
            {
                if (reference.ShareIndex < 0)
                {
                    Add(Loc.Format(SandboxStrings.Check_Logon_NotInShare, ("path", p)));
                }
                else if (reference.HostPath is { } host
                         && env.GetPathState(settings.Shares[reference.ShareIndex]) == PathState.Exists
                         && !env.ExistingFiles.Contains(host))
                {
                    Add(Loc.Format(SandboxStrings.Check_Logon_FileMissing, ("path", host)));
                }

                continue;
            }

            // Pfad dieses Rechners, der in einer Freigabe liegt? Dann den Pfad in der Sandbox vorschlagen.
            var index = FindShareContaining(settings.Shares, p);
            if (index >= 0)
            {
                var sandboxPath = SandboxConfigBuilder.GetSandboxFolder(names[index]) +
                                  p[NormalizeForCompare(settings.Shares[index].Path).TrimEnd('\\').Length..];
                Add(Loc.Format(SandboxStrings.Check_Logon_HostPath, ("path", p), ("sandboxPath", sandboxPath)));
                continue;
            }

            if (SandboxOwnPaths.Any(own => p.StartsWith(own, StringComparison.OrdinalIgnoreCase)))
                continue;

            Add(Loc.Format(SandboxStrings.Check_Logon_Outside, ("path", p), ("desktop", SandboxConfigBuilder.SandboxDesktop)));
        }
    }

    private static int FindShareContaining(IReadOnlyList<SandboxShare> shares, string path)
    {
        for (var i = 0; i < shares.Count; i++)
        {
            var root = NormalizeForCompare(shares[i].Path).TrimEnd('\\');
            if (path.Equals(root, StringComparison.OrdinalIgnoreCase) || path.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase))
                return i;
        }

        return -1;
    }
}
