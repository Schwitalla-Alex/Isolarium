using System.Collections.ObjectModel;
using System.Security.Principal;
using CommunityToolkit.Mvvm.ComponentModel;
using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.Core;
using Isolarium.Core.Services;

namespace Isolarium.App.Shell;

/// <summary>ViewModel des Hauptfensters: Navigation zwischen den Bereichen.</summary>
public sealed partial class MainWindowViewModel : ObservableObject
{
    public MainWindowViewModel(IEnumerable<IFeatureArea> areas, IPrivilegeService privileges, SandboxStatusViewModel sandbox,
        DisplayIdentity? identity = null)
    {
        Sandbox = sandbox;
        sandbox.StartMonitoring();

        Areas = new ObservableCollection<IFeatureArea>(areas.OrderBy(a => a.Order));

        var status = privileges.GetStatus();
        var role = status.IsElevated ? "Administrator"
            : status.IsHyperVAdministrator ? "Hyper-V-Administrator"
            : "ohne Hyper-V-Rechte";
        UserText = $"{(identity ?? DisplayIdentity.Real).UserName(WindowsIdentity.GetCurrent().Name)} · {role}";

        SelectedArea = Areas.FirstOrDefault();
    }

    public ObservableCollection<IFeatureArea> Areas { get; }

    /// <summary>Windows Sandbox: Zustand in der Statusleiste.</summary>
    public SandboxStatusViewModel Sandbox { get; }

    public string UserText { get; }

    /// <summary>Die Navigation wird erst eingeblendet, wenn es mehr als einen Bereich gibt.</summary>
    public bool ShowNavigation => Areas.Count > 1;

    [ObservableProperty]
    public partial IFeatureArea? SelectedArea { get; set; }

    partial void OnSelectedAreaChanged(IFeatureArea? oldValue, IFeatureArea? newValue)
    {
        oldValue?.Deactivate();
        _ = newValue?.ActivateAsync();
    }
}
