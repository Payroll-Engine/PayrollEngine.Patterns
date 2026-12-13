using System.Globalization;

namespace PayrollEngine.Patterns.BaselinePreservation;

/// <summary>
/// Baseline Preservation — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        foreach (var storeEmpty in new[] { false, true })
        {
            var store = new ResultStore(storeEmpty);
            store.Store("P1", 100m);
            // a second run of the same period yields zero
            store.Store("P1", 0m);

            var baseline = store.Baseline("P1");
            var recalculated = 30m;
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{(storeEmpty ? "With" : "Without")} empty results: stored baseline {baseline}, " +
                $"recalculated {recalculated}, delta {recalculated - baseline}"));
        }
    }

    /// <summary>
    /// The 'ResultStore': the newest stored result of a period is the baseline of a later correction
    /// </summary>
    internal sealed class ResultStore(bool storeEmpty)
    {
        private readonly List<(string Period, decimal Value)> results = [];

        public void Store(string period, decimal value)
        {
            if (value != 0m || storeEmpty)
            {
                results.Add((period, value));
            }
        }

        public decimal Baseline(string period) =>
            results.Where(x => x.Period == period).Select(x => x.Value).LastOrDefault();
    }
}
