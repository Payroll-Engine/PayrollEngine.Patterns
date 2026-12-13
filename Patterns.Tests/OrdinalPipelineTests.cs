using PayrollEngine.Patterns.OrdinalPipeline;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Ordinal Pipeline — the number of a step is its execution order; a step reads lower numbers only
/// </summary>
public class OrdinalPipelineTests
{
    [Fact]
    public void Run_StepsRegisteredOutOfOrder_RunInNumberOrder()
    {
        var pipeline = new Structural.Pipeline(
        [
            new Structural.Step(30, x => x.Result(10) + x.Result(20)),
            new Structural.Step(10, _ => 5m),
            new Structural.Step(20, x => x.Result(10) * 2)
        ]);

        Assert.Equal([10, 20, 30], pipeline.Order);
        Assert.Equal(15m, pipeline.Run()[30]);
    }

    [Fact]
    public void Run_StepReadsHigherNumber_IsRejected()
    {
        var pipeline = new Structural.Pipeline([new Structural.Step(15, x => x.Result(20)), new Structural.Step(20, _ => 1m)]);

        var exception = Assert.Throws<InvalidOperationException>(() => pipeline.Run());
        Assert.Contains("reads 20", exception.Message);
    }

    [Fact]
    public void Calculate_GrossSalaryRange_SumsAllLowerIncomeWageTypes()
    {
        var payrun = new RealWorld.Payrun(
        [
            new RealWorld.WageType(5000, "GrossSalary", x => x.Range(1000, 4999)),
            new RealWorld.WageType(1000, "BaseSalary", x => x.Employee.Salary),
            new RealWorld.WageType(1100, "Overtime", x => x.Employee.OvertimeHours * 40m)
        ]);

        var results = payrun.Calculate(new RealWorld.Employee(Salary: 5000m, OvertimeHours: 10m));

        Assert.Equal(5400m, results.Single(x => x.Number == 5000).Value);
    }

    [Fact]
    public void Calculate_IncomeWageTypeReadsGrossSalary_IsRejected()
    {
        var payrun = new RealWorld.Payrun(
        [
            new RealWorld.WageType(1200, "Bonus", x => x.Value(5000) * 0.10m),
            new RealWorld.WageType(5000, "GrossSalary", x => x.Range(1000, 4999))
        ]);

        Assert.Throws<InvalidOperationException>(() => payrun.Calculate(new RealWorld.Employee(Salary: 5000m, OvertimeHours: 0m)));
    }
}
