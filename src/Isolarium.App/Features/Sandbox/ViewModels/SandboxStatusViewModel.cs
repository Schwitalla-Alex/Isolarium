using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Isolarium.App.Features.HyperV.Services;
using Isolarium.App.Resources;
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
        : Status.IsWindowOpen ? AppStrings.Sandbox_Status_Running
        : AppStrings.Sandbox_Status_RunningHidden;

    /// <summary>Hinweis, wenn das Fenster zu ist: Die Sandbox läuft dann im Hintergrund weiter.</summary>
    public string? HintText => Status.IsRunning && !Status.IsWindowOpen
        ? AppStrings.Sandbox_Status_Hint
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
            {
                Isolarium.Core.Localization.UiLanguage.FollowDefaults(); // Sprachwechsel auch in dieser Schleife übernehmen
                await RefreshAsync();
            }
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
        if (!_dialogs.Confirm(AppStrings.Sandbox_Stop_Title, AppStrings.Sandbox_Stop_Question,
                AppStrings.Shell_Sandbox_Stop, isDangerous: true))
            return;

        await RunAsync(id => _sandbox.StopAsync(id), AppStrings.Sandbox_Stop_Title);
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
            _dialogs.ShowError(title, SandboxEntryActions.WithDetails(ex));
        }
        finally
        {
            IsBusy = false;
        }

        await RefreshAsync();
    }
}
