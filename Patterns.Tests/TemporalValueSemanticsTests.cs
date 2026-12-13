using PayrollEngine.Patterns.TemporalValueSemantics;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Temporal Value Semantics — edge cases of the time types
/// </summary>
public class TemporalValueSemanticsTests
{
    [Fact]
    public void Moment_ValueOutsidePeriod_IsExcluded()
    {
        var values = Distribute(new Structural.Moment(), Value(100m, Day(11)));

        Assert.Empty(values);
    }

    [Fact]
    public void Moment_ValuesOnPeriodBoundaries_AreIncluded()
    {
        var values = Distribute(new Structural.Moment(), Value(100m, Day(1)), Value(50m, Day(10)));

        Assert.Equal(150m, Assert.Single(values).Value);
    }

    [Fact]
    public void Timeless_ValueStartingAfterPeriod_StillHolds()
    {
        var values = Distribute(new Structural.Timeless(), Value(100m, Day(1)), Value(200m, Day(20)));

        Assert.Equal(200m, Assert.Single(values).Value);
    }

    [Fact]
    public void CalendarPeriod_ValueFromBeforePeriod_IsNotScaled()
    {
        var values = Distribute(new Structural.CalendarPeriod(), Value(100m, new DateTime(2025, 12, 1)));

        Assert.Equal(100m, Assert.Single(values).Value);
    }

    [Fact]
    public void CalendarPeriod_StartWithinPeriod_LeavesTheDaysBeforeEmpty()
    {
        var values = Distribute(new Structural.CalendarPeriod(), Value(100m, Day(9)));

        var value = Assert.Single(values);
        Assert.Equal((Day(9), Day(10)), (value.Start, value.End));
        Assert.Equal(20m, value.Value);
    }

    [Fact]
    public void CalendarPeriod_UnchangedValueReentered_SumsToFullValue()
    {
        var values = Distribute(new Structural.CalendarPeriod(), Value(100m, Day(1)), Value(100m, Day(4)));

        Assert.Equal(100m, values.Sum(x => x.Value));
    }

    [Fact]
    public void Period_CorrectionWithSameStart_LatestRecordedWins()
    {
        var values = Distribute(new Structural.Period(), Value(0.5m, Day(1)), Value(0.4m, Day(1)));

        Assert.Equal(0.4m, Assert.Single(values).Value);
    }

    private static Structural.TimeValue Value(decimal value, DateTime start) => new(value, start);

    private static IReadOnlyList<Structural.PeriodValue> Distribute(Structural.ITimeType timeType,
        params Structural.TimeValue[] values)
    {
        var field = new Structural.TimeField("X", timeType);
        foreach (var value in values)
        {
            field.Add(value);
        }
        return field.Distribute(Day(1), Day(10));
    }

    private static DateTime Day(int day) => new(2026, 1, day);
}
