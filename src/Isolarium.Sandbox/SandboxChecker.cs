using System.Text.RegularExpressions;
using Isolarium.Core.Formatting;

namespace Isolarium.Sandbox;

/// <summary>
/// Prüft die Einstellungen vor dem Start. Reine Logik: Alles über den Rechner steht in
/// <see cref="SandboxEnvironment"/> (ermittelt von <see cref="SandboxEnvironmentProbe"/>).
/// Fehler sperren den Start, Warnungen nicht. Texte nach dem Muster
/// „&lt;Was&gt; geht nicht, weil &lt;Grund&gt;. So beheben: &lt;Maßnahme&gt;.“
/// </summary>
public static partial class SandboxChecker
{
    public const int MinimumMemoryMB = 1024;

    private const string ItBlocked = "von Ihrer IT gesperrt ist (Gruppenrichtlinie)";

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

    private static string Error(string what, string why, string fix) => $"{what} geht nicht, weil {why}. So beheben: {fix}.";

    private static void CheckGeneral(SandboxEnvironment env, List<SandboxCheck> checks)
    {
        if (env.Availability == SandboxAvailability.NotInstalled)
            checks.Add(new(CheckSeverity.Error, CheckArea.General, Error("Die Sandbox",
                "Windows Sandbox auf diesem Rechner nicht installiert ist",
                "unter „Windows-Features aktivieren oder deaktivieren“ „Windows-Sandbox“ einschalten")));

        if (env.SandboxRunning)
            checks.Add(new(CheckSeverity.Error, CheckArea.General, Error("Eine neue Sandbox",
                "bereits eine Windows Sandbox läuft und immer nur eine gleichzeitig laufen kann",
                "die laufende Sandbox beenden, z. B. mit „Beenden“ in der Statusleiste")));
    }

    // ---------------------------------------------------------------- Freigaben

    /// <summary>Bezeichnung einer Freigabe in Meldungen, z. B. „USB-Laufwerk E: (Stick)“.</summary>
    public static string Describe(SandboxShare share)
    {
        if (share.Kind == ShareKind.Drive && share.DriveLetter is { } letter)
        {
            var label = string.IsNullOrWhiteSpace(share.Label) ? "" : $" ({share.Label.Trim()})";
            return share.DriveKind switch
            {
                DriveKind.Usb => $"USB-Laufwerk {letter}:{label}",
                DriveKind.Network => $"Netzlaufwerk {letter}:{label}",
                DriveKind.Optical => $"CD/DVD-Laufwerk {letter}:{label}",
                _ => $"Laufwerk {letter}:{label}",
            };
        }

        return $"Die Freigabe „{share.Path}“";
    }

    private static void CheckShares(SandboxSettings settings, SandboxEnvironment env, List<SandboxCheck> checks)
    {
        var shares = settings.Shares;
        if (shares.Count > 0 && !env.Policy.MappedFolders)
            checks.Add(new(CheckSeverity.Error, CheckArea.Shares, Error("Freigaben",
                $"das Freigeben von Ordnern für die Sandbox {ItBlocked}",
                "alle Freigaben entfernen oder Ihre IT fragen")));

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
                Add(CheckSeverity.Error, Error(what, "der Pfad nicht vollständig ist", "einen vollständigen Pfad wählen, z. B. D:\\Daten"));
                continue;
            }

            if (!seen.Add(NormalizeForCompare(path)))
                Add(CheckSeverity.Error, Error(what, "dieser Pfad schon in der Liste steht", "einen der beiden Einträge entfernen"));

            var drive = share.DriveLetter is { } letter ? env.Drives.FirstOrDefault(d => d.Letter == letter) : null;
            var kind = drive?.Kind is { } k and not DriveKind.Unknown && share.DriveKind == DriveKind.Unknown ? k : share.DriveKind;
            var reachable = CheckShareReachable(share, what, drive, env, Add);

            if (share.AllowWrite)
                CheckWriteAccess(share, what, kind, drive, reachable, env, Add);

            if (kind == DriveKind.Virtual)
                Add(CheckSeverity.Warning,
                    $"{what} lässt sich vermutlich nicht freigeben, weil es ein virtuelles Laufwerk eines Programms ist " +
                    "(z. B. Google Drive) – Windows Sandbox verweigert darauf meist den Zugriff. " +
                    "So beheben: einen Ordner auf einer echten Festplatte oder einem USB-Laufwerk freigeben.");
        }

        var writable = shares.Count(s => s.AllowWrite);
        if (writable > 0)
            checks.Add(new(CheckSeverity.Warning, CheckArea.Shares,
                (writable == 1 ? "1 Freigabe mit Schreibzugriff" : $"{writable} Freigaben mit Schreibzugriff") +
                ": Programme in der Sandbox können dort Dateien ändern oder löschen. " +
                "So beheben: Häkchen „Schreibzugriff“ nur dort lassen, wo die Sandbox wirklich schreiben muss."));
    }

    /// <summary>True, wenn der Pfad erreichbar ist.</summary>
    private static bool CheckShareReachable(SandboxShare share, string what, DriveEntry? drive, SandboxEnvironment env,
        Action<CheckSeverity, string> add)
    {
        var state = env.GetPathState(share);
        var letter = share.DriveLetter;

        if (letter is not null && drive is null)
        {
            var (why, fix) = share.DriveKind switch
            {
                DriveKind.Usb => ("der USB-Datenträger nicht eingesteckt ist",
                    "den Datenträger einstecken – die Prüfung läuft dann von selbst erneut – oder den Eintrag entfernen"),
                DriveKind.Network => ($"das Netzlaufwerk {letter}: nicht verbunden ist",
                    "das Netzlaufwerk im Explorer verbinden oder den Eintrag entfernen"),
                DriveKind.Optical => ($"es das Laufwerk {letter}: gerade nicht gibt",
                    "das CD/DVD-Laufwerk anschließen oder den Eintrag entfernen"),
                _ => ($"es das Laufwerk {letter}: auf diesem Rechner nicht gibt",
                    "den Datenträger anschließen oder den Eintrag entfernen"),
            };
            add(CheckSeverity.Error, Error(what, why, fix));
            return false;
        }

        if (drive is { Kind: DriveKind.Network })
        {
            if (!drive.IsReady)
            {
                add(CheckSeverity.Error, Error(what, $"das Netzlaufwerk {drive.Letter}: nicht verbunden ist",
                    "das Netzlaufwerk im Explorer verbinden (z. B. per VPN) und dann „Erneut prüfen“ – oder den Eintrag entfernen"));
                return false;
            }

            if (drive.NetworkPath is null)
            {
                add(CheckSeverity.Error, Error(what, $"der Serverpfad des Netzlaufwerks {drive.Letter}: nicht ermittelt werden kann",
                    "statt des Laufwerksbuchstabens den Serverpfad (\\\\server\\freigabe) als Ordner hinzufügen"));
                return false;
            }
        }
        else if (drive is { IsReady: false })
        {
            add(CheckSeverity.Error, Error(what, $"im Laufwerk {drive.Letter}: kein Datenträger eingelegt ist",
                "einen Datenträger einlegen oder den Eintrag entfernen"));
            return false;
        }

        switch (state)
        {
            case PathState.Unreachable:
                var server = ServerName(share.NetworkPath ?? drive?.NetworkPath ?? share.Path);
                add(CheckSeverity.Error, Error(what,
                    server is null
                        ? $"der Pfad nicht innerhalb von {env.NetworkTimeout.TotalSeconds:0} Sekunden antwortet"
                        : $"der Server „{server}“ nicht innerhalb von {env.NetworkTimeout.TotalSeconds:0} Sekunden antwortet",
                    "Netzwerk bzw. VPN prüfen und dann „Erneut prüfen“ – oder den Eintrag entfernen"));
                return false;
            case PathState.Missing:
                add(CheckSeverity.Error, Error(what, $"es „{share.Path}“ nicht mehr gibt",
                    "den Eintrag entfernen und den Ordner neu auswählen"));
                return false;
            default:
                return true;
        }
    }

    private static void CheckWriteAccess(SandboxShare share, string what, DriveKind kind, DriveEntry? drive, bool reachable,
        SandboxEnvironment env, Action<CheckSeverity, string> add)
    {
        var writeWhat = $"Schreibzugriff auf {LowerFirst(what)}";
        if (!env.Policy.WriteToMappedFolders)
            add(CheckSeverity.Error, Error(writeWhat, $"das Schreiben in Freigaben {ItBlocked}", "Häkchen „Schreibzugriff“ entfernen"));

        if (kind == DriveKind.Optical || (reachable && drive is { IsReadOnly: true }))
            add(CheckSeverity.Error, Error(writeWhat,
                "der Datenträger nur gelesen werden kann (CD/DVD oder Schreibschutz)",
                "Häkchen „Schreibzugriff“ entfernen oder den Schreibschutz am Datenträger lösen"));
        else if (share.IsOnNetwork || kind == DriveKind.Network)
            add(CheckSeverity.Warning,
                $"Achtung, {writeWhat}: Programme in der Sandbox können dann mit Ihren Rechten Dateien auf dem Server ändern oder löschen. " +
                "So beheben: Häkchen „Schreibzugriff“ entfernen, wenn Lesen genügt.");
        else if (kind == DriveKind.Usb)
            add(CheckSeverity.Warning,
                $"Achtung, {writeWhat}: Programme in der Sandbox können dann Dateien auf dem USB-Datenträger ändern oder löschen. " +
                "So beheben: Häkchen „Schreibzugriff“ entfernen, wenn Lesen genügt.");
    }

    private static string LowerFirst(string s) => s.StartsWith("Die ", StringComparison.Ordinal) ? "die " + s[4..] : s;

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
            checks.Add(new(CheckSeverity.Error, CheckArea.Networking,
                Error("Internetzugang", $"er {ItBlocked}", "Häkchen „Internetzugang“ entfernen")));
    }

    private static void CheckMemory(int memoryMB, SandboxEnvironment env, List<SandboxCheck> checks)
    {
        var bytes = memoryMB * 1024L * 1024;
        if (memoryMB < MinimumMemoryMB)
            checks.Add(new(CheckSeverity.Error, CheckArea.Memory, Error($"Arbeitsspeicher {memoryMB} MB",
                $"die Sandbox mindestens {MinimumMemoryMB} MB braucht", $"mindestens {MinimumMemoryMB} MB eintragen")));
        else if (env.TotalMemoryBytes > 0 && bytes > env.TotalMemoryBytes)
            checks.Add(new(CheckSeverity.Error, CheckArea.Memory, Error($"Arbeitsspeicher {memoryMB} MB",
                $"dieser Rechner insgesamt nur {DisplayFormat.Bytes(env.TotalMemoryBytes)} hat",
                $"höchstens {env.TotalMemoryBytes / 1024 / 1024} MB eintragen, besser deutlich weniger")));
        else if (env.FreeMemoryBytes > 0 && bytes > env.FreeMemoryBytes)
            checks.Add(new(CheckSeverity.Warning, CheckArea.Memory,
                $"Arbeitsspeicher {memoryMB} MB ist knapp, weil gerade nur {DisplayFormat.Bytes(env.FreeMemoryBytes)} frei sind – " +
                "Rechner und Sandbox können langsam werden. So beheben: weniger Arbeitsspeicher eintragen oder Programme schließen."));
    }

    private static void CheckDevices(SandboxSettings settings, SandboxEnvironment env, List<SandboxCheck> checks)
    {
        void Blocked(bool on, bool allowed, CheckArea area, string what)
        {
            if (on && !allowed)
                checks.Add(new(CheckSeverity.Error, area, Error(what, $"das {ItBlocked}", $"Häkchen „{what}“ entfernen")));
        }

        Blocked(settings.Clipboard, env.Policy.Clipboard, CheckArea.Clipboard, "Zwischenablage");
        Blocked(settings.Printer, env.Policy.Printer, CheckArea.Printer, "Drucker");
        Blocked(settings.Microphone, env.Policy.AudioInput, CheckArea.Microphone, "Mikrofon");
        Blocked(settings.Camera, env.Policy.VideoInput, CheckArea.Camera, "Kamera");
        Blocked(settings.VGpu, env.Policy.VGpu, CheckArea.VGpu, "Grafikkarte (vGPU)");

        // Angehakt, aber nicht vorhanden: Fehler, damit „Sandbox starten“ gesperrt bleibt
        // (siehe docs\Entscheidungen.md). Wird das Gerät angeschlossen, verschwindet der Fehler
        // bei der nächsten automatischen Prüfung.
        void Missing(bool on, bool present, CheckArea area, string what, string why, string fix)
        {
            if (on && !present)
                checks.Add(new(CheckSeverity.Error, area, Error(what, why, $"{fix} oder Häkchen „{what}“ entfernen")));
        }

        Missing(settings.Microphone, env.Devices.HasMicrophone, CheckArea.Microphone, "Mikrofon",
            "an diesem Rechner kein Mikrofon gefunden wurde", "Mikrofon anschließen bzw. einschalten");
        Missing(settings.Camera, env.Devices.HasCamera, CheckArea.Camera, "Kamera",
            "an diesem Rechner keine Kamera gefunden wurde", "Kamera anschließen bzw. einschalten");
        Missing(settings.Printer, env.Devices.HasPrinter, CheckArea.Printer, "Drucker",
            "auf diesem Rechner kein Drucker eingerichtet ist", "Drucker in den Windows-Einstellungen hinzufügen");

        // Null = nicht abfragbar (z. B. ohne Rechte) – dann keine Meldung.
        if (settings.VGpu && env.Devices.VGpuSupported == false)
            checks.Add(new(CheckSeverity.Error, CheckArea.VGpu, Error("Grafikkarte (vGPU)",
                "die Grafikkarte dieses Rechners nicht mit virtuellen Maschinen geteilt werden kann",
                "Häkchen „Grafikkarte (vGPU)“ entfernen – die Sandbox nutzt dann Software-Grafik")));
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
        void Add(string why, string fix) => checks.Add(new(CheckSeverity.Error, CheckArea.LogonCommand, Error("Der Startbefehl", why, fix)));

        var names = SandboxConfigBuilder.GetDesktopNames(settings.Shares);
        foreach (var reference in GetLogonFileReferences(settings))
        {
            var p = reference.CommandPath;
            if (p.StartsWith(SandboxConfigBuilder.SandboxDesktop + "\\", StringComparison.OrdinalIgnoreCase))
            {
                if (reference.ShareIndex < 0)
                {
                    Add($"„{p}“ in keiner Freigabe liegt (auf dem Desktop der Sandbox gibt es diesen Ordner nicht)",
                        "den Ordner mit der Datei freigeben oder den Pfad korrigieren");
                }
                else if (reference.HostPath is { } host
                         && env.GetPathState(settings.Shares[reference.ShareIndex]) == PathState.Exists
                         && !env.ExistingFiles.Contains(host))
                {
                    Add($"es die Datei „{host}“ in der Freigabe nicht gibt", "den Pfad im Startbefehl korrigieren");
                }

                continue;
            }

            // Pfad dieses Rechners, der in einer Freigabe liegt? Dann den Pfad in der Sandbox vorschlagen.
            var index = FindShareContaining(settings.Shares, p);
            if (index >= 0)
            {
                var sandboxPath = SandboxConfigBuilder.GetSandboxFolder(names[index]) +
                                  p[NormalizeForCompare(settings.Shares[index].Path).TrimEnd('\\').Length..];
                Add($"„{p}“ ein Pfad auf diesem Rechner ist – in der Sandbox heißt er anders",
                    $"„{sandboxPath}“ verwenden");
                continue;
            }

            if (SandboxOwnPaths.Any(own => p.StartsWith(own, StringComparison.OrdinalIgnoreCase)))
                continue;

            Add($"„{p}“ in keiner Freigabe liegt – die Sandbox sieht nur ihre eigenen Dateien und die Freigaben",
                $"den Ordner mit der Datei freigeben und den Pfad in der Sandbox verwenden ({SandboxConfigBuilder.SandboxDesktop}\\<Name der Freigabe>\\…)");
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
