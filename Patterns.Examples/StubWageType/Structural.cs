using System.Globalization;

namespace PayrollEngine.Patterns.StubWageType;

/// <summary>
/// Stub Wage Type — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var baseRegulation = new BaseRegulation(
        [
            new WageType(10, "Income", _ => 100m, Collector: "Base"),
            // the stub: position and collector are fixed, the value is zero
            new WageType(20, "Hook", _ => 0m, Collector: "Base"),
            new WageType(30, "Tax", x => x.Collector("Base") * 0.1m)
        ]);

        Write(output, "Base regulation", new Payrun(baseRegulation.Compose([])).Run(), 20);
        Write(output, "Override of the stub",
            new Payrun(baseRegulation.Compose([new ValueOverride(20, _ => -20m)])).Run(), 20);
        Write(output, "Own wage type 40 instead",
            new Payrun(baseRegulation.Compose([], [new WageType(40, "Extra", _ => -20m, Collector: "Base")])).Run(), 40);
    }

    private static void Write(TextWriter output, string label, Results results, int number) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: {results.Name(number)} {results.Value(number)}, Base {results.Collector("Base")}, Tax {results.Value(30):0.##}"));

    /// <summary>
    /// The 'WageType': number, collector and value; the number fixes the position in the run
    /// </summary>
    internal sealed record WageType(int Number, string Name, Func<Results, decimal> Value, string? Collector = null);

    /// <summary>
    /// The 'Override': replaces the value of a wage type of the base regulation, nothing else
    /// </summary>
    internal sealed record ValueOverride(int Number, Func<Results, decimal> Value);

    /// <summary>
    /// The 'BaseRegulation': defines the stub and composes it with the overrides of a higher layer
    /// </summary>
    internal sealed class BaseRegulation(IReadOnlyList<WageType> wageTypes)
    {
        public IReadOnlyList<WageType> Compose(IEnumerable<ValueOverride> overrides, IEnumerable<WageType>? additions = null)
        {
            var values = overrides.ToDictionary(x => x.Number, x => x.Value);
            return wageTypes
                .Select(x => values.TryGetValue(x.Number, out var value) ? x with { Value = value } : x)
                .Concat(additions ?? [])
                .OrderBy(x => x.Number)
                .ToList();
        }
    }

    /// <summary>
    /// The results of a run: wage type values and collector totals
    /// </summary>
    internal sealed class Results
    {
        private readonly Dictionary<int, (string Name, decimal Value)> values = [];
        private readonly Dictionary<string, decimal> collectors = [];

        public void Add(WageType wageType, decimal value)
        {
            values[wageType.Number] = (wageType.Name, value);
            if (wageType.Collector != null)
            {
                collectors[wageType.Collector] = Collector(wageType.Collector) + value;
            }
        }

        public string Name(int number) => values[number].Name;

        public decimal Value(int number) => values.TryGetValue(number, out var result) ? result.Value : 0m;

        public decimal Collector(string name) => collectors.GetValueOrDefault(name);
    }

    /// <summary>
    /// The payrun: calculates the wage types in number order and feeds the collectors immediately
    /// </summary>
    internal sealed class Payrun(IReadOnlyList<WageType> wageTypes)
    {
        public Results Run()
        {
            var results = new Results();
            foreach (var wageType in wageTypes)
            {
                results.Add(wageType, wageType.Value(results));
            }
            return results;
        }
    }
}
