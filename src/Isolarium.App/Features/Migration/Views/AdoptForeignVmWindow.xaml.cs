using System.ComponentModel;
using System.Windows;
using Isolarium.App.Features.Migration.ViewModels;

namespace Isolarium.App.Features.Migration.Views;

/// <summary>Dialog „Von VirtualBox/VMware übernehmen“.</summary>
public partial class AdoptForeignVmWindow : Window
{
    private readonly AdoptForeignVmViewModel _viewModel;
    private bool _closeAllowed;

    public AdoptForeignVmWindow(AdoptForeignVmViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;
        viewModel.CloseRequested += (_, result) =>
        {
            _closeAllowed = true;
            DialogResult = result;
        };
        Loaded += async (_, _) => await viewModel.LoadAsync();
        Closed += (_, _) => viewModel.Dispose();
    }

    /// <summary>Während der Umwandlung erst nachfragen und abbrechen – das Fenster bleibt bis zum Ende des Abbruchs offen.</summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_closeAllowed && !_viewModel.CanClose())
            e.Cancel = true;
        base.OnClosing(e);
    }
}
