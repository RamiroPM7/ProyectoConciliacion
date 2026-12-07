using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoConciliacion.Domain.Catalogs;

namespace ProyectoConciliacion.Infrastructure.Persistence.Configurations;

internal sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .HasMaxLength(Account.NameMaxLength)
            .UseCollation(SqlCollations.CaseAndAccentInsensitive)
            .IsRequired();

        // The same name may exist in different branches ("Caja" in each one),
        // but not twice in the same branch.
        builder.HasIndex(a => new { a.BranchId, a.Name }).IsUnique();

        builder.HasOne(a => a.Branch)
            .WithMany(b => b.Accounts)
            .HasForeignKey(a => a.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
