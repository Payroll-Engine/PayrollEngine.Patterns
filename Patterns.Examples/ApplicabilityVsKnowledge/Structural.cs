using System.Globalization;

namespace PayrollEngine.Patterns.ApplicabilityVsKnowledge;

/// <summary>
/// Applicability vs. Knowledge — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var rules = new RuleStore();
        rules.Publish(new RuleVersion("v1", 0.10m, ValidFrom: Day(1), Recorded: Day(1)));
        // published on day 3, applicable from day 4
        rules.Publish(new RuleVersion("v2", 0.12m, ValidFrom: Day(4), Recorded: Day(3)));

        var facts = new FactStore();
        facts.Append(new Fact("X", 100m, ValidFrom: Day(1), Recorded: Day(1)));
        // correction recorded on day 6, valid from day 1
        facts.Append(new Fact("X", 110m, ValidFrom: Day(1), Recorded: Day(6)));

        EvaluationContext[] contexts =
        [
            new(Period: Day(2), EvaluationTime: Day(2)),
            new(Period: Day(2), EvaluationTime: Day(9)),
            new(Period: Day(5), EvaluationTime: Day(2)),
            new(Period: Day(5), EvaluationTime: Day(9))
        ];
        foreach (var context in contexts)
        {
            var resolver = new Resolver(rules, facts, context);
            var rule = resolver.Rule();
            var fact = resolver.Fact("X");
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"Period {context.Period:yyyy-MM-dd}, evaluation {context.EvaluationTime:yyyy-MM-dd}: " +
                $"rule {rule?.Name}, X={fact}, result {fact * (rule?.Rate ?? 0m):N2}"));
        }
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The 'RuleVersion': a published rule version; never modified
    /// </summary>
    internal sealed record RuleVersion(string Name, decimal Rate, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The 'Fact': a value with its valid-from date and recording time
    /// </summary>
    internal sealed record Fact(string Key, decimal Value, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The 'EvaluationContext': the queried period and the evaluation time — two independent coordinates
    /// </summary>
    internal sealed record EvaluationContext(DateTime Period, DateTime EvaluationTime);

    /// <summary>
    /// The 'RuleStore': append-only store of rule versions
    /// </summary>
    internal sealed class RuleStore
    {
        private readonly List<RuleVersion> versions = [];

        public IEnumerable<RuleVersion> Versions => versions;

        public void Publish(RuleVersion version) => versions.Add(version);
    }

    /// <summary>
    /// The 'FactStore': append-only store of facts
    /// </summary>
    internal sealed class FactStore
    {
        private readonly List<Fact> facts = [];

        public IEnumerable<Fact> Facts => facts;

        public void Append(Fact fact) => facts.Add(fact);
    }

    /// <summary>
    /// The 'Resolver': applies both filters to rule versions and to facts
    /// </summary>
    internal sealed class Resolver(RuleStore rules, FactStore facts, EvaluationContext context)
    {
        public RuleVersion? Rule() =>
            rules.Versions
                .Where(x => x.Recorded <= context.EvaluationTime && x.ValidFrom <= context.Period)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Recorded)
                .LastOrDefault();

        public decimal Fact(string key) =>
            facts.Facts
                .Where(x => x.Key == key && x.Recorded <= context.EvaluationTime && x.ValidFrom <= context.Period)
                .MaxBy(x => x.Recorded)?.Value ?? 0m;
    }
}
