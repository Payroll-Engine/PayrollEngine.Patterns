using System.Globalization;

namespace PayrollEngine.Patterns.DoubleNegation;

/// <summary>
/// Double Negation — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        const decimal gross = 100m;
        Write(output, "Sign set twice, in the wage type and the collector", gross, deduction: -10m);
        Write(output, "Sign set once, in the collector", gross, deduction: 10m);
    }

    private static void Write(TextWriter output, string label, decimal gross, decimal deduction)
    {
        var deductions = new Collector(negated: true);
        deductions.Add(deduction);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: deduction {deduction:0.##}, Deductions {deductions.Value:0.##}, net {gross + deductions.Value:0.##}"));
    }

    /// <summary>
    /// A collector that negates its sum; the 'AntiPattern' feeds it values that are already negative,
    /// the 'RefactoredSolution' feeds it positive amounts and leaves the sign to the collector
    /// </summary>
    internal sealed class Collector(bool negated)
    {
        private decimal sum;

        public decimal Value => negated ? -sum : sum;

        public void Add(decimal value) => sum += value;
    }
}
