using ProyectoConciliacion.Domain.Catalogs;

namespace ProyectoConciliacion.Domain.Mappings;

/// <summary>The code an external system uses for one of our branches.</summary>
public sealed class BranchMapping : CatalogMapping
{
    private BranchMapping()
    {
    }

    public BranchMapping(SourceSystem sourceSystem, string externalCode, int branchId)
        : base(sourceSystem, externalCode)
    {
        BranchId = branchId;
    }

    public int BranchId { get; private set; }

    public Branch? Branch { get; private set; }
}
