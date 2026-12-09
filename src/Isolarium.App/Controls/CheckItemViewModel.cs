using Isolarium.Core.Checks;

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
        CheckStatus.Ok => "OK",
        CheckStatus.Info => "Info",
        CheckStatus.Warning => "Warnung",
        _ => "Fehler",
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
    public string AccessibleName => $"{StatusText}: {Title} – {Details}" + (HasAction ? $" Maßnahme: {Action}" : "");

    public override string ToString() => AccessibleName;
}
