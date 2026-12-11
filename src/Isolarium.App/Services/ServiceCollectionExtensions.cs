using Isolarium.App.Features.Help;
using Isolarium.App.Features.HyperV;
using Isolarium.App.Features.Migration;
using Isolarium.App.Features.Sandbox;
using Isolarium.App.Features.SystemImage;
using Isolarium.App.Shell;
using Isolarium.Core.Services;
using Isolarium.HyperV;
using Microsoft.Extensions.DependencyInjection;

namespace Isolarium.App.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registriert alle Dienste der Anwendung. Jeder Bereich (Hyper-V, später Windows Sandbox)
    /// meldet sich als <see cref="IFeatureArea"/> an und erscheint dann in der Navigation.
    /// </summary>
    public static IServiceCollection AddIsolarium(this IServiceCollection services)
    {
        // Gemeinsame Dienste
        services.AddSingleton<IPrivilegeService, WindowsPrivilegeService>();
        services.AddSingleton<IFileSystem, PhysicalFileSystem>();
        services.AddSingleton<IDialogService, DialogService>();
#if DEBUG
        // Prüfbau: Testzugang ohne Windows-Dateidialog (ISOLARIUM_TEST_PICK_FILE / ..._FOLDER, nur Pfade unter %TEMP%)
        if (TestFilePickerService.FromEnvironment() is { } testPicker)
            services.AddSingleton<IFilePickerService>(testPicker);
        else
#endif
        services.AddSingleton<IFilePickerService, FilePickerService>();
        services.AddHelp();

        // Hauptfenster
        services.AddSingleton<MainWindowViewModel>();
        // Transient: Nach einem Sprachwechsel baut die App das Fenster neu auf (gleiches ViewModel).
        services.AddTransient<MainWindow>();

        // Bereiche
        services.AddHyperVArea();

        // Werkzeuge im Hauptfenster
        services.AddSandbox();
        services.AddSystemImage();
        services.AddMigration();

        return services;
    }
}
