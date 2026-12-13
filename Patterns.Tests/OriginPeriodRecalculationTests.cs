using PayrollEngine.Patterns.OriginPeriodRecalculation;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Origin-Period Recalculation — affected periods and the effect of per-period rules
/// </summary>
public class OriginPeriodRecalculationTests
{
    [Fact]
    public void AffectedPeriods_NothingRecordedSinceLastRun_IsEmpty()
    {
        var log = new Structural.FactLog();
        log.Add(new Structural.Fact(100m, ValidFrom: Month(10), Recorded: new(2026, 9, 25)));

        Assert.Empty(log.AffectedPeriods(lastEvaluation: new(2026, 10, 31), current: Month(11)));
    }

    [Fact]
    public void AffectedPeriods_FutureFact_IsNotRetroactive()
    {
        var log = new Structural.FactLog();
        log.Add(new Structural.Fact(100m, ValidFrom: Month(12), Recorded: new(2026, 11, 10)));

        Assert.Empty(log.AffectedPeriods(lastEvaluation: new(2026, 10, 31), current: Month(11)));
    }

    [Fact]
    public void AffectedPeriods_SeveralCorrections_StartAtTheEarliestOrigin()
    {
        var log = new Structural.FactLog();
        log.Add(new Structural.Fact(120m, ValidFrom: Month(10), Recorded: new(2026, 11, 3)));
        log.Add(new Structural.Fact(110m, ValidFrom: Month(8), Recorded: new(2026, 11, 5)));

        Assert.Equal([Month(8), Month(9), Month(10)], log.AffectedPeriods(lastEvaluation: new(2026, 10, 31), current: Month(11)));
    }

    [Fact]
    public void Calculate_BelowTheCeiling_BackPayAndRecalculationAgree()
    {
        var salaries = new RealWorld.CaseValueLog();
        salaries.Add(new RealWorld.CaseValue(4600m, Start: Month(9), Created: new(2026, 8, 20)));
        salaries.Add(new RealWorld.CaseValue(4700m, Start: Month(9), Created: new(2026, 11, 10)));
        var rule = new RealWorld.ContributionRule(MonthlyCeiling: 5000m, Rate: 0.10m);
        var payrun = new RealWorld.Payrun(salaries, rule);
        var evaluation = new DateTime(2026, 11, 30);

        var retro = 2 * (payrun.Calculate(Month(9), evaluation).Contribution - rule.Calculate(4600m).Contribution);
        var recalculated = payrun.Calculate(Month(11), evaluation).Contribution + retro;
        var backPay = rule.Calculate(4700m + 2 * 100m).Contribution;

        Assert.Equal(recalculated, backPay);
    }

    private static DateTime Month(int month) => new(2026, month, 1);
}
