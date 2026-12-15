using System.Diagnostics;
using System.Windows;
using Isolarium.App.Features.SystemImage.ViewModels;
using Isolarium.App.Features.SystemImage.Views;
using Isolarium.App.Resources;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Services;
using Isolarium.SystemImage;

namespace Isolarium.App.Features.SystemImage.Services;

/// <summary>Aufrufe nach außen (Browser, winget, Zwischenablage) – in Tests durch eine Attrappe ersetzt.</summary>
public interface ISystemImageShell
{
    void OpenUrl(string url);

    /// <summary>Startet „winget install“ in einem sichtbaren Konsolenfenster (der Benutzer bestätigt dort selbst).</summary>
    void StartWingetInstall(string packageId);

    void CopyToClipboard(string text);
}

public sealed class SystemImageShell : ISystemImageShell
{
    public void OpenUrl(string url) => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true })?.Dispose();

    public void StartWingetInstall(string packageId)
    {
        var startInfo = new ProcessStartInfo("cmd.exe") { UseShellExecute = true };
        // „/k“: Das Fenster bleibt offen, damit das Ergebnis lesbar ist. Lizenzbedingungen bestätigt der Benutzer selbst.
        startInfo.ArgumentList.Add("/k");
        startInfo.ArgumentList.Add($"winget install --id {packageId} --exact --source winget");
        try
        {
            Process.Start(startInfo)?.Dispose();
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            throw new HyperVException(AppStrings.SystemImage_WingetFailed, ex) { TechnicalDetails = ex.Message };
        }
    }

    public void CopyToClipboard(string text) => Clipboard.SetText(text);
}

/// <summary>Dialog „Systemabbild erstellen“.</summary>
public interface ISystemImageDialogService
{
    /// <summary>Zeigt den Dialog. Gibt die VHDX zurück, wenn daraus eine VM angelegt werden soll, sonst null.</summary>
    string? ShowDialog();
}

public sealed class SystemImageDialogService(
    SystemImageChecker checker,
    IDisk2VhdLocator locator,
    ISystemImageRunner runner,
    IFilePickerService filePicker,
    IDialogService dialogs,
    ISystemImageShell shell,
    SystemImageRegistry registry) : ISystemImageDialogService
{
    public string? ShowDialog()
    {
        var viewModel = new SystemImageViewModel(checker, locator, runner, filePicker, dialogs, shell, ScreenshotValues.Time(DateTime.Today), registry);
        var window = new SystemImageWindow(viewModel) { Owner = DialogService.Owner };
        window.ShowDialog();
        return viewModel.VmFromImagePath;
    }
}
