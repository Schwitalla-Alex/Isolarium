using System.Windows;
using System.Windows.Media;

namespace Isolarium.App.Dialogs;

public enum MessageKind { Info, Question, Warning, Error }

/// <summary>Meldungs- und Bestätigungsdialog im Stil der Anwendung.</summary>
public partial class MessageWindow : Window
{
    private MessageWindow() => InitializeComponent();

    /// <summary>Zeigt die Meldung. True, wenn der Hauptbutton gewählt wurde.</summary>
    public static bool Show(Window? owner, string title, string message, MessageKind kind,
        string primaryText, string? secondaryText, bool isDangerous = false)
    {
        var window = new MessageWindow
        {
            Title = title,
            Owner = owner is { IsVisible: true } ? owner : null,
        };
        if (window.Owner is null)
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;

        window.HeadingText.Text = title;
        window.MessageText.Text = message;
        window.IconText.Text = kind switch
        {
            MessageKind.Error => "\uEA39",
            MessageKind.Warning => "\uE7BA",
            MessageKind.Question => "\uE9CE",
            _ => "\uE946",
        };
        window.IconText.SetResourceReference(ForegroundProperty, kind switch
        {
            MessageKind.Error => "SystemFillColorCriticalBrush",
            MessageKind.Warning => "SystemFillColorCautionBrush",
            _ => "AccentFillColorDefaultBrush",
        });

        window.PrimaryButton.Content = primaryText;
        window.PrimaryButton.Style = (Style)window.FindResource(isDangerous ? "DangerButton" : "AccentButton");

        if (secondaryText is null)
        {
            window.SecondaryButton.Visibility = Visibility.Collapsed;
            window.PrimaryButton.IsCancel = true;
            window.PrimaryButton.IsDefault = true;
            window.PrimaryButton.Margin = new Thickness(0);
        }
        else
        {
            window.SecondaryButton.Content = secondaryText;
            // Bei gefährlichen Aktionen ist "Abbrechen" vorausgewählt, damit Enter nichts zerstört.
            window.SecondaryButton.IsDefault = isDangerous;
            window.PrimaryButton.IsDefault = !isDangerous;
        }

        window.Loaded += (_, _) => (window.SecondaryButton.IsDefault ? window.SecondaryButton : window.PrimaryButton).Focus();
        return window.ShowDialog() == true;
    }

    private void OnPrimaryClick(object sender, RoutedEventArgs e) => DialogResult = true;

    private void OnSecondaryClick(object sender, RoutedEventArgs e) => DialogResult = false;
}
