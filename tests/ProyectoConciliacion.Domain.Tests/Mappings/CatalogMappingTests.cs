using ProyectoConciliacion.Domain.Mappings;

namespace ProyectoConciliacion.Domain.Tests.Mappings;

// CatalogMapping is abstract, so its rules are tested through BranchMapping.
public class CatalogMappingTests
{
    [Fact]
    public void Source_system_must_be_a_known_one()
    {
        var unknownSystem = (SourceSystem)99;

        Assert.Throws<ArgumentOutOfRangeException>(() => new BranchMapping(unknownSystem, "101", branchId: 1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void External_code_is_required(string code)
    {
        Assert.Throws<ArgumentException>(() => new BranchMapping(SourceSystem.Core, code, branchId: 1));
    }
}
