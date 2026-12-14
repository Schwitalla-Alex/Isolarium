using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using Isolarium.App.Resources;
using Isolarium.Core;
using Isolarium.Core.Services;

namespace Isolarium.App.Startup;

/// <summary>Hinweis beim Start, wenn die Rechte für Hyper-V fehlen.</summary>
public partial class PrivilegeWindow : Window
{
    private enum Choice { Exit, Continue, Restart }

    private Choice _choice = Choice.Exit;

    private PrivilegeWindow(bool programFolderWritable)
    {
        InitializeComponent();
        SetBoldMarkup(ExplanationText, AppStrings.Privilege_Text);

        // Ist der Programmordner für normale Benutzer beschreibbar, liefe beim Neustart als Administrator jede dort
        // veränderte Datei mit vollen Rechten: zuerst die Gruppe empfehlen, den Neustart nicht als Standard anbieten.
        if (programFolderWritable)
        {
            SetBoldMarkup(FolderWarningText, AppStrings.Privilege_FolderWritable);
            FolderWarning.Visibility = Visibility.Visible;
            RestartButton.ClearValue(StyleProperty);
            RestartButton.IsDefault = false;
        }
    }

    /// <summary>Setzt einen Text, in dem <c>&lt;b&gt;…&lt;/b&gt;</c> fett erscheint (Übersetzungen behalten so die Hervorhebung).</summary>
    internal static void SetBoldMarkup(TextBlock target, string text)
    {
        target.Inlines.Clear();
        var parts = Regex.Split(text, "(<b>.*?</b>)");
        foreach (var part in parts)
        {
            if (part.Length == 0)
                continue;
            if (part.StartsWith("<b>", StringComparison.Ordinal) && part.EndsWith("</b>", StringComparison.Ordinal))
                target.Inlines.Add(new Bold(new Run(part[3..^4])));
            else
                target.Inlines.Add(new Run(part));
        }
    }

    /// <summary>
    /// Prüft die Rechte und zeigt bei Bedarf den Hinweis.
    /// Gibt true zurück, wenn die Anwendung weiterlaufen soll.
    /// </summary>
    public static bool EnsurePrivileges(IPrivilegeService privileges)
    {
        if (privileges.GetStatus().CanManageHyperV)
            return true;

        var programFolderWritable = privileges.IsProgramFolderWritableByUser();
        while (true)
        {
            var window = new PrivilegeWindow(programFolderWritable);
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
                Services.RtlMessageBox.ShowError(Services.ScreenshotMasking.MaskText(ex.Message));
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
