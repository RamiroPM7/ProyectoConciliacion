using Microsoft.EntityFrameworkCore;
using ProyectoConciliacion.Domain;
using ProyectoConciliacion.Domain.Catalogs;
using ProyectoConciliacion.Domain.Mappings;

namespace ProyectoConciliacion.Infrastructure.Persistence.Seeding;

/// <summary>
/// Sample mappings for local development: the made-up code each external system uses for the sample catalogs.
/// Runs after <see cref="CatalogSeeder"/> and does nothing if any mapping already exists.
/// </summary>
internal static class MappingSeeder
{
    // A null code means the system does not use that item, so no mapping row is created.
    private sealed record Codes(string? Erp, string? Core, string? Cards);

    private static readonly Dictionary<string, Codes> DepartmentCodes = new()
    {
        ["Zona Norte"] = new("ZN", "1", "N"),
        ["Zona Centro"] = new("ZC", "2", "C"),
        ["Zona Sur"] = new("ZS", "3", "S"),
    };

    private static readonly Dictionary<string, Codes> BranchCodes = new()
    {
        ["Monterrey"] = new("MTY", "101", "C-MTY"),
        ["Saltillo"] = new("SAL", "102", "C-SAL"),
        ["Chihuahua"] = new("CHI", "103", "C-CHI"),
        ["Querétaro"] = new("QRO", "201", "C-QRO"),
        ["León"] = new("LEO", "202", "C-LEO"),
        ["Toluca"] = new("TOL", "203", "C-TOL"),
        ["Mérida"] = new("MID", "301", "C-MID"),
        ["Oaxaca"] = new("OAX", "302", "C-OAX"),
        ["Villahermosa"] = new("VHA", "303", "C-VHA"),
    };

    // The same codes repeat in every branch: account codes are numbered per branch.
    // The ERP has every account; Core and Cards only have their own.
    private static readonly Dictionary<string, Codes> AccountCodes = new()
    {
        ["Caja"] = new("1001", "1", null),
        ["Bancos"] = new("1002", "2", null),
        ["Cartera de crédito"] = new("1003", "3", null),
        ["Tarjetas por cobrar"] = new("1004", null, "A1"),
        ["Ingresos por intereses"] = new("1005", "4", null),
        ["Comisiones cobradas"] = new("1006", null, "A2"),
    };

    public static void Seed(DbContext context)
    {
        var db = (ConciliacionDbContext)context;

        if (db.DepartmentMappings.Any() || db.BranchMappings.Any() || db.AccountMappings.Any())
        {
            return;
        }

        db.AddRange(BuildMappings(CatalogsWithChildren(db).ToList()));
        db.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        var db = (ConciliacionDbContext)context;

        if (await db.DepartmentMappings.AnyAsync(cancellationToken)
            || await db.BranchMappings.AnyAsync(cancellationToken)
            || await db.AccountMappings.AnyAsync(cancellationToken))
        {
            return;
        }

        db.AddRange(BuildMappings(await CatalogsWithChildren(db).ToListAsync(cancellationToken)));
        await db.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Department> CatalogsWithChildren(ConciliacionDbContext db) =>
        db.Departments
            .AsNoTracking()
            .Include(d => d.Branches)
            .ThenInclude(b => b.Accounts);

    // Items that are not part of the sample catalogs have no codes here and are left unmapped.
    private static List<CatalogMapping> BuildMappings(List<Department> departments)
    {
        var mappings = new List<CatalogMapping>();

        foreach (var department in departments)
        {
            foreach (var (system, code) in CodesFor(DepartmentCodes, department.Name))
            {
                mappings.Add(new DepartmentMapping(system, code, department.Id));
            }

            foreach (var branch in department.Branches)
            {
                foreach (var (system, code) in CodesFor(BranchCodes, branch.Name))
                {
                    mappings.Add(new BranchMapping(system, code, branch.Id));
                }

                foreach (var account in branch.Accounts)
                {
                    foreach (var (system, code) in CodesFor(AccountCodes, account.Name))
                    {
                        mappings.Add(new AccountMapping(system, code, branch.Id, account.Id));
                    }
                }
            }
        }

        return mappings;
    }

    private static IEnumerable<(SourceSystem System, string Code)> CodesFor(
        Dictionary<string, Codes> codesByName,
        string name)
    {
        if (!codesByName.TryGetValue(name, out var codes))
        {
            yield break;
        }

        if (codes.Erp is not null)
        {
            yield return (SourceSystem.Erp, codes.Erp);
        }

        if (codes.Core is not null)
        {
            yield return (SourceSystem.Core, codes.Core);
        }

        if (codes.Cards is not null)
        {
            yield return (SourceSystem.Cards, codes.Cards);
        }
    }
}
