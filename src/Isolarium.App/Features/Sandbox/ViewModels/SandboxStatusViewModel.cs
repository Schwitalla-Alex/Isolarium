using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Sandbox;

namespace Isolarium.App.Features.Sandbox.ViewModels;

/// <summary>
/// Windows Sandbox im Hauptfenster: Anzeige in der Statusleiste, ob gerade eine Sandbox läuft
/// (mit "Fenster öffnen" und "Beenden"). Die Übersicht liest den Zustand von hier.
/// </summary>
public sealed partial class SandboxStatusViewModel : ObservableObject, IDisposable
{
    private readonly ISandboxService _sandbox;
    private readonly IDialogService _dialogs;
    private CancellationTokenSource? _monitor;
    private int _refreshRunning;

    public SandboxStatusViewModel(ISandboxService sandbox, IDialogService dialogs)
    {
        _sandbox = sandbox;
        _dialogs = dialogs;
    }

    /// <summary>Abstand der Statusabfrage.</summary>
    public TimeSpan RefreshInterval { get; init; } = TimeSpan.FromSeconds(4);

    public bool IsAvailable => _sandbox.Availability != SandboxAvailability.NotInstalled;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText), nameof(HintText), nameof(CanReopenWindow))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand), nameof(OpenWindowCommand))]
    public partial SandboxStatus Status { get; private set; } = SandboxStatus.NotRunning;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StopCommand), nameof(OpenWindowCommand))]
    public partial bool IsBusy { get; private set; }

    public string StatusText => !Status.IsRunning ? ""
        : Status.IsWindowOpen ? "Windows Sandbox läuft"
        : "Windows Sandbox läuft im Hintergrund weiter – Fenster geschlossen";

    /// <summary>Hinweis, wenn das Fenster zu ist: Die Sandbox läuft dann im Hintergrund weiter.</summary>
    public string? HintText => Status.IsRunning && !Status.IsWindowOpen
        ? "Das Schließen des Fensters beendet die Sandbox nicht – sie läuft im Hintergrund weiter und belegt Arbeitsspeicher. Zum Beenden „Beenden“ wählen."
        : null;

    public bool CanReopenWindow => Status.IsRunning && !Status.IsWindowOpen && Status.Id is not null;

    /// <summary>Startet die regelmäßige Statusabfrage.</summary>
    public void StartMonitoring()
    {
        if (_monitor is not null || !IsAvailable)
            return;
        _monitor = new CancellationTokenSource();
        _ = MonitorAsync(_monitor.Token);
    }

    public void Dispose()
    {
        _monitor?.Cancel();
        _monitor?.Dispose();
        _monitor = null;
    }

    private async Task MonitorAsync(CancellationToken token)
    {
        await RefreshAsync();
        using var timer = new PeriodicTimer(RefreshInterval);
        try
        {
            while (await timer.WaitForNextTickAsync(token))
                await RefreshAsync();
        }
        catch (OperationCanceledException)
        {
            // App wird beendet.
        }
    }

    /// <summary>Fragt den Zustand ab. Fehler hier stören nicht (Anzeige bleibt beim letzten Stand).</summary>
    public async Task RefreshAsync()
    {
        if (Interlocked.Exchange(ref _refreshRunning, 1) == 1)
            return;
        try
        {
            Status = await _sandbox.GetStatusAsync();
        }
        catch (HyperVException)
        {
            // z. B. wsb.exe kurz nicht erreichbar – beim nächsten Mal erneut versuchen.
        }
        finally
        {
            Volatile.Write(ref _refreshRunning, 0);
        }
    }

    [RelayCommand(CanExecute = nameof(CanStop))]
    private async Task StopAsync()
    {
        if (!_dialogs.Confirm("Sandbox beenden",
                "Die Windows Sandbox wird beendet. Alle Programme und Änderungen in der Sandbox gehen dabei verloren.\n\n" +
                "Der freigegebene Ordner auf diesem Rechner bleibt erhalten.",
                "Beenden", isDangerous: true))
            return;

        await RunAsync(id => _sandbox.StopAsync(id), "Sandbox beenden");
    }

    private bool CanStop() => !IsBusy && Status.IsRunning && Status.Id is not null;

    [RelayCommand(CanExecute = nameof(CanOpenWindow))]
    private Task OpenWindowAsync() => RunAsync(id => _sandbox.ConnectAsync(id), "Windows Sandbox");

    private bool CanOpenWindow() => !IsBusy && CanReopenWindow;

    private async Task RunAsync(Func<string, Task> action, string title)
    {
        if (Status.Id is not { } id)
            return;
        IsBusy = true;
        try
        {
            await action(id);
        }
        catch (HyperVException ex)
        {
            _dialogs.ShowError(title, ex.Message + (ex.TechnicalDetails is { } d ? "\n\nDetails:\n" + d : ""));
        }
        finally
        {
            IsBusy = false;
        }

        await RefreshAsync();
    }
}
