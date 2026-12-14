using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;
using Isolarium.Setup.Core.ViewModels;

namespace Isolarium.Setup;

/// <summary>Deinstallation (Aufruf über „Apps“: Isolarium.Setup.exe --uninstall).</summary>
public partial class UninstallWindow : Window
{
    private readonly UninstallViewModel _vm;

    public UninstallWindow(UninstallViewModel vm)
    {
        _vm = vm;
        InitializeComponent();
        DataContext = vm;
        WindowCulture.Apply(this);
        Loaded += (_, _) => UninstallButton.Focus();
        vm.PropertyChanged += OnViewModelChanged;
    }

    /// <summary>Die Sicherheitsabfrage steht unten im Fenster: ins Bild holen und den Knopf „Löschen“ fokussieren.</summary>
    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(UninstallViewModel.IsDeleteConfirmationVisible) || !_vm.IsDeleteConfirmationVisible)
            return;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            Scroller.ScrollToEnd();
            ConfirmDeleteButton.Focus();
        });
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_vm.CanCloseWindow)
            e.Cancel = true;
        base.OnClosing(e);
    }
}
