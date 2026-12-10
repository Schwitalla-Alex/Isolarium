using Isolarium.App.Resources;
using Isolarium.Core.Formatting;
using Isolarium.Core.Localization;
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
        { Kind: DriveKind.Network, IsReady: false } => AppStrings.DrivePicker_Hint_NotConnected,
        { IsReady: false } => AppStrings.DrivePicker_Hint_NoMedia,
        { Kind: DriveKind.Virtual } => AppStrings.DrivePicker_Hint_Virtual,
        { Kind: DriveKind.Optical } => AppStrings.DrivePicker_Hint_ReadOnly,
        { IsReadOnly: true } => AppStrings.DrivePicker_Hint_WriteProtected,
        _ => "",
    };

    public string AccessibleName => Hint.Length > 0
        ? Loc.Format(AppStrings.DrivePicker_AccessibleNameWithHint, ("letter", Letter), ("kind", KindText), ("label", Label), ("size", SizeText), ("hint", Hint))
        : Loc.Format(AppStrings.DrivePicker_AccessibleName, ("letter", Letter), ("kind", KindText), ("label", Label), ("size", SizeText));
}
