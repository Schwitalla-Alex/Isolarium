using System.Globalization;
using Isolarium.Core.Localization;
using Isolarium.Core.Models;
using Isolarium.Core.Resources;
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
            result.Add(nameof(NewVmRequest.Generation), CoreStrings.NewVm_Error_Generation);

        var maxCpu = Math.Max(1, logicalProcessorCount);
        if (request.ProcessorCount < 1 || request.ProcessorCount > maxCpu)
            result.Add(nameof(NewVmRequest.ProcessorCount),
                Loc.Format(CoreStrings.NewVm_Error_ProcessorCount, ("max", maxCpu)));

        ValidateDisk(request, result);
        ValidateIso(request, result);

        if (request.EnableTpm && request.Generation != 2)
            result.Add(nameof(NewVmRequest.EnableTpm), CoreStrings.NewVm_Error_TpmGeneration);

        return result;
    }

    private static void ValidateName(NewVmRequest request, IEnumerable<string> existingVmNames, ValidationResult result)
    {
        const string prop = nameof(NewVmRequest.Name);
        var name = request.Name ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            result.Add(prop, CoreStrings.NewVm_Error_NameEmpty);
            return;
        }

        if (name != name.Trim())
            result.Add(prop, CoreStrings.NewVm_Error_NameWhitespace);
        if (name.Length > MaxNameLength)
            result.Add(prop, Loc.Format(CoreStrings.NewVm_Error_NameTooLong, ("max", MaxNameLength)));
        if (name.IndexOfAny(InvalidNameChars) >= 0 || name.Any(char.IsControl))
            result.Add(prop, CoreStrings.NewVm_Error_NameInvalidChars);
        if (name.EndsWith('.'))
            result.Add(prop, CoreStrings.NewVm_Error_NameEndsWithDot);
        if (existingVmNames.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase)))
            result.Add(prop, Loc.Format(CoreStrings.NewVm_Error_NameExists, ("name", name)));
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
            result.Add(prop, CoreStrings.NewVm_Error_PathEmpty);
            return;
        }

        if (!IsFullPath(path))
        {
            result.Add(prop, CoreStrings.NewVm_Error_PathNotFull);
            return;
        }

        var root = Path.GetPathRoot(path);
        if (string.IsNullOrEmpty(root) || !fileSystem.DirectoryExists(root))
            result.Add(prop, Loc.Format(CoreStrings.NewVm_Error_DriveMissing, ("drive", root)));
        else if (!fileSystem.CanWriteTo(path))
            result.Add(prop, NoWriteAccess(path));
    }

    private static string NoWriteAccess(string folder) =>
        Loc.Format(CoreStrings.NewVm_Error_NoWriteAccess, ("folder", folder));

    private static void ValidateMemory(NewVmRequest request, ValidationResult result)
    {
        const string startup = nameof(NewVmRequest.MemoryStartupMB);
        const string min = nameof(NewVmRequest.MemoryMinimumMB);
        const string max = nameof(NewVmRequest.MemoryMaximumMB);

        CheckMemoryValue(request.MemoryStartupMB, startup, "startup", result);

        if (!request.DynamicMemory)
            return;

        CheckMemoryValue(request.MemoryMinimumMB, min, "minimum", result);
        CheckMemoryValue(request.MemoryMaximumMB, max, "maximum", result);

        if (request.MemoryMinimumMB > request.MemoryStartupMB)
            result.Add(min, CoreStrings.NewVm_Error_MinimumAboveStartup);
        if (request.MemoryMaximumMB < request.MemoryStartupMB)
            result.Add(max, CoreStrings.NewVm_Error_MaximumBelowStartup);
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
                Loc.Format(CoreStrings.NewVm_Error_MoreThanHost, ("total", Formatting.DisplayFormat.Bytes(hostMemoryBytes))));
    }

    private static void CheckMemoryValue(long valueMB, string prop, string field, ValidationResult result)
    {
        if (valueMB < MinMemoryMB || valueMB > MaxMemoryMB)
            result.Add(prop, Loc.Format(CoreStrings.NewVm_Error_MemoryRange, ("field", field), ("min", MinMemoryMB),
                ("max", MaxMemoryMB.ToString("N0", CultureInfo.CurrentCulture))));
        else if (valueMB % 2 != 0)
            result.Add(prop, Loc.Format(CoreStrings.NewVm_Error_MemoryMultiple, ("field", field)));
    }

    private void ValidateDisk(NewVmRequest request, ValidationResult result)
    {
        switch (request.DiskMode)
        {
            case DiskMode.New:
                if (request.NewDiskSizeGB < 1 || request.NewDiskSizeGB > MaxDiskSizeGB)
                    result.Add(nameof(NewVmRequest.NewDiskSizeGB),
                        Loc.Format(CoreStrings.NewVm_Error_DiskSize, ("max", MaxDiskSizeGB.ToString("N0", CultureInfo.CurrentCulture))));

                if (request.UseHostDefaultLocation && !string.IsNullOrWhiteSpace(request.HostDiskFolder)
                    && !fileSystem.CanWriteTo(request.HostDiskFolder))
                    result.Add(nameof(NewVmRequest.NewDiskSizeGB), NoWriteAccess(request.HostDiskFolder));

                if (!string.IsNullOrWhiteSpace(request.Name)
                    && (request.UseHostDefaultLocation || IsFullPath(request.Path ?? ""))
                    && fileSystem.FileExists(request.GetNewDiskPath()))
                    result.Add(nameof(NewVmRequest.NewDiskSizeGB),
                        Loc.Format(CoreStrings.NewVm_Error_DiskFileExists, ("path", request.GetNewDiskPath())));
                break;

            case DiskMode.Existing:
                const string prop = nameof(NewVmRequest.ExistingDiskPath);
                var path = request.ExistingDiskPath;
                if (string.IsNullOrWhiteSpace(path))
                    result.Add(prop, CoreStrings.NewVm_Error_ExistingDiskEmpty);
                else if (!HasExtension(path, ".vhdx", ".vhd"))
                    result.Add(prop, CoreStrings.NewVm_Error_DiskExtension);
                else if (!fileSystem.FileExists(path))
                    result.Add(prop, Loc.Format(CoreStrings.NewVm_Error_FileNotFound, ("path", path)));
                else if (request.Generation == 2 && HasExtension(path, ".vhd"))
                    result.Add(prop, CoreStrings.NewVm_Error_Gen2NeedsVhdx);

                foreach (var extra in request.AdditionalDiskPaths)
                {
                    if (!HasExtension(extra, ".vhdx", ".vhd"))
                        result.Add(nameof(NewVmRequest.AdditionalDiskPaths), Loc.Format(CoreStrings.NewVm_Error_ExtraDiskExtension, ("path", extra)));
                    else if (!fileSystem.FileExists(extra))
                        result.Add(nameof(NewVmRequest.AdditionalDiskPaths), Loc.Format(CoreStrings.NewVm_Error_ExtraDiskNotFound, ("path", extra)));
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
            result.Add(prop, CoreStrings.NewVm_Error_IsoEmpty);
            return;
        }

        if (!HasExtension(path, ".iso"))
            result.Add(prop, CoreStrings.NewVm_Error_IsoExtension);
        else if (!fileSystem.FileExists(path))
            result.Add(prop, Loc.Format(CoreStrings.NewVm_Error_IsoNotFound, ("path", path)));
    }

    private static bool HasExtension(string path, params string[] extensions) =>
        extensions.Any(e => string.Equals(Path.GetExtension(path), e, StringComparison.OrdinalIgnoreCase));

    private static bool IsFullPath(string path) =>
        Path.IsPathFullyQualified(path) && path.IndexOfAny(Path.GetInvalidPathChars()) < 0;
}
