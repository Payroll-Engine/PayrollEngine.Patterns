using PayrollEngine.Patterns.RetroSwitchOff;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Retro Switch-off as Workaround — a run without retro consumes pending changes, fixing the cause keeps them
/// </summary>
public class RetroSwitchOffTests
{
    [Fact]
    public void Run_RetroOff_ConsumesPendingChangesWithoutSettling()
    {
        var payroll = new Structural.Payroll();
        payroll.Change("P1", 10m);

        Assert.Equal(0m, payroll.Run(retro: false));
        Assert.Equal(0, payroll.PendingCount);
        Assert.Equal(0m, payroll.Run(retro: true));
    }

    [Fact]
    public void Run_RetroOn_SettlesPendingChanges()
    {
        var payroll = new Structural.Payroll();
        payroll.Change("P1", 10m);

        Assert.Equal(10m, payroll.Run(retro: true));
    }

    [Fact]
    public void Run_MissingLookup_FailsWithoutConsumingPendingChanges()
    {
        var payroll = new RealWorld.Payroll(lookupMonths: [1, 3, 4]);
        payroll.EnterRaise(raise: 300m, fromMonth: 2, enteredMonth: 4);

        var result = payroll.Run(month: 4, retro: true);

        Assert.Equal("retro run of February fails, lookup missing", result.Issue);
        Assert.Equal(2, payroll.PendingCount);
    }

    [Fact]
    public void Run_CauseFixed_PaysBackPayForEveryRecalculatedMonth()
    {
        var payroll = new RealWorld.Payroll(lookupMonths: [1, 2, 3, 4]);
        payroll.EnterRaise(raise: 300m, fromMonth: 2, enteredMonth: 4);

        Assert.Equal(600m, payroll.Run(month: 4, retro: true).BackPay);
    }
}
