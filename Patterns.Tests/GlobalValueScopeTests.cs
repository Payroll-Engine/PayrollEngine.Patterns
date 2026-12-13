using PayrollEngine.Patterns.GlobalValueScope;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Global Value Scope — one value shared by every division of an employee, division values kept apart
/// </summary>
public class GlobalValueScopeTests
{
    [Fact]
    public void Set_GlobalValueInOneDivision_IsReadByAllDivisions()
    {
        var store = new Structural.ValueStore(new Dictionary<string, Structural.ValueScope> { ["A"] = Structural.ValueScope.Global });
        store.Set("A", division: "D2", 120m);

        Assert.Equal(120m, store.Get("A", "D1"));
    }

    [Fact]
    public void Set_DivisionValue_StaysInItsDivision()
    {
        var store = new Structural.ValueStore(new Dictionary<string, Structural.ValueScope> { ["B"] = Structural.ValueScope.Division });
        store.Set("B", division: "D1", 0.6m);

        Assert.Equal(0m, store.Get("B", "D2"));
    }

    [Fact]
    public void BaseSalary_SplitEmployee_SharesAddUpToTheSalary()
    {
        var caseValues = Store(salaryScope: RealWorld.ValueScope.Global);

        var total = new RealWorld.Payroll("XX", caseValues).BaseSalary("lea") + new RealWorld.Payroll("YY", caseValues).BaseSalary("lea");

        Assert.Equal(7000m, total);
    }

    [Fact]
    public void BaseSalary_SalaryPerDivision_RaiseInOneDivisionBreaksTheTotal()
    {
        var caseValues = Store(salaryScope: RealWorld.ValueScope.Division);
        caseValues.Add("lea", "Salary", division: "XX", 7500m);

        var total = new RealWorld.Payroll("XX", caseValues).BaseSalary("lea") + new RealWorld.Payroll("YY", caseValues).BaseSalary("lea");

        Assert.Equal(7300m, total);
    }

    private static RealWorld.CaseValueStore Store(RealWorld.ValueScope salaryScope)
    {
        var schema = new RealWorld.CaseFieldSchema();
        schema.Define("Salary", salaryScope);
        schema.Define("EmploymentLevel", RealWorld.ValueScope.Division);
        var store = new RealWorld.CaseValueStore(schema);
        store.Add("lea", "Salary", division: "XX", 7000m);
        store.Add("lea", "Salary", division: "YY", 7000m);
        store.Add("lea", "EmploymentLevel", division: "XX", 0.6m);
        store.Add("lea", "EmploymentLevel", division: "YY", 0.4m);
        return store;
    }
}
