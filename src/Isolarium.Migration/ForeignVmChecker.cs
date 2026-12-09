using Isolarium.Core.Formatting;

namespace Isolarium.Migration;

/// <summary>Was übernommen werden soll.</summary>
/// <param name="VmName">Name der neuen VM (bestimmt die Namen der VHDX-Dateien).</param>
/// <param name="TargetFolder">Ordner für die VHDX-Dateien.</param>
/// <param name="Generation">Gewählte Generation; null = noch nicht gewählt (Firmware unbekannt).</param>
public sealed record ForeignVmRequest(string VmName, string TargetFolder, int? Generation)
{
    /// <summary>Zielpfade in Plattenreihenfolge: Name.vhdx, Name-2.vhdx, …</summary>
    public IReadOnlyList<string> TargetPaths(int diskCount) =>
        Enumerable.Range(1, diskCount)
            .Select(i => Path.Combine(TargetFolder.Trim(), VmName.Trim() + (i == 1 ? "" : "-" + i) + ".vhdx"))
            .ToList();
}

/// <summary>Ermittelte Umgebung (Dateizugriffe), getrennt von der Bewertung.</summary>
public sealed record ForeignVmEnvironment
{
    /// <summary>Pfad zu qemu-img.exe; null = nicht gefunden.</summary>
    public string? QemuImgPath { get; init; }

    /// <summary>Quelldateien, die ein anderes Programm zum Schreiben geöffnet hat.</summary>
    public IReadOnlyList<string> LockedFiles { get; init; } = [];

    /// <summary>VMware-Sperrordner (*.lck): die VM läuft oder wurde nicht sauber beendet.</summary>
    public IReadOnlyList<string> LockFolders { get; init; } = [];

    /// <summary>VMware-Datei des gespeicherten Zustands (*.vmss) gefunden.</summary>
    public bool HasVmwareSuspendFile { get; init; }

    /// <summary>Freier Platz am Ziel; null = nicht ermittelbar (z. B. Laufwerk fehlt).</summary>
    public long? FreeBytes { get; init; }

    public bool TargetFolderExists { get; init; }

    /// <summary>Darf das Konto im Zielordner schreiben? null = nicht geprüft (Ordner fehlt).</summary>
    public bool? TargetWritable { get; init; }

    /// <summary>Zieldateien, die es schon gibt.</summary>
    public IReadOnlyList<string> ExistingTargets { get; init; } = [];
}

/// <summary>Ergebnis der Prüfung.</summary>
public sealed record ForeignVmCheckReport(IReadOnlyList<CheckResult> Checks)
{
    public bool HasErrors => Checks.Any(c => c.Status == CheckStatus.Error);
}

/// <summary>
/// Bewertet, ob eine fremde VM übernommen werden kann (reine Logik, ohne Dateizugriff).
/// Fehler sperren die Umwandlung, Warnungen nicht.
/// </summary>
public static class ForeignVmChecker
{
    /// <summary>Feste Reserve am Ziel zusätzlich zu 10 % der Quelle.</summary>
    public const long FixedReserveBytes = 2L * 1024 * 1024 * 1024;

    public static long RequiredWithReserve(long bytes) => bytes + bytes / 10 + FixedReserveBytes;

    /// <summary>Braucht die Umwandlung qemu-img? (VHD geht mit Convert-VHD, alles andere nicht.)</summary>
    public static bool NeedsQemuImg(ForeignVmInfo info) => info.Disks.Any(d => d.Format != DiskFormat.Vhd);

    public static ForeignVmCheckReport Check(ForeignVmInfo info, ForeignVmRequest request, ForeignVmEnvironment env)
    {
        var checks = new List<CheckResult>();
        AddSource(info, checks);
        AddDisks(info, checks);
        AddTool(info, env, checks);
        AddSnapshots(info, checks);
        AddRunning(info, env, checks);
        AddTarget(info, request, env, checks);
        AddGeneration(info, request, checks);
        AddGuest(info, request, checks);
        return new ForeignVmCheckReport(checks);
    }

    private static void AddSource(ForeignVmInfo info, List<CheckResult> checks)
    {
        var what = info.Kind switch
        {
            ForeignSourceKind.VirtualBox => "VirtualBox-Konfiguration",
            ForeignSourceKind.VMware => "VMware-Konfiguration",
            ForeignSourceKind.Ovf => "OVF-Beschreibung",
            _ => null,
        };
        if (what is null)
            checks.Add(new("Quelle", CheckStatus.Info,
                $"Nur die Festplatte „{Path.GetFileName(info.SourceFile)}“ – im selben Ordner gibt es keine passende Konfiguration (.vbox, .vmx, .ovf).",
                "Arbeitsspeicher, Prozessoren und Generation bitte selbst wählen."));
        else
            checks.Add(new("Quelle", CheckStatus.Ok,
                $"{what} „{Path.GetFileName(info.ConfigFile)}“ gelesen: " + string.Join(", ", new[]
                {
                    info.MemoryMB is { } mb ? $"{DisplayFormat.Bytes(mb * 1024 * 1024)} Arbeitsspeicher" : null,
                    info.ProcessorCount is { } n ? (n == 1 ? "1 Prozessor" : $"{n} Prozessoren") : null,
                    info.Disks.Count == 1 ? "1 Festplatte" : $"{info.Disks.Count} Festplatten",
                }.OfType<string>()) + "."));

        foreach (var warning in info.ReadWarnings)
            checks.Add(new("Hinweis zur Quelle", CheckStatus.Warning, warning));
    }

    private static void AddDisks(ForeignVmInfo info, List<CheckResult> checks)
    {
        if (info.Disks.Count == 0)
        {
            checks.Add(new("Festplatten", CheckStatus.Error, "Die Quelle enthält keine Festplatte, die übernommen werden kann."));
            return;
        }

        foreach (var disk in info.Disks.Where(d => !d.Exists))
            checks.Add(new("Festplatte fehlt", CheckStatus.Error,
                $"„{disk.Path}“ (oder eine ihrer Teildateien) gibt es nicht.",
                "Die Dateien der VM vollständig an diesen Ort kopieren oder die Festplatte selbst auswählen."));

        var unsupported = info.Disks.Where(d => d.Format == DiskFormat.Unknown).ToList();
        foreach (var disk in unsupported)
            checks.Add(new("Format", CheckStatus.Error, $"Das Format von „{disk.FileName}“ ist unbekannt und lässt sich nicht umwandeln."));

        if (info.Disks.All(d => d.Exists) && unsupported.Count == 0)
        {
            var size = info.Disks.Sum(d => d.FileSizeBytes ?? 0);
            checks.Add(new("Festplatten", CheckStatus.Ok,
                (info.Disks.Count == 1 ? $"„{info.Disks[0].FileName}“" : $"{info.Disks.Count} Festplatten, die erste („{info.Disks[0].FileName}“) wird die Startfestplatte")
                + $" – zusammen {DisplayFormat.Bytes(size)} belegt."));
        }
    }

    private static void AddTool(ForeignVmInfo info, ForeignVmEnvironment env, List<CheckResult> checks)
    {
        if (!NeedsQemuImg(info))
        {
            checks.Add(new("Umwandlungswerkzeug", CheckStatus.Ok, "VHD wird mit dem Windows-Bordmittel Convert-VHD umgewandelt."));
            return;
        }

        checks.Add(env.QemuImgPath is { } path
            ? new("Umwandlungswerkzeug", CheckStatus.Ok, $"qemu-img gefunden: {path}")
            : new("Umwandlungswerkzeug", CheckStatus.Error,
                "Für VDI- und VMDK-Platten wird qemu-img gebraucht (Teil von QEMU, freie Software unter GPL-2). Es ist nicht installiert.",
                "Mit „QEMU installieren (winget)“ installieren, die Download-Seite öffnen oder den Pfad zu qemu-img.exe wählen."));
    }

    private static void AddSnapshots(ForeignVmInfo info, List<CheckResult> checks)
    {
        if (!info.HasSnapshots)
        {
            checks.Add(new("Snapshots", CheckStatus.Ok, "Keine Snapshots oder Differenzplatten gefunden."));
            return;
        }

        var hints = info.SnapshotHints.ToList();
        hints.AddRange(info.Disks.Where(d => d.IsDifferencing)
            .Select(d => $"„{d.FileName}“ ist eine Differenzplatte" + (d.ParentHint is { } p ? $" (Elternplatte „{p}“)." : ".")));
        var software = info.Kind switch
        {
            ForeignSourceKind.VMware => "VMware (Snapshot-Manager → Snapshots löschen; der aktuelle Stand bleibt erhalten)",
            ForeignSourceKind.VirtualBox => "VirtualBox (Snapshots löschen; der aktuelle Stand bleibt erhalten)",
            _ => "der alten Software",
        };
        checks.Add(new("Snapshots", CheckStatus.Error,
            "Die Quelle hat Snapshots: " + string.Join(" ", hints) +
            " Würde nur die Basisplatte umgewandelt, fehlte der aktuelle Stand.",
            $"Die Snapshots zuerst in {software} zusammenführen, dann erneut prüfen."));
    }

    private static void AddRunning(ForeignVmInfo info, ForeignVmEnvironment env, List<CheckResult> checks)
    {
        if (env.LockedFiles.Count > 0 || env.LockFolders.Count > 0)
            checks.Add(new("Quell-VM", CheckStatus.Error,
                "Die Quell-VM läuft vermutlich noch: " + string.Join(", ",
                    env.LockedFiles.Select(f => $"„{Path.GetFileName(f)}“ ist von einem anderen Programm geöffnet")
                        .Concat(env.LockFolders.Select(f => $"Sperrordner „{Path.GetFileName(f)}“ vorhanden"))) + ".",
                "Die VM in VirtualBox bzw. VMware herunterfahren (nicht nur pausieren) und das Programm schließen. " +
                "Bleibt ein Sperrordner (*.lck) nach dem Beenden liegen, darf er gelöscht werden."));
        else if (info.HasSavedState || env.HasVmwareSuspendFile)
            checks.Add(new("Quell-VM", CheckStatus.Warning,
                "Die Quell-VM ist im „gespeicherten Zustand“ statt heruntergefahren. Hyper-V übernimmt diesen Zustand nicht – das Gastsystem startet wie nach einem Stromausfall.",
                "Besser: die VM in der alten Software starten, normal herunterfahren und dann erneut prüfen."));
        else
            checks.Add(new("Quell-VM", CheckStatus.Ok, "Die Quelldateien sind nicht in Benutzung."));
    }

    private static void AddTarget(ForeignVmInfo info, ForeignVmRequest request, ForeignVmEnvironment env, List<CheckResult> checks)
    {
        if (string.IsNullOrWhiteSpace(request.TargetFolder))
        {
            checks.Add(new("Zielordner", CheckStatus.Error, "Bitte einen Zielordner für die VHDX-Dateien wählen."));
            return;
        }

        if (!env.TargetFolderExists && env.FreeBytes is null)
        {
            checks.Add(new("Zielordner", CheckStatus.Error, $"Das Laufwerk von „{request.TargetFolder}“ ist nicht erreichbar."));
            return;
        }

        if (env.TargetWritable == false)
            checks.Add(new("Zielordner", CheckStatus.Error, $"In „{request.TargetFolder}“ darf dieses Konto nicht schreiben.",
                "Einen anderen Ordner wählen, z. B. den Standardordner für Festplatten von Hyper-V."));
        else
            checks.Add(new("Zielordner", CheckStatus.Ok,
                env.TargetFolderExists ? request.TargetFolder : $"{request.TargetFolder} (wird angelegt)"));

        foreach (var existing in env.ExistingTargets)
            checks.Add(new("Zieldatei", CheckStatus.Error, $"„{existing}“ gibt es schon und wird nicht überschrieben.",
                "Einen anderen VM-Namen oder Zielordner wählen."));

        if (env.FreeBytes is not { } free)
            return;
        var used = info.Disks.Sum(d => d.FileSizeBytes ?? d.CapacityBytes ?? 0);
        var capacity = info.Disks.All(d => d.CapacityBytes is not null) ? info.Disks.Sum(d => d.CapacityBytes!.Value) : (long?)null;
        var required = RequiredWithReserve(used);
        if (free < required)
            checks.Add(new("Speicherplatz", CheckStatus.Error,
                $"Am Ziel sind {DisplayFormat.Bytes(free)} frei, gebraucht werden etwa {DisplayFormat.Bytes(required)} (Quelle plus Reserve).",
                "Platz schaffen oder einen anderen Zielordner wählen."));
        else if (info.Kind == ForeignSourceKind.Ovf && capacity is { } max && free < max + FixedReserveBytes)
            checks.Add(new("Speicherplatz", CheckStatus.Warning,
                $"Am Ziel sind {DisplayFormat.Bytes(free)} frei. Die Platten in der OVF/OVA sind gepackt; ausgepackt können sie bis zu {DisplayFormat.Bytes(max)} belegen."));
        else
            checks.Add(new("Speicherplatz", CheckStatus.Ok, $"{DisplayFormat.Bytes(free)} frei, gebraucht etwa {DisplayFormat.Bytes(required)}."));
    }

    private static void AddGeneration(ForeignVmInfo info, ForeignVmRequest request, List<CheckResult> checks)
    {
        const string why = "Eine falsche Generation ist der häufigste Grund, warum eine übernommene VM nicht startet: " +
                           "Generation 1 startet nur Systeme mit BIOS (MBR-Platte), Generation 2 nur Systeme mit UEFI (GPT-Platte).";
        switch (info.SuggestedGeneration, request.Generation)
        {
            case (null, null):
                checks.Add(new("Generation", CheckStatus.Warning, "Die Firmware der Quelle (BIOS oder UEFI) ist unbekannt. " + why,
                    "Bitte unten die Generation wählen. Im Zweifel: ältere oder Linux-VMs meist Generation 1, Windows 11 immer Generation 2."));
                break;
            case (null, { } chosen):
                checks.Add(new("Generation", CheckStatus.Warning, $"Firmware unbekannt – gewählt: Generation {chosen}. " + why,
                    "Startet die VM nicht, die VM löschen (Festplatte behalten) und mit der anderen Generation neu anlegen."));
                break;
            case ({ } suggested, { } chosen) when chosen != suggested:
                checks.Add(new("Generation", CheckStatus.Warning,
                    $"Die Quelle nutzt {FirmwareText(info.Firmware)}, passend wäre Generation {suggested}; gewählt ist Generation {chosen}. " + why));
                break;
            case ({ } suggested, _):
                checks.Add(new("Generation", CheckStatus.Ok, $"{FirmwareText(info.Firmware)} → Generation {suggested}."));
                break;
        }
    }

    private static string FirmwareText(FirmwareType firmware) => firmware == FirmwareType.Efi ? "UEFI" : "BIOS";

    private static void AddGuest(ForeignVmInfo info, ForeignVmRequest request, List<CheckResult> checks)
    {
        var os = info.GuestOsText is { } t ? $" („{t}“)" : "";
        switch (info.GuestOs)
        {
            case GuestOsFamily.Windows:
                var tools = info.Kind switch
                {
                    ForeignSourceKind.VMware => "VMware Tools",
                    ForeignSourceKind.VirtualBox => "VirtualBox Guest Additions",
                    _ => "VirtualBox Guest Additions bzw. VMware Tools",
                };
                checks.Add(new("Gastsystem", CheckStatus.Warning,
                    $"Windows-Gast erkannt{os}. Die {tools} sollten vorher in der alten Software deinstalliert werden – in Hyper-V sind sie nutzlos und stören teils Maus und Grafik. " +
                    "Durch die neue virtuelle Hardware muss Windows eventuell neu aktiviert werden.",
                    "Wenn noch möglich: VM in der alten Software starten, Tools deinstallieren, herunterfahren."));
                break;
            case GuestOsFamily.Linux:
                checks.Add(new("Gastsystem", CheckStatus.Info,
                    $"Linux-Gast erkannt{os}." + (request.Generation == 2 || (request.Generation is null && info.SuggestedGeneration == 2)
                        ? " Secure Boot wird mit der Vorlage „Microsoft UEFI Certificate Authority“ vorbelegt."
                        : "")));
                break;
            default:
                checks.Add(new("Gastsystem", CheckStatus.Info,
                    $"Das Gastsystem ist nicht bekannt{os}. Bei Generation 2 bitte die Secure-Boot-Vorlage im nächsten Schritt prüfen."));
                break;
        }
    }
}
