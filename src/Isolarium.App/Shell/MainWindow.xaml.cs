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
    }

    /// <summary>Sprachknopf: Menü über dem Knopf öffnen (auch per Tastatur mit Enter oder Leertaste).</summary>
    private void OnLanguageButtonClick(object sender, RoutedEventArgs e)
    {
        FillLanguageMenu();
        LanguageMenu.PlacementTarget = LanguageButton;
        LanguageMenu.Placement = PlacementMode.Top;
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
