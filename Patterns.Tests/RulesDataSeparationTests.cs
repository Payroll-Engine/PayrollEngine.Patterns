using PayrollEngine.Patterns.RulesDataSeparation;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Rules/Data Separation — one rule, parameters resolved from the data version of the period
/// </summary>
public class RulesDataSeparationTests
{
    [Fact]
    public void Version_PeriodBeforeFirstVersion_Throws()
    {
        var data = new Structural.DataRegulation();
        data.Publish(new Structural.DataVersion("2026.1", new(2026, 1, 1), new Dictionary<string, decimal> { ["Rate"] = 0.1m }));

        Assert.Throws<InvalidOperationException>(() => data.Version(new(2025, 12, 1)));
    }

    [Fact]
    public void Version_PublishedOutOfOrder_ResolvesByValidFrom()
    {
        var data = new Structural.DataRegulation();
        data.Publish(new Structural.DataVersion("2027.1", new(2027, 1, 1), new Dictionary<string, decimal> { ["Rate"] = 0.11m }));
        data.Publish(new Structural.DataVersion("2026.1", new(2026, 1, 1), new Dictionary<string, decimal> { ["Rate"] = 0.10m }));

        Assert.Equal("2026.1", data.Version(new(2026, 12, 1)).Name);
        Assert.Equal("2027.1", data.Version(new(2027, 2, 1)).Name);
    }

    [Fact]
    public void Calculate_SalaryBelowCeiling_UsesFullSalary()
    {
        var data = new RealWorld.DataRegulation("Data");
        data.Import(new RealWorld.LookupRelease("2026.1", new(2026, 1, 1), MonthlyCeiling: 5000m, Rate: 0.10m));

        Assert.Equal(400m, new RealWorld.ContributionRule("Rules").Calculate(4000m, data, new(2026, 5, 1)));
    }

    [Fact]
    public void Calculate_MidYearRelease_AppliesFromItsValidFrom()
    {
        var data = new RealWorld.DataRegulation("Data");
        data.Import(new RealWorld.LookupRelease("2026.1", new(2026, 1, 1), MonthlyCeiling: 5000m, Rate: 0.10m));
        data.Import(new RealWorld.LookupRelease("2026.2", new(2026, 7, 1), MonthlyCeiling: 5000m, Rate: 0.12m));
        var rule = new RealWorld.ContributionRule("Rules");

        Assert.Equal(500m, rule.Calculate(6000m, data, new(2026, 6, 1)));
        Assert.Equal(600m, rule.Calculate(6000m, data, new(2026, 7, 1)));
    }
}
