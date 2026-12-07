using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoConciliacion.Domain.Mappings;

namespace ProyectoConciliacion.Infrastructure.Persistence.Configurations;

internal sealed class BranchMappingConfiguration : IEntityTypeConfiguration<BranchMapping>
{
    public void Configure(EntityTypeBuilder<BranchMapping> builder)
    {
        CatalogMappingConfiguration.ConfigureMapping(builder, "BranchMappings", nameof(BranchMapping.BranchId));

        builder.HasOne(m => m.Branch)
            .WithMany()
            .HasForeignKey(m => m.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
