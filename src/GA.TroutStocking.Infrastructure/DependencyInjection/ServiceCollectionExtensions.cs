using GA.TroutStocking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GA.TroutStocking.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GaTroutDbContext>(options =>
        {
            var cs = configuration.GetConnectionString("GaTrout");
            options.UseSqlServer(cs);
        });

        RegisterByConvention(services, typeof(ServiceCollectionExtensions).Assembly, "Repository");

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        RegisterByConvention(services, typeof(GA.TroutStocking.Application.WeeklyTroutStockingService).Assembly, "Service");
        return services;
    }

    private static void RegisterByConvention(IServiceCollection services, System.Reflection.Assembly assembly, string suffix)
    {
        var types = assembly
            .GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false })
            .Where(t => t.Name.EndsWith(suffix, StringComparison.Ordinal))
            .OrderBy(t => t.FullName, StringComparer.Ordinal)
            .ToArray();

        foreach (var impl in types)
        {
            var serviceInterfaces = impl.GetInterfaces()
                .Where(i => i.Name == $"I{impl.Name}")
                .OrderBy(i => i.FullName, StringComparer.Ordinal)
                .ToArray();

            foreach (var iface in serviceInterfaces)
            {
                services.AddScoped(iface, impl);
            }
        }
    }
}