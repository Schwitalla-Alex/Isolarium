using Isolarium.Core.Models;
using Isolarium.Core.Services;

namespace Isolarium.Core.Validation;

/// <summary>Prüft die Eingaben für eine neue VM, bevor Hyper-V angesprochen wird.</summary>
public sealed class NewVmRequestValidator(IFileSystem fileSystem)
{
    public const int MaxNameLength = 100;
    public const long MinMemoryMB = 32;

    /// <summary>Obergrenze von Hyper-V für den Arbeitsspeicher einer VM (12 TB bei Generation 2).</summary>
    public const long MaxMemoryMB = 12L * 1024 * 1024;
    public const int MaxDiskSizeGB = 64 * 1024;

    private static readonly char[] InvalidNameChars = ['\\', '/', ':', '*', '?', '"', '<', '>', '|'];

    /// <param name="request">Die Eingaben.</param>
    /// <param name="existingVmNames">Namen der vorhandenen VMs (Vergleich ohne Groß-/Kleinschreibung).</param>
    /// <param name="logicalProcessorCount">Anzahl logischer Prozessoren des Hosts.</param>
    /// <param name="hostMemoryBytes">Arbeitsspeicher des Hosts in Byte; 0 = unbekannt, dann keine Prüfung dagegen.</param>
    public ValidationResult Validate(NewVmRequest request, IEnumerable<string> existingVmNames, int logicalProcessorCount,
        long hostMemoryBytes = 0)
    {
        var result = new ValidationResult();

        ValidateName(request, existingVmNames, result);
        ValidatePath(request, result);
        ValidateMemory(request, result);
        ValidateAgainstHostMemory(request, hostMemoryBytes, result);

        if (request.Generation is not (1 or 2))
            result.Add(nameof(NewVmRequest.Generation), "Die Generation muss 1 oder 2 sein.");

        var maxCpu = Math.Max(1, logicalProcessorCount);
        if (request.ProcessorCount < 1 || request.ProcessorCount > maxCpu)
            result.Add(nameof(NewVmRequest.ProcessorCount),
                $"Die Anzahl der Prozessoren muss zwischen 1 und {maxCpu} liegen (logische Prozessoren dieses Rechners).");

        ValidateDisk(request, result);
        ValidateIso(request, result);

        if (request.EnableTpm && request.Generation != 2)
            result.Add(nameof(NewVmRequest.EnableTpm), "Ein virtuelles TPM ist nur bei Generation 2 möglich.");

        return result;
    }

    private static void ValidateName(NewVmRequest request, IEnumerable<string> existingVmNames, ValidationResult result)
    {
        const string prop = nameof(NewVmRequest.Name);
        var name = request.Name ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            result.Add(prop, "Bitte einen Namen für die VM eingeben.");
            return;
        }

        if (name != name.Trim())
            result.Add(prop, "Der Name darf nicht mit Leerzeichen beginnen oder enden.");
        if (name.Length > MaxNameLength)
            result.Add(prop, $"Der Name darf höchstens {MaxNameLength} Zeichen lang sein.");
        if (name.IndexOfAny(InvalidNameChars) >= 0 || name.Any(char.IsControl))
            result.Add(prop, "Der Name darf keines dieser Zeichen enthalten: \\ / : * ? \" < > |");
        if (name.EndsWith('.'))
            result.Add(prop, "Der Name darf nicht mit einem Punkt enden.");
        if (existingVmNames.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase)))
            result.Add(prop, $"Es gibt bereits eine VM mit dem Namen „{name}“.");
    }

    private void ValidatePath(NewVmRequest request, ValidationResult result)
    {
        const string prop = nameof(NewVmRequest.Path);
        var path = request.Path ?? "";

        // Standardspeicherort: Hyper-V legt die Konfiguration selbst ab; geprüft wird nur der Festplattenordner.
        if (request.UseHostDefaultLocation)
            return;

        if (string.IsNullOrWhiteSpace(path))
        {
            result.Add(prop, "Bitte einen Speicherort angeben.");
            return;
        }

        if (!IsFullPath(path))
        {
            result.Add(prop, "Bitte einen vollständigen Pfad angeben, z. B. „D:\\Hyper-V“.");
            return;
        }

        var root = Path.GetPathRoot(path);
        if (string.IsNullOrEmpty(root) || !fileSystem.DirectoryExists(root))
            result.Add(prop, $"Das Laufwerk „{root}“ ist nicht vorhanden.");
        else if (!fileSystem.CanWriteTo(path))
            result.Add(prop, NoWriteAccess(path));
    }

    private static string NoWriteAccess(string folder) =>
        $"Ihr Benutzerkonto darf in „{folder}“ nichts anlegen. Wählen Sie einen anderen Ordner (z. B. „D:\\Hyper-V“), den Standardspeicherort oder starten Sie die App als Administrator.";

    private static void ValidateMemory(NewVmRequest request, ValidationResult result)
    {
        const string startup = nameof(NewVmRequest.MemoryStartupMB);
        const string min = nameof(NewVmRequest.MemoryMinimumMB);
        const string max = nameof(NewVmRequest.MemoryMaximumMB);

        CheckMemoryValue(request.MemoryStartupMB, startup, "Der Arbeitsspeicher", result);

        if (!request.DynamicMemory)
            return;

        CheckMemoryValue(request.MemoryMinimumMB, min, "Das Minimum", result);
        CheckMemoryValue(request.MemoryMaximumMB, max, "Das Maximum", result);

        if (request.MemoryMinimumMB > request.MemoryStartupMB)
            result.Add(min, "Das Minimum darf nicht größer sein als der Arbeitsspeicher beim Start.");
        if (request.MemoryMaximumMB < request.MemoryStartupMB)
            result.Add(max, "Das Maximum darf nicht kleiner sein als der Arbeitsspeicher beim Start.");
    }

    /// <summary>
    /// Mehr Arbeitsspeicher beim Start, als der Rechner überhaupt hat, lässt Hyper-V zwar anlegen,
    /// die VM startet dann aber nie. Das Maximum bei dynamischem Speicher darf darüber liegen.
    /// </summary>
    private static void ValidateAgainstHostMemory(NewVmRequest request, long hostMemoryBytes, ValidationResult result)
    {
        if (hostMemoryBytes <= 0 || request.MemoryStartupMB < MinMemoryMB || request.MemoryStartupMB > MaxMemoryMB)
            return;
        if (request.MemoryStartupMB * 1024L * 1024L > hostMemoryBytes)
            result.Add(nameof(NewVmRequest.MemoryStartupMB),
                $"So viel Arbeitsspeicher hat dieser Rechner nicht (insgesamt {Formatting.DisplayFormat.Bytes(hostMemoryBytes)}). Die VM könnte nie starten.");
    }

    private static void CheckMemoryValue(long valueMB, string prop, string label, ValidationResult result)
    {
        if (valueMB < MinMemoryMB || valueMB > MaxMemoryMB)
            result.Add(prop, $"{label} muss zwischen {MinMemoryMB} MB und {MaxMemoryMB:N0} MB liegen.");
        else if (valueMB % 2 != 0)
            result.Add(prop, $"{label} muss ein Vielfaches von 2 MB sein.");
    }

    private void ValidateDisk(NewVmRequest request, ValidationResult result)
    {
        switch (request.DiskMode)
        {
            case DiskMode.New:
                if (request.NewDiskSizeGB < 1 || request.NewDiskSizeGB > MaxDiskSizeGB)
                    result.Add(nameof(NewVmRequest.NewDiskSizeGB),
                        $"Die Größe der Festplatte muss zwischen 1 GB und {MaxDiskSizeGB:N0} GB liegen.");

                if (request.UseHostDefaultLocation && !string.IsNullOrWhiteSpace(request.HostDiskFolder)
                    && !fileSystem.CanWriteTo(request.HostDiskFolder))
                    result.Add(nameof(NewVmRequest.NewDiskSizeGB), NoWriteAccess(request.HostDiskFolder));

                if (!string.IsNullOrWhiteSpace(request.Name)
                    && (request.UseHostDefaultLocation || IsFullPath(request.Path ?? ""))
                    && fileSystem.FileExists(request.GetNewDiskPath()))
                    result.Add(nameof(NewVmRequest.NewDiskSizeGB),
                        $"Die Datei „{request.GetNewDiskPath()}“ existiert bereits. Bitte einen anderen Namen oder Speicherort wählen oder die vorhandene Festplatte verwenden.");
                break;

            case DiskMode.Existing:
                const string prop = nameof(NewVmRequest.ExistingDiskPath);
                var path = request.ExistingDiskPath;
                if (string.IsNullOrWhiteSpace(path))
                    result.Add(prop, "Bitte eine vorhandene Festplattendatei auswählen.");
                else if (!HasExtension(path, ".vhdx", ".vhd"))
                    result.Add(prop, "Die Festplatte muss eine .vhdx- oder .vhd-Datei sein.");
                else if (!fileSystem.FileExists(path))
                    result.Add(prop, $"Die Datei „{path}“ wurde nicht gefunden.");
                else if (request.Generation == 2 && HasExtension(path, ".vhd"))
                    result.Add(prop, "VMs der Generation 2 unterstützen nur .vhdx-Dateien.");

                foreach (var extra in request.AdditionalDiskPaths)
                {
                    if (!HasExtension(extra, ".vhdx", ".vhd"))
                        result.Add(nameof(NewVmRequest.AdditionalDiskPaths), $"„{extra}“ ist keine .vhdx- oder .vhd-Datei.");
                    else if (!fileSystem.FileExists(extra))
                        result.Add(nameof(NewVmRequest.AdditionalDiskPaths), $"Die weitere Festplatte „{extra}“ wurde nicht gefunden.");
                }
                break;
        }
    }

    private void ValidateIso(NewVmRequest request, ValidationResult result)
    {
        const string prop = nameof(NewVmRequest.IsoPath);
        var path = request.IsoPath;
        if (!request.InstallFromIso)
            return;
        if (string.IsNullOrWhiteSpace(path))
        {
            result.Add(prop, "Bitte eine ISO-Datei auswählen – oder „Kein Installationsmedium“ wählen.");
            return;
        }

        if (!HasExtension(path, ".iso"))
            result.Add(prop, "Das Installationsmedium muss eine .iso-Datei sein.");
        else if (!fileSystem.FileExists(path))
            result.Add(prop, $"Die ISO-Datei „{path}“ wurde nicht gefunden.");
    }

    private static bool HasExtension(string path, params string[] extensions) =>
        extensions.Any(e => string.Equals(Path.GetExtension(path), e, StringComparison.OrdinalIgnoreCase));

    private static bool IsFullPath(string path) =>
        Path.IsPathFullyQualified(path) && path.IndexOfAny(Path.GetInvalidPathChars()) < 0;
}
