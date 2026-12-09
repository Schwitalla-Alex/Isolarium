using System.Windows;

namespace Isolarium.App.Features.HyperV.Views;

/// <summary>Sicherheitsabfrage beim Löschen einer VM. Festplatten werden nur auf ausdrücklichen Wunsch gelöscht.</summary>
public partial class DeleteVmWindow : Window
{
    public DeleteVmWindow(string vmName, bool isRunning, IReadOnlyList<string> diskFiles)
    {
        InitializeComponent();

        HeadingText.Text = $"Soll die VM „{vmName}“ gelöscht werden?";
        RunningWarning.Visibility = isRunning ? Visibility.Visible : Visibility.Collapsed;

        DiskList.ItemsSource = diskFiles;
        DeleteDisksBox.IsChecked = false; // Standard: Festplatten bleiben erhalten
        if (diskFiles.Count == 0)
        {
            DeleteDisksBox.IsEnabled = false;
            DiskList.Visibility = Visibility.Collapsed;
            DisksHint.Text = "Die VM hat keine virtuellen Festplatten.";
        }
        UpdateHint();
    }

    public bool DeleteDiskFiles => DeleteDisksBox.IsChecked == true;

    private void OnDeleteDisksChanged(object sender, RoutedEventArgs e) => UpdateHint();

    private void UpdateHint()
    {
        if (DiskList.Items.Count == 0)
            return;

        DiskList.Opacity = DeleteDiskFiles ? 1.0 : 0.6;
        DisksHint.Text = DeleteDiskFiles
            ? "Diese Dateien werden endgültig gelöscht (nicht in den Papierkorb):"
            : "Diese Dateien bleiben erhalten und können später wieder verwendet werden:";
        DeleteButton.Content = DeleteDiskFiles ? "VM und Festplatten löschen" : "VM löschen";
    }

    private void OnDeleteClick(object sender, RoutedEventArgs e) => DialogResult = true;
}
