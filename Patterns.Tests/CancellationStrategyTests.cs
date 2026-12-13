using PayrollEngine.Patterns.CancellationStrategy;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Cancellation Strategy — the compensating value depends on the strategy of the field
/// </summary>
public class CancellationStrategyTests
{
    [Fact]
    public void Previous_NoEarlierValue_CompensatesWithZero()
    {
        var field = new Structural.Field(Structural.Resolution.Latest, new Structural.Previous());
        var only = field.Add(15m);

        Assert.Equal(0m, field.Cancel(only));
        Assert.Equal(0m, field.Value());
    }

    [Fact]
    public void Invert_SumField_RestoresTheSumBeforeTheCancelledValue()
    {
        var field = new Structural.Field(Structural.Resolution.Sum, new Structural.Invert());
        field.Add(10m);
        field.Add(20m);
        var wrong = field.Add(15m);

        field.Cancel(wrong);

        Assert.Equal(30m, field.Value());
    }

    [Fact]
    public void Strategy_WithoutOverride_FollowsTheTimeType()
    {
        Assert.Equal("Invert", new RealWorld.CaseField("Bonus", RealWorld.TimeType.Moment).Strategy.Name);
        Assert.Equal("Previous", new RealWorld.CaseField("Salary", RealWorld.TimeType.Period).Strategy.Name);
    }

    [Fact]
    public void Strategy_WithOverride_IgnoresTheTimeType()
    {
        var field = new RealWorld.CaseField("AdvancePayment", RealWorld.TimeType.Period, new RealWorld.ResetToDefault());

        Assert.Equal("Reset", field.Strategy.Name);
    }

    [Fact]
    public void Cancel_ChangeSet_LeavesOtherChangeSetsUntouched()
    {
        var bonus = new RealWorld.CaseField("Bonus", RealWorld.TimeType.Moment);
        var log = new RealWorld.CaseChangeLog();
        log.Add(1, new RealWorld.CaseValue(bonus, 500m, Start: new(2026, 3, 2)));
        log.Add(2, new RealWorld.CaseValue(bonus, 1000m, Start: new(2026, 3, 10)));

        var compensations = log.Cancel(2);

        Assert.Single(compensations);
        Assert.Equal(500m, log.MarchValue(bonus));
    }
}
