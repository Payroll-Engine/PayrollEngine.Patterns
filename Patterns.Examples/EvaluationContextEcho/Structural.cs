using System.Globalization;

namespace PayrollEngine.Patterns.EvaluationContextEcho;

/// <summary>
/// Evaluation Context Echo — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var clock = new Clock { Now = Day(4) };
        var store = new FactStore();
        store.Append(new Fact("A", 10m, ValidFrom: Day(1), Recorded: Day(1)));
        var service = new QueryService(store, clock);

        var first = service.Query("A", period: Day(3));
        output.WriteLine($"Query: {first}");
        var periodCache = new Dictionary<(string, DateTime), Result> { [("A", Day(3))] = first };
        var identityCache = new Dictionary<ResultIdentity, Result> { [first.Identity] = first };

        store.Append(new Fact("A", 12m, ValidFrom: Day(1), Recorded: Day(5)));
        clock.Now = Day(6);
        output.WriteLine("Fact A=12 recorded on 2026-01-05");

        output.WriteLine($"Cache by key and period: {periodCache[("A", Day(3))]}");
        var identity = service.Identify("A", period: Day(3));
        if (!identityCache.TryGetValue(identity, out var cached))
        {
            output.WriteLine("Cache by key, period and evaluation time: miss");
            cached = service.Query("A", period: Day(3));
            identityCache[cached.Identity] = cached;
        }
        output.WriteLine($"Query: {cached}");

        var replay = service.Query("A", period: Day(3), evaluationTime: first.Identity.EvaluationTime);
        output.WriteLine($"Replay with echoed evaluation time: {replay}");
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The source of 'now' for defaulted evaluation times
    /// </summary>
    internal sealed class Clock
    {
        public DateTime Now { get; set; }
    }

    /// <summary>
    /// A fact with its valid-from date and recording time
    /// </summary>
    internal sealed record Fact(string Key, decimal Value, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The 'ResultIdentity': business key, queried period and evaluation time
    /// </summary>
    internal sealed record ResultIdentity(string Key, DateTime Period, DateTime EvaluationTime);

    /// <summary>
    /// The 'Result': the value together with its identity and whether the evaluation time was defaulted
    /// </summary>
    internal sealed record Result(ResultIdentity Identity, decimal Value, bool Defaulted)
    {
        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture,
                $"{Identity.Key}={Value} [period {Identity.Period:yyyy-MM-dd}, evaluation {Identity.EvaluationTime:yyyy-MM-dd}{(Defaulted ? ", defaulted" : string.Empty)}]");
    }

    /// <summary>
    /// Append-only store of facts
    /// </summary>
    internal sealed class FactStore
    {
        private readonly List<Fact> facts = [];

        public IEnumerable<Fact> Facts => facts;

        public void Append(Fact fact) => facts.Add(fact);
    }

    /// <summary>
    /// The 'QueryService': resolves the evaluation time, including the default, and echoes it in the result
    /// </summary>
    internal sealed class QueryService(FactStore store, Clock clock)
    {
        public ResultIdentity Identify(string key, DateTime period, DateTime? evaluationTime = null) =>
            new(key, period, evaluationTime ?? clock.Now);

        public Result Query(string key, DateTime period, DateTime? evaluationTime = null)
        {
            var identity = Identify(key, period, evaluationTime);
            var value = store.Facts
                .Where(x => x.Key == key && x.Recorded <= identity.EvaluationTime && x.ValidFrom <= period)
                .MaxBy(x => x.Recorded)?.Value ?? 0m;
            return new(identity, value, Defaulted: evaluationTime == null);
        }
    }
}
