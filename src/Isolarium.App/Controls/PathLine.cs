namespace Isolarium.App.Controls;

/// <summary>
/// Beschriftung und Pfad für eine reine Pfadanzeige: Die Ansicht zeigt den Pfad in einem eigenen Textblock mit dem Stil
/// „PathText“, der immer links nach rechts läuft. <see cref="ToString"/> liefert beides für den Screenreader.
/// </summary>
public sealed record PathLine(string Label, string Path)
{
    public override string ToString() => $"{Label} {Path}";
}
