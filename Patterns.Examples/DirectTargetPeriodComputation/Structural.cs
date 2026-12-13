using System.Globalization;

namespace PayrollEngine.Patterns.DirectTargetPeriodComputation;

/// <summary>
/// Direct Target-Period Computation — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var log = new EventLog();
        log.Append(new Fact(10m, ValidFrom: Month(1), Recorded: Recorded));
        log.Append(new Fact(15m, ValidFrom: Month(7), Recorded: Recorded));

        var rule = new CappedRule(Cap: 130m);
        var context = new TargetContext(Period: Month(11), EvaluationTime: Recorded);

        var sequential = new SequentialEngine(log, rule);
        Print(output, "Sequential replay", context, sequential.Calculate(context), sequential.Calculations);
        var direct = new DirectEngine(log, rule);
        Print(output, "Direct target period", context, direct.Calculate(context), direct.Calculations);
    }

    private static void Print(TextWriter output, string engine, TargetContext context, decimal result, int calculations) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{engine}: period {context.Period:yyyy-MM}, result {result}, calculations {calculations}"));

    private static readonly DateTime Recorded = new(2026, 12, 1);

    private static DateTime Month(int month) => new(2027, month, 1);

    /// <summary>
    /// The 'Fact': a value per period from its valid-from period
    /// </summary>
    internal sealed record Fact(decimal Value, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The 'TargetContext': the target period and the evaluation time — both may lie in the future
    /// </summary>
    internal sealed record TargetContext(DateTime Period, DateTime EvaluationTime);

    /// <summary>
    /// The 'EventLog': append-only log; the value of any period is derived from it
    /// </summary>
    internal sealed class EventLog
    {
        private readonly List<Fact> facts = [];

        public void Append(Fact fact) => facts.Add(fact);

        public decimal Value(DateTime period, DateTime evaluationTime) =>
            facts.Where(x => x.Recorded <= evaluationTime && x.ValidFrom <= period)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Recorded)
                .Select(x => x.Value)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'Rule': the period result depends on a cumulative value — the part of the cap still open
    /// </summary>
    internal sealed record CappedRule(decimal Cap)
    {
        public decimal Calculate(decimal value, decimal cumulativeBefore) =>
            Math.Min(cumulativeBefore + value, Cap) - Math.Min(cumulativeBefore, Cap);
    }

    /// <summary>
    /// The 'SequentialEngine': the cumulative value exists only as the output of the previous run
    /// </summary>
    internal sealed class SequentialEngine(EventLog log, CappedRule rule)
    {
        public int Calculations { get; private set; }

        public decimal Calculate(TargetContext context)
        {
            var cumulative = 0m;
            var result = 0m;
            for (var period = new DateTime(context.Period.Year, 1, 1); period <= context.Period; period = period.AddMonths(1))
            {
                var value = log.Value(period, context.EvaluationTime);
                result = rule.Calculate(value, cumulative);
                cumulative += value;
                Calculations++;
            }
            return result;
        }
    }

    /// <summary>
    /// The 'DirectEngine': derives the cumulative value from the log and calculates the target period only
    /// </summary>
    internal sealed class DirectEngine(EventLog log, CappedRule rule)
    {
        public int Calculations { get; private set; }

        public decimal Calculate(TargetContext context)
        {
            var cumulativeBefore = Enumerable.Range(1, context.Period.Month - 1)
                .Sum(month => log.Value(new DateTime(context.Period.Year, month, 1), context.EvaluationTime));
            Calculations++;
            return rule.Calculate(log.Value(context.Period, context.EvaluationTime), cumulativeBefore);
        }
    }
}
