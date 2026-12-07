namespace ProyectoConciliacion.Domain.Catalogs;

/// <summary>
/// An accounting account. Belongs to exactly one branch; its zone comes through the branch.
/// </summary>
public sealed class Account
{
    public const int NameMaxLength = 150;

    private Account()
    {
        Name = string.Empty;
    }

    public Account(string name, int branchId)
    {
        Name = Guard.RequiredText(name, NameMaxLength, nameof(name));
        BranchId = branchId;
    }

    // Used by Branch.AddAccount: the foreign key is set by EF Core when both are saved together.
    internal Account(string name, Branch branch)
    {
        Name = Guard.RequiredText(name, NameMaxLength, nameof(name));
        Branch = branch;
    }

    public int Id { get; private set; }

    public string Name { get; private set; }

    public int BranchId { get; private set; }

    public Branch? Branch { get; private set; }
}
