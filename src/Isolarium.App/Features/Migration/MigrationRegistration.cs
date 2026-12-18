using Isolarium.App.Features.Migration.Services;
using Isolarium.Migration;
using Microsoft.Extensions.DependencyInjection;

namespace Isolarium.App.Features.Migration;

public static class MigrationRegistration
{
    /// <summary>Registriert „Hyper-V-Export importieren“ und „Von VirtualBox/VMware übernehmen“ (Menü „+ Neu“).</summary>
    public static IServiceCollection AddMigration(this IServiceCollection services)
    {
        services.AddSingleton<IToolRunner, ToolRunner>();
        services.AddSingleton<IQemuImgLocator, QemuImgLocator>(_ => new QemuImgLocator());
        services.AddSingleton<IForeignVmProbe, ForeignVmProbe>();
        services.AddSingleton(sp => new ForeignVmAnalyzer(sp.GetRequiredService<IToolRunner>(), ForeignVmAnalyzer.DefaultTempRoot));
        services.AddSingleton<IAsciiPathBridge>(_ => new AsciiPathBridge());
        services.AddSingleton<DiskConversionRunner>();
        services.AddSingleton<IMigrationDialogService, MigrationDialogService>();
        return services;
    }
}
