using Isolarium.Core.Resources;

namespace Isolarium.Core;

/// <summary>
/// Rechner- und Benutzername, wie die Oberfläche sie anzeigt. Mit dem Startparameter
/// <c>--screenshot</c> stehen dort neutrale Platzhalter („PC01“, „Benutzer“), damit sich
/// Screenshots ohne Nachbearbeitung veröffentlichen lassen.
/// </summary>
public sealed class DisplayIdentity(bool usePlaceholders)
{
    public const string ScreenshotSwitch = "--screenshot";
    public const string PlaceholderComputerName = "PC01";
    /// <summary>Platzhalter für den Benutzernamen in der Oberflächensprache („Benutzer“, „User“).</summary>
    public static string PlaceholderUserName => CoreStrings.Identity_PlaceholderUser;

    /// <summary>Echte Namen (Normalfall).</summary>
    public static DisplayIdentity Real { get; } = new(false);

    public bool UsePlaceholders { get; } = usePlaceholders;

    public string ComputerName(string? realName) => UsePlaceholders ? PlaceholderComputerName : realName ?? "";

    public string UserName(string realName) => UsePlaceholders ? PlaceholderUserName : realName;

    public static bool IsScreenshotSwitch(string argument) =>
        string.Equals(argument, ScreenshotSwitch, StringComparison.OrdinalIgnoreCase);

    /// <summary>Liest den Schalter aus den Startargumenten.</summary>
    public static DisplayIdentity FromArgs(IEnumerable<string> args) => new(args.Any(IsScreenshotSwitch));
}
