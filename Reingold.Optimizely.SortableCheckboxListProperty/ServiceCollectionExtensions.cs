using EPiServer.Shell.Modules;
using Microsoft.Extensions.DependencyInjection;

namespace Reingold.Optimizely.SortableCheckboxListProperty;

public static class ServiceCollectionExtensions
{
    public const string ModuleName = "Reingold.Optimizely.SortableCheckboxListProperty";

    public static IServiceCollection AddSortableCheckboxListProperty(this IServiceCollection services)
    {
        services.Configure<ProtectedModuleOptions>(pm =>
        {
            if (!pm.Items.Any(i => i.Name.Equals(ModuleName, StringComparison.OrdinalIgnoreCase)))
            {
                pm.Items.Add(new ModuleDetails { Name = ModuleName, Assemblies = { ModuleName } });
            }
        });

        return services;
    }
}
