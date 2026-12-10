using System.Windows;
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
        LanguageMenu.PlacementTarget = LanguageButton;
        LanguageMenu.Placement = PlacementMode.Top;
        LanguageMenu.IsOpen = true;
    }
}
