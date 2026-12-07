using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoConciliacion.Domain.Mappings;

namespace ProyectoConciliacion.Infrastructure.Persistence.Configurations;

internal sealed class AccountMappingConfiguration : IEntityTypeConfiguration<AccountMapping>
{
    public void Configure(EntityTypeBuilder<AccountMapping> builder)
    {
        CatalogMappingConfiguration.ConfigureMapping(builder, "AccountMappings", nameof(AccountMapping.AccountId));

        builder.HasOne(m => m.Account)
            .WithMany()
            .HasForeignKey(m => m.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
