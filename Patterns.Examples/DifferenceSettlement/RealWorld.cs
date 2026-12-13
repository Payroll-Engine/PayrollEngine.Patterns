using System.Globalization;

namespace PayrollEngine.Patterns.DifferenceSettlement;

/// <summary>
/// Difference Settlement — real-world code: a retroactive raise settled on the November payslip
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var stored = new WageTypeResults();
        stored.Store(Month(9), 4600m);
        stored.Store(Month(10), 4600m);
        Func<DateTime, decimal> salary = _ => 5200m;

        var payrun = new Payrun(stored, new WageType(100, "BaseSalary", salary), deltaClusters: Cluster.Legal);
        var payslip = payrun.Run(retroPeriods: [Month(9), Month(10)], current: Month(11));
        foreach (var retro in payrun.RetroRuns)
        {
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"Retro run {retro.Period:yyyy-MM}: BaseSalary {retro.Value:N2} (stored {stored.Get(retro.Period):N2})"));
        }
        var baseSalary = payslip.Single(x => x.Number == 100).Value;
        var delta = payslip.Single(x => x.Number == 102).Value;
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Payslip 2026-11: BaseSalary {baseSalary:N2}, BaseSalaryRetro {delta:N2}, total {baseSalary + delta:N2}"));

        var misplaced = new Payrun(stored, new WageType(100, "BaseSalary", salary), deltaClusters: Cluster.Legal | Cluster.Retro);
        misplaced.Run(retroPeriods: [Month(9), Month(10)], current: Month(11));
        var paid = misplaced.DeltaResults.Select(x => x.Value).ToList();
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Delta wage type in retro runs too: BaseSalaryRetro {string.Join(" + ", paid.Select(x => x.ToString("N2", CultureInfo.InvariantCulture)))} = {paid.Sum():N2} paid"));
    }

    private static DateTime Month(int month) => new(2026, month, 1);

    /// <summary>
    /// The clusters a wage type runs in: the legal run of the current period and the retro runs of earlier periods
    /// </summary>
    [Flags]
    internal enum Cluster
    {
        Legal = 1,
        Retro = 2
    }

    /// <summary>
    /// A wage type result of a run
    /// </summary>
    internal sealed record WageTypeResult(DateTime Period, int Number, decimal Value);

    /// <summary>
    /// The 'BaseRule': a wage type re-executed in the current period and in every retro run
    /// </summary>
    internal sealed record WageType(int Number, string Name, Func<DateTime, decimal> Calculate);

    /// <summary>
    /// The results stored when the periods were first paid
    /// </summary>
    internal sealed class WageTypeResults
    {
        private readonly Dictionary<DateTime, decimal> results = [];

        public void Store(DateTime period, decimal value) => results[period] = value;

        public decimal Get(DateTime period) => results[period];
    }

    /// <summary>
    /// The 'Payrun' with its 'RetroBuffer' and the 'DeltaRule' wage type 102: the retro sum of wage type 100
    /// </summary>
    internal sealed class Payrun(WageTypeResults stored, WageType baseSalary, Cluster deltaClusters)
    {
        public List<WageTypeResult> RetroRuns { get; } = [];

        public List<WageTypeResult> DeltaResults { get; } = [];

        public IReadOnlyList<WageTypeResult> Run(IEnumerable<DateTime> retroPeriods, DateTime current)
        {
            var retroSum = 0m;
            foreach (var period in retroPeriods)
            {
                var value = baseSalary.Calculate(period);
                RetroRuns.Add(new(period, baseSalary.Number, value));
                retroSum += value - stored.Get(period);
                if (deltaClusters.HasFlag(Cluster.Retro))
                {
                    DeltaResults.Add(new(period, 102, retroSum));
                }
            }

            var payslip = new List<WageTypeResult> { new(current, baseSalary.Number, baseSalary.Calculate(current)) };
            if (deltaClusters.HasFlag(Cluster.Legal))
            {
                var delta = new WageTypeResult(current, 102, retroSum);
                DeltaResults.Add(delta);
                payslip.Add(delta);
            }
            return payslip;
        }
    }
}
