using PayrollEngine.Patterns.NaivePeriodSum;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Naive Period Sum — summing replaced results double counts corrections, latest-per-period sums each period once
/// </summary>
public class NaivePeriodSumTests
{
    private static readonly Structural.Result[] Results = [new("P1", 100m), new("P1", 120m), new("P2", 100m)];

    [Fact]
    public void NaiveSum_CorrectedPeriod_CountsBothResults()
    {
        Assert.Equal(320m, Structural.Aggregation.NaiveSum(Results));
    }

    [Fact]
    public void LatestPerPeriod_CorrectedPeriod_CountsTheCorrectionOnly()
    {
        Assert.Equal(220m, Structural.Aggregation.LatestPerPeriod(Results));
    }

    [Fact]
    public void Run_NaiveYearToDate_OverWithholdsCumulativeTax()
    {
        var payroll = Payroll(latestPerPeriod: false);

        Assert.Equal(20200m, payroll.YearToDate(x => x.Gross));
        Assert.Equal(1640m, payroll.YearToDate(x => x.IncomeTax));
    }

    [Fact]
    public void Run_LatestPerPeriodYearToDate_WithholdsTheDueTax()
    {
        var payroll = Payroll(latestPerPeriod: true);

        Assert.Equal(15200m, payroll.YearToDate(x => x.Gross));
        Assert.Equal(640m, payroll.YearToDate(x => x.IncomeTax));
    }

    private static RealWorld.CumulativeTaxPayroll Payroll(bool latestPerPeriod)
    {
        var payroll = new RealWorld.CumulativeTaxPayroll(latestPerPeriod);
        var january = new DateTime(2026, 1, 1);
        payroll.Run(january, 5000m);
        payroll.Run(january, 5200m);
        payroll.Run(january.AddMonths(1), 5000m);
        payroll.Run(january.AddMonths(2), 5000m);
        return payroll;
    }
}
