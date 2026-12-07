using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoConciliacion.Domain.Catalogs;

namespace ProyectoConciliacion.Infrastructure.Persistence.Configurations;

internal sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Name)
            .HasMaxLength(Department.NameMaxLength)
            .UseCollation(SqlCollations.CaseAndAccentInsensitive)
            .IsRequired();

        builder.HasIndex(d => d.Name).IsUnique();
    }
}
