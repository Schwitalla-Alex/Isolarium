using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Isolarium.Setup.Core;
using Isolarium.Setup.Core.Resources;

namespace Isolarium.Setup.Themes;

/// <summary>true → Collapsed, false → Visible.</summary>
public sealed class InverseBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Sichtbar, wenn der Aufzählungswert dem Parameter entspricht (Schritt des Assistenten).</summary>
public sealed class EnumToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value?.ToString() == parameter?.ToString() ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Symbol der Schrift Segoe Fluent Icons je Ergebnis (als Escape, siehe CLAUDE.md).</summary>
public sealed class CheckStateGlyphConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value switch
    {
        CheckState.Ok => "\uE73E",       // Häkchen
        CheckState.Warning => "\uE7BA",  // Warndreieck
        _ => "\uE946",                   // Info
    };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Name des Symbols für Bildschirmleser.</summary>
public sealed class CheckStateNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value switch
    {
        CheckState.Ok => SetupStrings.Check_State_Ok,
        CheckState.Warning => SetupStrings.Check_State_Warning,
        _ => SetupStrings.Check_State_Info,
    };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>true → false und umgekehrt.</summary>
public sealed class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;
}
