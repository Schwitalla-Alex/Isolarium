using System.ComponentModel;
using System.Windows;
using Isolarium.App.Features.HyperV.ViewModels;

namespace Isolarium.App.Features.HyperV.Views;

public partial class NewVmWindow : Window
{
    private readonly NewVmViewModel _viewModel;

    public NewVmWindow(NewVmViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;
        viewModel.CloseRequested += (_, created) => DialogResult = created;
    }

    /// <summary>Während die VM angelegt wird, darf das Fenster nicht geschlossen werden.</summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        if (_viewModel.IsCreating)
            e.Cancel = true;
        base.OnClosing(e);
    }
}
