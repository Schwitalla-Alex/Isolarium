using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Isolarium.App.Resources;

namespace Isolarium.App.Controls;

/// <summary>
/// Fehlerleiste mit kurzer Meldung und aufklappbaren Details (vollständiger Hyper-V-Fehlertext)
/// samt Kopieren-Schaltfläche.
/// </summary>
public partial class ErrorBanner : UserControl
{
    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message), typeof(string), typeof(ErrorBanner), new PropertyMetadata(null, (d, _) => ((ErrorBanner)d).OnContentChanged()));

    public static readonly DependencyProperty DetailsProperty = DependencyProperty.Register(
        nameof(Details), typeof(string), typeof(ErrorBanner), new PropertyMetadata(null, (d, _) => ((ErrorBanner)d).OnContentChanged()));

    public static readonly DependencyProperty DismissCommandProperty = DependencyProperty.Register(
        nameof(DismissCommand), typeof(ICommand), typeof(ErrorBanner), new PropertyMetadata(null, (d, _) => ((ErrorBanner)d).UpdateDismiss()));

    private readonly DispatcherTimer _copiedTimer = new() { Interval = TimeSpan.FromSeconds(2) };

    public ErrorBanner()
    {
        InitializeComponent();
        _copiedTimer.Tick += (_, _) =>
        {
            _copiedTimer.Stop();
            CopiedText.Visibility = Visibility.Collapsed;
        };
        OnContentChanged();
        UpdateDismiss();
    }

    public string? Message
    {
        get => (string?)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public string? Details
    {
        get => (string?)GetValue(DetailsProperty);
        set => SetValue(DetailsProperty, value);
    }

    /// <summary>Befehl zum Schließen; ohne Befehl gibt es keine Schließen-Schaltfläche.</summary>
    public ICommand? DismissCommand
    {
        get => (ICommand?)GetValue(DismissCommandProperty);
        set => SetValue(DismissCommandProperty, value);
    }

    /// <summary>Neue Meldung: Details wieder zuklappen; ohne Details keinen Umschalter zeigen.</summary>
    private void OnContentChanged()
    {
        if (DetailsToggle is null)
            return;

        DetailsToggle.IsChecked = false;
        DetailsArea.Visibility = string.IsNullOrWhiteSpace(Details) ? Visibility.Collapsed : Visibility.Visible;
    }

    private void UpdateDismiss()
    {
        if (DismissButton is not null)
            DismissButton.Visibility = DismissCommand is null ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OnDetailsToggled(object sender, RoutedEventArgs e)
    {
        var open = DetailsToggle.IsChecked == true;
        DetailsPanel.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        DetailsToggleText.Text = open ? AppStrings.ErrorBanner_HideDetails : AppStrings.ErrorBanner_ShowDetails;
        DetailsChevron.Text = open ? "\uE70E" : "\uE70D";
    }

    private void OnCopyClick(object sender, RoutedEventArgs e)
    {
        var text = $"{Message}{Environment.NewLine}{Environment.NewLine}{Details}";
        try
        {
            Clipboard.SetText(text);
            CopiedText.Text = AppStrings.ErrorBanner_Copied;
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            // Zwischenablage gerade von einem anderen Programm belegt.
            CopiedText.Text = AppStrings.ErrorBanner_ClipboardBusy;
        }

        CopiedText.Visibility = Visibility.Visible;
        _copiedTimer.Stop();
        _copiedTimer.Start();
    }
}
