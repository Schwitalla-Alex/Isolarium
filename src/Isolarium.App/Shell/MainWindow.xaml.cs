using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Isolarium.App.Shell;

public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        // Die gewählte Sprache sichtbar machen, auch wenn das Menü scrollt
        LanguageMenu.Opened += (_, _) =>
            LanguageMenu.Items.OfType<MenuItem>().FirstOrDefault(i => i.IsChecked)?.BringIntoView();
    }

    /// <summary>Sprachknopf: Menü über dem Knopf öffnen (auch per Tastatur mit Enter oder Leertaste).</summary>
    private void OnLanguageButtonClick(object sender, RoutedEventArgs e)
    {
        FillLanguageMenu();
        LanguageMenu.PlacementTarget = LanguageButton;
        // Über dem Knopf, rechtsbündig mit ihm: Linksbündig ragte das Menü (breiter als der Knopf am rechten Rand) aus dem
        // Fenster. Bei rechts-nach-links spiegelt WPF die Lage, das Menü bleibt auch dann im Fenster.
        LanguageMenu.Placement = PlacementMode.Custom;
        LanguageMenu.CustomPopupPlacementCallback = (popupSize, targetSize, _) =>
            [new CustomPopupPlacement(new Point(targetSize.Width - popupSize.Width, -popupSize.Height), PopupPrimaryAxis.Horizontal)];
        LanguageMenu.IsOpen = true;
    }

    /// <summary>Rechtsklick bzw. Kontextmenü-Taste öffnen dasselbe Menü.</summary>
    private void OnLanguageMenuOpening(object sender, ContextMenuEventArgs e) => FillLanguageMenu();

    /// <summary>
    /// Baut das Sprachmenü bei jedem Öffnen neu auf: die Sprachen (angehakt die gespeicherte Einstellung) und darunter
    /// – getrennt – der Hinweis auf maschinelle Übersetzung, der „Übersetzungsfehler melden“ öffnet. Im Code statt per
    /// ItemsSource, weil die Liste zwei Arten von Einträgen mischt.
    /// </summary>
    private void FillLanguageMenu()
    {
        if (DataContext is not MainWindowViewModel vm)
            return;

        // Höchstens so hoch wie der Platz im Fenster über dem Knopf: Mit allen Sprachen war das Menü höher, WPF schob es bis an
        // den Bildschirmrand – über Titelleiste und Fensterrand hinaus. So bleibt es im Fenster und scrollt.
        var spaceAbove = LanguageButton.TranslatePoint(new Point(0, 0), this).Y - 8;
        LanguageMenu.MaxHeight = Math.Max(240, spaceAbove);

        LanguageMenu.Items.Clear();
        foreach (var item in vm.LanguageItems)
            LanguageMenu.Items.Add(new MenuItem
            {
                Header = item.DisplayName,
                IsChecked = item.IsChecked,
                Command = vm.ChangeLanguageCommand,
                CommandParameter = item.Setting,
            });

        if (!vm.ShowMachineTranslationNote)
            return;
        LanguageMenu.Items.Add(new Separator());
        var note = new MenuItem
        {
            // TextBlock statt Text als Header: ein „_“ im Hinweis würde sonst als Tastenkürzel gelesen.
            Header = new TextBlock { Text = vm.MachineTranslationNote, TextWrapping = TextWrapping.Wrap, MaxWidth = 320 },
            Command = vm.ReportTranslationCommand,
        };
        System.Windows.Automation.AutomationProperties.SetName(note, vm.MachineTranslationNote);
        LanguageMenu.Items.Add(note);
    }
}
