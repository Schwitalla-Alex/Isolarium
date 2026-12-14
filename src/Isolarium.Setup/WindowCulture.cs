using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using Isolarium.Core.Localization;

namespace Isolarium.Setup;

/// <summary>
/// Schreibrichtung, Sprachkennung und Ziffern eines Fensters – wie in der App (src\Isolarium.App\App.xaml.cs):
/// Arabisch von rechts nach links ohne Sprachkennung (sonst ordnet WPF lateinische Ziffern falsch an), für Chinesisch
/// und Japanisch die Kennung, damit WPF die passende Ersatzschrift wählt; Ziffern immer lateinisch.
/// </summary>
internal static class WindowCulture
{
    public static void Apply(Window window)
    {
        var culture = CultureInfo.CurrentUICulture;
        window.FlowDirection = culture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        window.Language = culture.TextInfo.IsRightToLeft ? XmlLanguage.Empty : XmlLanguage.GetLanguage(UiLanguage.LanguageTag(culture));
        NumberSubstitution.SetSubstitution(window, NumberSubstitutionMethod.European);
    }
}
