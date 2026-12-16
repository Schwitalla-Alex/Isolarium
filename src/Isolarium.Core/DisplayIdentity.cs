using Isolarium.Core.Resources;

namespace Isolarium.Core;

/// <summary>
/// Rechner- und Benutzername, wie die Oberfläche sie anzeigt. Mit dem Startparameter
/// <c>--screenshot</c> stehen dort neutrale Platzhalter („PC01“, „Benutzer“), damit sich
/// Screenshots ohne Nachbearbeitung veröffentlichen lassen.
/// </summary>
public sealed class DisplayIdentity(bool usePlaceholders, IdentityFacts? facts = null)
{
    private IdentityMasker? _masker;

    public const string ScreenshotSwitch = "--screenshot";
    public const string PlaceholderComputerName = "PC01";
    /// <summary>Platzhalter für den Benutzernamen in der Oberflächensprache („Benutzer“, „User“).</summary>
    public static string PlaceholderUserName => CoreStrings.Identity_PlaceholderUser;

    /// <summary>Echte Namen (Normalfall).</summary>
    public static DisplayIdentity Real { get; } = new(false);

    public bool UsePlaceholders { get; } = usePlaceholders;

    public string ComputerName(string? realName) => UsePlaceholders ? PlaceholderComputerName : realName ?? "";

    public string UserName(string realName) => UsePlaceholders ? PlaceholderUserName : realName;

    /// <summary>
    /// Beliebiger Text der Oberfläche (Pfad, Meldung, Tooltip): im Screenshot-Modus mit Platzhaltern für Profilpfad,
    /// Benutzer, Domäne, Rechner und Server (<see cref="IdentityMasker"/>), sonst unverändert.
    /// </summary>
    public string Mask(string? text) => UsePlaceholders ? Masker.Mask(text) : text ?? "";

    /// <summary>Gegenstück für Eingabefelder: ein maskierter Profilpfad wird wieder zum echten.</summary>
    public string UnmaskPath(string? text) => UsePlaceholders ? Masker.UnmaskPath(text) : text ?? "";

    /// <summary>Maskierer mit dem Platzhalter der aktuellen Oberflächensprache (nach einem Sprachwechsel neu gebildet).</summary>
    private IdentityMasker Masker
    {
        get
        {
            var placeholder = PlaceholderUserName;
            if (_masker is null || _maskerPlaceholder != placeholder || _maskerFolders != _folders.Count)
            {
                _masker = new IdentityMasker(facts ?? IdentityFacts.Current(), placeholder, [.. _folders]);
                _maskerPlaceholder = placeholder;
                _maskerFolders = _folders.Count;
            }
            return _masker;
        }
    }

    private string? _maskerPlaceholder;
    private int _maskerFolders;
    private readonly List<(string Real, string Shown)> _folders = [];

    /// <summary>Neutraler Standardordner von Hyper-V für virtuelle Festplatten (wie Windows ihn benennt, in jeder Sprache gleich).</summary>
    public const string PlaceholderDiskFolder = @"C:\Hyper-V\Virtual Hard Disks";
    /// <summary>Neutraler Standardordner von Hyper-V für VMs.</summary>
    public const string PlaceholderVmFolder = @"C:\Hyper-V\Virtual Machines";

    /// <summary>
    /// Im Screenshot-Modus die Standardordner dieses Rechners (Get-VMHost) neutral zeigen – ein selbst gewählter Ordner
    /// wie „C:\Hyper-V\Festplatten“ verrät die Einrichtung und passt nicht zur Sprache der Bilder. Eingabefelder bekommen
    /// über <see cref="UnmaskPath"/> wieder den echten Ordner. Ohne Screenshot-Modus geschieht nichts.
    /// </summary>
    public void UseHostFolders(string? vmFolder, string? diskFolder)
    {
        if (!UsePlaceholders)
            return;
        foreach (var (real, shown) in new[] { (diskFolder, PlaceholderDiskFolder), (vmFolder, PlaceholderVmFolder) })
            if (!string.IsNullOrWhiteSpace(real) && !_folders.Any(f => string.Equals(f.Real, real, StringComparison.OrdinalIgnoreCase)))
                _folders.Add((real, shown));
    }

    public static bool IsScreenshotSwitch(string argument) =>
        string.Equals(argument, ScreenshotSwitch, StringComparison.OrdinalIgnoreCase);

    /// <summary>Liest den Schalter aus den Startargumenten.</summary>
    public static DisplayIdentity FromArgs(IEnumerable<string> args) => new(args.Any(IsScreenshotSwitch));
}
