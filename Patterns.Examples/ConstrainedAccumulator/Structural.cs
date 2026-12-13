using System.Globalization;

namespace PayrollEngine.Patterns.ConstrainedAccumulator;

/// <summary>
/// Constrained Accumulator — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var capped = new Accumulator(cap: 100m);
        capped.Add(60m);
        capped.Add(50m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Capped accumulator: 60 + 50, cap 100 = {capped.Result}"));

        // the counterpart: the cap applied to each contribution
        var perContribution = Math.Min(60m, 100m) + Math.Min(50m, 100m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Cap on each contribution: 60 + 50 = {perContribution}"));

        var floored = new Accumulator(floor: 30m);
        floored.Add(20m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Floored accumulator: 20, floor 30 = {floored.Result}"));

        var negated = new Accumulator(negated: true);
        negated.Add(10m);
        negated.Add(5m);
        var doubleNegated = new Accumulator(negated: true);
        doubleNegated.Add(-10m);
        doubleNegated.Add(-5m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Negated accumulator: 10 + 5 = {negated.Result}; contributions negated as well: {doubleNegated.Result}"));
    }

    /// <summary>
    /// The 'Accumulator': sums the raw contributions; cap, floor and sign apply to the total only
    /// </summary>
    internal sealed class Accumulator(decimal? cap = null, decimal? floor = null, bool negated = false)
    {
        private decimal sum;

        public void Add(decimal contribution) => sum += contribution;

        public decimal Result
        {
            get
            {
                var value = sum;
                if (floor is { } minimum)
                {
                    value = Math.Max(value, minimum);
                }
                if (cap is { } maximum)
                {
                    value = Math.Min(value, maximum);
                }
                return negated ? -value : value;
            }
        }
    }
}
