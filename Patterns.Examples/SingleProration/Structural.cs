using System.Globalization;

namespace PayrollEngine.Patterns.SingleProration;

/// <summary>
/// Single Proration — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var factor = new Proration(Days: 15, PeriodDays: 30);
        var pipeline = new Pipeline(factor);
        var results = pipeline.Calculate(monthlyA: 100m, monthlyC: 20m);
        output.WriteLine($"Factor {factor}");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Single proration: A {results.A:0.##}, B {results.B:0.##}, C {results.C:0.##}"));

        // the counterparts: B prorated again, C prorated by its own rule
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"B prorated again: {factor.Apply(results.B):0.##}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"C prorated with its own factor 11/20: {new Proration(Days: 11, PeriodDays: 20).Apply(20m):0.##} instead of {results.C:0.##}"));
    }

    /// <summary>
    /// The 'Factor': the share of the period, computed once
    /// </summary>
    internal sealed record Proration(int Days, int PeriodDays)
    {
        public decimal Apply(decimal amount) => amount * Days / PeriodDays;

        public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Days}/{PeriodDays}");
    }

    /// <summary>
    /// The results: A and C are period amounts, B is derived from the prorated A
    /// </summary>
    internal sealed record Results(decimal A, decimal B, decimal C);

    /// <summary>
    /// The 'Pipeline': every period amount is multiplied with the one factor; derived amounts are not prorated again
    /// </summary>
    internal sealed class Pipeline(Proration factor)
    {
        public Results Calculate(decimal monthlyA, decimal monthlyC)
        {
            var a = factor.Apply(monthlyA);
            var b = a * 0.1m;
            var c = factor.Apply(monthlyC);
            return new(a, b, c);
        }
    }
}
