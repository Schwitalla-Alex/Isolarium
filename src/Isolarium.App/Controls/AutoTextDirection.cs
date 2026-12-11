using System.Windows;
using System.Windows.Controls;
using Isolarium.Core.Localization;

namespace Isolarium.App.Controls;

/// <summary>
/// Schreibrichtung eines Eingabefelds nach seinem Inhalt (wie <c>dir="auto"</c> in HTML): Der erste starke Buchstabe
/// entscheidet. Ein Name wie „TEST VM (2)“ erschien in der arabischen Oberfläche sonst als „(TEST VM (2“, ein arabischer
/// Name in einer links-nach-rechts-Oberfläche rechtsbündig falsch herum. Leeres Feld: Richtung der Oberfläche.
/// Für Felder mit Namen; Pfade und Befehle sind fest <c>FlowDirection="LeftToRight"</c>.
/// </summary>
public static class AutoTextDirection
{
    public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached(
        "IsEnabled", typeof(bool), typeof(AutoTextDirection), new PropertyMetadata(false, OnIsEnabledChanged));

    public static bool GetIsEnabled(DependencyObject element) => (bool)element.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(DependencyObject element, bool value) => element.SetValue(IsEnabledProperty, value);

    private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TextBox box)
            return;
        box.TextChanged -= OnTextChanged;
        if (e.NewValue is true)
        {
            box.TextChanged += OnTextChanged;
            Apply(box);
        }
    }

    private static void OnTextChanged(object sender, TextChangedEventArgs e) => Apply((TextBox)sender);

    private static void Apply(TextBox box)
    {
        switch (BidiText.FirstStrongIsRightToLeft(box.Text ?? ""))
        {
            case true:
                box.FlowDirection = FlowDirection.RightToLeft;
                break;
            case false:
                box.FlowDirection = FlowDirection.LeftToRight;
                break;
            default:
                box.ClearValue(FrameworkElement.FlowDirectionProperty);
                break;
        }
    }
}
