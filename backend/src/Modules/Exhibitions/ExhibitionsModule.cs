using ExhibitionPlatform.Modules.Exhibitions.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExhibitionPlatform.Modules.Exhibitions;

public static class ExhibitionsModule
{
    public static IServiceCollection AddExhibitionsModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ExhibitionsDbContext>(opts =>
            opts.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsql => npgsql.MigrationsAssembly(
                    typeof(ExhibitionsDbContext).Assembly.GetName().Name)));

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ExhibitionsModule).Assembly));

        // Repositories registered as tasks are implemented

        return services;
    }
}
