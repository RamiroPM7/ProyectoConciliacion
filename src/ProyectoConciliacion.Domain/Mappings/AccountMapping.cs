using ProyectoConciliacion.Domain.Catalogs;

namespace ProyectoConciliacion.Domain.Mappings;

/// <summary>
/// The code an external system uses for one of our accounts.
/// Account codes are numbered per branch: "1" can exist in every branch of the same system.
/// </summary>
public sealed class AccountMapping : CatalogMapping
{
    private AccountMapping()
    {
    }

    /// <param name="branchId">The branch the code belongs to. The database rejects it if the account is not in that branch.</param>
    public AccountMapping(SourceSystem sourceSystem, string externalCode, int branchId, int accountId)
        : base(sourceSystem, externalCode)
    {
        BranchId = branchId;
        AccountId = accountId;
    }

    public int BranchId { get; private set; }

    public int AccountId { get; private set; }

    public Account? Account { get; private set; }
}
