using EPiServer.Shell.Modules;
using Microsoft.Extensions.DependencyInjection;

namespace Reingold.Optimizely.SortableCheckboxListProperty;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSortableCheckboxListProperty(this IServiceCollection services)
    {
        services.Configure<ProtectedModuleOptions>(pm =>
        {
            if (!pm.Items.Any(i => i.Name.Equals(Constants.ModuleName, StringComparison.OrdinalIgnoreCase)))
            {
                pm.Items.Add(new ModuleDetails { Name = Constants.ModuleName, Assemblies = { Constants.ModuleName } });
            }
        });

        return services;
    }
}
