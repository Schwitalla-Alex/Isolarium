using Isolarium.App.Features.HyperV.Services;
using Isolarium.App.Features.HyperV.ViewModels;
using Isolarium.App.Shell;
using Isolarium.Core.Services;
using Isolarium.Core.Validation;
using Isolarium.HyperV;
using Microsoft.Extensions.DependencyInjection;

namespace Isolarium.App.Features.HyperV;

public static class HyperVAreaRegistration
{
    /// <summary>Registriert die Übersicht (VMs, Sandbox-Profile, Abbilder) mit allen Diensten.</summary>
    public static IServiceCollection AddHyperVArea(this IServiceCollection services)
    {
        services.AddSingleton<IHyperVService, PowerShellHyperVService>();
        services.AddSingleton<IVmConsoleLauncher, VmConnectLauncher>();
        services.AddSingleton<NewVmRequestValidator>();
        services.AddSingleton<IHyperVDialogService, HyperVDialogService>();

        // Sandbox-Profile und Systemabbilder in der Übersicht (Dienste aus AddSandbox und AddSystemImage).
        services.AddSingleton<SandboxEntryActions>();
        services.AddSingleton<SystemImageEntryActions>();

        services.AddSingleton<HyperVAreaViewModel>();
        services.AddSingleton<IFeatureArea>(sp => sp.GetRequiredService<HyperVAreaViewModel>());
        return services;
    }
}
