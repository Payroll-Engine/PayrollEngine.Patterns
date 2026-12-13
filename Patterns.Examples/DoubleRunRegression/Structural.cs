using System.Globalization;

namespace PayrollEngine.Patterns.DoubleRunRegression;

/// <summary>
/// Double-Run Regression — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        Write(output, "Single run per period, naive engine", new Engine(latestPerPeriod: false), runs: [1, 2]);
        Write(output, "P1 run twice, naive engine", new Engine(latestPerPeriod: false), runs: [1, 1, 2]);
        Write(output, "P1 run twice, latest-per-period engine", new Engine(latestPerPeriod: true), runs: [1, 1, 2]);
    }

    private static void Write(TextWriter output, string label, Engine engine, int[] runs)
    {
        var test = new RegressionTest(runs, expectedTotal: 200m);
        var total = test.Execute(engine);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: total after P2 = {total}, {(total == test.ExpectedTotal ? "passed" : "failed")}"));
    }

    /// <summary>
    /// The 'SystemUnderTest': stores a result per run and totals the stored results
    /// </summary>
    internal sealed class Engine(bool latestPerPeriod)
    {
        private readonly List<(int Period, decimal Value)> results = [];

        public void Run(int period) => results.Add((period, 100m));

        public decimal Total(int upToPeriod)
        {
            var relevant = results.Where(x => x.Period <= upToPeriod);
            return latestPerPeriod
                ? relevant.GroupBy(x => x.Period).Sum(x => x.Last().Value)
                : relevant.Sum(x => x.Value);
        }
    }

    /// <summary>
    /// The 'RegressionTest': a sequence of runs, then an assertion on the following period
    /// </summary>
    internal sealed class RegressionTest(int[] runs, decimal expectedTotal)
    {
        public decimal ExpectedTotal => expectedTotal;

        public decimal Execute(Engine engine)
        {
            foreach (var period in runs)
            {
                engine.Run(period);
            }
            return engine.Total(runs.Max());
        }
    }
}
