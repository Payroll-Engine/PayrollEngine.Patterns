using System.Globalization;

namespace PayrollEngine.Patterns.NaivePeriodSum;

/// <summary>
/// Naive Period Sum — real-world code: cumulative income tax after a retro correction of January
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        output.WriteLine("Stored Gross results: Jan 5,000.00, Jan 5,200.00 (retro correction), Feb 5,000.00, Mar 5,000.00");
        Write(output, "Naive period sum", new CumulativeTaxPayroll(latestPerPeriod: false));
        Write(output, "Latest per period", new CumulativeTaxPayroll(latestPerPeriod: true));
    }

    private static void Write(TextWriter output, string label, CumulativeTaxPayroll payroll)
    {
        var january = new DateTime(2026, 1, 1);
        payroll.Run(january, 5000m);
        // the retro correction of January stores a second result for January
        payroll.Run(january, 5200m);
        payroll.Run(january.AddMonths(1), 5000m);
        var march = payroll.Run(january.AddMonths(2), 5000m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: YtdGross {payroll.YearToDate(x => x.Gross):N2}, March IncomeTax {march.IncomeTax:N2}, year-to-date tax {payroll.YearToDate(x => x.IncomeTax):N2}"));
    }

    /// <summary>
    /// A stored payrun result
    /// </summary>
    internal sealed record PayrunResult(DateTime Period, decimal Gross, decimal IncomeTax);

    /// <summary>
    /// Cumulative income tax: 20% of the year-to-date gross above an allowance, less the tax already withheld;
    /// the allowance and the rate are illustrative, not statutory
    /// </summary>
    internal sealed class CumulativeTaxPayroll(bool latestPerPeriod)
    {
        private const decimal AnnualAllowance = 12000m;
        private const decimal TaxRate = 0.20m;
        private readonly List<PayrunResult> results = [];

        public PayrunResult Run(DateTime period, decimal gross)
        {
            var earlier = Aggregate(results.Where(x => x.Period < period)).ToList();
            var ytdGross = earlier.Sum(x => x.Gross) + gross;
            var ytdTax = Math.Max(0m, ytdGross - AnnualAllowance) * TaxRate;
            var result = new PayrunResult(period, gross, ytdTax - earlier.Sum(x => x.IncomeTax));
            results.Add(result);
            return result;
        }

        public decimal YearToDate(Func<PayrunResult, decimal> value) => Aggregate(results).Sum(value);

        /// <summary>
        /// The 'AntiPattern' takes every stored result, the 'RefactoredSolution' the newest result per period
        /// </summary>
        private IEnumerable<PayrunResult> Aggregate(IEnumerable<PayrunResult> stored) =>
            latestPerPeriod ? stored.GroupBy(x => x.Period).Select(x => x.Last()) : stored;
    }
}
