using System.Globalization;

namespace PayrollEngine.Patterns.NaivePeriodSum;

/// <summary>
/// Naive Period Sum — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        Result[] results = [new("P1", 100m), new("P1", 120m), new("P2", 100m)];
        output.WriteLine("Stored results: P1 100, P1 120 (correction), P2 100");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Naive period sum: {Aggregation.NaiveSum(results)}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Latest per period: {Aggregation.LatestPerPeriod(results)}"));
    }

    /// <summary>
    /// A stored result of a period, in the order of storage
    /// </summary>
    internal sealed record Result(string Period, decimal Value);

    /// <summary>
    /// The aggregations over the stored results
    /// </summary>
    internal static class Aggregation
    {
        /// <summary>
        /// The 'AntiPattern': every stored result is summed, including replaced ones
        /// </summary>
        public static decimal NaiveSum(IEnumerable<Result> results) => results.Sum(x => x.Value);

        /// <summary>
        /// The 'RefactoredSolution': the newest result of each period is summed
        /// </summary>
        public static decimal LatestPerPeriod(IEnumerable<Result> results) =>
            results.GroupBy(x => x.Period).Sum(x => x.Last().Value);
    }
}
