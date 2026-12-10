using System.Diagnostics;
using System.Windows;
using System.Windows.Documents;
using Isolarium.App.Resources;
using Isolarium.Core;
using Isolarium.Core.Support;

namespace Isolarium.App.Features.Help.Views;

/// <summary>„Über Isolarium“: Version mit Commit-Kennung, Entwickler, Lizenz, Quellcode und Kontakt.</summary>
public partial class AboutWindow : Window
{
    private readonly IExternalLinkOpener _linkOpener;

    public AboutWindow(IExternalLinkOpener linkOpener)
    {
        _linkOpener = linkOpener;
        InitializeComponent();
        VersionRun.Text = AppInfo.FullVersion;
        LicenseLink.ToolTip = AppInfo.LicenseUrl;
        SourceLink.ToolTip = AppInfo.RepositoryUrl;
    }

    private void OnLicenseClick(object sender, RoutedEventArgs e) => Open(AppInfo.LicenseUrl);

    private void OnSourceClick(object sender, RoutedEventArgs e) => Open(AppInfo.RepositoryUrl);

    /// <summary>Die Adresse steht nur in der XAML (Ausnahme für persönliche Daten), hier wird sie aus dem Link gelesen.</summary>
    private string ContactAddress => new TextRange(ContactLink.ContentStart, ContactLink.ContentEnd).Text.Trim();

    private void OnContactClick(object sender, RoutedEventArgs e)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo("mailto:" + ContactAddress) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            // Kein Mailprogramm eingerichtet: Adresse in die Zwischenablage, damit sie sich einfügen lässt
            try { Clipboard.SetText(ContactAddress); } catch (System.Runtime.InteropServices.ExternalException) { }
        }
    }

    private void Open(string url)
    {
        if (!_linkOpener.OpenUrl(url))
            Dialogs.MessageWindow.Show(this, AppStrings.About_Title, AppStrings.Help_OpenFailed + "\n\n" + url,
                Dialogs.MessageKind.Warning, AppStrings.Common_OK, null);
    }
}
