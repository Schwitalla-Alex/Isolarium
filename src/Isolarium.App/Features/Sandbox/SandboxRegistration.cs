using Isolarium.App.Features.Sandbox.Services;
using Isolarium.App.Features.Sandbox.ViewModels;
using Isolarium.Sandbox;
using Microsoft.Extensions.DependencyInjection;

namespace Isolarium.App.Features.Sandbox;

public static class SandboxRegistration
{
    /// <summary>
    /// Registriert die Windows Sandbox. Sie ist kein eigener Bereich, sondern erscheint als Button
    /// neben „Neue VM“ und mit ihrem Zustand in der Statusleiste des Hauptfensters.
    /// </summary>
    public static IServiceCollection AddSandbox(this IServiceCollection services)
    {
        services.AddSingleton<IProcessRunner, ProcessRunner>();
        services.AddSingleton<ISandboxService, WsbSandboxService>();

        // Prüfungen vor dem Start (Laufwerke, Geräte, Richtlinien, Speicher) und Profile.
        services.AddSingleton<IDriveInfoProvider, WindowsDriveInfoProvider>();
        services.AddSingleton<IDeviceInfoProvider, WindowsDeviceInfoProvider>();
        services.AddSingleton<ISandboxPolicyReader, RegistrySandboxPolicyReader>();
        services.AddSingleton<IMemoryInfo, WindowsMemoryInfo>();
        services.AddSingleton<IPathProbe, PhysicalPathProbe>();
        services.AddSingleton(sp => new SandboxEnvironmentProbe(
            sp.GetRequiredService<ISandboxService>(), sp.GetRequiredService<IDriveInfoProvider>(),
            sp.GetRequiredService<IDeviceInfoProvider>(), sp.GetRequiredService<ISandboxPolicyReader>(),
            sp.GetRequiredService<IMemoryInfo>(), sp.GetRequiredService<IPathProbe>()));
        services.AddSingleton(_ => new SandboxProfileStore(SandboxProfileStore.DefaultFolder));
        services.AddSingleton(_ => new SandboxRunRegistry(SandboxRunRegistry.DefaultFile));

        services.AddSingleton<ISandboxProfileDialogs, SandboxProfileDialogs>();
        services.AddSingleton<ISandboxDialogService, SandboxDialogService>();
        services.AddSingleton<SandboxStatusViewModel>();
        return services;
    }
}
