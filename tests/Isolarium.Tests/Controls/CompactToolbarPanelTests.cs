using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Isolarium.App.Controls;

namespace Isolarium.Tests.Controls;

/// <summary>
/// Aktionsleiste: bricht nie um; bei wenig Platz erst nur Symbole, dann die hinteren Aktionen im „…“-Menü.
/// „+ Neu“ und „Hilfe“ (Pinned) bleiben immer voll sichtbar. Breiten fest, damit die Tests nicht von Schriften abhängen.
/// </summary>
public class CompactToolbarPanelTests
{
    private sealed record Bar(CompactToolbarPanel Panel, Button New, Button Help, Button[] Actions, Button More);

    /// <summary>Knopf mit Symbol (20 px) und Beschriftung (80 px), die sich im Kompaktmodus ausblendet → 100 bzw. 20 px.</summary>
    private static Button Action(string name)
    {
        var label = new TextBlock { Text = name, Style = LabelStyle };
        var button = new Button
        {
            Content = new StackPanel { Orientation = Orientation.Horizontal, Children = { new TextBlock { Text = "\uE768", Width = 20 }, label } },
            Command = new RoutedCommand(name, typeof(CompactToolbarPanelTests)),
            ToolTip = name + " (Tooltip)",
            Padding = new Thickness(0), BorderThickness = new Thickness(0), MinWidth = 0,
        };
        AutomationProperties.SetName(button, name);
        return button;
    }

    /// <summary>Wie „ToolbarLabel“ in der App: Beschriftung blendet sich im Kompaktmodus aus.</summary>
    private static readonly Style LabelStyle = CreateLabelStyle();

    private static Style CreateLabelStyle()
    {
        var style = new Style(typeof(TextBlock));
        style.Setters.Add(new Setter(FrameworkElement.WidthProperty, 80.0));
        var trigger = new Trigger { Property = CompactToolbarPanel.IsCompactProperty, Value = true };
        trigger.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Hidden));
        trigger.Setters.Add(new Setter(FrameworkElement.WidthProperty, 0.0));
        style.Triggers.Add(trigger);
        return style;
    }

    private static Button Fixed(string name, double width, ToolbarItemRole role)
    {
        var button = new Button { Content = name, Width = width, MinWidth = 0, Padding = new Thickness(0) };
        AutomationProperties.SetName(button, name);
        CompactToolbarPanel.SetRole(button, role);
        return button;
    }

    private static Border Separator() => new() { Width = 10 };

    /// <summary>Neu (100) | Hilfe (100) | Sep | A B | Sep | C D → voll 620 px, kompakt 300 px; „…“ 30 px.</summary>
    private static Bar Build()
    {
        var actions = new[] { Action("A"), Action("B"), Action("C"), Action("D") };
        var bar = new Bar(new CompactToolbarPanel(), Fixed("Neu", 100, ToolbarItemRole.Pinned), Fixed("Hilfe", 100, ToolbarItemRole.Pinned),
            actions, Fixed("…", 30, ToolbarItemRole.Overflow));
        foreach (UIElement e in new UIElement[] { bar.New, bar.Help, Separator(), actions[0], actions[1], Separator(), actions[2], actions[3], bar.More })
            bar.Panel.Children.Add(e);
        return bar;
    }

    private static void Layout(Bar bar, double width)
    {
        bar.Panel.Measure(new Size(width, 40));
        bar.Panel.Arrange(new Rect(0, 0, width, 40));
    }

    private static bool Arranged(UIElement e) => LayoutInformation.GetLayoutSlot((FrameworkElement)e).Width > 0;

    [Fact]
    public void GenugPlatz_AllesMitBeschriftung() => StaThread.Run(() =>
    {
        var bar = Build();
        Layout(bar, 700);
        Assert.Equal(ToolbarMode.Full, bar.Panel.Mode);
        Assert.All(bar.Actions, a => Assert.False(CompactToolbarPanel.GetIsCompact(a)));
        Assert.All(bar.Actions, a => Assert.Equal(100, a.DesiredSize.Width));
        Assert.False(Arranged(bar.More));
        Assert.Equal(Visibility.Hidden, bar.More.Visibility);
        Assert.Empty(bar.Panel.OverflowItems);
    });

    [Fact]
    public void WenigPlatz_HintereAktionenNurAlsSymbol() => StaThread.Run(() =>
    {
        var bar = Build();
        Layout(bar, 400);   // D, C und B als Symbol: 200 + 10 + 100 + 20 + 10 + 20 + 20 = 380
        Assert.Equal(ToolbarMode.Compact, bar.Panel.Mode);
        Assert.Equal([false, true, true, true], bar.Actions.Select(CompactToolbarPanel.GetIsCompact));
        Assert.Equal(100, bar.Actions[0].DesiredSize.Width);
        Assert.Equal(20, bar.Actions[3].DesiredSize.Width);

        Layout(bar, 300);   // alle Aktionen als Symbol
        Assert.Equal(ToolbarMode.Compact, bar.Panel.Mode);
        Assert.All(bar.Actions, a => Assert.True(CompactToolbarPanel.GetIsCompact(a)));
        Assert.All(bar.Actions, a => Assert.True(Arranged(a)));
        Assert.Equal(100, bar.New.RenderSize.Width);
        Assert.Equal(100, bar.Help.RenderSize.Width);
        Assert.False(Arranged(bar.More));
    });

    [Fact]
    public void SehrWenigPlatz_HintereAktionenImMenue_NeuUndHilfeBleiben() => StaThread.Run(() =>
    {
        var bar = Build();
        Layout(bar, 295);   // kompakt 300 passt nicht; mit „…“ (30) müssen C und D ins Menü
        Assert.Equal(ToolbarMode.Overflow, bar.Panel.Mode);
        Assert.Equal(["C", "D"], bar.Panel.OverflowItems.Select(AutomationProperties.GetName));
        Assert.True(Arranged(bar.Actions[0]) && Arranged(bar.Actions[1]));
        Assert.False(Arranged(bar.Actions[2]) || Arranged(bar.Actions[3]));
        Assert.Equal(Visibility.Hidden, bar.Actions[3].Visibility);
        Assert.True(Arranged(bar.More));
        Assert.Equal(Visibility.Visible, bar.More.Visibility);
        Assert.Equal(100, bar.New.RenderSize.Width);
        Assert.Equal(100, bar.Help.RenderSize.Width);
        Assert.True(bar.More.TranslatePoint(new Point(), bar.Panel).X + 30 <= 295);

        Layout(bar, 235);   // nur noch Neu, Hilfe und „…“
        Assert.Equal(["A", "B", "C", "D"], bar.Panel.OverflowItems.Select(AutomationProperties.GetName));
        Assert.Equal(100, bar.New.RenderSize.Width);
        Assert.Equal(100, bar.Help.RenderSize.Width);
        Assert.True(Arranged(bar.More));
    });

    [Fact]
    public void MehrPlatz_KehrtZurVollenLeisteZurueck() => StaThread.Run(() =>
    {
        var bar = Build();
        Layout(bar, 235);
        Layout(bar, 1000);
        Assert.Equal(ToolbarMode.Full, bar.Panel.Mode);
        Assert.All(bar.Actions, a => Assert.True(Arranged(a) && a.Visibility == Visibility.Visible && a.DesiredSize.Width == 100));
        Assert.False(Arranged(bar.More));
    });

    [Fact]
    public void AusgeblendeteAktionen_ZaehlenNicht_UndKommenNichtInsMenue() => StaThread.Run(() =>
    {
        var bar = Build();
        bar.Actions[1].Visibility = Visibility.Collapsed;   // z. B. „Bearbeiten“ nur bei Sandboxen
        Layout(bar, 520);   // voll ohne B: 520
        Assert.Equal(ToolbarMode.Full, bar.Panel.Mode);
        Layout(bar, 235);
        Assert.Equal(["A", "C", "D"], bar.Panel.OverflowItems.Select(AutomationProperties.GetName));
        Assert.Equal(Visibility.Collapsed, bar.Actions[1].Visibility);
    });

    [Fact]
    public void Menue_EnthaeltNameBefehlTooltipSymbol_GruppenGetrennt() => StaThread.Run(() =>
    {
        var bar = Build();
        Layout(bar, 235);
        var menu = bar.Panel.BuildOverflowMenu();
        var entries = menu.Items.Cast<object>().ToList();
        Assert.Equal(5, entries.Count);
        Assert.IsType<Separator>(entries[2]);              // Trennstrich zwischen A B und C D, keiner am Anfang
        var a = Assert.IsType<MenuItem>(entries[0]);
        Assert.Equal("A", a.Header);
        Assert.Same(bar.Actions[0].Command, a.Command);
        Assert.Equal("A (Tooltip)", a.ToolTip);
        Assert.Equal("\uE768", Assert.IsType<TextBlock>(a.Icon).Text);
        Assert.True(ToolTipService.GetShowOnDisabled(a));
    });
}
