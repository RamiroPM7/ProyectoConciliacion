using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProyectoConciliacion.Infrastructure.Persistence;
using ProyectoConciliacion.Infrastructure.Persistence.Seeding;

namespace ProyectoConciliacion.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers everything the Infrastructure layer provides (today, the SQL Server database).
    /// The API calls this once at startup without knowing which database is behind it.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Conciliacion")
            ?? throw new InvalidOperationException("Connection string 'Conciliacion' is not configured.");

        // Only appsettings.Development.json turns this on, so sample data never reaches production.
        var seedSampleData = bool.TryParse(configuration["Database:SeedSampleData"], out var seed) && seed;

        services.AddDbContext<ConciliacionDbContext>(options =>
        {
            options.UseSqlServer(connectionString);

            if (seedSampleData)
            {
                // Runs after migrations are applied (dotnet ef database update or Database.Migrate).
                // Catalogs go first: the mappings point to them.
                options.UseSeeding((context, _) =>
                {
                    CatalogSeeder.Seed(context);
                    MappingSeeder.Seed(context);
                });
                options.UseAsyncSeeding(async (context, _, cancellationToken) =>
                {
                    await CatalogSeeder.SeedAsync(context, cancellationToken);
                    await MappingSeeder.SeedAsync(context, cancellationToken);
                });
            }
        });

        // /health reports Unhealthy when the database cannot be reached.
        services.AddHealthChecks()
            .AddDbContextCheck<ConciliacionDbContext>("database");

        return services;
    }
}
