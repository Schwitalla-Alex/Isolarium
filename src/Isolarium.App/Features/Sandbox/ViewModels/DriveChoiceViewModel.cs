using Isolarium.Core.Formatting;
using Isolarium.Sandbox;

namespace Isolarium.App.Features.Sandbox.ViewModels;

/// <summary>Ein Laufwerk in der Auswahl „Laufwerk hinzufügen“.</summary>
public sealed class DriveChoiceViewModel(DriveEntry drive)
{
    public DriveEntry Drive { get; } = drive;

    public string Letter => $"{Drive.Letter}:";

    public string KindText => SandboxShare.KindText(Drive.Kind);

    public string Label => Drive.Kind == DriveKind.Network && Drive.NetworkPath is { } unc
        ? $"{Drive.Label} ({unc})"
        : string.IsNullOrWhiteSpace(Drive.Label) ? "–" : Drive.Label!;

    public string SizeText => Drive.TotalBytes is { } bytes ? DisplayFormat.Bytes(bytes) : "–";

    /// <summary>Hinweis, wenn sich das Laufwerk vermutlich nicht freigeben lässt.</summary>
    public string Hint => Drive switch
    {
        { Kind: DriveKind.Network, IsReady: false } => "nicht verbunden bzw. Server antwortet nicht",
        { IsReady: false } => "kein Datenträger eingelegt",
        { Kind: DriveKind.Virtual } => "virtuelles Laufwerk – lässt sich vermutlich nicht freigeben",
        { Kind: DriveKind.Optical } => "nur lesbar",
        { IsReadOnly: true } => "schreibgeschützt",
        _ => "",
    };

    public string AccessibleName => $"{Letter} {KindText}, {Label}, {SizeText}" + (Hint.Length > 0 ? $", {Hint}" : "");
}
