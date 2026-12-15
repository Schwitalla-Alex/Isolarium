using System.Windows;
using Isolarium.App.Controls;
using Isolarium.App.Features.HyperV.Views;

namespace Isolarium.Tests.Controls;

/// <summary>
/// Die Übersicht lässt sich mit den Ressourcen der App laden und anordnen. Ein fehlender Stil (StaticResource) fällt
/// sonst erst beim Start auf – und dort führte die Fehlermeldung über die erneute Anordnung zu einem Stapelüberlauf.
/// </summary>
public class ViewLoadTests
{
    [Fact]
    public void Uebersicht_LaedtMitDenRessourcenDerApp_UndDieLeisteBrichtNichtUm() => StaThread.Run(() =>
    {
        // Nur ausdrücklich beenden: Mit der Vorgabe OnLastWindowClose begann beim Schließen des Fensters unten das Beenden
        // der Application, deren Thread danach endet – sie wurde nie fertig beendet, und WPF zeigte im ganzen Testprozess
        // kein Fenster mehr an (Window.Show tat nichts). Andere Tests mit Fenster scheiterten dann je nach Reihenfolge.
        var app = Application.Current ?? new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/Isolarium;component/Themes/Styles.xaml") });
        var view = new HyperVView();
        var window = new Window
        {
            Content = view, Width = 960, Height = 700, Left = -3000, ShowInTaskbar = false, ShowActivated = false,
        };
        window.Show();
        try
        {
            window.UpdateLayout();
            var bar = Descendant<CompactToolbarPanel>(view);
            Assert.NotNull(bar);
            Assert.True(bar.ActualHeight < 60, $"Leiste {bar.ActualHeight} px hoch – umgebrochen?");
        }
        finally
        {
            window.Close();
        }
    });

    private static T? Descendant<T>(DependencyObject root) where T : DependencyObject
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
            if (child is T found || (found = Descendant<T>(child)!) is not null)
                return found;
        }
        return null;
    }
}
