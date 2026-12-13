using PayrollEngine.Patterns.SingleProration;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Single Proration — one factor per period, applied once to period amounts and never to derived amounts
/// </summary>
public class SingleProrationTests
{
    [Fact]
    public void Calculate_DerivedAmount_IsNotProratedAgain()
    {
        var results = new Structural.Pipeline(new Structural.Proration(Days: 15, PeriodDays: 30)).Calculate(monthlyA: 100m, monthlyC: 20m);

        Assert.Equal(50m, results.A);
        Assert.Equal(5m, results.B);
    }

    [Fact]
    public void Apply_FactorAsFraction_StaysExact()
    {
        Assert.Equal(2400m, new RealWorld.ProrationFactor(16, 31).Apply(4650m));
    }

    [Fact]
    public void Calculate_JoinerMidMonth_CountsTheEntryDay()
    {
        var payslip = Calculate(new DateTime(2026, 3, 16));

        Assert.Equal(new RealWorld.ProrationFactor(16, 31), payslip.Factor);
        Assert.Equal(120m, payslip.PensionContribution);
    }

    [Fact]
    public void Calculate_EntryBeforePeriod_PaysTheFullMonth()
    {
        var payslip = Calculate(new DateTime(2025, 11, 1));

        Assert.Equal(4650m, payslip.BaseSalary);
        Assert.Equal(310m, payslip.MealAllowance);
    }

    private static RealWorld.Payslip Calculate(DateTime entry) =>
        new RealWorld.Payrun().Calculate(new RealWorld.Contract(MonthlySalary: 4650m, MonthlyMealAllowance: 310m, PensionRate: 0.05m),
            new DateTime(2026, 3, 1), entry);
}
