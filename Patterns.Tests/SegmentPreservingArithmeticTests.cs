using PayrollEngine.Patterns.SegmentPreservingArithmetic;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Segment-Preserving Arithmetic — edge cases of the segment operators
/// </summary>
public class SegmentPreservingArithmeticTests
{
    [Fact]
    public void Get_OperandsShareTheBoundariesOfAllRequestedFields()
    {
        var provider = new Structural.ValueProvider();
        provider.Define("X", Structural.TimeType.Period, Value(1m, Day(1)), Value(2m, Day(4)));
        provider.Define("Y", Structural.TimeType.Period, Value(1m, Day(1)), Value(3m, Day(7)));

        var values = provider.Get(Day(1), Day(10), "X", "Y");

        Assert.Equal([Day(1), Day(4), Day(7)], values["X"].Segments.Select(x => x.Start));
        Assert.Equal([Day(1), Day(4), Day(7)], values["Y"].Segments.Select(x => x.Start));
    }

    [Fact]
    public void Get_ValueStartingBeforePeriod_AddsNoBoundary()
    {
        var provider = new Structural.ValueProvider();
        provider.Define("X", Structural.TimeType.CalendarPeriod, Value(100m, new DateTime(2025, 12, 15)));

        var segment = Assert.Single(provider.Get(Day(1), Day(10), "X")["X"].Segments);

        Assert.Equal(100m, segment.Value);
    }

    [Fact]
    public void Multiply_OperandWithoutValue_YieldsZeroForTheSegment()
    {
        var provider = new Structural.ValueProvider();
        provider.Define("X", Structural.TimeType.CalendarPeriod, Value(100m, Day(1)));
        provider.Define("Y", Structural.TimeType.Period, Value(0.5m, Day(6)));

        var values = provider.Get(Day(1), Day(10), "X", "Y");
        var product = values["X"] * values["Y"];

        Assert.Equal([0m, 25m], product.Segments.Select(x => x.Value));
    }

    [Fact]
    public void Multiply_NoChangeWithinPeriod_EqualsProductOfPeriodValues()
    {
        var provider = new Structural.ValueProvider();
        provider.Define("X", Structural.TimeType.CalendarPeriod, Value(100m, Day(1)));
        provider.Define("Y", Structural.TimeType.Period, Value(0.5m, Day(1)));

        var values = provider.Get(Day(1), Day(10), "X", "Y");

        Assert.Equal(values["X"].Sum() * values["Y"].WeightedAverage(), (values["X"] * values["Y"]).Sum());
    }

    [Fact]
    public void Multiply_TwoCalendarPeriodOperands_ProratesTwice()
    {
        var provider = new Structural.ValueProvider();
        provider.Define("X", Structural.TimeType.CalendarPeriod, Value(100m, Day(6)));
        provider.Define("Y", Structural.TimeType.CalendarPeriod, Value(1m, Day(6)));

        var values = provider.Get(Day(1), Day(10), "X", "Y");

        Assert.Equal(25m, (values["X"] * values["Y"]).Sum());
    }

    private static Structural.TimeValue Value(decimal value, DateTime start) => new(value, start);

    private static DateTime Day(int day) => new(2026, 1, day);
}
