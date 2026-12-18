using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Data;
using System.Windows.Threading;
using Isolarium.App.Resources;
using Isolarium.App.Features.HyperV.ViewModels;

namespace Isolarium.App.Features.HyperV.Views;

/// <summary>
/// Übersicht. Öffnet das Menü „+ Neu“ und meldet Gerätemeldungen von Windows (Laufwerk
/// angeschlossen/getrennt) an das ViewModel, damit Abbild-Einträge sofort neu geprüft werden.
/// </summary>
public partial class HyperVView : UserControl
{
    private const int WmDeviceChange = 0x0219;
    private const int DbtDeviceArrival = 0x8000;
    private const int DbtDeviceRemoveComplete = 0x8004;
    private const int DbtDevNodesChanged = 0x0007;

    /// <summary>Gerätemeldungen kommen oft mehrfach – kurz sammeln, dann einmal prüfen.</summary>
    private readonly DispatcherTimer _deviceDebounce = new() { Interval = TimeSpan.FromMilliseconds(600) };

    private HwndSource? _source;

    public HyperVView()
    {
        InitializeComponent();
        InputBindings.Add(new KeyBinding { Key = Key.F5, Command = new RelayCommandProxy(() => (DataContext as HyperVAreaViewModel)?.RefreshCommand) });

        _deviceDebounce.Tick += (_, _) =>
        {
            _deviceDebounce.Stop();
            (DataContext as HyperVAreaViewModel)?.OnDevicesChanged();
        };
        Loaded += (_, _) =>
        {
            HookDeviceMessages();
            foreach (var column in EntryGrid.Columns)
                _designMinWidths[column] = column.MinWidth;
            UpdateColumns();
        };
        Unloaded += (_, _) => UnhookDeviceMessages();
        EntryGrid.SizeChanged += (_, _) => ScheduleColumnUpdate();
        ((System.Collections.Specialized.INotifyCollectionChanged)EntryGrid.Items).CollectionChanged += (_, _) => ScheduleColumnUpdate();
        DataContextChanged += (_, e) =>
        {
            if (e.OldValue is System.ComponentModel.INotifyPropertyChanged old)
                old.PropertyChanged -= OnViewModelPropertyChanged;
            if (e.NewValue is System.ComponentModel.INotifyPropertyChanged now)
                now.PropertyChanged += OnViewModelPropertyChanged;
        };
    }

    /// <summary>
    /// Spaltenbreiten der Übersicht: Jede Spalte ist mindestens so breit wie ihre Überschrift in der aktuellen Sprache
    /// (sonst drückte die Liste „Gen.“ und „CPUs“ auf 20 Pixel zusammen). Reicht der Platz nicht, fallen statt eines
    /// waagrechten Bildlaufs die weniger wichtigen Zahlenspalten weg (Reihenfolge in <see cref="HideOrder"/>); ihre Werte
    /// stehen weiter in den Details der Auswahl. Die Spalte mit den Knöpfen für fehlende Abbilder erscheint nur, wenn ein
    /// Eintrag sie braucht.
    /// </summary>
    private void UpdateColumns()
    {
        _columnsPending = false;
        if (!IsLoaded || EntryGrid.ActualWidth <= 0)
            return;
        var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        var headerFace = new Typeface(EntryGrid.FontFamily, FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
        var cellFace = new Typeface(EntryGrid.FontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
        double Measure(string text, Typeface face) =>
            Math.Ceiling(new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection, face, EntryGrid.FontSize, Brushes.Black, dpi)
                .WidthIncludingTrailingWhitespace);

        var entries = EntryGrid.Items.OfType<EntryItemViewModel>().ToList();
        var needsButtons = entries.OfType<SystemImageItemViewModel>().Any(i => i.IsFileMissing);
        var demands = new List<ColumnDemand>();
        foreach (var column in EntryGrid.Columns)
        {
            var header = column.Header as string ?? "";
            var headerWidth = header.Length > 0 ? Measure(header, headerFace) + HeaderExtraWidth : 0;
            column.MinWidth = Math.Max(_designMinWidths.GetValueOrDefault(column), headerWidth);
            // Typ: nach dem längsten Typnamen der Sprache, nicht nur den angezeigten Einträgen – sonst stieß z. B.
            // japanisch „サンドボックス“ an den Namen, wenn die Sandbox erst nach dem ersten Anordnen dazukam.
            if (column.SortMemberPath == "Kind")
                column.MinWidth = Math.Max(column.MinWidth, KindColumnMinWidth(text => Measure(text, cellFace)));
            double width;
            if (header.Length == 0)
                width = needsButtons ? column.Width.DisplayValue : 0;
            else if (column is DataGridTextColumn { Binding: Binding { Path.Path: { } path } })
            {
                var widest = entries.Select(e => e.GetType().GetProperty(path)?.GetValue(e) as string)
                    .Where(v => !string.IsNullOrEmpty(v)).Select(v => Measure(v!, cellFace) + CellExtraWidth).DefaultIfEmpty(0).Max();
                width = Math.Max(column.MinWidth, widest);
            }
            else if (column.SortMemberPath == "Kind")
                width = Math.Max(column.MinWidth, entries.Select(e => Measure(e.KindText, cellFace) + KindIconWidth + CellExtraWidth).DefaultIfEmpty(0).Max());
            else
                width = column.MinWidth;
            demands.Add(new ColumnDemand(width, HideOrder.TryGetValue(header, out var order) ? order : null));
        }

        // Platz ohne senkrechte Bildlaufleiste und Rahmen
        var available = EntryGrid.ActualWidth - SystemParameters.VerticalScrollBarWidth - 4;
        var hidden = ColumnFit.Hidden(available, demands);
        for (var i = 0; i < EntryGrid.Columns.Count; i++)
        {
            var column = EntryGrid.Columns[i];
            var visible = !hidden.Contains(i) && (column.Header is not "" || needsButtons);
            column.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    /// <summary>Mindestbreite der Spalte „Typ“: längster der drei Typnamen der aktuellen Sprache samt Symbol und Innenabstand.</summary>
    public static double KindColumnMinWidth(Func<string, double> measure) =>
        new[] { AppStrings.Entry_Kind_Vm, AppStrings.Entry_Kind_Sandbox, AppStrings.Entry_Kind_Image }
            .Max(measure) + KindIconWidth + CellExtraWidth;

    /// <summary>Spalten neu anpassen, gesammelt einmal je Durchlauf der Oberfläche.</summary>
    private void ScheduleColumnUpdate()
    {
        if (_columnsPending)
            return;
        _columnsPending = true;
        Dispatcher.BeginInvoke(UpdateColumns, DispatcherPriority.Background);
    }

    private bool _columnsPending;
    private readonly Dictionary<DataGridColumn, double> _designMinWidths = [];

    /// <summary>Reihenfolge, in der Spalten bei Platzmangel wegfallen (kleinste Zahl zuerst); als Eigenschaft, weil die Überschriften der Sprache folgen.</summary>
    private static Dictionary<string, int> HideOrder => new()
    {
        [AppStrings.Overview_Column_Generation] = 1,
        [AppStrings.Overview_Column_CpuLoad] = 2,
        [AppStrings.Overview_Column_Cpus] = 3,
        [AppStrings.Overview_Column_Uptime] = 4,
        [AppStrings.Overview_Column_Memory] = 5,
    };

    /// <summary>Innenabstand der Spaltenüberschrift und Platz für den Sortierpfeil.</summary>
    private const double HeaderExtraWidth = 30;

    /// <summary>Innenabstand einer Zelle.</summary>
    private const double CellExtraWidth = 16;

    /// <summary>Symbol vor dem Typ samt Abstand.</summary>
    private const double KindIconWidth = 20;

    /// <summary>Nach jeder Aktualisierung können Werte breiter geworden sein (Laufzeit, Auslastung).</summary>
    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => ScheduleColumnUpdate();

    /// <summary>„+ Neu ▾“: Menü unter dem Button öffnen (auch per Tastatur mit Enter oder Leertaste).</summary>
    private void OnHelpButtonClick(object sender, RoutedEventArgs e)
    {
        HelpMenu.PlacementTarget = HelpButton;
        HelpMenu.Placement = PlacementMode.Bottom;
        HelpMenu.IsOpen = true;
    }

    private void OnNewButtonClick(object sender, RoutedEventArgs e)
    {
        NewMenu.PlacementTarget = NewButton;
        NewMenu.Placement = PlacementMode.Bottom;
        NewMenu.IsOpen = true;
    }

    /// <summary>Doppelklick: VM-Konsole bzw. Fenster der laufenden Sandbox öffnen, Sandbox-Profil sonst bearbeiten.</summary>
    private void OnGridDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is not DependencyObject source
            || ItemsControl.ContainerFromElement(EntryGrid, source) is not DataGridRow
            || DataContext is not HyperVAreaViewModel vm)
            return;

        if (vm.ConnectCommand.CanExecute(null))
            vm.ConnectCommand.Execute(null);
        else if (vm.IsSandboxSelected && vm.EditCommand.CanExecute(null))
            vm.EditCommand.Execute(null);
    }

    private void HookDeviceMessages()
    {
        if (_source is not null || Window.GetWindow(this) is not { } window)
            return;
        _source = HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);
        _source?.AddHook(WndProc);
    }

    private void UnhookDeviceMessages()
    {
        _deviceDebounce.Stop();
        _source?.RemoveHook(WndProc);
        _source = null;
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmDeviceChange && (int)wParam is DbtDeviceArrival or DbtDeviceRemoveComplete or DbtDevNodesChanged)
        {
            _deviceDebounce.Stop();
            _deviceDebounce.Start();
        }

        return IntPtr.Zero;
    }

    /// <summary>Leitet einen Befehl an den Befehl des aktuellen ViewModels weiter.</summary>
    private sealed class RelayCommandProxy(Func<ICommand?> target) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter)
        {
            if (target() is { } command && command.CanExecute(parameter))
                command.Execute(parameter);
        }
    }
}
