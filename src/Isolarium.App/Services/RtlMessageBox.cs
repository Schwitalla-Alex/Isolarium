using System.Windows;
using Isolarium.Core.Localization;

namespace Isolarium.App.Services;

/// <summary>
/// Win32-Meldungsfenster in der Schreibrichtung der Oberfläche: Bei Arabisch rechtsbündig und von rechts nach links
/// (<see cref="MessageBoxOptions.RtlReading"/>), sonst wie <see cref="MessageBox.Show(string, string, MessageBoxButton, MessageBoxImage)"/>.
/// Die eigenen Dialoge der App bekommen die Richtung über <c>App.OnWindowLoaded</c>; das Win32-Fenster nicht.
/// </summary>
public static class RtlMessageBox
{
    public static MessageBoxResult ShowError(string message) =>
        MessageBox.Show(message, "Isolarium", MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, Options);

    /// <summary>Optionen für die aktuelle Oberflächensprache.</summary>
    public static MessageBoxOptions Options =>
        BidiText.IsRightToLeftUi ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : MessageBoxOptions.None;
}
