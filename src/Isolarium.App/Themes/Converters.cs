using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Isolarium.App.Themes;

/// <summary>true → Collapsed, false → Visible.</summary>
public sealed class InverseBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>0 → Visible, sonst Collapsed (z. B. Hinweis bei leerer Liste).</summary>
public sealed class ZeroToVisibleConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is 0 ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Kehrt einen bool-Wert um.</summary>
public sealed class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;
}

/// <summary>
/// Enum-Wert gleich ConverterParameter → true (für Umschaltknöpfe wie den Filter der Übersicht);
/// zurück nur beim Einschalten.
/// </summary>
public sealed class EnumEqualsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is not null && parameter is string name && string.Equals(value.ToString(), name, StringComparison.Ordinal);

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true && parameter is string name ? Enum.Parse(targetType, name) : Binding.DoNothing;
}

/// <summary>null bzw. leerer Text → Collapsed, sonst Visible (z. B. Fehlertext am Eingabefeld).</summary>
public sealed class NullToCollapsedConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is null or "" ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
/// <summary>
/// Namen, Pfade und Befehle als eigene Einheit anzeigen (<see cref="Isolarium.Core.Localization.BidiText.Isolate(string?)"/>):
/// In der arabischen Oberfläche läuft jeder Text von rechts nach links – ein Name wie „Test VM (2)“ erschiene sonst als
/// „(Test VM (2“, ein Pfad mit „\“ am Ende mit dem Strich vorne. In links-nach-rechts-Oberflächen bleibt der Text gleich.
/// Nur für Anzeigen (TextBlock, Spalten), nicht für Eingabefelder.
/// </summary>
public sealed class BidiIsolateConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is string text ? Isolarium.Core.Localization.BidiText.Isolate(text) : value;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is string text ? Isolarium.Core.Localization.BidiText.RemoveMarks(text) : value;
}
