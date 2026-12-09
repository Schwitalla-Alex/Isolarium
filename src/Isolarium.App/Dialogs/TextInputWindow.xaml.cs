using System.Windows;
using System.Windows.Controls;

namespace Isolarium.App.Dialogs;

/// <summary>Einfache Texteingabe.</summary>
public partial class TextInputWindow : Window
{
    private TextInputWindow() => InitializeComponent();

    public static string? Ask(Window? owner, string title, string prompt, string defaultValue)
    {
        var window = new TextInputWindow { Title = title, Owner = owner is { IsVisible: true } ? owner : null };
        if (window.Owner is null)
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;

        window.PromptText.Text = prompt;
        window.InputBox.Text = defaultValue;
        window.Loaded += (_, _) =>
        {
            window.InputBox.Focus();
            window.InputBox.SelectAll();
        };
        return window.ShowDialog() == true ? window.InputBox.Text.Trim() : null;
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e) =>
        OkButton.IsEnabled = !string.IsNullOrWhiteSpace(InputBox.Text);

    private void OnOkClick(object sender, RoutedEventArgs e) => DialogResult = true;
}
