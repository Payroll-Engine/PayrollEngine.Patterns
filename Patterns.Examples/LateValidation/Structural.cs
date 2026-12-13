using System.Globalization;

namespace PayrollEngine.Patterns.LateValidation;

/// <summary>
/// Late Validation — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var entered = new DateTime(2026, 1, 5);
        var calculated = new DateTime(2026, 3, 31);

        var store = new Store();
        store.Set(-5m, entered);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Stored without validation: X = -5 on {entered:yyyy-MM-dd}"));

        var run = new Calculation().Calculate(store.Value);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Run {calculated:yyyy-MM}: result {(run.Result.HasValue ? "present" : "missing")}, issue \"{run.Issue}\" found {(calculated - store.Entered).Days} days after entry"));

        var rejection = new Gate(new Store()).Set(-5m, entered);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Validated at the gate: X = -5 on {entered:yyyy-MM-dd} {rejection}"));
    }

    private static string? Validate(decimal value) => value < 0m ? "X must not be negative" : null;

    /// <summary>
    /// The store of X
    /// </summary>
    internal sealed class Store
    {
        public decimal Value { get; private set; }

        public DateTime Entered { get; private set; }

        public void Set(decimal value, DateTime entered) => (Value, Entered) = (value, entered);
    }

    /// <summary>
    /// The 'AntiPattern': the calculation is the first to check X, long after it was stored
    /// </summary>
    internal sealed class Calculation
    {
        public (decimal? Result, string? Issue) Calculate(decimal value) =>
            Validate(value) is { } issue ? (null, issue) : (value * 2m, null);
    }

    /// <summary>
    /// The 'RefactoredSolution': X is checked before it is stored
    /// </summary>
    internal sealed class Gate(Store store)
    {
        public string? Set(decimal value, DateTime entered)
        {
            if (Validate(value) is { } issue)
            {
                return string.Create(CultureInfo.InvariantCulture, $"rejected, {issue}");
            }
            store.Set(value, entered);
            return null;
        }
    }
}
