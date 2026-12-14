using PayrollEngine.Patterns.TritemporalEventSourcing;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Tritemporal Event Sourcing — unique transaction time, and one resolution for data and rules
/// </summary>
public class TritemporalEventSourcingTests
{
    [Fact]
    public void TryAppend_DuplicateRecordingTime_IsRejectedAndNotStored()
    {
        var log = new Structural.EventLog();
        log.TryAppend(new Structural.Event("A", 100m, ValidFrom: Date(2026, 1, 1), Recorded: Date(2026, 1, 5)), out _);

        var appended = log.TryAppend(new Structural.Event("A", 999m, ValidFrom: Date(2026, 1, 1), Recorded: Date(2026, 1, 5)), out var error);

        Assert.False(appended);
        Assert.NotNull(error);
        Assert.Equal(100m, log.Resolve("A", new Structural.Coordinates(Date(2026, 2, 1), Date(2026, 12, 31))));
    }

    [Fact]
    public void TryAppend_SameRecordingTimeOtherKey_IsAccepted()
    {
        var log = new Structural.EventLog();
        log.TryAppend(new Structural.Event("A", 100m, ValidFrom: Date(2026, 1, 1), Recorded: Date(2026, 1, 5)), out _);

        Assert.True(log.TryAppend(new Structural.Event("B", 200m, ValidFrom: Date(2026, 1, 1), Recorded: Date(2026, 1, 5)), out _));
    }

    [Fact]
    public void Resolve_EventRecordedAfterEvaluation_IsInvisible()
    {
        var log = new Structural.EventLog();
        log.TryAppend(new Structural.Event("A", 100m, ValidFrom: Date(2026, 1, 1), Recorded: Date(2026, 1, 1)), out _);
        log.TryAppend(new Structural.Event("A", 110m, ValidFrom: Date(2026, 1, 1), Recorded: Date(2026, 4, 10)), out _);

        Assert.Equal(100m, log.Resolve("A", new Structural.Coordinates(Date(2026, 1, 1), Date(2026, 4, 9))));
        Assert.Equal(110m, log.Resolve("A", new Structural.Coordinates(Date(2026, 1, 1), Date(2026, 4, 10))));
    }

    [Fact]
    public void Resolve_CorrectionRecordedAfterPlannedValue_LatestRecordedWins()
    {
        var log = new Structural.EventLog();
        log.TryAppend(new Structural.Event("A", 100m, ValidFrom: Date(2026, 1, 1), Recorded: Date(2025, 12, 15)), out _);
        // planned value from December, recorded in September
        log.TryAppend(new Structural.Event("A", 130m, ValidFrom: Date(2026, 12, 1), Recorded: Date(2026, 9, 10)), out _);
        // open-ended correction from April, recorded in October
        log.TryAppend(new Structural.Event("A", 110m, ValidFrom: Date(2026, 4, 1), Recorded: Date(2026, 10, 5)), out _);

        Assert.Equal(130m, log.Resolve("A", new Structural.Coordinates(Date(2026, 12, 1), Date(2026, 9, 30))));
        Assert.Equal(110m, log.Resolve("A", new Structural.Coordinates(Date(2026, 12, 1), Date(2026, 12, 31))));
        Assert.Equal(100m, log.Resolve("A", new Structural.Coordinates(Date(2026, 3, 1), Date(2026, 12, 31))));
    }

    [Fact]
    public void Calculate_CorrectedRateVersionWithSameValidFrom_LatestCreatedWins()
    {
        var store = new RealWorld.TimeCube();
        store.AddSalary(new RealWorld.CaseValue(5000m, Start: Date(2026, 1, 1), Created: Date(2025, 12, 1)));
        store.AddRate(new RealWorld.RateVersion(0.10m, ValidFrom: Date(2026, 1, 1), Created: Date(2025, 12, 1)));
        store.AddRate(new RealWorld.RateVersion(0.12m, ValidFrom: Date(2026, 7, 1), Created: Date(2026, 6, 1)));
        // corrected version of the first rate, created after the second version
        store.AddRate(new RealWorld.RateVersion(0.11m, ValidFrom: Date(2026, 1, 1), Created: Date(2026, 8, 1)));
        var engine = new RealWorld.CalculationEngine(store);

        Assert.Equal(550m, engine.Calculate(Date(2026, 3, 1), Date(2026, 8, 31)).Contribution);
        Assert.Equal(600m, engine.Calculate(Date(2026, 9, 1), Date(2026, 8, 31)).Contribution);
    }

    [Fact]
    public void Calculate_RateVersionCreatedAfterEvaluation_IsNotApplied()
    {
        var store = new RealWorld.TimeCube();
        store.AddSalary(new RealWorld.CaseValue(5000m, Start: Date(2026, 1, 1), Created: Date(2025, 12, 1)));
        store.AddRate(new RealWorld.RateVersion(0.10m, ValidFrom: Date(2026, 1, 1), Created: Date(2025, 12, 1)));
        store.AddRate(new RealWorld.RateVersion(0.12m, ValidFrom: Date(2026, 7, 1), Created: Date(2026, 6, 1)));
        var engine = new RealWorld.CalculationEngine(store);

        Assert.Equal(500m, engine.Calculate(Date(2026, 9, 1), Date(2026, 5, 31)).Contribution);
        Assert.Equal(600m, engine.Calculate(Date(2026, 9, 1), Date(2026, 6, 1)).Contribution);
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);
}
