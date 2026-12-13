using PayrollEngine.Patterns.SelfExpiringValue;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Self-Expiring Value — the end date bounds the value, including partial months
/// </summary>
public class SelfExpiringValueTests
{
    [Fact]
    public void Covers_EndDate_IsInclusive()
    {
        var value = new Structural.TimeValue(200m, Start: Date(2026, 2, 1), End: Date(2026, 4, 30));

        Assert.True(value.Covers(Date(2026, 4, 30)));
        Assert.False(value.Covers(Date(2026, 5, 1)));
    }

    [Fact]
    public void Value_AfterEndWithoutLaterValue_IsZero()
    {
        var store = new Structural.ValueStore();
        store.Add(new Structural.TimeValue(200m, Start: Date(2026, 2, 1), End: Date(2026, 4, 30)));

        Assert.Equal(0m, store.Value(Date(2026, 5, 1)));
    }

    [Fact]
    public void MonthValue_EndInsideMonth_IsProratedByCalendarDays()
    {
        var history = new RealWorld.CaseValueHistory();
        history.Add(new RealWorld.CaseValue(310m, Start: Date(2026, 5, 1), End: Date(2026, 5, 10), Created: Date(2026, 4, 1)));

        Assert.Equal(100m, history.MonthValue(Date(2026, 5, 1), evaluationDate: Date(2026, 4, 1)));
    }

    [Fact]
    public void MonthValue_ShorterNewerValue_DoesNotShortenTheOlderValue()
    {
        var history = new RealWorld.CaseValueHistory();
        history.Add(new RealWorld.CaseValue(300m, Start: Date(2026, 2, 1), End: Date(2026, 4, 30), Created: Date(2026, 1, 20)));
        history.Add(new RealWorld.CaseValue(300m, Start: Date(2026, 2, 1), End: Date(2026, 3, 31), Created: Date(2026, 3, 1)));

        Assert.Equal(300m, history.MonthValue(Date(2026, 4, 1), evaluationDate: Date(2026, 3, 31)));
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);
}
