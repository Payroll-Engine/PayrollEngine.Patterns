using PayrollEngine.Patterns.BackpayField;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Backpay Field — a correction paid under the rule of the payment period, refactored into origin-period recalculation
/// </summary>
public class BackpayFieldTests
{
    private static readonly Structural.PeriodRule Rule = new(new Dictionary<int, decimal> { [1] = 0.10m, [3] = 0.12m });

    [Fact]
    public void Settle_BackpayEntry_CorrectionFollowsThePaymentPeriodRate()
    {
        var settlement = new Structural.BackpayEntry(Rule).Settle(correctedPeriod: 1, originalBase: 100m, amount: 50m, paymentPeriod: 3, paymentPeriodBase: 100m);

        Assert.Equal(18m, settlement.PaymentContribution);
        Assert.Equal(0m, settlement.Difference);
    }

    [Fact]
    public void Settle_Recalculation_CorrectionFollowsTheOriginPeriodRate()
    {
        var settlement = new Structural.Recalculation(Rule).Settle(correctedPeriod: 1, originalBase: 100m, amount: 50m, paymentPeriod: 3, paymentPeriodBase: 100m);

        Assert.Equal(5m, settlement.Difference);
        Assert.Equal(12m, settlement.PaymentContribution);
    }

    [Fact]
    public void April_BackpayField_CeilingSwallowsTheBackPayContribution()
    {
        var result = new RealWorld.BackpayFieldPayrun(Contribution()).April([4800m, 4800m, 4800m], aprilSalary: 5100m, raise: 300m);

        Assert.Equal(0m, result.BackPayContribution);
        Assert.Equal(1940m, result.Total);
    }

    [Fact]
    public void April_Recalculation_EachMonthMeetsItsOwnCeiling()
    {
        var result = new RealWorld.RecalculatingPayrun(Contribution()).April([4800m, 4800m, 4800m], aprilSalary: 5100m, raise: 300m);

        Assert.Equal(60m, result.BackPayContribution);
        Assert.Equal(2000m, result.Total);
    }

    private static RealWorld.SocialContribution Contribution() => new(monthlyCeiling: 5000m, rate: 0.10m);
}
