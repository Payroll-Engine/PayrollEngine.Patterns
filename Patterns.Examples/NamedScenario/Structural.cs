using System.Globalization;

namespace PayrollEngine.Patterns.NamedScenario;

/// <summary>
/// Named Scenario — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var store = new FactStore();
        store.Append(new Fact("A", 10m));
        store.Append(new Fact("B", 2m));
        store.Append(new Fact("A", 12m, Scenario: "S1"));
        store.Append(new Fact("B", 3m, Scenario: "S2"));

        var results = new ResultStore();
        var calculation = new Calculation(store, results);
        foreach (var scenario in new string?[] { null, "S1", "S2" })
        {
            var result = calculation.Run(scenario);
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{scenario ?? "Production"}: A {store.Value("A", scenario)}, B {store.Value("B", scenario)}, result {result}"));
        }

        var production = results.Results(scenario: null);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Production results after both scenarios: {string.Join(", ", production.Select(x => x.Value))}; " +
            $"scenario results stored apart: {results.Count - production.Count}"));
    }

    /// <summary>
    /// The 'Fact': a value, optionally tagged with a scenario name
    /// </summary>
    internal sealed record Fact(string Key, decimal Value, string? Scenario = null);

    /// <summary>
    /// The 'Result': a calculation result, tagged with the scenario that produced it
    /// </summary>
    internal sealed record Result(decimal Value, string? Scenario);

    /// <summary>
    /// The 'FactStore': a scenario value overrides the production value only inside its scenario
    /// </summary>
    internal sealed class FactStore
    {
        private readonly List<Fact> facts = [];

        public void Append(Fact fact) => facts.Add(fact);

        public decimal Value(string key, string? scenario) =>
            facts.Where(x => x.Key == key && (x.Scenario == null || x.Scenario == scenario))
                .OrderBy(x => x.Scenario != null)
                .Select(x => x.Value)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'ResultStore': results of each scenario are stored apart from production results
    /// </summary>
    internal sealed class ResultStore
    {
        private readonly List<Result> results = [];

        public int Count => results.Count;

        public void Store(Result result) => results.Add(result);

        public IReadOnlyList<Result> Results(string? scenario) =>
            results.Where(x => x.Scenario == scenario).ToList();
    }

    /// <summary>
    /// The 'Calculation': one rule for production and every scenario
    /// </summary>
    internal sealed class Calculation(FactStore store, ResultStore results)
    {
        public decimal Run(string? scenario)
        {
            var value = store.Value("A", scenario) * store.Value("B", scenario);
            results.Store(new Result(value, scenario));
            return value;
        }
    }
}
