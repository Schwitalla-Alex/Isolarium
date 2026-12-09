using Isolarium.Core.Formatting;

namespace Isolarium.SystemImage;

/// <summary>Was der Benutzer im Dialog angegeben hat.</summary>
public sealed record SystemImageRequest(string TargetFolder, string FileName)
{
    /// <summary>Vollständiger Pfad der VHDX.</summary>
    public string TargetPath => Path.Combine(TargetFolder.Trim(), FileName.Trim());
}

/// <summary>Ergebnis aller Prüfungen vor dem Start.</summary>
public sealed record SystemImageCheckReport(
    IReadOnlyList<CheckResult> Checks,
    IReadOnlyList<VolumeChoice> Volumes,
    string? Disk2VhdPath,
    long RequiredBytes)
{
    /// <summary>Bei einem Fehler ist „Starten“ gesperrt.</summary>
    public bool HasErrors => Checks.Any(c => c.Status == CheckStatus.Error);
}

/// <summary>Prüft vor dem Start, ob ein Systemabbild mit Disk2vhd gelingen kann.</summary>
public sealed class SystemImageChecker(ISystemInfo system, IDisk2VhdLocator locator, ISignatureVerifier signatures)
{
    /// <summary>Feste Reserve zusätzlich zu 10 % des belegten Platzes.</summary>
    public const long FixedReserveBytes = 10L * 1024 * 1024 * 1024;

    private const string EfiSystemGpt = "c12a7328-f81f-11d2-ba4b-00a0c93ec93b";
    private const string RecoveryGpt = "de94bba4-06d1-4d40-a16a-bfd50179d6ac";
    private const int RecoveryMbr = 0x27;

    /// <summary>Vorgabe für den Dateinamen: &lt;Computername&gt;-&lt;Datum&gt;.vhdx.</summary>
    public string DefaultFileName(DateTime today) => $"{system.ComputerName}-{today:yyyy-MM-dd}.vhdx";

    /// <summary>Platz, der am Ziel frei sein sollte: belegter Platz + 10 % + 10 GB.</summary>
    public static long RequiredWithReserve(long usedBytes) => usedBytes + usedBytes / 10 + FixedReserveBytes;

    public SystemImageCheckReport Run(SystemImageRequest request)
    {
        var checks = new List<CheckResult>();

        // 1. Werkzeug und Signatur
        var disk2Vhd = locator.Find();
        if (disk2Vhd is null)
        {
            checks.Add(new("Disk2vhd vorhanden", CheckStatus.Error, "Disk2vhd (Sysinternals) wurde nicht gefunden.",
                "Mit „Disk2vhd installieren (winget)“ die Sysinternals Suite installieren oder Disk2vhd über „Download-Seite öffnen“ laden und mit „Disk2vhd-Pfad wählen …“ angeben."));
        }
        else
        {
            checks.Add(new("Disk2vhd vorhanden", CheckStatus.Ok, disk2Vhd));
            var signature = signatures.Verify(disk2Vhd);
            checks.Add(signature.IsValidMicrosoftSignature
                ? new("Signatur von Disk2vhd", CheckStatus.Ok, signature.Message)
                : new("Signatur von Disk2vhd", CheckStatus.Error, signature.Message,
                    "Disk2vhd nur aus einer vertrauenswürdigen Quelle verwenden (winget oder learn.microsoft.com) und die Datei neu laden."));
        }

        // 2. Volumes
        var volumes = ClassifyVolumes(system.GetVolumes(), system.WindowsDrive);
        var included = volumes.Where(v => v.Include).ToList();
        checks.Add(CheckVolumes(volumes));

        // 3. BitLocker auf den zu kopierenden Laufwerken
        foreach (var choice in included.Where(v => v.Volume.DriveLetter is not null))
            checks.Add(CheckBitLocker(choice.Volume.DriveLetter!, system.GetBitLockerState(choice.Volume.DriveLetter!)));

        // 4. Ziel
        var used = included.Sum(v => v.Volume.UsedBytes);
        var required = RequiredWithReserve(used);
        checks.AddRange(CheckTarget(request, used, required));

        // 5. Administratorrechte
        checks.Add(system.GetElevationKind() switch
        {
            ElevationKind.AlreadyElevated => new("Administratorrechte", CheckStatus.Ok, "Die Anwendung läuft bereits mit Administratorrechten."),
            ElevationKind.ConsentPrompt => new("Administratorrechte", CheckStatus.Info,
                "Nur der Abbild-Vorgang wird mit Administratorrechten gestartet – dafür erscheint eine UAC-Abfrage."),
            _ => new("Administratorrechte", CheckStatus.Warning,
                "Ihr Konto ist kein Administrator. Die UAC-Abfrage verlangt Name und Kennwort eines Administrators."),
        });

        return new SystemImageCheckReport(checks, volumes, disk2Vhd, required);
    }

    /// <summary>
    /// Ordnet jedes Volume ein und empfiehlt, ob es in Disk2vhd angehakt werden soll: Windows-Laufwerk,
    /// EFI-Systempartition und Wiederherstellung ja; alles andere nein.
    /// </summary>
    public static IReadOnlyList<VolumeChoice> ClassifyVolumes(IReadOnlyList<VolumeInfo> volumes, string windowsDrive)
    {
        var windows = volumes.FirstOrDefault(v => string.Equals(v.DriveLetter, windowsDrive, StringComparison.OrdinalIgnoreCase))
                      ?? volumes.FirstOrDefault(v => v.IsBootPartition);
        var systemDisk = windows?.DiskNumber;

        var result = volumes.Select(v =>
        {
            if (v.DiskNumber is null)
                return new VolumeChoice(v, VolumeRole.Virtual, false, "Virtuelles Laufwerk ohne Partition (z. B. Cloud-Speicher) – nicht anhaken.");
            if (ReferenceEquals(v, windows))
                return new VolumeChoice(v, VolumeRole.Windows, true, "Windows-Laufwerk – anhaken.");
            if (v.DiskNumber != systemDisk)
                return new VolumeChoice(v, VolumeRole.OtherDisk, false, "Liegt auf einem anderen Datenträger – nicht anhaken.");
            if (v.IsSystemPartition || string.Equals(v.GptType, EfiSystemGpt, StringComparison.OrdinalIgnoreCase))
                return new VolumeChoice(v, VolumeRole.System, true, "EFI-Systempartition – anhaken, sonst startet die VM nicht.");
            if (string.Equals(v.GptType, RecoveryGpt, StringComparison.OrdinalIgnoreCase) || v.MbrType == RecoveryMbr)
                return new VolumeChoice(v, VolumeRole.Recovery, true, "Windows-Wiederherstellung (WinRE) – anhaken.");
            return new VolumeChoice(v, VolumeRole.OtherOnSystemDisk, false,
                "Weitere Partition (z. B. Hersteller-Wiederherstellung) – für die VM nicht nötig, nicht anhaken.");
        });

        return result.OrderByDescending(c => c.Include).ThenBy(c => c.Role).ToList();
    }

    private static CheckResult CheckVolumes(IReadOnlyList<VolumeChoice> volumes)
    {
        const string title = "Volumes für das Abbild";
        if (!volumes.Any(v => v.Role == VolumeRole.Windows))
            return new(title, CheckStatus.Error, "Das Windows-Laufwerk wurde nicht gefunden.");
        if (!volumes.Any(v => v.Role == VolumeRole.System))
            return new(title, CheckStatus.Warning,
                "Keine EFI-Systempartition gefunden. Eine VM der Generation 2 kann aus dem Abbild vermutlich nicht starten.");

        var include = volumes.Count(v => v.Include);
        var exclude = volumes.Count - include;
        return new(title, CheckStatus.Ok,
            $"{include} Volumes anhaken, {exclude} nicht – siehe Liste. Disk2vhd fragt die Auswahl selbst ab.");
    }

    private static CheckResult CheckBitLocker(string drive, BitLockerState state)
    {
        var title = $"BitLocker auf {drive}";
        const string action = "BitLocker ausschalten und warten, bis das Laufwerk vollständig entschlüsselt ist. Disk2vhd unterstützt kein BitLocker.";
        return state switch
        {
            BitLockerState.Off => new(title, CheckStatus.Ok, "Aus."),
            BitLockerState.On => new(title, CheckStatus.Error, "BitLocker ist eingeschaltet.", action),
            BitLockerState.Suspended => new(title, CheckStatus.Error,
                "BitLocker ist angehalten – die Daten sind aber weiterhin verschlüsselt.", action),
            BitLockerState.Encrypting => new(title, CheckStatus.Error, "Das Laufwerk wird gerade verschlüsselt.", action),
            BitLockerState.Decrypting => new(title, CheckStatus.Error,
                "Das Laufwerk wird gerade entschlüsselt.", "Warten, bis die Entschlüsselung abgeschlossen ist."),
            _ => new(title, CheckStatus.Warning, "Der BitLocker-Zustand ließ sich nicht ermitteln.",
                "Bitte selbst prüfen (Systemsteuerung › BitLocker-Laufwerkverschlüsselung)."),
        };
    }

    private IEnumerable<CheckResult> CheckTarget(SystemImageRequest request, long usedBytes, long requiredBytes)
    {
        var folder = (request.TargetFolder ?? "").Trim();
        var fileName = (request.FileName ?? "").Trim();

        // Zielordner
        if (folder.Length == 0)
        {
            yield return new("Zielordner", CheckStatus.Error, "Bitte wählen Sie einen Zielordner.");
            yield break;
        }

        if (!Path.IsPathFullyQualified(folder))
        {
            yield return new("Zielordner", CheckStatus.Error, "Bitte geben Sie einen vollständigen Pfad an (z. B. E:\\Abbilder).");
            yield break;
        }

        var target = system.GetTargetInfo(folder);
        if (target.IsMappedNetworkDrive)
        {
            yield return new("Zielordner", CheckStatus.Error,
                "Das Ziel ist ein verbundenes Netzlaufwerk. Der Abbild-Vorgang läuft mit Administratorrechten und sieht diesen Laufwerksbuchstaben nicht.",
                $"Stattdessen den UNC-Pfad angeben (\\\\Server\\Freigabe\\…).");
            yield break;
        }

        if (!target.Exists)
        {
            yield return new("Zielordner", CheckStatus.Error, "Diesen Ordner gibt es nicht.");
            yield break;
        }

        yield return new("Zielordner", CheckStatus.Ok, folder);

        // Dateiname
        if (fileName.Length == 0)
            yield return new("Dateiname", CheckStatus.Error, "Bitte geben Sie einen Dateinamen an.");
        else if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            yield return new("Dateiname", CheckStatus.Error, "Der Dateiname enthält unzulässige Zeichen.");
        else if (!fileName.EndsWith(".vhdx", StringComparison.OrdinalIgnoreCase))
            yield return new("Dateiname", CheckStatus.Error, "Der Dateiname muss auf „.vhdx“ enden.");
        else if (system.FileExists(request.TargetPath))
            yield return new("Dateiname", CheckStatus.Error, "Diese Datei gibt es schon.", "Einen anderen Namen wählen.");
        else
            yield return new("Dateiname", CheckStatus.Ok, fileName);

        // Gleiches Laufwerk wie Windows
        var windowsRoot = system.WindowsDrive.TrimEnd('\\') + "\\";
        if (string.Equals(target.Root, windowsRoot, StringComparison.OrdinalIgnoreCase))
            yield return new("Ziel auf eigenem Laufwerk", CheckStatus.Warning,
                $"Das Abbild landet auf {system.WindowsDrive}, also auf dem Laufwerk, das kopiert wird.",
                "Besser ein anderes Laufwerk verwenden, z. B. eine externe Festplatte.");
        else
            yield return new("Ziel auf eigenem Laufwerk", CheckStatus.Ok, $"Ziel liegt nicht auf {system.WindowsDrive}.");

        // Dateisystem
        yield return CheckFileSystem(target);

        // Platz
        var needed = $"belegt {DisplayFormat.Bytes(usedBytes)}, mit Reserve etwa {DisplayFormat.Bytes(requiredBytes)}";
        if (target.FreeBytes < requiredBytes)
            yield return new("Freier Platz am Ziel", CheckStatus.Error,
                $"Am Ziel sind {DisplayFormat.Bytes(target.FreeBytes)} frei, nötig sind {needed}.",
                "Ein Ziel mit mehr freiem Platz wählen.");
        else
            yield return new("Freier Platz am Ziel", CheckStatus.Ok,
                $"{DisplayFormat.Bytes(target.FreeBytes)} frei, nötig sind {needed}.");
    }

    private static CheckResult CheckFileSystem(TargetInfo target)
    {
        const string title = "Dateisystem des Ziels";
        var fs = target.FileSystem.ToUpperInvariant();
        return fs switch
        {
            "NTFS" or "REFS" => new(title, CheckStatus.Ok, target.FileSystem),
            "EXFAT" => new(title, CheckStatus.Warning,
                "exFAT kann große Dateien speichern, hat aber kein Journal – bei einem Abbruch wird die Datei leichter beschädigt.",
                "Wenn möglich ein NTFS-Laufwerk verwenden."),
            "FAT32" or "FAT" or "FAT16" or "FAT12" => new(title, CheckStatus.Error,
                $"{target.FileSystem} erlaubt nur Dateien bis 4 GB.", "Ein NTFS-Laufwerk verwenden."),
            "" when target.IsUncPath => new(title, CheckStatus.Info, "Netzwerkfreigabe – das Dateisystem lässt sich nicht prüfen."),
            _ => new(title, CheckStatus.Warning, $"Unbekanntes Dateisystem „{target.FileSystem}“.", "Wenn möglich ein NTFS-Laufwerk verwenden."),
        };
    }
}
