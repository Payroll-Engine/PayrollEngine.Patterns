using System.Globalization;

namespace PayrollEngine.Patterns.DoubleRunRegression;

/// <summary>
/// Double-Run Regression — real-world code: January paid twice, February asserted on year-to-date values
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var january = new DateTime(2026, 1, 1);
        var february = new DateTime(2026, 2, 1);

        var single = new PayrunTest("Single January run",
            [new(january, 5000m), new(february, 5000m)], ExpectedYtdGross: 10000m, ExpectedTax: 0m);
        var doubleRun = new PayrunTest("January run twice (salary corrected to 5,200.00)",
            [new(january, 5000m), new(january, 5200m), new(february, 5000m)], ExpectedYtdGross: 10200m, ExpectedTax: 0m);

        Write(output, single, new Payroll(latestPerPeriod: false));
        Write(output, doubleRun, new Payroll(latestPerPeriod: false));
        Write(output, doubleRun with { Name = "With latest-per-period aggregation" }, new Payroll(latestPerPeriod: true));
    }

    private static void Write(TextWriter output, PayrunTest test, Payroll payroll)
    {
        var (ytdGross, tax, passed) = test.Execute(payroll);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{test.Name}: February YtdGross {ytdGross:N2}, IncomeTax {tax:N2}, test {(passed ? "passed" : "failed")}"));
    }

    /// <summary>
    /// A payrun job of the test: period and salary
    /// </summary>
    internal sealed record PayrunJob(DateTime Period, decimal Salary);

    /// <summary>
    /// A stored payrun result
    /// </summary>
    internal sealed record PayrunResult(DateTime Period, decimal Gross, decimal IncomeTax);

    /// <summary>
    /// The 'SystemUnderTest': cumulative income tax on the year-to-date gross above an allowance;
    /// the allowance and the rate are illustrative, not statutory
    /// </summary>
    internal sealed class Payroll(bool latestPerPeriod)
    {
        private const decimal AnnualAllowance = 12000m;
        private const decimal TaxRate = 0.20m;
        private readonly List<PayrunResult> results = [];

        public PayrunResult Run(PayrunJob job)
        {
            var previous = Consolidated(job.Period).ToList();
            var ytdGross = previous.Sum(x => x.Gross) + job.Salary;
            var ytdTax = Math.Max(0m, ytdGross - AnnualAllowance) * TaxRate;
            var result = new PayrunResult(job.Period, job.Salary, ytdTax - previous.Sum(x => x.IncomeTax));
            results.Add(result);
            return result;
        }

        public decimal YtdGross(DateTime period) => Consolidated(period.AddMonths(1)).Sum(x => x.Gross);

        private IEnumerable<PayrunResult> Consolidated(DateTime before)
        {
            var earlier = results.Where(x => x.Period < before);
            return latestPerPeriod ? earlier.GroupBy(x => x.Period).Select(x => x.Last()) : earlier;
        }
    }

    /// <summary>
    /// The 'RegressionTest': runs the jobs in order and asserts the last period
    /// </summary>
    internal sealed record PayrunTest(string Name, IReadOnlyList<PayrunJob> Jobs, decimal ExpectedYtdGross, decimal ExpectedTax)
    {
        public (decimal YtdGross, decimal IncomeTax, bool Passed) Execute(Payroll payroll)
        {
            PayrunResult last = null!;
            foreach (var job in Jobs)
            {
                last = payroll.Run(job);
            }
            var ytdGross = payroll.YtdGross(last.Period);
            return (ytdGross, last.IncomeTax, ytdGross == ExpectedYtdGross && last.IncomeTax == ExpectedTax);
        }
    }
}
