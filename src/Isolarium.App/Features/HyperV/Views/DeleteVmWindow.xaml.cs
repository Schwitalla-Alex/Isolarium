using System.Windows;
using Isolarium.App.Resources;
using Isolarium.Core.Localization;

namespace Isolarium.App.Features.HyperV.Views;

/// <summary>Sicherheitsabfrage beim Löschen einer VM. Festplatten werden nur auf ausdrücklichen Wunsch gelöscht.</summary>
public partial class DeleteVmWindow : Window
{
    public DeleteVmWindow(string vmName, bool isRunning, IReadOnlyList<string> diskFiles)
    {
        InitializeComponent();

        HeadingText.Text = Loc.Format(AppStrings.DeleteVm_Heading, ("name", vmName));
        RunningWarning.Visibility = isRunning ? Visibility.Visible : Visibility.Collapsed;

        DiskList.ItemsSource = diskFiles;
        DeleteDisksBox.IsChecked = false; // Standard: Festplatten bleiben erhalten
        if (diskFiles.Count == 0)
        {
            DeleteDisksBox.IsEnabled = false;
            DiskList.Visibility = Visibility.Collapsed;
            DisksHint.Text = AppStrings.DeleteVm_NoDisks;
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
            ? AppStrings.DeleteVm_HintDelete
            : AppStrings.DeleteVm_HintKeep;
        DeleteButton.Content = DeleteDiskFiles ? AppStrings.DeleteVm_DeleteVmAndDisks : AppStrings.DeleteVm_DeleteVm;
    }

    private void OnDeleteClick(object sender, RoutedEventArgs e) => DialogResult = true;
}
