using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Isolarium.Core.Formatting;

namespace Isolarium.App.Controls;

/// <summary>
/// Einzeilige Pfadanzeige: immer links nach rechts (auch in der arabischen Oberfläche), bei Platzmangel in der Mitte
/// gekürzt („C:\Users\…\Shares\TEST-Projects“, siehe <see cref="PathEllipsis"/>), der vollständige Pfad als Tooltip und
/// für den Screenreader. Ein <see cref="TextBlock"/> mit <c>TextTrimming</c> kürzt nur am Ende – und gar nicht, wenn er
/// unbegrenzt Platz bekommt (waagerechtes StackPanel); in rechts-nach-links-Fenstern schnitt das Fenster den Pfad dann
/// am Anfang ab. Das Element braucht deshalb eine begrenzte Breite (Grid-Spalte „*“, DockPanel, senkrechtes StackPanel).
/// Schrift und Farbe kommen geerbt (<c>TextElement.FontSize</c> usw.). Ein Decorator, weil
/// <c>TextBlock.MeasureOverride</c> versiegelt ist.
/// </summary>
public sealed class PathTextBlock : Decorator
{
    public static readonly DependencyProperty PathProperty = DependencyProperty.Register(
        nameof(Path), typeof(string), typeof(PathTextBlock),
        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.AffectsMeasure, OnPathChanged));

    private readonly TextBlock _text = new() { TextWrapping = TextWrapping.NoWrap, FlowDirection = FlowDirection.LeftToRight };

    public PathTextBlock()
    {
        FlowDirection = FlowDirection.LeftToRight;
        Child = _text;
    }

    /// <summary>Der vollständige Pfad; angezeigt wird er gekürzt, wenn er nicht passt.</summary>
    public string? Path
    {
        get => (string?)GetValue(PathProperty);
        set => SetValue(PathProperty, value);
    }

    /// <summary>Der angezeigte (eventuell gekürzte) Text – für Tests und UI Automation.</summary>
    public string DisplayedText => _text.Text;

    private static void OnPathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var block = (PathTextBlock)d;
        var path = e.NewValue as string ?? "";
        block._text.Text = path;
        block.ToolTip = string.IsNullOrEmpty(path) ? null : path;
        AutomationProperties.SetName(block, path);
        AutomationProperties.SetName(block._text, path);
    }

    protected override Size MeasureOverride(Size constraint)
    {
        _text.Text = PathEllipsis.KeepSegmentOrder(PathEllipsis.Shorten(Path ?? "", MeasureText, constraint.Width));
        return base.MeasureOverride(constraint);
    }

    private double MeasureText(string text)
    {
        var typeface = new Typeface(TextElement.GetFontFamily(this), TextElement.GetFontStyle(this),
            TextElement.GetFontWeight(this), TextElement.GetFontStretch(this));
        var formatted = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, typeface,
            TextElement.GetFontSize(this), Brushes.Black, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        // eine Spur Luft, damit die Rundung beim Anordnen nicht doch abschneidet
        return Math.Ceiling(formatted.WidthIncludingTrailingWhitespace) + 1;
    }
}
