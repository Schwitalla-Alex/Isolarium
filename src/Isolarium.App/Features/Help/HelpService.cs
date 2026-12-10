using System.Globalization;
using System.Windows;
using Isolarium.App.Features.Help.ViewModels;
using Isolarium.App.Features.Help.Views;
using Isolarium.App.Resources;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Core.Support;
using Microsoft.Extensions.DependencyInjection;

namespace Isolarium.App.Features.Help;

/// <summary>Einträge des Menüs „Hilfe“ in der Aktionsleiste.</summary>
public interface IHelpService
{
    /// <summary>Gibt es einen Spendenweg? Sonst bleibt „Isolarium unterstützen“ ausgeblendet.</summary>
    bool CanSupport { get; }

    void ShowAbout();

    /// <summary>Öffnet ein neues GitHub-Issue (Vorlage translation.yml) mit Sprache und Version.</summary>
    void ReportTranslation();

    void ShowSupport();
}

public sealed class HelpService(IExternalLinkOpener linkOpener, IDialogService dialogs) : IHelpService
{
    public bool CanSupport => DonationOptions.Current.HasAny;

    public void ShowAbout() => Show(new AboutWindow(linkOpener));

    public void ReportTranslation()
    {
        var url = AppInfo.TranslationIssueUrl(CultureInfo.CurrentUICulture.Name);
        if (!linkOpener.OpenUrl(url))
            dialogs.ShowError(AppStrings.Help_ReportTranslation, AppStrings.Help_OpenFailed + "\n\n" + url);
    }

    public void ShowSupport()
    {
        if (CanSupport)
            Show(new SupportWindow(new SupportViewModel(DonationOptions.Current, linkOpener)));
    }

    private static void Show(Window window)
    {
        window.Owner = DialogService.Owner is { IsVisible: true } owner ? owner : null;
        if (window.Owner is null)
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        window.ShowDialog();
    }
}

public static class HelpServiceCollectionExtensions
{
    public static IServiceCollection AddHelp(this IServiceCollection services)
    {
        services.AddSingleton<IExternalLinkOpener, ExternalLinkOpener>();
        services.AddSingleton<IHelpService, HelpService>();
        return services;
    }
}
