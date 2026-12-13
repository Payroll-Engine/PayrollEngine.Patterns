using PayrollEngine.Patterns.LayeredRegulation;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Layered Regulation — higher layers add or replace by override key, null delegates downwards
/// </summary>
public class LayeredRegulationTests
{
    [Fact]
    public void Evaluate_LayerOrder_FollowsLevelNotInsertionOrder()
    {
        var payroll = new Structural.Payroll(
        [
            new Structural.Layer("Top", Level: 2, Rules(("A", 2m))),
            new Structural.Layer("Base", Level: 1, Rules(("A", 1m)))
        ]);

        Assert.Equal((2m, "Top"), payroll.Evaluate("A", new Structural.Context("x")));
    }

    [Fact]
    public void Evaluate_AllLayersReturnNull_HasNoValue()
    {
        var payroll = new Structural.Payroll(
        [
            new Structural.Layer("Base", Level: 1, new Dictionary<string, Func<Structural.Context, decimal?>> { ["A"] = _ => null })
        ]);

        Assert.Equal((null, null), payroll.Evaluate("A", new Structural.Context("x")));
    }

    [Fact]
    public void Calculate_EmployerOverrideReturnsNull_UsesIndustryRule()
    {
        var payrun = new RealWorld.Payrun(Payroll());

        var allowance = payrun.Calculate(new RealWorld.Employee("ben", Salary: 1600m, SundayHours: 10m, FullTime: false))
            .Single(x => x.Number == 1100);

        Assert.Equal(50m, allowance.Value);
        Assert.Equal("XX.Retail", allowance.Regulation);
    }

    [Fact]
    public void Calculate_WithoutIndustryLayer_HasNoAllowanceForPartTime()
    {
        var payroll = new RealWorld.Payroll(
        [
            new RealWorld.Regulation("XX", Level: 1, [new RealWorld.WageType(1000, "BaseSalary", x => x.Employee.Salary)]),
            new RealWorld.Regulation("XX.Acme", Level: 3, [new RealWorld.WageType(1100, "SundayAllowance", x => x.Employee.FullTime ? 1m : null)])
        ]);

        var results = new RealWorld.Payrun(payroll).Calculate(new RealWorld.Employee("ben", Salary: 1600m, SundayHours: 10m, FullTime: false));

        Assert.DoesNotContain(results, x => x.Number == 1100);
    }

    private static Dictionary<string, Func<Structural.Context, decimal?>> Rules(params (string Key, decimal Value)[] rules) =>
        rules.ToDictionary(x => x.Key, x => (Func<Structural.Context, decimal?>)(_ => x.Value));

    private static RealWorld.Payroll Payroll() => new(
    [
        new RealWorld.Regulation("XX", Level: 1, [new RealWorld.WageType(1000, "BaseSalary", x => x.Employee.Salary)]),
        new RealWorld.Regulation("XX.Retail", Level: 2,
            [new RealWorld.WageType(1100, "SundayAllowance", x => x.Employee.SundayHours * x.Employee.HourlyRate * 0.50m)]),
        new RealWorld.Regulation("XX.Retail.Acme", Level: 3,
            [new RealWorld.WageType(1100, "SundayAllowance", x => x.Employee.FullTime ? 999m : null)])
    ]);
}
