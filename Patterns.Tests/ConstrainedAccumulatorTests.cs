using PayrollEngine.Patterns.ConstrainedAccumulator;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Constrained Accumulator — cap, floor and sign apply to the accumulated total, not to the contributions
/// </summary>
public class ConstrainedAccumulatorTests
{
    [Fact]
    public void Result_SumAboveCap_IsCappedOnTheTotal()
    {
        var accumulator = new Structural.Accumulator(cap: 100m);
        accumulator.Add(60m);
        accumulator.Add(50m);

        Assert.Equal(100m, accumulator.Result);
    }

    [Fact]
    public void Result_NegatedWithNegatedContributions_FlipsTheSignTwice()
    {
        var accumulator = new Structural.Accumulator(negated: true);
        accumulator.Add(-10m);
        accumulator.Add(-5m);

        Assert.Equal(15m, accumulator.Result);
    }

    [Fact]
    public void Calculate_PartTimeBelowFloor_RaisesTheContributionBase()
    {
        var results = RealWorld.Payrun.Calculate(baseSalary: 800m, bonus: 0m);

        Assert.Equal(1000m, results.Collector("SocialBase").Result);
        Assert.Equal(100m, results.Value("SocialContribution"));
        Assert.Equal(540m, results.Value("NetSalary"));
    }

    [Fact]
    public void Calculate_CeilingPerWageType_MissesTheMonthlyCeiling()
    {
        var onCollector = RealWorld.Payrun.Calculate(baseSalary: 4200m, bonus: 1500m);
        var perWageType = RealWorld.Payrun.Calculate(baseSalary: 4200m, bonus: 1500m, ceilingPerWageType: true);

        Assert.Equal(500m, onCollector.Value("SocialContribution"));
        Assert.Equal(570m, perWageType.Value("SocialContribution"));
    }
}
