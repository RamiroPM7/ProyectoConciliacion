using ProyectoConciliacion.Domain.Catalogs;

namespace ProyectoConciliacion.Domain.Tests.Catalogs;

public class BranchTests
{
    [Theory]
    [InlineData("Cartera de crédito")]
    [InlineData("CARTERA DE CRÉDITO")]
    [InlineData("Cartera de credito")]
    [InlineData("  Cartera de crédito  ")]
    public void AddAccount_rejects_a_name_the_branch_already_has(string repeatedName)
    {
        var branch = new Branch("Monterrey", departmentId: 1);
        branch.AddAccount("Cartera de crédito");

        Assert.Throws<InvalidOperationException>(() => branch.AddAccount(repeatedName));

        Assert.Single(branch.Accounts);
    }

    [Fact]
    public void AddAccount_accepts_different_names()
    {
        var branch = new Branch("Monterrey", departmentId: 1);

        branch.AddAccount("Caja");
        branch.AddAccount("Bancos");

        Assert.Equal(["Caja", "Bancos"], branch.Accounts.Select(a => a.Name));
    }

    [Fact]
    public void AddAccount_accepts_the_same_name_in_another_branch()
    {
        var monterrey = new Branch("Monterrey", departmentId: 1);
        var leon = new Branch("León", departmentId: 2);

        monterrey.AddAccount("Caja");
        leon.AddAccount("Caja");

        Assert.Single(monterrey.Accounts);
        Assert.Single(leon.Accounts);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Name_is_required(string name)
    {
        Assert.Throws<ArgumentException>(() => new Branch(name, departmentId: 1));
    }

    [Fact]
    public void Name_is_stored_without_surrounding_spaces()
    {
        var branch = new Branch("  León  ", departmentId: 1);

        Assert.Equal("León", branch.Name);
    }

    [Fact]
    public void Name_can_be_as_long_as_the_limit_but_not_longer()
    {
        var longest = new string('a', Branch.NameMaxLength);

        Assert.Equal(longest, new Branch(longest, departmentId: 1).Name);
        Assert.Throws<ArgumentException>(() => new Branch(longest + "a", departmentId: 1));
    }
}
