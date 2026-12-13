using PayrollEngine.Patterns.DifferenceSettlement;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Difference Settlement — the delta runs once, in the current period, with sign
/// </summary>
public class DifferenceSettlementTests
{
    [Fact]
    public void Run_NoRetroPeriods_SettlesZero()
    {
        var payrun = new Structural.Payrun(new Dictionary<string, decimal>(), new Structural.BaseRule(_ => 12m), deltaInRetro: false);

        Assert.Equal(0m, Assert.Single(payrun.Run(retroPeriods: [])).Value);
    }

    [Fact]
    public void Run_Overpaid_SettlesNegativeDelta()
    {
        var stored = new Dictionary<string, decimal> { ["P1"] = 10m };
        var payrun = new Structural.Payrun(stored, new Structural.BaseRule(_ => 7m), deltaInRetro: false);

        Assert.Equal(-3m, Assert.Single(payrun.Run(retroPeriods: ["P1"])).Value);
    }

    [Fact]
    public void Run_DeltaInLegalClusterOnly_SettlesOnce()
    {
        var payrun = new RealWorld.Payrun(Stored(), new RealWorld.WageType(100, "BaseSalary", _ => 5200m), RealWorld.Cluster.Legal);

        payrun.Run(retroPeriods: [Month(9), Month(10)], current: Month(11));

        Assert.Equal(1200m, Assert.Single(payrun.DeltaResults).Value);
    }

    [Fact]
    public void Run_DeltaInRetroClusterOnly_NeverReachesThePayslip()
    {
        var payrun = new RealWorld.Payrun(Stored(), new RealWorld.WageType(100, "BaseSalary", _ => 5200m), RealWorld.Cluster.Retro);

        var payslip = payrun.Run(retroPeriods: [Month(9), Month(10)], current: Month(11));

        Assert.DoesNotContain(payslip, x => x.Number == 102);
    }

    private static RealWorld.WageTypeResults Stored()
    {
        var stored = new RealWorld.WageTypeResults();
        stored.Store(Month(9), 4600m);
        stored.Store(Month(10), 4600m);
        return stored;
    }

    private static DateTime Month(int month) => new(2026, month, 1);
}
