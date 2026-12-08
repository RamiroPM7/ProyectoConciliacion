using ProyectoConciliacion.Domain.Catalogs;

namespace ProyectoConciliacion.Domain.Mappings;

/// <summary>The code an external system uses for one of our departments (zones).</summary>
public sealed class DepartmentMapping : CatalogMapping
{
    private DepartmentMapping()
    {
    }

    public DepartmentMapping(SourceSystem sourceSystem, string externalCode, int departmentId)
        : base(sourceSystem, externalCode)
    {
        DepartmentId = departmentId;
    }

    public int DepartmentId { get; private set; }

    public Department? Department { get; private set; }
}
