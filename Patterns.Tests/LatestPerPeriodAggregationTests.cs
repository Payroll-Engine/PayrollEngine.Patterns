using PayrollEngine.Patterns.LatestPerPeriodAggregation;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Latest-per-Period Aggregation — one result per period, the newest under the evaluation time
/// </summary>
public class LatestPerPeriodAggregationTests
{
    [Fact]
    public void LatestPerPeriod_NoCorrections_EqualsTheNaiveSum()
    {
        var store = new Structural.ResultStore();
        store.Add(new Structural.Result("P1", 10m, Created: Day(1)));
        store.Add(new Structural.Result("P2", 10m, Created: Day(2)));

        Assert.Equal(store.NaiveSum(), store.LatestPerPeriod());
    }

    [Fact]
    public void LatestPerPeriod_RepeatedCorrections_TakesOnlyTheNewest()
    {
        var store = new Structural.ResultStore();
        store.Add(new Structural.Result("P1", 10m, Created: Day(1)));
        store.Add(new Structural.Result("P1", 12m, Created: Day(3)));
        store.Add(new Structural.Result("P1", 11m, Created: Day(5)));

        Assert.Equal(11m, store.LatestPerPeriod());
    }

    [Fact]
    public void LatestPerPeriod_EvaluationBeforeAllResults_IsZero()
    {
        var store = new Structural.ResultStore();
        store.Add(new Structural.Result("P1", 10m, Created: Day(2)));

        Assert.Equal(0m, store.LatestPerPeriod(evaluation: Day(1)));
    }

    [Fact]
    public void YearToDate_ResultsOfThePreviousYear_AreExcluded()
    {
        var store = new RealWorld.WageTypeResultStore();
        store.Add(new RealWorld.WageTypeResult(new(2025, 12, 1), 5000m, Created: new(2025, 12, 31)));
        store.Add(new RealWorld.WageTypeResult(new(2026, 1, 1), 5000m, Created: new(2026, 1, 31)));

        Assert.Equal(5000m, store.YearToDate(2026));
    }

    private static DateTime Day(int day) => new(2026, 1, day);
}
