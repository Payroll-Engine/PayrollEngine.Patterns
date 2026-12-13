using System.Globalization;

namespace PayrollEngine.Patterns.OriginPeriodRecalculation;

/// <summary>
/// Origin-Period Recalculation — real-world code: a retroactive raise against a monthly contribution ceiling
/// </summary>
/// <remarks>The ceiling and the rate are illustrative, not statutory.</remarks>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var salaries = new CaseValueLog();
        salaries.Add(new CaseValue(4600m, Start: Month(9), Created: new DateTime(2026, 8, 20)));
        var rule = new ContributionRule(MonthlyCeiling: 5000m, Rate: 0.10m);
        var payrun = new Payrun(salaries, rule);
        var results = new ResultStore();
        results.Store(Month(9), payrun.Calculate(Month(9), EndOf(Month(9))));
        results.Store(Month(10), payrun.Calculate(Month(10), EndOf(Month(10))));

        salaries.Add(new CaseValue(5200m, Start: Month(9), Created: new DateTime(2026, 11, 10)));
        output.WriteLine("Correction recorded 2026-11-10: salary 5,200.00 from 2026-09 (paid: 4,600.00)");

        var evaluation = EndOf(Month(11));
        var affected = salaries.AffectedPeriods(lastEvaluation: EndOf(Month(10)), current: Month(11));
        output.WriteLine($"Affected periods: {string.Join(", ", affected.Select(Format))}");

        var lines = new List<string>();
        var retro = 0m;
        foreach (var period in affected)
        {
            var recalculated = payrun.Calculate(period, evaluation);
            retro += recalculated.Contribution - results.Get(period).Contribution;
            lines.Add(string.Create(CultureInfo.InvariantCulture,
                $"{Format(period)} contribution {recalculated.Contribution:N2} (paid {results.Get(period).Contribution:N2})"));
        }
        var november = payrun.Calculate(Month(11), evaluation);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Origin-period recalculation: {string.Join(", ", lines)}, retro {retro:N2}, November {november.Contribution:N2}"));

        var backPay = affected.Sum(x => salaries.Salary(x, evaluation) - results.Get(x).Salary);
        var backPayResult = rule.Calculate(salaries.Salary(Month(11), evaluation) + backPay);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Back pay in November: contributory {backPayResult.Salary:N2} capped at {rule.MonthlyCeiling:N2}, " +
            $"contribution {backPayResult.Contribution:N2}, retro 0.00; {retro:N2} not collected"));
    }

    private static DateTime Month(int month) => new(2026, month, 1);

    private static DateTime EndOf(DateTime period) => period.AddMonths(1).AddDays(-1);

    private static string Format(DateTime period) => period.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>
    /// The 'Fact': a salary from its start, with its creation date
    /// </summary>
    internal sealed record CaseValue(decimal Salary, DateTime Start, DateTime Created);

    /// <summary>
    /// A stored period result
    /// </summary>
    internal sealed record PeriodResult(decimal Salary, decimal Contribution);

    /// <summary>
    /// The 'FactLog': resolves salaries and finds the periods affected by values created after the last run
    /// </summary>
    internal sealed class CaseValueLog
    {
        private readonly List<CaseValue> values = [];

        public void Add(CaseValue value) => values.Add(value);

        public decimal Salary(DateTime period, DateTime evaluationDate) =>
            values.Where(x => x.Created <= evaluationDate && x.Start <= period)
                .OrderBy(x => x.Start)
                .ThenBy(x => x.Created)
                .Select(x => x.Salary)
                .LastOrDefault();

        public IReadOnlyList<DateTime> AffectedPeriods(DateTime lastEvaluation, DateTime current)
        {
            var periods = new List<DateTime>();
            var earliest = values.Where(x => x.Created > lastEvaluation && x.Start < current).Select(x => (DateTime?)x.Start).Min();
            for (var period = earliest; period < current; period = period.Value.AddMonths(1))
            {
                periods.Add(period!.Value);
            }
            return periods;
        }
    }

    /// <summary>
    /// The 'Rule': a contribution on the salary up to a monthly ceiling
    /// </summary>
    internal sealed record ContributionRule(decimal MonthlyCeiling, decimal Rate)
    {
        public PeriodResult Calculate(decimal salary) => new(salary, Math.Min(salary, MonthlyCeiling) * Rate);
    }

    /// <summary>
    /// The 'Payroll': calculates any period under an evaluation date
    /// </summary>
    internal sealed class Payrun(CaseValueLog salaries, ContributionRule rule)
    {
        public PeriodResult Calculate(DateTime period, DateTime evaluationDate) =>
            rule.Calculate(salaries.Salary(period, evaluationDate));
    }

    /// <summary>
    /// The results as paid, per period
    /// </summary>
    internal sealed class ResultStore
    {
        private readonly Dictionary<DateTime, PeriodResult> results = [];

        public void Store(DateTime period, PeriodResult result) => results[period] = result;

        public PeriodResult Get(DateTime period) => results[period];
    }
}
