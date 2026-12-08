namespace ProyectoConciliacion.Domain.Mappings;

/// <summary>
/// Says which code an external system uses for one of our catalog items.
/// Each catalog (zones, branches, accounts) has its own mapping table.
/// </summary>
public abstract class CatalogMapping
{
    public const int ExternalCodeMaxLength = 50;

    // Required by EF Core to create instances when reading from the database.
    protected CatalogMapping()
    {
        ExternalCode = string.Empty;
    }

    protected CatalogMapping(SourceSystem sourceSystem, string externalCode)
    {
        if (!Enum.IsDefined(sourceSystem))
        {
            throw new ArgumentOutOfRangeException(nameof(sourceSystem), sourceSystem, "Unknown source system.");
        }

        SourceSystem = sourceSystem;
        ExternalCode = Guard.RequiredText(externalCode, ExternalCodeMaxLength, nameof(externalCode));
    }

    public int Id { get; private set; }

    public SourceSystem SourceSystem { get; private set; }

    /// <summary>The code as the external system writes it, e.g. "105" in Core for a branch.</summary>
    public string ExternalCode { get; private set; }
}
