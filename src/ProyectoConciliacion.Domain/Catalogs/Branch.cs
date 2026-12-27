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

    // Used by Department.AddBranch: the foreign key is set by EF Core when both are saved together.
    internal Branch(string name, Department department)
    {
        Name = Guard.RequiredText(name, NameMaxLength, nameof(name));
        Department = department;
    }

    public int Id { get; private set; }

    public string Name { get; private set; }

    public int DepartmentId { get; private set; }

    public Department? Department { get; private set; }

    /// <summary>The accounts of this branch. Not a column: EF Core fills it from Account.BranchId.</summary>
    public ICollection<Account> Accounts { get; private set; } = [];

    /// <summary>Creates an account in this branch. Names cannot repeat within the same branch.</summary>
    public Account AddAccount(string name)
    {
        var account = new Account(name, this);

        // Same rule as the database: case and accents are ignored ("Credito" = "Crédito").
        if (Accounts.Any(a => SameName(a.Name, account.Name)))
        {
            throw new InvalidOperationException($"Branch '{Name}' already has an account named '{account.Name}'.");
        }

        Accounts.Add(account);
        return account;
    }

    private static bool SameName(string left, string right) =>
        string.Compare(
            left,
            right,
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.CompareOptions.IgnoreCase | System.Globalization.CompareOptions.IgnoreNonSpace) == 0;
}
