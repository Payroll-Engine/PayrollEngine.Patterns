using System.Globalization;

namespace PayrollEngine.Patterns.ValidateAtTheGate;

/// <summary>
/// Validate at the Gate — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var store = new Store();
        var gate = new Gate(store, [new Rule("X", x => x > 0, "X must be greater than 0")]);
        Submit(output, gate, 4m);
        Submit(output, gate, 0m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Run with gate: 100 / X = {Calculation.Run(store)}"));

        // the counterpart: values stored without a gate
        var unguarded = new Store();
        var open = new Gate(unguarded, []);
        open.Submit("X", 4m);
        open.Submit("X", 0m);
        try
        {
            Calculation.Run(unguarded);
        }
        catch (DivideByZeroException exception)
        {
            output.WriteLine($"Without gate: X = 0 stored; run failed with {exception.GetType().Name}");
        }
    }

    private static void Submit(TextWriter output, Gate gate, decimal value)
    {
        var error = gate.Submit("X", value);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Gate: X = {value} {error ?? "accepted"}"));
    }

    /// <summary>
    /// The 'Rule': a validity condition of a field
    /// </summary>
    internal sealed record Rule(string Field, Func<decimal, bool> IsValid, string Message);

    /// <summary>
    /// The 'Store': holds the values that passed the gate
    /// </summary>
    internal sealed class Store
    {
        private readonly Dictionary<string, decimal> values = [];

        public void Set(string field, decimal value) => values[field] = value;

        public decimal Get(string field) => values[field];
    }

    /// <summary>
    /// The 'Gate': validates every value before it is stored; a rejected value never reaches the store
    /// </summary>
    internal sealed class Gate(Store store, IReadOnlyList<Rule> rules)
    {
        public string? Submit(string field, decimal value)
        {
            var violation = rules.FirstOrDefault(x => x.Field == field && !x.IsValid(value));
            if (violation != null)
            {
                return $"rejected, {violation.Message}";
            }
            store.Set(field, value);
            return null;
        }
    }

    /// <summary>
    /// The 'Consumer': the calculation, which trusts the store
    /// </summary>
    internal static class Calculation
    {
        public static decimal Run(Store store) => 100m / store.Get("X");
    }
}
