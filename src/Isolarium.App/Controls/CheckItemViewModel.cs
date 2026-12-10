using Isolarium.App.Resources;
using Isolarium.Core.Checks;
using Isolarium.Core.Localization;

namespace Isolarium.App.Controls;

/// <summary>Eine Zeile der Prüfliste mit Symbol (OK / Info / Warnung / Fehler).</summary>
public sealed record CheckItemViewModel(CheckResult Result)
{
    public string Title => Result.Title;
    public string Details => Result.Details;
    public string? Action => Result.Action;
    public bool HasAction => !string.IsNullOrEmpty(Result.Action);
    public CheckStatus Status => Result.Status;

    public string StatusText => Result.Status switch
    {
        CheckStatus.Ok => AppStrings.Check_Status_Ok,
        CheckStatus.Info => AppStrings.Check_Status_Info,
        CheckStatus.Warning => AppStrings.Check_Status_Warning,
        _ => AppStrings.Check_Status_Error,
    };

    /// <summary>Segoe-Fluent-Symbol: Häkchen, Info, Warndreieck, Fehlerkreis.</summary>
    public string Glyph => Result.Status switch
    {
        CheckStatus.Ok => "\uE73E",
        CheckStatus.Info => "\uE946",
        CheckStatus.Warning => "\uE7BA",
        _ => "\uEA39",
    };

    /// <summary>Für die Bedienungshilfe: „OK: Zielordner – E:\Abbilder“.</summary>
    public string AccessibleName => HasAction
        ? Loc.Format(AppStrings.Check_AccessibleNameWithAction, ("status", StatusText), ("title", Title), ("details", Details), ("action", Action))
        : Loc.Format(AppStrings.Check_AccessibleName, ("status", StatusText), ("title", Title), ("details", Details));

    public override string ToString() => AccessibleName;
}
