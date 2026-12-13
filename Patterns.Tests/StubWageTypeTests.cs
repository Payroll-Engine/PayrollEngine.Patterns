using PayrollEngine.Patterns.StubWageType;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Stub Wage Type — the base fixes position and collectors, the override supplies the value only
/// </summary>
public class StubWageTypeTests
{
    [Fact]
    public void Compose_Override_KeepsNumberAndCollector()
    {
        var baseRegulation = new Structural.BaseRegulation([new Structural.WageType(20, "Hook", _ => 0m, Collector: "Base")]);

        var hook = Assert.Single(baseRegulation.Compose([new Structural.ValueOverride(20, _ => 5m)]));

        Assert.Equal(20, hook.Number);
        Assert.Equal("Base", hook.Collector);
    }

    [Fact]
    public void Compose_OverrideOfUnknownNumber_IsIgnored()
    {
        var baseRegulation = new Structural.BaseRegulation([new Structural.WageType(20, "Hook", _ => 0m, Collector: "Base")]);

        var results = new Structural.Payrun(baseRegulation.Compose([new Structural.ValueOverride(99, _ => 5m)])).Run();

        Assert.Equal(0m, results.Collector("Base"));
    }

    [Fact]
    public void Run_StubWithoutOverride_LeavesTaxUnchanged()
    {
        var results = RealWorld.Payrun.Run(Country().Compose([]), salary: 3000m);

        Assert.Equal(0m, results.Value(2100));
        Assert.Equal(600m, results.Value(5000));
    }

    [Fact]
    public void Run_Override_ReducesTaxableIncome()
    {
        var results = RealWorld.Payrun.Run(Country().Compose([new RealWorld.WageTypeOverride(2100, _ => 100m)]), salary: 3000m);

        Assert.Equal(2900m, results.Value(4900));
        Assert.Equal(2320m, results.Value(9000));
    }

    private static RealWorld.CountryRegulation Country() => new(
    [
        new RealWorld.WageType(1000, "BaseSalary", x => x.Salary, ["GrossIncome"]),
        new RealWorld.WageType(2100, "PensionContribution", _ => 0m, ["PreTaxDeductions", "Deductions"]),
        new RealWorld.WageType(4900, "TaxableIncome", x => x.Collector("GrossIncome") - x.Collector("PreTaxDeductions"), []),
        new RealWorld.WageType(5000, "IncomeTax", x => x.Value(4900) * 0.20m, ["Deductions"]),
        new RealWorld.WageType(9000, "NetSalary", x => x.Collector("GrossIncome") - x.Collector("Deductions"), [])
    ]);
}
