using Microsoft.EntityFrameworkCore;
using ProyectoConciliacion.Domain.Catalogs;

namespace ProyectoConciliacion.Infrastructure.Persistence.Seeding;

/// <summary>
/// Sample catalogs for local development: 3 zones, 9 branches and 6 accounts per branch.
/// Runs after migrations and does nothing if the catalogs already have data.
/// </summary>
internal static class CatalogSeeder
{
    private static readonly (string Zone, string[] Branches)[] Zones =
    [
        ("Zona Norte", ["Monterrey", "Saltillo", "Chihuahua"]),
        ("Zona Centro", ["Querétaro", "León", "Toluca"]),
        ("Zona Sur", ["Mérida", "Oaxaca", "Villahermosa"]),
    ];

    // Standard accounting accounts; every branch gets its own set.
    private static readonly string[] AccountNames =
    [
        "Caja",
        "Bancos",
        "Cartera de crédito",
        "Tarjetas por cobrar",
        "Ingresos por intereses",
        "Comisiones cobradas",
    ];

    public static void Seed(DbContext context)
    {
        var db = (ConciliacionDbContext)context;

        if (db.Departments.Any())
        {
            return;
        }

        db.Departments.AddRange(BuildCatalogs());
        db.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        var db = (ConciliacionDbContext)context;

        if (await db.Departments.AnyAsync(cancellationToken))
        {
            return;
        }

        db.Departments.AddRange(BuildCatalogs());
        await db.SaveChangesAsync(cancellationToken);
    }

    // Builds the whole tree in memory; EF Core inserts it in one SaveChanges (one transaction).
    private static List<Department> BuildCatalogs()
    {
        var departments = new List<Department>();

        foreach (var (zoneName, branchNames) in Zones)
        {
            var department = new Department(zoneName);

            foreach (var branchName in branchNames)
            {
                var branch = department.AddBranch(branchName);

                foreach (var accountName in AccountNames)
                {
                    branch.AddAccount(accountName);
                }
            }

            departments.Add(department);
        }

        return departments;
    }
}
