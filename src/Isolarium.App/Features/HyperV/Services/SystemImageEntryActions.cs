using System.IO;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Resources;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
using Isolarium.Core.Services;
using Isolarium.SystemImage;

namespace Isolarium.App.Features.HyperV.Services;

/// <summary>
/// Aktionen für Abbild-Einträge der Übersicht: hinzufügen, neu zuordnen, Eintrag entfernen und
/// Datei löschen. Die Liste (systemabbilder.json) ändert nur Einträge; die VHDX selbst wird nur
/// beim ausdrücklichen „Löschen“ angefasst.
/// </summary>
public sealed class SystemImageEntryActions(
    SystemImageRegistry registry,
    ISystemImageFiles files,
    IFilePickerService filePicker,
    IDialogService dialogs,
    IHyperVService hyperV)
{
    private static string VhdxFilter => AppStrings.SystemImage_VhdxFilter;

    public IReadOnlyList<SystemImageEntry> List()
    {
        try
        {
            return registry.List();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    public Task<SystemImageStatus> EvaluateAsync(string path) => files.EvaluateAsync(path);

    /// <summary>
    /// „Vorhandenes Abbild hinzufügen …“: Datei wählen und nur in die Liste eintragen (nicht kopieren,
    /// nicht verändern). Gibt den Pfad zum Auswählen zurück; null bei Abbruch oder Fehler.
    /// </summary>
    public string? AddExisting()
    {
        var file = filePicker.PickFile(AppStrings.Overview_New_Image_ExistingName, VhdxFilter, null);
        if (file is null)
            return null;
        try
        {
            if (!registry.Add(file, DateTime.Now))
            {
                var existing = registry.List().First(e => SystemImageRegistry.SamePath(e.Path, file));
                dialogs.ShowInfo(AppStrings.ImageActions_AddTitle,
                    Loc.Format(AppStrings.ImageActions_AlreadyListed, ("name", Path.GetFileName(file))));
                return existing.Path;
            }

            return registry.List().First(e => SystemImageRegistry.SamePath(e.Path, file)).Path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            dialogs.ShowError(AppStrings.ImageActions_AddTitle, Loc.Format(AppStrings.SystemImage_RegisterFailed, ("error", ex.Message)));
            return null;
        }
    }

    /// <summary>
    /// „Suchen …“: verschobene Datei neu zuordnen. Gibt den Pfad des Eintrags danach zurück
    /// (bei derselben Datei den alten); null bei Abbruch oder wenn nichts geändert wurde.
    /// </summary>
    public string? Locate(SystemImageItemViewModel item)
    {
        var file = filePicker.PickFile(Loc.Format(AppStrings.ImageActions_LocatePick, ("name", item.Name)), VhdxFilter, item.FilePath);
        if (file is null || SystemImageRegistry.SamePath(file, item.FilePath))
            return file is null ? null : item.FilePath; // gleiche Datei: nur neu prüfen
        try
        {
            if (registry.Reassign(item.FilePath, file))
                return registry.List().First(e => SystemImageRegistry.SamePath(e.Path, file)).Path;
            dialogs.ShowInfo(AppStrings.ImageActions_LocateTitle,
                Loc.Format(AppStrings.ImageActions_OtherEntry, ("path", file)));
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            dialogs.ShowError(AppStrings.ImageActions_LocateTitle, Loc.Format(AppStrings.ImageActions_ChangeFailed, ("error", ex.Message)));
            return null;
        }
    }

    /// <summary>„Eintrag entfernen“: nur der Listeneintrag, ohne Rückfrage – die Datei bleibt unberührt.</summary>
    public bool RemoveEntry(SystemImageItemViewModel item)
    {
        try
        {
            registry.Remove(item.FilePath);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            dialogs.ShowError(AppStrings.ImageActions_RemoveTitle, Loc.Format(AppStrings.ImageActions_RemoveFailed, ("error", ex.Message)));
            return false;
        }
    }

    /// <summary>Name der VM, die die Datei als Festplatte benutzt; null, wenn keine.</summary>
    public async Task<string?> FindUsingVmAsync(string path, IEnumerable<VmItemViewModel> vms)
    {
        foreach (var vm in vms.ToList())
        {
            var disks = await hyperV.GetDiskFilesAsync(vm.Id);
            if (disks.Any(d => SystemImageRegistry.SamePath(d, path)))
                return vm.Name;
        }

        return null;
    }

    /// <summary>
    /// Datei löschen (nur Zustand „vorhanden“): vorher prüfen, ob eine VM sie benutzt, dann Rückfrage
    /// mit Pfad und Größe. True, wenn gelöscht.
    /// </summary>
    public async Task<bool> DeleteAsync(SystemImageItemViewModel item, IEnumerable<VmItemViewModel> vms)
    {
        if (!item.IsPresent)
            return false;

        string? usedBy;
        try
        {
            usedBy = await FindUsingVmAsync(item.FilePath, vms);
        }
        catch (HyperVException ex)
        {
            dialogs.ShowError(AppStrings.ImageActions_DeleteTitle,
                Loc.Format(AppStrings.ImageActions_UsageUnknown, ("error", ex.Message)));
            return false;
        }

        item.SetUsedBy(usedBy);
        if (usedBy is not null)
        {
            dialogs.ShowError(AppStrings.ImageActions_DeleteTitle,
                Loc.Format(AppStrings.ImageActions_InUse, ("name", item.Name), ("vm", usedBy)));
            return false;
        }

        var size = item.Status?.SizeBytes is { } bytes ? DisplayFormat.Bytes(bytes) : AppStrings.ImageActions_SizeUnknown;
        if (!dialogs.Confirm(AppStrings.ImageActions_DeleteTitle,
                Loc.Format(AppStrings.ImageActions_DeleteConfirm, ("path", item.FilePath), ("size", size)),
                AppStrings.Common_Delete, isDangerous: true))
            return false;

        try
        {
            files.Delete(item.FilePath);
            registry.Remove(item.FilePath);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            dialogs.ShowError(AppStrings.ImageActions_DeleteTitle, Loc.Format(AppStrings.ImageActions_DeleteFailed, ("path", item.FilePath), ("error", ex.Message)));
            return false;
        }
    }
}
