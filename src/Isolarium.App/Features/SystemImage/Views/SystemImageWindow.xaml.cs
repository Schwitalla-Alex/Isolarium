using System.ComponentModel;
using System.Windows;
using Isolarium.App.Features.SystemImage.ViewModels;

namespace Isolarium.App.Features.SystemImage.Views;

public partial class SystemImageWindow : Window
{
    private readonly SystemImageViewModel _viewModel;

    public SystemImageWindow(SystemImageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;
        viewModel.CloseRequested += (_, _) => Close();
        Loaded += async (_, _) => await viewModel.RefreshChecksAsync();
    }

    /// <summary>Während Disk2vhd läuft, bleibt das Fenster offen (sonst ginge die Fortschrittsanzeige verloren).</summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_viewModel.CanClose())
            e.Cancel = true;
        base.OnClosing(e);
    }
}
