using System.Globalization;

namespace PayrollEngine.Patterns.ConstrainedAccumulator;

/// <summary>
/// Constrained Accumulator — real-world code: a capped and floored contribution base and a negated deduction collector
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the ceiling, floor and rates are illustrative, not statutory
        Write(output, "Full-time", Payrun.Calculate(baseSalary: 4200m, bonus: 1500m));
        Write(output, "Part-time", Payrun.Calculate(baseSalary: 800m, bonus: 0m));

        var perWageType = Payrun.Calculate(baseSalary: 4200m, bonus: 1500m, ceilingPerWageType: true);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Ceiling on each wage type instead: SocialBase {perWageType.Collector("SocialBase").Result:N2}, SocialContribution {perWageType.Value("SocialContribution"):N2}"));

        var doubleNegated = Payrun.Calculate(baseSalary: 4200m, bonus: 1500m, negateDeductionWageTypes: true);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Deduction wage types negated as well: Deductions {doubleNegated.Collector("Deductions").Result:N2}, NetSalary {doubleNegated.Value("NetSalary"):N2}"));
    }

    private static void Write(TextWriter output, string label, PayrunResults results)
    {
        var socialBase = results.Collector("SocialBase");
        var constraint = socialBase.Result == socialBase.Sum ? string.Empty
            : string.Create(CultureInfo.InvariantCulture, $" ({(socialBase.Result < socialBase.Sum ? "capped" : "floored")} from {socialBase.Sum:N2})");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: GrossIncome {results.Collector("GrossIncome").Result:N2}, SocialBase {socialBase.Result:N2}{constraint}, " +
            $"SocialContribution {results.Value("SocialContribution"):N2}, Deductions {results.Collector("Deductions").Result:N2}, " +
            $"NetSalary {results.Value("NetSalary"):N2}"));
    }

    /// <summary>
    /// The 'Accumulator': a collector with optional maximum and minimum result and sign inversion
    /// </summary>
    internal sealed class Collector(string name, decimal? maxResult = null, decimal? minResult = null, bool negated = false)
    {
        public string Name => name;

        public decimal Sum { get; private set; }

        public void Apply(decimal value) => Sum += value;

        public decimal Result
        {
            get
            {
                var value = Sum;
                if (minResult is { } minimum)
                {
                    value = Math.Max(value, minimum);
                }
                if (maxResult is { } maximum)
                {
                    value = Math.Min(value, maximum);
                }
                return negated ? -value : value;
            }
        }
    }

    /// <summary>
    /// The wage type results and collectors of an employee
    /// </summary>
    internal sealed class PayrunResults(IEnumerable<Collector> collectors)
    {
        private readonly Dictionary<string, Collector> collectors = collectors.ToDictionary(x => x.Name);
        private readonly Dictionary<string, decimal> values = [];

        public Collector Collector(string name) => collectors[name];

        public decimal Value(string wageType) => values[wageType];

        public void Add(string wageType, decimal value, params string[] collectorNames)
        {
            values[wageType] = value;
            foreach (var collector in collectorNames)
            {
                collectors[collector].Apply(value);
            }
        }
    }

    /// <summary>
    /// The 'Contribution' side: wage types feed the raw amounts, the collectors apply the constraints
    /// </summary>
    internal static class Payrun
    {
        private const decimal MonthlyCeiling = 5000m;
        private const decimal MonthlyFloor = 1000m;

        public static PayrunResults Calculate(decimal baseSalary, decimal bonus,
            bool ceilingPerWageType = false, bool negateDeductionWageTypes = false)
        {
            var results = new PayrunResults(
            [
                new Collector("GrossIncome"),
                new Collector("SocialBase", maxResult: ceilingPerWageType ? null : MonthlyCeiling, minResult: MonthlyFloor),
                new Collector("Deductions", negated: true)
            ]);
            var sign = negateDeductionWageTypes ? -1m : 1m;

            Feed(results, "BaseSalary", baseSalary, ceilingPerWageType);
            Feed(results, "Bonus", bonus, ceilingPerWageType);
            var gross = results.Collector("GrossIncome").Result;
            results.Add("IncomeTax", sign * gross * 0.20m, "Deductions");
            results.Add("SocialContribution", sign * results.Collector("SocialBase").Result * 0.10m, "Deductions");
            results.Add("NetSalary", gross + results.Collector("Deductions").Result);
            return results;
        }

        private static void Feed(PayrunResults results, string wageType, decimal value, bool ceilingPerWageType)
        {
            results.Add(wageType, value, "GrossIncome");
            results.Collector("SocialBase").Apply(ceilingPerWageType ? Math.Min(value, MonthlyCeiling) : value);
        }
    }
}
