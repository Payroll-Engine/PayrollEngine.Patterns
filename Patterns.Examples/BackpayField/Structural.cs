using System.Globalization;

namespace PayrollEngine.Patterns.BackpayField;

/// <summary>
/// Backpay Field — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var rule = new PeriodRule(new Dictionary<int, decimal> { [1] = 0.10m, [2] = 0.10m, [3] = 0.12m });
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"P1 paid: base 100, contribution {rule.Contribution(1, 100m):0.##} at 10%"));

        var backpay = new BackpayEntry(rule).Settle(correctedPeriod: 1, originalBase: 100m, amount: 50m, paymentPeriod: 3, paymentPeriodBase: 100m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Backpay field: 50 added to P3, base {backpay.PaymentBase:0.##}, contribution {backpay.PaymentContribution:0.##} at 12%; P1 stays at {rule.Contribution(1, 100m):0.##}"));

        var recalculation = new Recalculation(rule).Settle(correctedPeriod: 1, originalBase: 100m, amount: 50m, paymentPeriod: 3, paymentPeriodBase: 100m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Origin-period recalculation: P1 base 150, contribution {recalculation.OriginContribution:0.##} at 10%, difference {recalculation.Difference:0.##} settled in P3; " +
            $"P3 base {recalculation.PaymentBase:0.##}, contribution {recalculation.PaymentContribution:0.##}"));
    }

    /// <summary>
    /// The rule of each period: a contribution rate that changes in P3
    /// </summary>
    internal sealed class PeriodRule(IReadOnlyDictionary<int, decimal> rates)
    {
        public decimal Contribution(int period, decimal amount) => amount * rates[period];
    }

    /// <summary>
    /// The settlement of a correction
    /// </summary>
    internal sealed record Settlement(decimal PaymentBase, decimal PaymentContribution, decimal OriginContribution, decimal Difference);

    /// <summary>
    /// The 'AntiPattern': the correction is an amount in the payment period and follows its rule
    /// </summary>
    internal sealed class BackpayEntry(PeriodRule rule)
    {
        public Settlement Settle(int correctedPeriod, decimal originalBase, decimal amount, int paymentPeriod, decimal paymentPeriodBase)
        {
            var paymentBase = paymentPeriodBase + amount;
            return new(paymentBase, rule.Contribution(paymentPeriod, paymentBase), rule.Contribution(correctedPeriod, originalBase), 0m);
        }
    }

    /// <summary>
    /// The 'RefactoredSolution': the corrected period is recalculated under its own rule; only the difference is paid later
    /// </summary>
    internal sealed class Recalculation(PeriodRule rule)
    {
        public Settlement Settle(int correctedPeriod, decimal originalBase, decimal amount, int paymentPeriod, decimal paymentPeriodBase)
        {
            var recalculated = rule.Contribution(correctedPeriod, originalBase + amount);
            var difference = recalculated - rule.Contribution(correctedPeriod, originalBase);
            return new(paymentPeriodBase, rule.Contribution(paymentPeriod, paymentPeriodBase), recalculated, difference);
        }
    }
}
