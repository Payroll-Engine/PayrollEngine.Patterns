using PayrollEngine.Patterns.EvaluationPoint;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Evaluation Point — edge cases of the resolver
/// </summary>
public class EvaluationPointTests
{
    [Fact]
    public void Resolve_FactRecordedAfterEvaluationTime_IsInvisible()
    {
        var store = new Structural.FactStore();
        store.Append(new("A", 10m, Recorded: Day(5), ValidFrom: Day(1)));

        Assert.Equal(0m, Resolve(store, "A", period: Day(6), evaluationTime: Day(4)));
    }

    [Fact]
    public void Resolve_FactRecordedAtEvaluationTime_IsVisible()
    {
        var store = new Structural.FactStore();
        store.Append(new("A", 10m, Recorded: Day(5), ValidFrom: Day(1)));

        Assert.Equal(10m, Resolve(store, "A", period: Day(6), evaluationTime: Day(5)));
    }

    [Fact]
    public void Resolve_FactValidAfterPeriod_IsNotApplicable()
    {
        var store = new Structural.FactStore();
        store.Append(new("A", 10m, Recorded: Day(1), ValidFrom: Day(7)));

        Assert.Equal(0m, Resolve(store, "A", period: Day(6), evaluationTime: Day(9)));
    }

    [Fact]
    public void Resolve_CorrectionWithSameValidFrom_LatestRecordedWins()
    {
        var store = new Structural.FactStore();
        store.Append(new("A", 10m, Recorded: Day(1), ValidFrom: Day(1)));
        store.Append(new("A", 11m, Recorded: Day(3), ValidFrom: Day(1)));

        Assert.Equal(11m, Resolve(store, "A", period: Day(2), evaluationTime: Day(9)));
    }

    [Fact]
    public void Resolve_UnknownKey_ReturnsZero()
    {
        var store = new Structural.FactStore();
        store.Append(new("A", 10m, Recorded: Day(1), ValidFrom: Day(1)));

        Assert.Equal(0m, Resolve(store, "B", period: Day(2), evaluationTime: Day(9)));
    }

    private static decimal Resolve(Structural.FactStore store, string key, DateTime period, DateTime evaluationTime) =>
        new Structural.Resolver(store, new(period, evaluationTime)).Resolve(key);

    private static DateTime Day(int day) => new(2026, 1, day);
}
