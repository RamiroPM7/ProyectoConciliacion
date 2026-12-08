using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoConciliacion.Domain.Mappings;

namespace ProyectoConciliacion.Infrastructure.Persistence.Configurations;

internal sealed class DepartmentMappingConfiguration : IEntityTypeConfiguration<DepartmentMapping>
{
    public void Configure(EntityTypeBuilder<DepartmentMapping> builder)
    {
        CatalogMappingConfiguration.ConfigureMapping(builder, "DepartmentMappings", nameof(DepartmentMapping.DepartmentId));

        builder.HasOne(m => m.Department)
            .WithMany()
            .HasForeignKey(m => m.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
