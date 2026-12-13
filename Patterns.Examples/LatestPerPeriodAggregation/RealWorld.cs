using System.Globalization;

namespace PayrollEngine.Patterns.LatestPerPeriodAggregation;

/// <summary>
/// Latest-per-Period Aggregation — real-world code: year-to-date gross after a retro correction
/// </summary>
/// <remarks>The annual ceiling is illustrative, not statutory.</remarks>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var results = new WageTypeResultStore();
        results.Add(new WageTypeResult(Month(1), 5000m, Created: EndOf(Month(1))));
        results.Add(new WageTypeResult(Month(2), 5000m, Created: EndOf(Month(2))));
        results.Add(new WageTypeResult(Month(3), 5000m, Created: EndOf(Month(3))));
        // the April payrun recalculates February and March
        results.Add(new WageTypeResult(Month(2), 5400m, Created: EndOf(Month(4))));
        results.Add(new WageTypeResult(Month(3), 5400m, Created: EndOf(Month(4))));
        results.Add(new WageTypeResult(Month(4), 5400m, Created: EndOf(Month(4))));

        output.WriteLine("Stored results: " + string.Join(", ", results.All.Select(x => string.Create(CultureInfo.InvariantCulture,
            $"{x.Period:yyyy-MM} {x.Value:N2}{(x.Created > EndOf(x.Period) ? " (retro)" : string.Empty)}"))));

        var naive = results.NaiveYearToDate(2026);
        var latest = results.YearToDate(2026);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Year-to-date gross, naive sum: {naive:N2}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Year-to-date gross, latest per period: {latest:N2}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Year-to-date gross as of the March payslip: {results.YearToDate(2026, evaluationDate: EndOf(Month(3))):N2}"));

        const decimal ceiling = 30000m;
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Remaining annual ceiling of {ceiling:N2}: naive {Math.Max(0m, ceiling - naive):N2}, " +
            $"latest per period {Math.Max(0m, ceiling - latest):N2}"));
    }

    private static DateTime Month(int month) => new(2026, month, 1);

    private static DateTime EndOf(DateTime period) => period.AddMonths(1).AddDays(-1);

    /// <summary>
    /// The 'Result': a gross wage type result of a period, with its creation date
    /// </summary>
    internal sealed record WageTypeResult(DateTime Period, decimal Value, DateTime Created);

    /// <summary>
    /// The 'ResultStore': the year-to-date value takes the newest result of every period
    /// </summary>
    internal sealed class WageTypeResultStore
    {
        private readonly List<WageTypeResult> results = [];

        public IEnumerable<WageTypeResult> All => results;

        public void Add(WageTypeResult result) => results.Add(result);

        public decimal NaiveYearToDate(int year) => results.Where(x => x.Period.Year == year).Sum(x => x.Value);

        public decimal YearToDate(int year, DateTime? evaluationDate = null) =>
            results.Where(x => x.Period.Year == year && (evaluationDate == null || x.Created <= evaluationDate))
                .GroupBy(x => x.Period)
                .Sum(x => x.MaxBy(r => r.Created)!.Value);
    }
}
