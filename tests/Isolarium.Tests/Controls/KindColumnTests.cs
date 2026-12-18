using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Features.HyperV.Views;
using Isolarium.App.Resources;
using Isolarium.Setup.Core;
using Isolarium.Tests.Localization;

namespace Isolarium.Tests.Controls;

/// <summary>
/// Spalte „Typ“ der Übersicht: In keiner Sprache stößt der Typname an den Namen. Japanisch „サンドボックス“ ragte in die
/// Namensspalte, weil die Sandbox erst nach dem ersten Anordnen in die Liste kam und die Spalte nicht mitwuchs.
/// </summary>
public class KindColumnTests
{
    /// <summary>Mindestabstand zwischen Typname und Name (vorher stand „サンドボックスTEST-Browser“ ohne Abstand da).</summary>
    private const double MinGap = 8;

    public static TheoryData<string> Languages()
    {
        var data = new TheoryData<string>();
        foreach (var language in SetupLanguage.Cultures)
            data.Add(language);
        return data;
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void TypSpalte_FasstLaengstenTypnamen_AuchWennEintraegeSpaeterKommen(string language) => StaThread.Run(() =>
    {
        using var _ = new CultureScope(language);
        var app = Application.Current ?? new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        if (!app.Resources.MergedDictionaries.Any(d => d.Source?.OriginalString.EndsWith("Styles.xaml") == true))
            app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/Isolarium;component/Themes/Styles.xaml") });
        var view = new HyperVView();
        var grid = (DataGrid)view.FindName("EntryGrid");
        var entries = new ObservableCollection<EntryItemViewModel>();
        grid.ItemsSource = entries;
        var window = new Window { Content = view, Width = 1200, Height = 700, Left = -3000, ShowInTaskbar = false, ShowActivated = false };
        window.Show();
        try
        {
            Settle(window);
            entries.Add(new SandboxProfileItemViewModel("TEST-Browser", @"C:\Test\TEST-Browser.wsb"));
            Settle(window);

            var column = grid.Columns.Single(c => c.SortMemberPath == "Kind");
            foreach (var kind in new[] { AppStrings.Entry_Kind_Vm, AppStrings.Entry_Kind_Sandbox, AppStrings.Entry_Kind_Image })
            {
                var text = new TextBlock { Text = kind, FontFamily = grid.FontFamily, FontSize = grid.FontSize };
                text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                Assert.True(column.ActualWidth >= text.DesiredSize.Width + 20 + MinGap,
                    $"{language}: Spalte {column.ActualWidth:0} px, „{kind}“ braucht {text.DesiredSize.Width + 20 + MinGap:0} px.");
            }

            // Die tatsächlich angezeigte Zelle passt mit Abstand zum Namen in die Spalte.
            var row = (DataGridRow)grid.ItemContainerGenerator.ContainerFromIndex(0);
            var cell = (FrameworkElement)column.GetCellContent(row);
            var content = Descendant<StackPanel>(cell)!;
            Assert.True(content.DesiredSize.Width + MinGap <= column.ActualWidth,
                $"{language}: Zelle braucht {content.DesiredSize.Width:0} px, Spalte {column.ActualWidth:0} px.");
        }
        finally
        {
            window.Close();
        }
    });

    private static void Settle(Window window)
    {
        window.UpdateLayout();
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
        window.UpdateLayout();
    }

    private static T? Descendant<T>(DependencyObject root) where T : DependencyObject
    {
        if (root is T self)
            return self;
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            if (Descendant<T>(VisualTreeHelper.GetChild(root, i)) is { } found)
                return found;
        return null;
    }
}
