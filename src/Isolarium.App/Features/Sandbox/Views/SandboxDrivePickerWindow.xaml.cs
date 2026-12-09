using System.Windows;
using System.Windows.Input;
using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.Sandbox;

namespace Isolarium.App.Features.Sandbox.Views;

/// <summary>Auswahl eines Laufwerks mit Typ, Bezeichnung und Größe.</summary>
public partial class SandboxDrivePickerWindow : Window
{
    public SandboxDrivePickerWindow(IReadOnlyList<DriveEntry> drives)
    {
        InitializeComponent();
        DriveList.ItemsSource = drives.Select(d => new DriveChoiceViewModel(d)).ToList();
        DriveList.SelectionChanged += (_, _) => OkButton.IsEnabled = DriveList.SelectedItem is not null;
        Loaded += (_, _) =>
        {
            if (DriveList.Items.Count > 0)
                DriveList.SelectedIndex = 0;
            DriveList.Focus();
        };
    }

    public DriveEntry? SelectedDrive => (DriveList.SelectedItem as DriveChoiceViewModel)?.Drive;

    private void OnOk(object sender, RoutedEventArgs e) => DialogResult = SelectedDrive is not null;

    private void OnDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (SelectedDrive is not null)
            DialogResult = true;
    }
}
