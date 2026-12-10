using System.Windows;
using Isolarium.App.Dialogs;
using Isolarium.App.Resources;

namespace Isolarium.App.Services;

/// <summary>WPF-Umsetzung von <see cref="IDialogService"/>.</summary>
public sealed class DialogService : IDialogService
{
    /// <summary>Aktives Fenster der Anwendung als Besitzer für Dialoge.</summary>
    internal static Window? Owner =>
        Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Application.Current?.MainWindow;

    public bool Confirm(string title, string message, string confirmText, bool isDangerous = false) =>
        MessageWindow.Show(Owner, title, message, isDangerous ? MessageKind.Warning : MessageKind.Question, confirmText, AppStrings.Common_Cancel, isDangerous);

    public string? AskText(string title, string prompt, string defaultValue) =>
        TextInputWindow.Ask(Owner, title, prompt, defaultValue);

    public void ShowError(string title, string message) =>
        MessageWindow.Show(Owner, title, message, MessageKind.Error, AppStrings.Common_OK, null);

    public bool ShowErrorWithChoice(string title, string message, string actionText, string closeText) =>
        MessageWindow.Show(Owner, title, message, MessageKind.Error, actionText, closeText);

    public void ShowInfo(string title, string message) =>
        MessageWindow.Show(Owner, title, message, MessageKind.Info, AppStrings.Common_OK, null);
}
