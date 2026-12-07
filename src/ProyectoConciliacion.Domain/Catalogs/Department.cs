namespace ProyectoConciliacion.Domain.Catalogs;

/// <summary>A department (zone) that groups branches.</summary>
public sealed class Department
{
    public const int NameMaxLength = 100;

    // Required by EF Core to create instances when reading from the database.
    private Department()
    {
        Name = string.Empty;
    }

    public Department(string name)
    {
        Name = Guard.RequiredText(name, NameMaxLength, nameof(name));
    }

    public int Id { get; private set; }

    public string Name { get; private set; }

    /// <summary>The branches in this zone. Not a column: EF Core fills it from Branch.DepartmentId.</summary>
    public ICollection<Branch> Branches { get; private set; } = [];

    /// <summary>Creates a branch in this zone.</summary>
    public Branch AddBranch(string name)
    {
        var branch = new Branch(name, this);
        Branches.Add(branch);
        return branch;
    }
}
