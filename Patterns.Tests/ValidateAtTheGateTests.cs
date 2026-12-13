using PayrollEngine.Patterns.ValidateAtTheGate;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Validate at the Gate — invalid values are rejected at entry and never reach the calculation
/// </summary>
public class ValidateAtTheGateTests
{
    [Fact]
    public void Submit_InvalidValue_KeepsThePreviousValue()
    {
        var store = new Structural.Store();
        var gate = new Structural.Gate(store, [new Structural.Rule("X", x => x > 0, "X must be greater than 0")]);
        gate.Submit("X", 4m);

        Assert.NotNull(gate.Submit("X", 0m));
        Assert.Equal(4m, store.Get("X"));
    }

    [Fact]
    public void Run_WithoutGate_FailsInTheCalculation()
    {
        var store = new Structural.Store();
        new Structural.Gate(store, []).Submit("X", 0m);

        Assert.Throws<DivideByZeroException>(() => Structural.Calculation.Run(store));
    }

    [Fact]
    public void Add_ExitBeforeEntry_IsRejected()
    {
        var store = new RealWorld.CaseStore(new RealWorld.EmploymentValidator());

        var error = store.Add(new RealWorld.EmploymentChange("ben", new DateTime(2026, 3, 1), new DateTime(2026, 2, 15), 21m));

        Assert.StartsWith("rejected, ExitDate", error);
        Assert.Empty(store.Changes);
    }

    [Fact]
    public void Calculate_UnvalidatedExitBeforeEntry_ProducesNegativeSalary()
    {
        var store = new RealWorld.CaseStore(validator: null);
        store.Add(new RealWorld.EmploymentChange("ben", new DateTime(2026, 3, 1), new DateTime(2026, 2, 15), 21m));

        Assert.Equal(-910m, RealWorld.Payrun.Calculate(store, new DateTime(2026, 3, 1)).Single().Salary);
    }
}
