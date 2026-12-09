using System.Windows;
using Isolarium.App.Features.Sandbox.ViewModels;

namespace Isolarium.App.Features.Sandbox.Views;

/// <summary>Dialog „Vorhandenes Sandbox-Profil hinzufügen (.wsb)“.</summary>
public partial class AddSandboxProfileWindow : Window
{
    public AddSandboxProfileWindow(AddSandboxProfileViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += (_, result) => DialogResult = result;
        Loaded += async (_, _) =>
        {
            NameBox.Focus();
            NameBox.SelectAll();
            await viewModel.LoadAsync();
        };
    }
}
