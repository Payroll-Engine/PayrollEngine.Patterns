using PayrollEngine.Patterns.BaselinePreservation;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Baseline Preservation — the newest stored result is the baseline, including zero results
/// </summary>
public class BaselinePreservationTests
{
    [Fact]
    public void Baseline_NoStoredResult_IsZero()
    {
        Assert.Equal(0m, new Structural.ResultStore(storeEmpty: true).Baseline("P1"));
        Assert.Equal(0m, new Structural.ResultStore(storeEmpty: false).Baseline("P1"));
    }

    [Fact]
    public void Store_ZeroWithoutEmptyResults_KeepsTheEarlierBaseline()
    {
        var store = new Structural.ResultStore(storeEmpty: false);
        store.Store("P1", 100m);
        store.Store("P1", 0m);

        Assert.Equal(100m, store.Baseline("P1"));
    }

    [Fact]
    public void Store_ZeroWithEmptyResults_ReplacesTheEarlierBaseline()
    {
        var store = new Structural.ResultStore(storeEmpty: true);
        store.Store("P1", 100m);
        store.Store("P1", 0m);

        Assert.Equal(0m, store.Baseline("P1"));
    }

    [Fact]
    public void Baseline_OtherPeriod_IsNotAffected()
    {
        var store = new RealWorld.WageTypeResultStore(storeEmptyResults: true);
        store.Store(new DateTime(2026, 1, 1), 400m);
        store.Store(new DateTime(2026, 2, 1), 0m);

        Assert.Equal(400m, store.Baseline(new DateTime(2026, 1, 1)));
    }
}
