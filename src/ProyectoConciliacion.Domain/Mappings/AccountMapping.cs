using ProyectoConciliacion.Domain.Catalogs;

namespace ProyectoConciliacion.Domain.Mappings;

/// <summary>The code an external system uses for one of our accounts.</summary>
public sealed class AccountMapping : CatalogMapping
{
    private AccountMapping()
    {
    }

    public AccountMapping(SourceSystem sourceSystem, string externalCode, int accountId)
        : base(sourceSystem, externalCode)
    {
        AccountId = accountId;
    }

    public int AccountId { get; private set; }

    public Account? Account { get; private set; }
}
