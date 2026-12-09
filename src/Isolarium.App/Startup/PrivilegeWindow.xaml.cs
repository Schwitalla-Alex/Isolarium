using System.Windows;
using Isolarium.Core;
using Isolarium.Core.Services;

namespace Isolarium.App.Startup;

/// <summary>Hinweis beim Start, wenn die Rechte für Hyper-V fehlen.</summary>
public partial class PrivilegeWindow : Window
{
    private enum Choice { Exit, Continue, Restart }

    private Choice _choice = Choice.Exit;

    private PrivilegeWindow() => InitializeComponent();

    /// <summary>
    /// Prüft die Rechte und zeigt bei Bedarf den Hinweis.
    /// Gibt true zurück, wenn die Anwendung weiterlaufen soll.
    /// </summary>
    public static bool EnsurePrivileges(IPrivilegeService privileges)
    {
        if (privileges.GetStatus().CanManageHyperV)
            return true;

        while (true)
        {
            var window = new PrivilegeWindow();
            window.ShowDialog();

            switch (window._choice)
            {
                case Choice.Continue:
                    return true;
                case Choice.Exit:
                    return false;
            }

            try
            {
                // Bei Erfolg läuft gleich eine neue, erhöhte Instanz – diese hier beendet sich.
                if (privileges.TryRestartElevated())
                    return false;
            }
            catch (HyperVException ex)
            {
                MessageBox.Show(ex.Message, "Isolarium", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            // UAC abgebrochen oder Fehler: Hinweis erneut anzeigen.
        }
    }

    private void OnRestartClick(object sender, RoutedEventArgs e) => Close(Choice.Restart);
    private void OnContinueClick(object sender, RoutedEventArgs e) => Close(Choice.Continue);
    private void OnExitClick(object sender, RoutedEventArgs e) => Close(Choice.Exit);

    private void Close(Choice choice)
    {
        _choice = choice;
        Close();
    }
}
