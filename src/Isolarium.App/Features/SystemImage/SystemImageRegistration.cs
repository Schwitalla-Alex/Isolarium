using System.IO;
using Isolarium.App.Features.SystemImage.Services;
using Isolarium.App.Features.SystemImage.ViewModels;
using Isolarium.SystemImage;
using Microsoft.Extensions.DependencyInjection;

namespace Isolarium.App.Features.SystemImage;

public static class SystemImageRegistration
{
    /// <summary>Registriert „Neues Systemabbild …“ (Menü „+ Neu“) und die Liste der Abbilder.</summary>
    public static IServiceCollection AddSystemImage(this IServiceCollection services)
    {
        services.AddSingleton<ISystemInfo, WindowsSystemInfo>();
        services.AddSingleton<IDisk2VhdLocator, Disk2VhdLocator>();
        services.AddSingleton<ISignatureVerifier, AuthenticodeVerifier>();
        services.AddSingleton<SystemImageChecker>();
        services.AddSingleton<IElevatedLauncher, UacElevatedLauncher>();
        services.AddSingleton<ISystemImageRunner>(sp => new SystemImageRunner(
            sp.GetRequiredService<IElevatedLauncher>(),
            // Der Hilfsprozess ist diese Anwendung selbst (Schalter --systemabbild-helfer).
            Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "Isolarium.exe"),
            global::Isolarium.Core.AppDataPaths.In("Systemabbild")));
        services.AddSingleton<ISystemImageShell, SystemImageShell>();

        // Liste der Abbilder im Hauptfenster (nur die Liste, die VHDX-Dateien bleiben unberührt).
        services.AddSingleton(_ => new SystemImageRegistry(SystemImageRegistry.DefaultFile));
        services.AddSingleton<PhysicalSystemImageFiles>();
        services.AddSingleton<ISystemImageFiles>(sp => sp.GetRequiredService<PhysicalSystemImageFiles>());
        services.AddSingleton<ISystemImageDialogService, SystemImageDialogService>();
        return services;
    }
}
