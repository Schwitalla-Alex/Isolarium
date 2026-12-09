using System.IO;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Formatting;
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
    private const string VhdxFilter = "Virtuelle Festplatten (*.vhdx)|*.vhdx";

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
        var file = filePicker.PickFile("Vorhandenes Abbild hinzufügen", VhdxFilter, null);
        if (file is null)
            return null;
        try
        {
            if (!registry.Add(file, DateTime.Now))
            {
                var existing = registry.List().First(e => SystemImageRegistry.SamePath(e.Path, file));
                dialogs.ShowInfo("Abbild hinzufügen",
                    $"Das Abbild „{Path.GetFileName(file)}“ steht schon in der Liste. Der Eintrag ist jetzt ausgewählt.");
                return existing.Path;
            }

            return registry.List().First(e => SystemImageRegistry.SamePath(e.Path, file)).Path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            dialogs.ShowError("Abbild hinzufügen", $"Das Abbild konnte nicht in die Liste eingetragen werden: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// „Suchen …“: verschobene Datei neu zuordnen. Gibt den Pfad des Eintrags danach zurück
    /// (bei derselben Datei den alten); null bei Abbruch oder wenn nichts geändert wurde.
    /// </summary>
    public string? Locate(SystemImageItemViewModel item)
    {
        var file = filePicker.PickFile($"Abbild „{item.Name}“ suchen", VhdxFilter, item.FilePath);
        if (file is null || SystemImageRegistry.SamePath(file, item.FilePath))
            return file is null ? null : item.FilePath; // gleiche Datei: nur neu prüfen
        try
        {
            if (registry.Reassign(item.FilePath, file))
                return registry.List().First(e => SystemImageRegistry.SamePath(e.Path, file)).Path;
            dialogs.ShowInfo("Abbild suchen",
                $"Die Datei „{file}“ steht schon als anderer Eintrag in der Liste. Es wurde nichts geändert.");
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            dialogs.ShowError("Abbild suchen", $"Der Eintrag konnte nicht geändert werden: {ex.Message}");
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
            dialogs.ShowError("Eintrag entfernen", $"Der Eintrag konnte nicht entfernt werden: {ex.Message}");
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
            dialogs.ShowError("Abbild löschen",
                $"Es ließ sich nicht prüfen, ob eine VM das Abbild benutzt. Deshalb wurde nichts gelöscht.\n\n{ex.Message}");
            return false;
        }

        item.SetUsedBy(usedBy);
        if (usedBy is not null)
        {
            dialogs.ShowError("Abbild löschen",
                $"Das Abbild „{item.Name}“ lässt sich nicht löschen, weil die VM „{usedBy}“ es als Festplatte benutzt. " +
                "So beheben: erst die VM löschen oder ihr eine andere Festplatte geben.");
            return false;
        }

        var size = item.Status?.SizeBytes is { } bytes ? DisplayFormat.Bytes(bytes) : "unbekannt";
        if (!dialogs.Confirm("Abbild löschen",
                $"Diese Datei wird endgültig gelöscht (nicht in den Papierkorb):\n\n{item.FilePath}\nGröße: {size}\n\n" +
                "Das lässt sich nicht rückgängig machen.",
                "Löschen", isDangerous: true))
            return false;

        try
        {
            files.Delete(item.FilePath);
            registry.Remove(item.FilePath);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            dialogs.ShowError("Abbild löschen", $"Die Datei „{item.FilePath}“ konnte nicht gelöscht werden: {ex.Message}");
            return false;
        }
    }
}
