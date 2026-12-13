using System.Globalization;

namespace PayrollEngine.Patterns.OriginPeriodRecalculation;

/// <summary>
/// Origin-Period Recalculation — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var log = new FactLog();
        log.Add(new Fact(100m, ValidFrom: Month(10), Recorded: new DateTime(2026, 9, 25)));
        var rule = new CappedRule(Cap: 150m, Rate: 0.1m);
        var payroll = new Payroll(log, rule);

        var paid = payroll.Calculate(Month(10), evaluation: new DateTime(2026, 10, 31));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Paid in October: {paid:0.##}"));

        // the correction for October is entered in November, with its origin date
        log.Add(new Fact(140m, ValidFrom: Month(10), Recorded: new DateTime(2026, 11, 10)));
        var evaluation = new DateTime(2026, 11, 30);
        var affected = log.AffectedPeriods(lastEvaluation: new DateTime(2026, 10, 31), current: Month(11));
        output.WriteLine($"Affected periods: {string.Join(", ", affected.Select(x => x.ToString("yyyy-MM", CultureInfo.InvariantCulture)))}");

        var recalculated = payroll.Calculate(Month(10), evaluation);
        var correction = recalculated - paid;
        var november = payroll.Calculate(Month(11), evaluation);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Origin-period recalculation: October {recalculated:0.##}, correction {correction:0.##}, November {november:0.##}, payout {november + correction:0.##}"));

        var backPay = log.Value(Month(10), evaluation) - log.Value(Month(10), new DateTime(2026, 10, 31));
        var backPayBase = log.Value(Month(11), evaluation) + backPay;
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Back pay in current period: November base {backPayBase}, payout {rule.Calculate(backPayBase):0.##}"));
    }

    private static DateTime Month(int month) => new(2026, month, 1);

    /// <summary>
    /// The 'Fact': a value from its origin period, with its recording time
    /// </summary>
    internal sealed record Fact(decimal Value, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The 'FactLog': resolves values and finds the periods affected by facts recorded after the last run
    /// </summary>
    internal sealed class FactLog
    {
        private readonly List<Fact> facts = [];

        public void Add(Fact fact) => facts.Add(fact);

        public decimal Value(DateTime period, DateTime evaluation) =>
            facts.Where(x => x.Recorded <= evaluation && x.ValidFrom <= period)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Recorded)
                .Select(x => x.Value)
                .LastOrDefault();

        public IReadOnlyList<DateTime> AffectedPeriods(DateTime lastEvaluation, DateTime current)
        {
            var earliest = facts.Where(x => x.Recorded > lastEvaluation && x.ValidFrom < current)
                .Select(x => (DateTime?)x.ValidFrom)
                .Min();
            var periods = new List<DateTime>();
            for (var period = earliest; period < current; period = period.Value.AddMonths(1))
            {
                periods.Add(period!.Value);
            }
            return periods;
        }
    }

    /// <summary>
    /// The 'Rule': a period calculation that is not linear — the cap applies per period
    /// </summary>
    internal sealed record CappedRule(decimal Cap, decimal Rate)
    {
        public decimal Calculate(decimal value) => Math.Min(value, Cap) * Rate;
    }

    /// <summary>
    /// The 'Payroll': calculates any period, the origin period of a correction included
    /// </summary>
    internal sealed class Payroll(FactLog log, CappedRule rule)
    {
        public decimal Calculate(DateTime period, DateTime evaluation) => rule.Calculate(log.Value(period, evaluation));
    }
}
