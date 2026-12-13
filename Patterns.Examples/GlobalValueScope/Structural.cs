using System.Globalization;

namespace PayrollEngine.Patterns.GlobalValueScope;

/// <summary>
/// Global Value Scope — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var schema = new Dictionary<string, ValueScope> { ["A"] = ValueScope.Global, ["B"] = ValueScope.Division };
        var store = new ValueStore(schema);
        store.Set("A", division: "D1", 100m);
        store.Set("B", division: "D1", 0.6m);
        store.Set("B", division: "D2", 0.4m);
        foreach (var division in new[] { "D1", "D2" })
        {
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{division}: A {store.Get("A", division)}, B {store.Get("B", division)}, result {Result(store, division):0.##}"));
        }

        store.Set("A", division: "D2", 120m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"A updated to 120 once: D1 {Result(store, "D1"):0.##}, D2 {Result(store, "D2"):0.##}"));

        // the counterpart: A stored per division, the update entered in D1 only
        var perDivision = new ValueStore(new Dictionary<string, ValueScope> { ["A"] = ValueScope.Division, ["B"] = ValueScope.Division });
        perDivision.Set("A", division: "D1", 100m);
        perDivision.Set("A", division: "D2", 100m);
        perDivision.Set("B", division: "D1", 0.6m);
        perDivision.Set("B", division: "D2", 0.4m);
        perDivision.Set("A", division: "D1", 120m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"A per division, update entered in D1 only: D1 {Result(perDivision, "D1"):0.##}, D2 {Result(perDivision, "D2"):0.##}"));
    }

    private static decimal Result(ValueStore store, string division) => store.Get("A", division) * store.Get("B", division);

    /// <summary>
    /// The 'ValueScope': shared by all divisions or restricted to one
    /// </summary>
    internal enum ValueScope
    {
        Division,
        Global
    }

    /// <summary>
    /// The 'ValueStore': a global value is stored once and read by every division; a division value per division
    /// </summary>
    internal sealed class ValueStore(IReadOnlyDictionary<string, ValueScope> schema)
    {
        private readonly Dictionary<(string Field, string? Division), decimal> values = [];

        public void Set(string field, string division, decimal value) => values[Key(field, division)] = value;

        public decimal Get(string field, string division) => values.GetValueOrDefault(Key(field, division));

        private (string, string?) Key(string field, string division) =>
            (field, schema[field] == ValueScope.Global ? null : division);
    }
}
