using System.IO;
using System.Reflection;
using System.Windows;
using Isolarium.Setup.Core;

namespace Isolarium.Setup;

/// <summary>Zeigt den eingebetteten Lizenztext (Apache 2.0) – ohne Internet.</summary>
public partial class LicenseWindow : Window
{
    public LicenseWindow()
    {
        InitializeComponent();
        WindowCulture.Apply(this);
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LICENSE.txt");
        LicenseText.Text = stream == null ? Isolarium.Core.AppInfo.LicenseUrl : new StreamReader(stream).ReadToEnd();
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();
}

/// <summary>Öffnet das Lizenzfenster über dem aktiven Setup-Fenster.</summary>
internal sealed class LicenseViewer : ILicenseViewer
{
    public void Show()
    {
        var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Application.Current.MainWindow;
        new LicenseWindow { Owner = owner }.ShowDialog();
    }
}

/// <summary>Ordnerauswahl über den Windows-Dialog.</summary>
internal sealed class FolderPicker : IFolderPicker
{
    public string? PickFolder(string? initialDirectory)
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog { Multiselect = false };
        if (!string.IsNullOrEmpty(initialDirectory))
            dialog.InitialDirectory = initialDirectory;
        return dialog.ShowDialog(Application.Current.MainWindow) == true ? dialog.FolderName : null;
    }
}
