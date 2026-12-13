using PayrollEngine.Patterns.WideEffectiveDatedRow;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Wide Effective-Dated Row — one row per change with all attributes, refactored into one timeline per attribute
/// </summary>
public class WideEffectiveDatedRowTests
{
    private static readonly DateTime January = new(2026, 1, 1);
    private static readonly DateTime February = new(2026, 2, 1);
    private static readonly DateTime March = new(2026, 3, 1);

    [Fact]
    public void Change_EarlierChangeEnteredLater_IsLostInTheLaterRow()
    {
        var rows = new Structural.RowTable(January, new Dictionary<string, int> { ["A"] = 1, ["B"] = 1 });
        rows.Change("A", 2, March);
        rows.Change("B", 2, February);

        Assert.Equal(1, rows.At(March)["B"]);
    }

    [Fact]
    public void Set_EarlierChangeEnteredLater_HoldsInEveryLaterPeriod()
    {
        var values = new Structural.ValueTable();
        values.Set("B", 1, January);
        values.Set("B", 2, February);

        Assert.Equal(2, values.At("B", March));
    }

    [Fact]
    public void Change_EachChange_CopiesEveryAttribute()
    {
        var history = new RealWorld.EmployeeHistory(new RealWorld.EmployeeRow(January, Salary: 5000m, Department: "Finance"));
        history.Change(new DateTime(2026, 4, 1), x => x with { Salary = 5400m });

        Assert.Equal(2, history.RowCount);
        Assert.Equal("Finance", history.At(new DateTime(2026, 4, 1)).Department);
    }

    [Fact]
    public void At_DepartmentChangeFromMarch_RaiseFromAprilKeepsNewDepartment()
    {
        var caseValues = new RealWorld.CaseValueStore();
        caseValues.Add("Department", "Finance", January);
        caseValues.Add("Salary", "5400", new DateTime(2026, 4, 1));
        caseValues.Add("Department", "Sales", March);

        Assert.Equal("Sales", caseValues.At("Department", new DateTime(2026, 4, 1)));
    }
}
