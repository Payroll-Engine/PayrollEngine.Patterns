using PayrollEngine.Patterns.PeriodAssignment;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Period Assignment — edge cases of the assignment date at cycle boundaries
/// </summary>
public class PeriodAssignmentTests
{
    [Fact]
    public void Assign_PayDateEqualsPeriodEnd_BothAssignmentsAgree()
    {
        var period = new Structural.Period("P", Start: Day(6), End: Day(10), PayDate: Day(10));

        Assert.Equal(Engine(Structural.Assignment.PeriodEnd).Assign(period), Engine(Structural.Assignment.PayDate).Assign(period));
    }

    [Fact]
    public void Assign_PeriodAcrossTheCycleBoundary_PeriodEndAssignsTheNewCycle()
    {
        var period = new Structural.Period("P", Start: Day(8), End: Day(12), PayDate: Day(14));

        Assert.Equal(new Structural.Assigned(Cycle: 2, Version: "v2"), Engine(Structural.Assignment.PeriodEnd).Assign(period));
    }

    [Fact]
    public void Assign_VersionStartingOnTheAssignmentDate_IsActive()
    {
        var engine = Engine(Structural.Assignment.PeriodEnd);

        Assert.Equal("v1", engine.Assign(new("P", Start: Day(6), End: Day(10), PayDate: Day(12))).Version);
        Assert.Equal("v2", engine.Assign(new("P", Start: Day(7), End: Day(11), PayDate: Day(13))).Version);
    }

    [Fact]
    public void Calculate_PeriodEndAssignment_IgnoresThePayDate()
    {
        var payroll = Payroll(RealWorld.CycleAssignment.PeriodEnd);
        var december = Job(2026, 12);

        var regular = payroll.Calculate(december, History());
        var early = payroll.Calculate(december with { PayDate = new DateTime(2026, 12, 30) }, History());

        Assert.Equal(regular, early);
        Assert.Equal(2026, regular.TaxYear);
    }

    [Fact]
    public void Calculate_FirstPeriodOfTheTaxYear_StartsWithAnEmptyYearToDate()
    {
        var history = History().Append(Job(2026, 12)).ToList();

        var january = Payroll(RealWorld.CycleAssignment.PeriodEnd).Calculate(Job(2027, 1), history);

        Assert.Equal(2027, january.TaxYear);
        Assert.Equal(0m, january.YearToDateBefore);
        Assert.Equal(660m, january.Contribution);
    }

    [Fact]
    public void Calculate_PayDateAssignment_CountsThePeriodsPaidInTheTaxYear()
    {
        // December 2025 is paid in January 2026 and belongs to the tax year 2026
        var november = Payroll(RealWorld.CycleAssignment.PayDate).Calculate(Job(2026, 11), History().Take(11));

        Assert.Equal(2026, november.TaxYear);
        Assert.Equal(66000m, november.YearToDateBefore);
        Assert.Equal(400m, november.Contribution);
    }

    private static Structural.Engine Engine(Structural.Assignment assignment)
    {
        var versions = new Structural.VersionedData();
        versions.Append(new("v1", ValidFrom: Day(1)));
        versions.Append(new("v2", ValidFrom: Day(11)));
        return new(new Structural.Calendar(assignment, FirstCycleStart: Day(1), CycleDays: 10), versions);
    }

    private static RealWorld.Payroll Payroll(RealWorld.CycleAssignment assignment)
    {
        var rates = new RealWorld.RateTable();
        rates.Publish(new(0.10m, ValidFrom: new DateTime(2026, 1, 1)));
        rates.Publish(new(0.11m, ValidFrom: new DateTime(2027, 1, 1)));
        return new(new RealWorld.PayCalendar(assignment), rates, annualCeiling: 70000m);
    }

    /// <summary>
    /// The jobs of December 2025 to November 2026, paid on the 5th of the following month
    /// </summary>
    private static List<RealWorld.PayrunJob> History() =>
        Enumerable.Range(0, 12).Select(month => Job(new DateTime(2025, 12, 1).AddMonths(month))).ToList();

    private static RealWorld.PayrunJob Job(int year, int month) => Job(new DateTime(year, month, 1));

    private static RealWorld.PayrunJob Job(DateTime periodStart) =>
        new(periodStart, RealWorld.PayCalendar.PayDate(periodStart), Salary: 6000m);

    private static DateTime Day(int day) => new(2026, 1, day);
}
