using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoConciliacion.Domain;
using ProyectoConciliacion.Domain.Mappings;

namespace ProyectoConciliacion.Infrastructure.Persistence.Configurations;

/// <summary>Rules shared by the three mapping tables.</summary>
internal static class CatalogMappingConfiguration
{
    private const int SourceSystemMaxLength = 10;

    /// <param name="catalogKeyName">The foreign key column, e.g. "BranchId".</param>
    /// <param name="codeScopeKeyName">
    /// Optional column the codes are numbered within, e.g. "BranchId" for accounts.
    /// Without it, a code is unique in the whole system.
    /// </param>
    public static void ConfigureMapping<TMapping>(
        EntityTypeBuilder<TMapping> builder,
        string tableName,
        string catalogKeyName,
        string? codeScopeKeyName = null)
        where TMapping : CatalogMapping
    {
        // Only the values of the SourceSystem enum are accepted: 'Erp', 'Core', 'Cards'.
        var allowedSystems = string.Join(", ", Enum.GetNames<SourceSystem>().Select(name => $"'{name}'"));

        builder.ToTable(tableName, table =>
            table.HasCheckConstraint($"CK_{tableName}_SourceSystem", $"[SourceSystem] IN ({allowedSystems})"));

        builder.HasKey(m => m.Id);

        // Stored as text ('Core') so it reads clearly in SQL Server.
        builder.Property(m => m.SourceSystem)
            .HasConversion<string>()
            .HasMaxLength(SourceSystemMaxLength)
            .IsUnicode(false);

        builder.Property(m => m.ExternalCode)
            .HasMaxLength(CatalogMapping.ExternalCodeMaxLength)
            .IsUnicode(false)
            .IsRequired();

        // One-to-one per system:
        // a code points to a single catalog item (within its scope, if it has one)...
        if (codeScopeKeyName is null)
        {
            builder.HasIndex(m => new { m.SourceSystem, m.ExternalCode }).IsUnique();
        }
        else
        {
            builder.HasIndex(nameof(CatalogMapping.SourceSystem), codeScopeKeyName, nameof(CatalogMapping.ExternalCode))
                .IsUnique();
        }

        // ...and a catalog item has a single code in each system.
        builder.HasIndex(nameof(CatalogMapping.SourceSystem), catalogKeyName).IsUnique();
    }
}
