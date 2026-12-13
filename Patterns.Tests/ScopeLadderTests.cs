using PayrollEngine.Patterns.ScopeLadder;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Scope Ladder — every value lives on exactly one level and is resolved from there
/// </summary>
public class ScopeLadderTests
{
    [Fact]
    public void Resolve_CompanyValue_IsSharedByEmployeesOfTheCompanyOnly()
    {
        var store = Store();
        store.Set("Factor", Structural.Scope.Company, "C1", 2m);

        Assert.Equal(2m, store.Resolve("Factor", new Structural.Owner("e1", "C1", "N1")));
        Assert.Equal(0m, store.Resolve("Factor", new Structural.Owner("e3", "C2", "N1")));
    }

    [Fact]
    public void Set_ValueOnWiderLevel_IsRejected()
    {
        var store = Store();

        Assert.Throws<InvalidOperationException>(() => store.Set("Factor", Structural.Scope.National, "N1", 2m));
    }

    [Fact]
    public void Value_NationalUpdate_AppliesFromItsStartOnly()
    {
        var caseValues = RealWorldStore();
        caseValues.Add(new RealWorld.CaseValue("SocialRate", RealWorld.CaseType.National, "XX", 0.08m, new(2026, 1, 1)));
        caseValues.Add(new RealWorld.CaseValue("SocialRate", RealWorld.CaseType.National, "XX", 0.085m, new(2026, 7, 1)));
        var employee = new RealWorld.Employee("anna", Company: "Acme", Country: "XX");

        Assert.Equal(0.08m, caseValues.Value("SocialRate", employee, new(2026, 6, 1)));
        Assert.Equal(0.085m, caseValues.Value("SocialRate", employee, new(2026, 7, 1)));
    }

    [Fact]
    public void Value_EmployeeInOtherCountry_DoesNotSeeTheNationalValue()
    {
        var caseValues = RealWorldStore();
        caseValues.Add(new RealWorld.CaseValue("SocialRate", RealWorld.CaseType.National, "XX", 0.08m, new(2026, 1, 1)));

        Assert.Equal(0m, caseValues.Value("SocialRate", new RealWorld.Employee("luc", Company: "Acme", Country: "YY"), new(2026, 3, 1)));
    }

    private static Structural.ValueStore Store()
    {
        var schema = new Structural.Schema();
        schema.Define("Factor", Structural.Scope.Company);
        return new Structural.ValueStore(schema);
    }

    private static RealWorld.CaseValueStore RealWorldStore()
    {
        var schema = new RealWorld.CaseFieldSchema();
        schema.Define("SocialRate", RealWorld.CaseType.National);
        return new RealWorld.CaseValueStore(schema);
    }
}
