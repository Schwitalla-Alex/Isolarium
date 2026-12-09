using System.ComponentModel;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using Isolarium.App.Features.Sandbox.ViewModels;

namespace Isolarium.App.Features.Sandbox.Views;

/// <summary>
/// Sandbox-Profil-Dialog (neu bzw. bearbeiten). Prüft neu, sobald Windows eine Gerätemeldung schickt (USB-Stick
/// eingesteckt/entfernt, Netzlaufwerk verbunden/getrennt), und zusätzlich alle 10 Sekunden im
/// Hintergrund (freier Arbeitsspeicher, laufende Sandbox, Netzlaufwerke).
/// </summary>
public partial class SandboxProfileWindow : Window
{
    private const int WmDeviceChange = 0x0219;
    private const int DbtDeviceArrival = 0x8000;
    private const int DbtDeviceRemoveComplete = 0x8004;
    private const int DbtDevNodesChanged = 0x0007;

    private readonly SandboxProfileViewModel _viewModel;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(10) };

    /// <summary>Gerätemeldungen kommen oft mehrfach – kurz sammeln, dann einmal prüfen.</summary>
    private readonly DispatcherTimer _deviceDebounce = new() { Interval = TimeSpan.FromMilliseconds(600) };

    private HwndSource? _source;

    public SandboxProfileWindow(SandboxProfileViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;
        viewModel.CloseRequested += (_, saved) => DialogResult = saved;

        _timer.Tick += (_, _) => _viewModel.OnTimer();
        _deviceDebounce.Tick += (_, _) =>
        {
            _deviceDebounce.Stop();
            _viewModel.OnDevicesChanged();
        };

        Loaded += async (_, _) =>
        {
            _timer.Start();
            if (!_viewModel.IsEditMode)
                NameBox.Focus();
            await _viewModel.InitializeAsync();
        };
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        _source = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        _source?.AddHook(WndProc);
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

    /// <summary>Während die Sandbox startet, darf das Fenster nicht geschlossen werden.</summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        if (_viewModel.IsStarting)
            e.Cancel = true;
        base.OnClosing(e);
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        _deviceDebounce.Stop();
        _source?.RemoveHook(WndProc);
        base.OnClosed(e);
    }
}
