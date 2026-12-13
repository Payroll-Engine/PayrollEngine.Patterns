using PayrollEngine.Patterns.RetroBoundaryGuard;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Retro Boundary Guard — all affected periods are checked before any is recalculated
/// </summary>
public class RetroBoundaryGuardTests
{
    [Fact]
    public void Plan_CorrectionInTheCurrentPeriod_HasNothingToRecalculate()
    {
        var guard = new Structural.RetroGuard([new Structural.ClosedBoundary(ClosedThrough: 2)]);

        var plan = guard.Plan(from: 6, current: 6);

        Assert.Empty(plan.Periods);
        Assert.Null(plan.Reason);
    }

    [Fact]
    public void Plan_SeveralViolations_ReportsTheEarliestPeriod()
    {
        var guard = new Structural.RetroGuard([new Structural.LockedBoundary(Locked: [4]), new Structural.ClosedBoundary(ClosedThrough: 2)]);

        Assert.Equal("P2 is closed", guard.Plan(from: 2, current: 6).Reason);
    }

    [Fact]
    public void Plan_OneTimeFieldWithoutPaymentInPeriod_IsRecalculated()
    {
        var guard = Guard();

        var plan = guard.Plan(new RealWorld.RetroRequest("Bonus", Start: new(2026, 2, 1)), current: new(2026, 3, 1));

        Assert.Null(plan.Reason);
        Assert.Equal([new DateTime(2026, 2, 1)], plan.Periods);
    }

    [Fact]
    public void Plan_OtherFieldAcrossOneTimePaymentPeriod_IsRecalculated()
    {
        var guard = Guard();

        var plan = guard.Plan(new RealWorld.RetroRequest("Salary", Start: new(2026, 1, 1)), current: new(2026, 3, 1));

        Assert.Null(plan.Reason);
        Assert.Equal(2, plan.Periods.Count);
    }

    private static RealWorld.RetroGuard Guard() =>
        new([new RealWorld.ClosedTaxYear(LastClosedYear: 2025), new RealWorld.OneTimePayment("Bonus", PaidIn: [new DateTime(2026, 1, 1)])]);
}
