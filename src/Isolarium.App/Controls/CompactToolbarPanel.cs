using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Isolarium.App.Controls;

/// <summary>Rolle eines Elements in der <see cref="CompactToolbarPanel"/>.</summary>
public enum ToolbarItemRole
{
    /// <summary>Aktion (Knopf) oder Trennstrich: wird bei Platzmangel zum Symbol und wandert zuletzt ins „…“-Menü.</summary>
    Action,
    /// <summary>Immer voll sichtbar (z. B. „+ Neu“ und „Hilfe“).</summary>
    Pinned,
    /// <summary>Der Knopf „…“, der das Menü mit den ausgelagerten Aktionen öffnet.</summary>
    Overflow,
}

/// <summary>Stufe, in der die Leiste gerade steht.</summary>
public enum ToolbarMode
{
    /// <summary>Alle Knöpfe mit Beschriftung.</summary>
    Full,
    /// <summary>Die hinteren Aktionen (bei Bedarf alle) nur als Symbol – Name im Tooltip und für Screenreader.</summary>
    Compact,
    /// <summary>Symbole, und die hinteren Aktionen stehen im „…“-Menü.</summary>
    Overflow,
}

/// <summary>
/// Einzeilige Aktionsleiste, die nie umbricht. Reicht der Platz nicht, zeigen die Aktionen von hinten nur noch ihr Symbol
/// (<see cref="IsCompactProperty"/> – die Beschriftung blendet sich über ihren Stil aus); reicht auch das nicht, wandern
/// die Aktionen von hinten in das Menü des Knopfs „…“. Elemente mit <see cref="ToolbarItemRole.Pinned"/> bleiben immer
/// voll sichtbar. Ausgelagerte Elemente sind unsichtbar (Hidden: nicht per Tab und nicht für Screenreader
/// erreichbar); ihre eigene Sichtbarkeitsbindung bleibt erhalten.
/// </summary>
public sealed class CompactToolbarPanel : Panel
{
    public static readonly DependencyProperty IsCompactProperty = DependencyProperty.RegisterAttached(
        "IsCompact", typeof(bool), typeof(CompactToolbarPanel), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

    public static bool GetIsCompact(DependencyObject element) => (bool)element.GetValue(IsCompactProperty);
    public static void SetIsCompact(DependencyObject element, bool value) => element.SetValue(IsCompactProperty, value);

    public static readonly DependencyProperty RoleProperty = DependencyProperty.RegisterAttached(
        "Role", typeof(ToolbarItemRole), typeof(CompactToolbarPanel),
        new FrameworkPropertyMetadata(ToolbarItemRole.Action, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

    public static ToolbarItemRole GetRole(DependencyObject element) => (ToolbarItemRole)element.GetValue(RoleProperty);
    public static void SetRole(DependencyObject element, ToolbarItemRole value) => element.SetValue(RoleProperty, value);

    // Breiten je Element und Stufe. Beschriftungen ändern sich nicht (ein Sprachwechsel baut die Ansicht neu auf), so
    // muss nicht bei jeder Messung zwischen den Stufen hin- und hergeschaltet werden.
    private readonly Dictionary<UIElement, Size> _full = [];
    private readonly Dictionary<UIElement, Size> _compact = [];
    private readonly HashSet<UIElement> _hidden = [];
    private bool _overflowShown;

    public CompactToolbarPanel()
    {
        AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnClick));
    }

    /// <summary>Aktuelle Stufe (nach der letzten Messung).</summary>
    public ToolbarMode Mode { get; private set; }

    /// <summary>Knöpfe, die gerade im „…“-Menü stehen, in der Reihenfolge der Leiste.</summary>
    public IReadOnlyList<ButtonBase> OverflowItems =>
        Children.OfType<ButtonBase>().Where(b => _hidden.Contains(b)).ToList();

    private static bool IsShown(UIElement element) => element.Visibility != Visibility.Collapsed;
    private static bool IsSeparator(UIElement element) => element is not ButtonBase && GetRole(element) == ToolbarItemRole.Action;
    private static bool IsCompactable(UIElement element) => element is ButtonBase && GetRole(element) == ToolbarItemRole.Action;

    protected override Size MeasureOverride(Size available)
    {
        var height = double.IsInfinity(available.Height) ? double.PositiveInfinity : available.Height;
        var items = Children.OfType<UIElement>().ToList();
        var overflowButton = items.FirstOrDefault(i => GetRole(i) == ToolbarItemRole.Overflow);
        var content = items.Where(i => i != overflowButton).ToList();

        double Width(UIElement element, bool compact)
        {
            if (!IsShown(element))
                return 0;
            var cache = compact && IsCompactable(element) ? _compact : _full;
            if (!cache.TryGetValue(element, out var size))
            {
                SetCompact(element, compact && IsCompactable(element));
                element.Measure(new Size(double.PositiveInfinity, height));
                size = cache[element] = element.DesiredSize;
            }
            return size.Width;
        }
        var hidden = new HashSet<UIElement>();
        var compacted = new HashSet<UIElement>();
        double Sum() => content.Where(e => !hidden.Contains(e)).Sum(e => Width(e, compacted.Contains(e)));

        // Stufe 1: alles voll. Stufe 2: von hinten so viele Aktionen wie nötig nur als Symbol. Stufe 3: von hinten ins Menü.
        var actions = content.Where(e => IsCompactable(e) && IsShown(e)).Reverse().ToList();
        var mode = ToolbarMode.Full;
        if (Sum() > available.Width)
        {
            mode = ToolbarMode.Compact;
            foreach (var action in actions)
            {
                compacted.Add(action);
                if (Sum() <= available.Width)
                    break;
            }
            if (Sum() > available.Width)
            {
                mode = ToolbarMode.Overflow;
                var room = available.Width - (overflowButton is null ? 0 : Width(overflowButton, false));
                foreach (var action in actions)
                {
                    hidden.Add(action);
                    HideTrailingSeparators(content, hidden);
                    if (Sum() <= room)
                        break;
                }
            }
        }

        // Endgültig messen (Arrange braucht die aktuelle Messung) und die Breiten im Zwischenspeicher nachführen.
        _hidden.Clear();
        _hidden.UnionWith(hidden);
        _overflowShown = mode == ToolbarMode.Overflow && overflowButton is not null;
        Mode = mode;
        var total = new Size();
        foreach (var element in items)
        {
            if (IsCompactable(element))
                SetCompact(element, compacted.Contains(element));
            element.Measure(new Size(double.PositiveInfinity, height));
            if (IsShown(element) && element != overflowButton)
                (compacted.Contains(element) ? _compact : _full)[element] = element.DesiredSize;
            if (!IsShown(element) || hidden.Contains(element) || (element == overflowButton && !_overflowShown))
                continue;
            total.Width += element.DesiredSize.Width;
            total.Height = Math.Max(total.Height, element.DesiredSize.Height);
        }
        return new Size(Math.Min(total.Width, available.Width), total.Height);
    }

    /// <summary>
    /// Schaltet die Stufe eines Knopfs um. Die Beschriftung wird dadurch neu gemessen, Knopf und Inhalt gelten aber noch als
    /// gemessen (der LayoutManager würde das erst nach dieser Messung nachholen) – deshalb den Teilbaum für ungültig erklären.
    /// </summary>
    private static void SetCompact(UIElement element, bool compact)
    {
        if (GetIsCompact(element) == compact)
            return;
        SetIsCompact(element, compact);
        Invalidate(element);
    }

    private static void Invalidate(DependencyObject element)
    {
        if (element is UIElement ui)
            ui.InvalidateMeasure();
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(element); i++)
            Invalidate(System.Windows.Media.VisualTreeHelper.GetChild(element, i));
    }

    /// <summary>Trennstriche am Ende (ohne sichtbaren Knopf dahinter) gehören nicht in die Leiste.</summary>
    private static void HideTrailingSeparators(List<UIElement> content, HashSet<UIElement> hidden)
    {
        for (var i = content.Count - 1; i >= 0; i--)
        {
            var element = content[i];
            if (!IsShown(element) || hidden.Contains(element))
                continue;
            if (!IsSeparator(element))
                return;
            hidden.Add(element);
        }
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var x = 0.0;
        foreach (UIElement element in Children)
        {
            var isOverflowButton = GetRole(element) == ToolbarItemRole.Overflow;
            var visible = IsShown(element) && !_hidden.Contains(element) && (!isOverflowButton || _overflowShown);
            SetPanelHidden(element, hide: IsShown(element) && !visible);
            if (!visible)
            {
                element.Arrange(new Rect(0, 0, 0, 0));
                continue;
            }
            var width = element.DesiredSize.Width;
            element.Arrange(new Rect(x, 0, width, finalSize.Height));
            x += width;
        }
        return finalSize;
    }

    /// <summary>
    /// Ausgelagerte Elemente: <see cref="Visibility.Hidden"/> statt nur ohne Größe angeordnet – so sind sie weder per Tab
    /// noch für Screenreader erreichbar. Hidden ändert die Messung nicht; „Collapsed“ kommt nur von der eigenen Bindung
    /// des Elements, und beim Wiedereinblenden wird diese neu ausgewertet (<c>InvalidateProperty</c>), nicht überschrieben.
    /// </summary>
    private void SetPanelHidden(UIElement element, bool hide)
    {
        if (hide && element.Visibility == Visibility.Visible)
        {
            element.SetCurrentValue(VisibilityProperty, Visibility.Hidden);
            _panelHidden.Add(element);
        }
        else if (!hide && _panelHidden.Remove(element))
        {
            element.InvalidateProperty(VisibilityProperty);
        }
    }

    private readonly HashSet<UIElement> _panelHidden = [];

    private void OnClick(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is not ButtonBase button || GetRole(button) != ToolbarItemRole.Overflow)
            return;
        var menu = BuildOverflowMenu();
        menu.PlacementTarget = button;
        menu.Placement = PlacementMode.Bottom;
        menu.IsOpen = true;
        e.Handled = true;
    }

    /// <summary>Menü des Knopfs „…“: die ausgelagerten Aktionen mit Symbol, Name, Befehl und Tooltip, Gruppen wie in der Leiste.</summary>
    internal ContextMenu BuildOverflowMenu()
    {
        var overflowButton = Children.OfType<UIElement>().FirstOrDefault(i => GetRole(i) == ToolbarItemRole.Overflow);
        var menu = new ContextMenu();
        if (overflowButton is not null)
            AutomationProperties.SetName(menu, AutomationProperties.GetName(overflowButton));
        var separatorPending = false;
        foreach (UIElement element in Children)
        {
            if (!_hidden.Contains(element) || !IsShown(element))
                continue;
            if (element is not ButtonBase button)
            {
                separatorPending = true;
                continue;
            }
            if (separatorPending && menu.Items.Count > 0)
                menu.Items.Add(new Separator());
            separatorPending = false;

            var item = new MenuItem
            {
                Header = AutomationProperties.GetName(button),
                Command = button.Command,
                CommandParameter = button.CommandParameter,
                CommandTarget = button.CommandTarget,
                ToolTip = button.ToolTip,
            };
            ToolTipService.SetShowOnDisabled(item, true);
            if (Icon(button) is { } icon)
            {
                var copy = new TextBlock { Text = icon.Text, FontFamily = icon.FontFamily, FontSize = icon.FontSize };
                if (icon.ReadLocalValue(TextBlock.ForegroundProperty) != DependencyProperty.UnsetValue)
                    copy.Foreground = icon.Foreground;
                item.Icon = copy;
            }
            menu.Items.Add(item);
        }
        return menu;
    }

    /// <summary>Das Symbol eines Knopfs: der erste Textblock seines Inhalts.</summary>
    private static TextBlock? Icon(ButtonBase button) => button.Content switch
    {
        TextBlock text => text,
        Panel panel => panel.Children.OfType<TextBlock>().FirstOrDefault(),
        _ => null,
    };
}
