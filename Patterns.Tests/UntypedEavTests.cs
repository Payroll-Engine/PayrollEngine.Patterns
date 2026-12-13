using PayrollEngine.Patterns.UntypedEav;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Untyped EAV — text values without schema and validity, refactored into typed, effective-dated values
/// </summary>
public class UntypedEavTests
{
    [Fact]
    public void ReadDecimal_UnparsableText_SilentlyReadsZero()
    {
        var table = new Structural.AttributeTable();
        table.Set("e1", "Y", "abc");

        Assert.Equal(0m, table.ReadDecimal("e1", "Y"));
    }

    [Fact]
    public void Set_InvalidInputAgainstSchema_IsRejectedAndNotStored()
    {
        var schema = new Structural.Schema();
        schema.Define("X", Structural.ValueType.Decimal);
        var store = new Structural.ValueStore(schema);

        var rejection = store.Set("e1", "X", "12,5", new DateTime(2026, 1, 1));

        Assert.Equal("rejected, X expects a decimal", rejection);
        Assert.Equal(0m, store.Get("e1", "X", new DateTime(2026, 2, 1)));
    }

    [Fact]
    public void Number_LaterValueForAttribute_OverwritesEarlierPeriods()
    {
        var attributes = new RealWorld.EmployeeAttributes();
        attributes.Set("anna", "Salary", "5000");
        attributes.Set("anna", "Salary", "5400");

        Assert.Equal(5400m, attributes.Number("anna", "Salary"));
    }

    [Fact]
    public void Value_RaiseFromJuly_KeepsJanuaryValue()
    {
        var caseValues = new RealWorld.CaseValueStore(new Dictionary<string, string> { ["Salary"] = "Money" });
        caseValues.Add("anna", "Salary", "5000", new DateTime(2026, 1, 1));
        caseValues.Add("anna", "Salary", "5400", new DateTime(2026, 7, 1));

        Assert.Equal(5000m, caseValues.Value("anna", "Salary", new DateTime(2026, 1, 1)));
        Assert.Equal(5400m, caseValues.Value("anna", "Salary", new DateTime(2026, 7, 1)));
    }
}
