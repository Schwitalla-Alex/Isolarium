using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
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
            FitColumnsToHeaders();
        };
        Unloaded += (_, _) => UnhookDeviceMessages();
    }

    /// <summary>
    /// Jede Spalte mindestens so breit wie ihre Überschrift in der aktuellen Sprache (plus Rand und Sortierpfeil).
    /// Ohne Mindestbreite drückt die Liste bei wenig Platz die „Auto“-Spalten auf 20 Pixel zusammen („Gen.“, „CPUs“
    /// verschwanden, „Arbeitsspeicher“ wurde abgeschnitten); so scrollt sie stattdessen waagerecht.
    /// </summary>
    private void FitColumnsToHeaders()
    {
        var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        var typeface = new Typeface(EntryGrid.FontFamily, FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
        foreach (var column in EntryGrid.Columns)
        {
            if (column.Header is not string { Length: > 0 } header)
                continue;
            var text = new FormattedText(header, CultureInfo.CurrentUICulture, FlowDirection, typeface, EntryGrid.FontSize, Brushes.Black, dpi);
            column.MinWidth = Math.Max(column.MinWidth, Math.Ceiling(text.WidthIncludingTrailingWhitespace) + HeaderExtraWidth);
        }
    }

    /// <summary>Innenabstand der Spaltenüberschrift und Platz für den Sortierpfeil.</summary>
    private const double HeaderExtraWidth = 30;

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
