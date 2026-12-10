using System.IO;
using Isolarium.App.Resources;
using Isolarium.Core.Localization;

namespace Isolarium.App.Services;

/// <summary>Datei- und Ordnerauswahl.</summary>
public interface IFilePickerService
{
    string? PickFolder(string title, string? initialFolder);

    /// <param name="filter">Filter im Format von Microsoft.Win32.OpenFileDialog, z. B. "ISO-Dateien (*.iso)|*.iso".</param>
    string? PickFile(string title, string filter, string? initialPath);
}

/// <summary>WPF-Umsetzung mit den Windows-Standarddialogen.</summary>
public sealed class FilePickerService(IDialogService dialogs) : IFilePickerService
{
    /// <summary>So oft wird die Ordnerauswahl höchstens neu geöffnet, wenn der Ordner nicht eindeutig ist.</summary>
    private const int MaxFolderAttempts = 3;

    public string? PickFolder(string title, string? initialFolder)
    {
        var start = initialFolder;
        for (var attempt = 0; attempt < MaxFolderAttempts; attempt++)
        {
            var opened = DateTime.UtcNow;
            var dialog = new Microsoft.Win32.OpenFolderDialog { Title = title };
            if (!string.IsNullOrWhiteSpace(start) && Directory.Exists(start))
                dialog.InitialDirectory = start;
            if (dialog.ShowDialog(DialogService.Owner) != true)
                return null;

            var result = PickedFolderResolver.Resolve(dialog.FolderName, opened, PickedFolderResolver.Physical);
            if (result.Folder is not null)
                return result.Folder;

            dialogs.ShowInfo(title, result.Message!);
            start = result.RetryFolder;
        }

        return null;
    }

    public string? PickFile(string title, string filter, string? initialPath)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog { Title = title, Filter = filter, CheckFileExists = true };
        var folder = string.IsNullOrWhiteSpace(initialPath) ? null : Path.GetDirectoryName(initialPath);
        if (folder is not null && Directory.Exists(folder))
            dialog.InitialDirectory = folder;
        return dialog.ShowDialog(DialogService.Owner) == true ? dialog.FileName : null;
    }
}

/// <summary>
/// Korrigiert das Ergebnis der Ordnerauswahl, wenn der Ordner im Dialog gerade neu angelegt und
/// umbenannt wurde: Windows liefert dann manchmal noch den alten Namen („Neuer Ordner“), den es
/// nicht mehr gibt (siehe docs\Entscheidungen.md).
/// </summary>
public static class PickedFolderResolver
{
    /// <summary>Zugriff auf das Dateisystem (in Tests ersetzbar).</summary>
    /// <param name="DirectoryExists">Gibt es den Ordner?</param>
    /// <param name="GetSubfolders">Unterordner mit Erstellungszeit (UTC).</param>
    public sealed record Access(Func<string, bool> DirectoryExists, Func<string, IEnumerable<(string Path, DateTime CreatedUtc)>> GetSubfolders);

    public static Access Physical { get; } = new(Directory.Exists, folder =>
        new DirectoryInfo(folder).EnumerateDirectories().Select(d => (d.FullName, d.CreationTimeUtc)));

    /// <summary>Ergebnis: entweder ein Ordner oder eine Meldung und der Ordner für den nächsten Versuch.</summary>
    public sealed record Result(string? Folder, string? Message = null, string? RetryFolder = null);

    /// <summary>
    /// Standardnamen neuer Ordner, auch mit Zähler („Neuer Ordner (2)“): der Name, den der Explorer in der Sprache
    /// von Windows vergibt (aus shell32), dazu Deutsch und Englisch als Rückfall.
    /// </summary>
    private static readonly Lazy<System.Text.RegularExpressions.Regex> DefaultNewFolderName = new(() =>
        BuildNewFolderPattern(WindowsNewFolderName()));

    /// <summary>Muster für die Standardnamen; <paramref name="windowsName"/> = Name aus Windows (darf fehlen).</summary>
    public static System.Text.RegularExpressions.Regex BuildNewFolderPattern(string? windowsName)
    {
        var names = new[] { windowsName, "Neuer Ordner", "New folder" }
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => System.Text.RegularExpressions.Regex.Escape(n!.Trim()))
            .Distinct(StringComparer.OrdinalIgnoreCase);
        return new($"^({string.Join('|', names)})( \\(\\d+\\))?$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    }

    public static bool IsDefaultNewFolderName(string name) => DefaultNewFolderName.Value.IsMatch(name.Trim());

    /// <summary>Text 16888 aus shell32.dll: „Neuer Ordner“ in der Sprache von Windows; null, wenn nicht lesbar.</summary>
    private static string? WindowsNewFolderName()
    {
        try
        {
            var module = NativeMethods.LoadLibraryEx("shell32.dll", IntPtr.Zero, NativeMethods.LoadLibraryAsDataFile | NativeMethods.LoadLibraryAsImageResource);
            if (module == IntPtr.Zero)
                return null;
            var buffer = new System.Text.StringBuilder(260);
            return NativeMethods.LoadString(module, 16888, buffer, buffer.Capacity) > 0 ? buffer.ToString() : null;
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            return null;
        }
    }

    private static class NativeMethods
    {
        public const uint LoadLibraryAsDataFile = 0x02;
        public const uint LoadLibraryAsImageResource = 0x20;

        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr LoadLibraryEx(string fileName, IntPtr file, uint flags);

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        public static extern int LoadString(IntPtr instance, uint id, System.Text.StringBuilder buffer, int bufferMax);
    }

    private static bool SamePath(string a, string b) =>
        string.Equals(a.TrimEnd('\\'), b.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);

    private static List<(string Path, DateTime CreatedUtc)> CreatedDuringDialog(
        IEnumerable<(string Path, DateTime CreatedUtc)> subfolders, DateTime dialogOpenedUtc) =>
        subfolders.Where(d => d.CreatedUtc >= dialogOpenedUtc - Tolerance).ToList();

    /// <summary>Toleranz für die Erstellungszeit (Uhrzeit des Dateisystems ist grob).</summary>
    private static readonly TimeSpan Tolerance = TimeSpan.FromSeconds(2);

    /// <param name="picked">Vom Dialog gelieferter Ordner.</param>
    /// <param name="dialogOpenedUtc">Wann der Dialog geöffnet wurde.</param>
    public static Result Resolve(string picked, DateTime dialogOpenedUtc, Access fs)
    {
        try
        {
            var parent = Path.GetDirectoryName(picked.TrimEnd('\\'));
            if (fs.DirectoryExists(picked))
            {
                // Sonderfall: Ein ALTER Ordner „Neuer Ordner“ liegt schon da. Dann ist der veraltete
                // Pfad gültig, gemeint war aber der gerade angelegte und umbenannte Ordner.
                if (parent is not null && IsDefaultNewFolderName(Path.GetFileName(picked.TrimEnd('\\'))))
                {
                    var subfolders = fs.GetSubfolders(parent).ToList();
                    var pickedIsOld = subfolders.Any(d => SamePath(d.Path, picked) && d.CreatedUtc < dialogOpenedUtc - Tolerance);
                    var fresh = CreatedDuringDialog(subfolders, dialogOpenedUtc);
                    if (pickedIsOld && fresh.Count == 1)
                        return new(fresh[0].Path);
                }

                return new(picked);
            }

            if (string.IsNullOrEmpty(parent) || !fs.DirectoryExists(parent))
                return new(null, Loc.Format(AppStrings.Folder_NotFound, ("path", picked)), null);

            // Während der Dialog offen war, neu angelegt – und inzwischen umbenannt.
            var created = CreatedDuringDialog(fs.GetSubfolders(parent), dialogOpenedUtc);
            if (created.Count == 1)
                return new(created[0].Path);

            return new(null,
                Loc.Format(AppStrings.Folder_RenamedAmbiguous, ("name", Path.GetFileName(picked.TrimEnd('\\')))), parent);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new(null, Loc.Format(AppStrings.Folder_Unreadable, ("path", picked), ("error", ex.Message)), null);
        }
    }
}
