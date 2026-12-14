using System.ComponentModel;
using System.Windows;
using Isolarium.Setup.Core.ViewModels;

namespace Isolarium.Setup;

/// <summary>Installationsassistent. Nach einem Sprachwechsel baut <see cref="App"/> das Fenster neu auf.</summary>
public partial class SetupWindow : Window
{
    private readonly SetupWizardViewModel _vm;

    public SetupWindow(SetupWizardViewModel vm)
    {
        _vm = vm;
        InitializeComponent();
        DataContext = vm;
        WindowCulture.Apply(this);
        Loaded += (_, _) => NextButton.Focus();
    }

    /// <summary>Wird gerade durch ein neues Fenster ersetzt (Sprachwechsel) – dann nicht das Setup beenden.</summary>
    public bool IsBeingReplaced { get; set; }

    protected override void OnClosing(CancelEventArgs e)
    {
        // Während der Installation nicht schließen (das Paket würde halb entpackt liegen bleiben)
        if (!IsBeingReplaced && !_vm.CanClose)
            e.Cancel = true;
        base.OnClosing(e);
    }
}
