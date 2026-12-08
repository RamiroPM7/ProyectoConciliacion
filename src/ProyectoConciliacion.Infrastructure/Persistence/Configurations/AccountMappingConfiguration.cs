using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoConciliacion.Domain.Mappings;

namespace ProyectoConciliacion.Infrastructure.Persistence.Configurations;

internal sealed class AccountMappingConfiguration : IEntityTypeConfiguration<AccountMapping>
{
    public void Configure(EntityTypeBuilder<AccountMapping> builder)
    {
        // Account codes are numbered per branch: unique (SourceSystem, BranchId, ExternalCode).
        CatalogMappingConfiguration.ConfigureMapping(
            builder,
            "AccountMappings",
            nameof(AccountMapping.AccountId),
            codeScopeKeyName: nameof(AccountMapping.BranchId));

        // Composite FK to Accounts(Id, BranchId): the account must belong to the branch of the code.
        builder.HasOne(m => m.Account)
            .WithMany()
            .HasForeignKey(m => new { m.AccountId, m.BranchId })
            .HasPrincipalKey(a => new { a.Id, a.BranchId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
