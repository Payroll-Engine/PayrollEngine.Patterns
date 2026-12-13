using System.Globalization;

namespace PayrollEngine.Patterns.EvaluationPoint;

/// <summary>
/// Evaluation Point — real-world code: one salary history seen from different knowledge states
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var log = new ValueLog();
        // initial salary and risk bonus rate: recorded in January, effective February
        log.Append(new TimeValue("Salary", 5000m, Created: Date(2026, 1, 15), Start: Date(2026, 2, 1)));
        log.Append(new TimeValue("RiskBonusRate", 0.10m, Created: Date(2026, 1, 15), Start: Date(2026, 2, 1)));
        // salary correction: recorded in May, effective April
        log.Append(new TimeValue("Salary", 5500m, Created: Date(2026, 5, 10), Start: Date(2026, 4, 1)));
        // approved raise: recorded in September, effective next January
        log.Append(new TimeValue("Salary", 6000m, Created: Date(2026, 9, 15), Start: Date(2027, 1, 1)));

        var wageType = new GrossWage();
        var issued = Calculate(output, "Payslip April as issued",
            new(PeriodStart: Date(2026, 4, 1), EvaluationDate: Date(2026, 4, 30)), log, wageType);
        var current = Calculate(output, "April with today's knowledge",
            new(PeriodStart: Date(2026, 4, 1), EvaluationDate: Date(2026, 9, 30)), log, wageType);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Retro difference April: {current - issued:N2}"));
        Calculate(output, "September with February knowledge",
            new(PeriodStart: Date(2026, 9, 1), EvaluationDate: Date(2026, 2, 28)), log, wageType);
        Calculate(output, "Forecast January 2027",
            new(PeriodStart: Date(2027, 1, 1), EvaluationDate: Date(2026, 9, 30)), log, wageType);
    }

    private static decimal Calculate(TextWriter output, string question,
        EvaluationContext context, ValueLog log, GrossWage wageType)
    {
        var values = new ValueResolver(log, context);
        var gross = wageType.Calculate(values);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{question}: period {context.PeriodStart:yyyy-MM}, evaluation {context.EvaluationDate:yyyy-MM-dd}, " +
            $"salary {values.Value("Salary"):N2}, gross {gross:N2}"));
        return gross;
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Fact': a field value with its creation date and start date
    /// </summary>
    internal sealed record TimeValue(string Field, decimal Value, DateTime Created, DateTime Start);

    /// <summary>
    /// The 'EvaluationContext': the period to calculate and the knowledge state to calculate it with
    /// </summary>
    internal sealed record EvaluationContext(DateTime PeriodStart, DateTime EvaluationDate);

    /// <summary>
    /// The 'FactStore': append-only log of time values
    /// </summary>
    internal sealed class ValueLog
    {
        private readonly List<TimeValue> values = [];

        public IEnumerable<TimeValue> Values => values;

        public void Append(TimeValue value) => values.Add(value);
    }

    /// <summary>
    /// The 'Resolver': the value of a field for the period, as known at the evaluation date
    /// </summary>
    internal sealed class ValueResolver(ValueLog log, EvaluationContext context)
    {
        public decimal Value(string field) =>
            log.Values
                .Where(x => x.Field == field &&
                            x.Created <= context.EvaluationDate &&
                            x.Start <= context.PeriodStart)
                .MaxBy(x => x.Created)?.Value ?? 0m;
    }

    /// <summary>
    /// The 'Calculation': gross wage including risk bonus — no time logic
    /// </summary>
    internal sealed class GrossWage
    {
        public decimal Calculate(ValueResolver values) =>
            values.Value("Salary") * (1m + values.Value("RiskBonusRate"));
    }
}
