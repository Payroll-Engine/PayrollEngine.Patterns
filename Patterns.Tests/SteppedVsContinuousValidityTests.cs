using PayrollEngine.Patterns.SteppedVsContinuousValidity;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Stepped vs. Continuous Validity — edge cases of version selection and segmentation
/// </summary>
public class SteppedVsContinuousValidityTests
{
    private static readonly Structural.Knowledge AllKnown = new(Day(31));

    [Fact]
    public void Active_NoVersionKnown_ReturnsNull()
    {
        var versions = new Structural.VersionedData();
        versions.Append(new("v1", ValidFrom: Day(1), Recorded: Day(5)));

        Assert.Null(versions.Active(Day(1), new Structural.Knowledge(Day(4))));
    }

    [Fact]
    public void Active_VersionStartingWithinPeriod_IsActiveForThatPeriod()
    {
        var versions = new Structural.VersionedData();
        versions.Append(new("v1", ValidFrom: Day(1), Recorded: Day(1)));
        versions.Append(new("v2", ValidFrom: Day(15), Recorded: Day(1)));

        // period day 11 to day 20: the version is selected by the period end
        Assert.Equal("v2", versions.Active(Day(20), AllKnown)?.Name);
    }

    [Fact]
    public void Active_VersionStartingAfterPeriodEnd_IsNotActiveForThatPeriod()
    {
        var versions = new Structural.VersionedData();
        versions.Append(new("v1", ValidFrom: Day(1), Recorded: Day(1)));
        versions.Append(new("v2", ValidFrom: Day(15), Recorded: Day(1)));

        Assert.Equal("v1", versions.Active(Day(14), AllKnown)?.Name);
        Assert.Equal("v2", versions.Active(Day(15), AllKnown)?.Name);
    }

    [Fact]
    public void Segments_NoValues_SingleEmptySegment()
    {
        var segment = Assert.Single(new Structural.TimeData().Segments(Day(1), Day(10), AllKnown));

        Assert.Equal((Day(1), Day(10)), (segment.Start, segment.End));
        Assert.Empty(segment.Values);
    }

    [Fact]
    public void Segments_ValueEndingOnPeriodEnd_AddsNoSegment()
    {
        var timeData = new Structural.TimeData();
        timeData.Append(new("A", 1m, Start: Day(1), End: Day(10), Recorded: Day(1)));

        var segment = Assert.Single(timeData.Segments(Day(1), Day(10), AllKnown));

        Assert.Equal(1m, Assert.Single(segment.Values).Value);
    }

    [Fact]
    public void Segments_ValueStartingBeforePeriod_SplitsAtItsEnd()
    {
        var timeData = new Structural.TimeData();
        timeData.Append(new("A", 1m, Start: new DateTime(2025, 12, 20), End: Day(4), Recorded: Day(1)));

        var segments = timeData.Segments(Day(1), Day(10), AllKnown).ToList();

        Assert.Equal([(Day(1), Day(4)), (Day(5), Day(10))], segments.Select(x => (x.Start, x.End)));
        Assert.Single(segments[0].Values);
        Assert.Empty(segments[1].Values);
    }

    [Fact]
    public void Segments_ValueStartingAfterPeriod_IsIgnored()
    {
        var timeData = new Structural.TimeData();
        timeData.Append(new("A", 1m, Start: Day(11), End: null, Recorded: Day(1)));

        var segment = Assert.Single(timeData.Segments(Day(1), Day(10), AllKnown));

        Assert.Empty(segment.Values);
    }

    [Fact]
    public void Segments_OverlappingValuesOfOneField_LatestRecordedWins()
    {
        var timeData = new Structural.TimeData();
        timeData.Append(new("A", 1m, Start: Day(1), End: null, Recorded: Day(1)));
        timeData.Append(new("A", 2m, Start: Day(1), End: Day(5), Recorded: Day(2)));

        var segments = timeData.Segments(Day(1), Day(10), AllKnown).ToList();

        Assert.Equal([2m, 1m], segments.Select(x => Assert.Single(x.Values).Value));
    }

    private static DateTime Day(int day) => new(2026, 1, day);
}
