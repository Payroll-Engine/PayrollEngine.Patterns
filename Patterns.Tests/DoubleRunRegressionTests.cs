using PayrollEngine.Patterns.DoubleRunRegression;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Double-Run Regression — running a period twice exposes double counting in the following period
/// </summary>
public class DoubleRunRegressionTests
{
    [Fact]
    public void Execute_SingleRuns_HideTheNaiveAggregation()
    {
        Assert.Equal(200m, new Structural.RegressionTest([1, 2], expectedTotal: 200m).Execute(new Structural.Engine(latestPerPeriod: false)));
    }

    [Fact]
    public void Execute_DoubleRun_ExposesTheNaiveAggregation()
    {
        var test = new Structural.RegressionTest([1, 1, 2], expectedTotal: 200m);

        Assert.Equal(300m, test.Execute(new Structural.Engine(latestPerPeriod: false)));
        Assert.Equal(200m, new Structural.RegressionTest([1, 1, 2], expectedTotal: 200m).Execute(new Structural.Engine(latestPerPeriod: true)));
    }

    [Fact]
    public void Execute_JanuaryRunTwice_NaiveYearToDateTaxesTooEarly()
    {
        var (ytdGross, tax, passed) = DoubleRunTest().Execute(new RealWorld.Payroll(latestPerPeriod: false));

        Assert.Equal(15200m, ytdGross);
        Assert.Equal(640m, tax);
        Assert.False(passed);
    }

    [Fact]
    public void Execute_JanuaryRunTwice_LatestPerPeriodCountsTheCorrectionOnce()
    {
        var (ytdGross, _, passed) = DoubleRunTest().Execute(new RealWorld.Payroll(latestPerPeriod: true));

        Assert.Equal(10200m, ytdGross);
        Assert.True(passed);
    }

    private static RealWorld.PayrunTest DoubleRunTest() => new("double run",
        [new(new DateTime(2026, 1, 1), 5000m), new(new DateTime(2026, 1, 1), 5200m), new(new DateTime(2026, 2, 1), 5000m)],
        ExpectedYtdGross: 10200m, ExpectedTax: 0m);
}
