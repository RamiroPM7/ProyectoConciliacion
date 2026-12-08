using Microsoft.EntityFrameworkCore;
using ProyectoConciliacion.Domain.Catalogs;
using ProyectoConciliacion.Domain.Mappings;
using ProyectoConciliacion.Domain.Users;

namespace ProyectoConciliacion.Infrastructure.Persistence;

/// <summary>The application's database in C#. Each DbSet is a table.</summary>
public sealed class ConciliacionDbContext(DbContextOptions<ConciliacionDbContext> options)
    : DbContext(options)
{
    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<User> Users => Set<User>();

    public DbSet<DepartmentMapping> DepartmentMappings => Set<DepartmentMapping>();

    public DbSet<BranchMapping> BranchMappings => Set<BranchMapping>();

    public DbSet<AccountMapping> AccountMappings => Set<AccountMapping>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration class in this project (Configurations folder).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ConciliacionDbContext).Assembly);
    }
}
