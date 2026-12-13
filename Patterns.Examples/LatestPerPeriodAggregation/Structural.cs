using System.Globalization;

namespace PayrollEngine.Patterns.LatestPerPeriodAggregation;

/// <summary>
/// Latest-per-Period Aggregation — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var results = new ResultStore();
        results.Add(new Result("P1", 10m, Created: Day(1)));
        results.Add(new Result("P2", 10m, Created: Day(2)));
        results.Add(new Result("P1", 12m, Created: Day(3)));

        output.WriteLine("Results: P1 10, P2 10, P1 12 (correction)");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Naive sum: {results.NaiveSum()}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Latest per period: {results.LatestPerPeriod()}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Latest per period as known before the correction: {results.LatestPerPeriod(evaluation: Day(2))}"));
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The 'Result': a period result with its creation time; a correction adds a newer result for the same period
    /// </summary>
    internal sealed record Result(string Period, decimal Value, DateTime Created);

    /// <summary>
    /// The 'ResultStore': aggregates the newest result per period, optionally as known at an evaluation time
    /// </summary>
    internal sealed class ResultStore
    {
        private readonly List<Result> results = [];

        public void Add(Result result) => results.Add(result);

        public decimal NaiveSum() => results.Sum(x => x.Value);

        public decimal LatestPerPeriod(DateTime? evaluation = null) =>
            results.Where(x => evaluation == null || x.Created <= evaluation)
                .GroupBy(x => x.Period)
                .Sum(x => x.MaxBy(r => r.Created)!.Value);
    }
}
