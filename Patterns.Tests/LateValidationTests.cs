using PayrollEngine.Patterns.LateValidation;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Late Validation — the payrun finds invalid input long after entry, a gate rejects it on entry
/// </summary>
public class LateValidationTests
{
    [Fact]
    public void Calculate_NegativeValue_ResultMissing()
    {
        var run = new Structural.Calculation().Calculate(-5m);

        Assert.Null(run.Result);
        Assert.Equal("X must not be negative", run.Issue);
    }

    [Fact]
    public void Set_NegativeValueAtTheGate_IsRejectedAndNotStored()
    {
        var store = new Structural.Store();

        var rejection = new Structural.Gate(store).Set(-5m, new DateTime(2026, 1, 5));

        Assert.Equal("rejected, X must not be negative", rejection);
        Assert.Equal(default, store.Entered);
    }

    [Fact]
    public void Calculate_InvalidTaxId_PaysGrossAsNet()
    {
        var employee = new RealWorld.EmployeeCase();
        employee.SetTaxId("12345", new DateTime(2026, 1, 5));

        var result = new RealWorld.Payrun().Calculate(employee, salary: 5000m);

        Assert.Null(result.IncomeTax);
        Assert.Equal(5000m, result.NetSalary);
    }

    [Fact]
    public void SetTaxId_ValidTaxIdAtTheCaseChange_IsStored()
    {
        var employee = new RealWorld.EmployeeCase();

        var rejection = new RealWorld.CaseChangeValidator(employee).SetTaxId("12345678901", new DateTime(2026, 1, 5));

        Assert.Null(rejection);
        Assert.Equal("12345678901", employee.TaxId);
    }
}
