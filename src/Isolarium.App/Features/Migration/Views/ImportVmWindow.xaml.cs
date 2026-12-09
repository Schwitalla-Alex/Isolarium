using System.ComponentModel;
using System.Windows;
using Isolarium.App.Features.Migration.ViewModels;

namespace Isolarium.App.Features.Migration.Views;

/// <summary>Dialog „Hyper-V-Export importieren“.</summary>
public partial class ImportVmWindow : Window
{
    private readonly ImportVmViewModel _viewModel;
    private bool _closeAllowed;

    public ImportVmWindow(ImportVmViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;
        viewModel.CloseRequested += (_, result) =>
        {
            _closeAllowed = true;
            DialogResult = result;
        };
        Loaded += async (_, _) => await viewModel.CompareAsync();
    }

    /// <summary>Während Import-VM läuft, bleibt das Fenster offen (der Import lässt sich nicht abbrechen).</summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_closeAllowed && _viewModel.IsImporting)
            e.Cancel = true;
        base.OnClosing(e);
    }
}
