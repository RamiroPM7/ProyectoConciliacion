namespace ProyectoConciliacion.Domain.Catalogs;

/// <summary>A branch. Belongs to exactly one department (zone).</summary>
public sealed class Branch
{
    public const int NameMaxLength = 100;

    private Branch()
    {
        Name = string.Empty;
    }

    public Branch(string name, int departmentId)
    {
        Name = Guard.RequiredText(name, NameMaxLength, nameof(name));
        DepartmentId = departmentId;
    }

    public int Id { get; private set; }

    public string Name { get; private set; }

    public int DepartmentId { get; private set; }

    public Department? Department { get; private set; }

    /// <summary>The accounts of this branch. Not a column: EF Core fills it from Account.BranchId.</summary>
    public ICollection<Account> Accounts { get; private set; } = [];
}
