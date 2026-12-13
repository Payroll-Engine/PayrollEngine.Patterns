using System.Globalization;

namespace PayrollEngine.Patterns.EvaluationPoint;

/// <summary>
/// Evaluation Point — structural code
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
        store.Append(new Fact("A", 10m, Recorded: Day(1), ValidFrom: Day(2)));
        store.Append(new Fact("B", 2m, Recorded: Day(1), ValidFrom: Day(2)));
        store.Append(new Fact("A", 12m, Recorded: Day(5), ValidFrom: Day(4)));

        var calculation = new Calculation();
        EvaluationContext[] contexts =
        [
            new(Period: Day(3), EvaluationTime: Day(9)),
            new(Period: Day(6), EvaluationTime: Day(2)),
            new(Period: Day(6), EvaluationTime: Day(9))
        ];
        foreach (var context in contexts)
        {
            var result = calculation.Evaluate(new Resolver(store, context));
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"Period {context.Period:yyyy-MM-dd}, evaluation {context.EvaluationTime:yyyy-MM-dd}: {result}"));
        }
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The 'Fact': a value with its recording time and valid-from date
    /// </summary>
    internal sealed record Fact(string Key, decimal Value, DateTime Recorded, DateTime ValidFrom);

    /// <summary>
    /// The 'EvaluationContext': the question — queried period and evaluation time, never stored
    /// </summary>
    internal sealed record EvaluationContext(DateTime Period, DateTime EvaluationTime);

    /// <summary>
    /// The 'FactStore': append-only log of facts
    /// </summary>
    internal sealed class FactStore
    {
        private readonly List<Fact> facts = [];

        public IEnumerable<Fact> Facts => facts;

        public void Append(Fact fact) => facts.Add(fact);
    }

    /// <summary>
    /// The 'Resolver': resolves a value under the evaluation context
    /// </summary>
    internal sealed class Resolver(FactStore store, EvaluationContext context)
    {
        public decimal Resolve(string key) =>
            store.Facts
                .Where(x => x.Key == key &&
                            x.Recorded <= context.EvaluationTime &&
                            x.ValidFrom <= context.Period)
                .MaxBy(x => x.Recorded)?.Value ?? 0m;
    }

    /// <summary>
    /// The 'Calculation': a time-agnostic rule that sees only resolved values
    /// </summary>
    internal sealed class Calculation
    {
        public decimal Evaluate(Resolver resolver) =>
            resolver.Resolve("A") * resolver.Resolve("B");
    }
}
