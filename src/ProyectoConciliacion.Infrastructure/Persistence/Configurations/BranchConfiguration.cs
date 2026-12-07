using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoConciliacion.Domain.Catalogs;

namespace ProyectoConciliacion.Infrastructure.Persistence.Configurations;

internal sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .HasMaxLength(Branch.NameMaxLength)
            .UseCollation(SqlCollations.CaseAndAccentInsensitive)
            .IsRequired();

        builder.HasIndex(b => b.Name).IsUnique();

        // One department has many branches. The foreign key lives only here, on the "many" side.
        // Restrict: a department that still has branches cannot be deleted.
        builder.HasOne(b => b.Department)
            .WithMany(d => d.Branches)
            .HasForeignKey(b => b.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
