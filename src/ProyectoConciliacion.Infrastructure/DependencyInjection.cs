using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProyectoConciliacion.Infrastructure.Persistence;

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

        services.AddDbContext<ConciliacionDbContext>(options =>
            options.UseSqlServer(connectionString));

        // /health reports Unhealthy when the database cannot be reached.
        services.AddHealthChecks()
            .AddDbContextCheck<ConciliacionDbContext>("database");

        return services;
    }
}
