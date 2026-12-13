using System.Globalization;

namespace PayrollEngine.Patterns.ApplicabilityVsKnowledge;

/// <summary>
/// Applicability vs. Knowledge — real-world code: recalculating January after an April rate change
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var rates = new RateTable();
        rates.Publish(new RateVersion("Rates 2026", 0.050m, ValidFrom: Date(2026, 1, 1), Published: Date(2025, 11, 20)));
        // mid-year change: published in March, effective April
        rates.Publish(new RateVersion("Rates 2026-04", 0.055m, ValidFrom: Date(2026, 4, 1), Published: Date(2026, 3, 10)));

        var caseValues = new CaseValueLog();
        caseValues.Add(new CaseValue("Salary", 5000m, Start: Date(2026, 1, 1), Created: Date(2025, 12, 15)));
        // salary correction for January: recorded in August
        caseValues.Add(new CaseValue("Salary", 5200m, Start: Date(2026, 1, 1), Created: Date(2026, 8, 20)));

        var issued = Calculate(output, "January as issued",
            new(PeriodStart: Date(2026, 1, 1), EvaluationDate: Date(2026, 1, 31)), rates, caseValues);
        var recalculated = Calculate(output, "January recalculated in September",
            new(PeriodStart: Date(2026, 1, 1), EvaluationDate: Date(2026, 9, 30)), rates, caseValues);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Retro difference January: {recalculated - issued:N2}"));

        // a single as-of date drives both filters: one of them is always wrong for a recalculation
        SingleAsOf(output, Date(2026, 9, 30), "wrong rate for January", rates, caseValues);
        SingleAsOf(output, Date(2026, 1, 31), "correction missing", rates, caseValues);

        Calculate(output, "Forecast April with February knowledge",
            new(PeriodStart: Date(2026, 4, 1), EvaluationDate: Date(2026, 2, 28)), rates, caseValues);
    }

    private static decimal Calculate(TextWriter output, string question, PayrollContext context,
        RateTable rates, CaseValueLog caseValues)
    {
        var resolver = new PayrollResolver(rates, caseValues, context);
        var contribution = new EmployeeContribution().Calculate(resolver);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{question}: period {context.PeriodStart:yyyy-MM}, evaluation {context.EvaluationDate:yyyy-MM-dd}, " +
            $"{Describe(resolver, contribution)}"));
        return contribution;
    }

    private static void SingleAsOf(TextWriter output, DateTime asOf, string problem,
        RateTable rates, CaseValueLog caseValues)
    {
        var resolver = new PayrollResolver(rates, caseValues, new(PeriodStart: asOf, EvaluationDate: asOf));
        var contribution = new EmployeeContribution().Calculate(resolver);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"January with single as-of date {asOf:yyyy-MM-dd}: {Describe(resolver, contribution)}; {problem}"));
    }

    private static string Describe(PayrollResolver resolver, decimal contribution)
    {
        var rate = resolver.Rate();
        return string.Create(CultureInfo.InvariantCulture,
            $"rate {rate?.Rate * 100m:N2}% ({rate?.Name}), salary {resolver.Value("Salary"):N2}, contribution {contribution:N2}");
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'RuleVersion': a published contribution rate version; never modified
    /// </summary>
    internal sealed record RateVersion(string Name, decimal Rate, DateTime ValidFrom, DateTime Published);

    /// <summary>
    /// The 'Fact': a case value with its start and creation date
    /// </summary>
    internal sealed record CaseValue(string Field, decimal Value, DateTime Start, DateTime Created);

    /// <summary>
    /// The 'EvaluationContext': the work period selects the rules, the evaluation date limits the knowledge
    /// </summary>
    internal sealed record PayrollContext(DateTime PeriodStart, DateTime EvaluationDate);

    /// <summary>
    /// The 'RuleStore': append-only table of rate versions
    /// </summary>
    internal sealed class RateTable
    {
        private readonly List<RateVersion> versions = [];

        public IEnumerable<RateVersion> Versions => versions;

        public void Publish(RateVersion version) => versions.Add(version);
    }

    /// <summary>
    /// The 'FactStore': append-only log of case values
    /// </summary>
    internal sealed class CaseValueLog
    {
        private readonly List<CaseValue> values = [];

        public IEnumerable<CaseValue> Values => values;

        public void Add(CaseValue value) => values.Add(value);
    }

    /// <summary>
    /// The 'Resolver': rate version and case values, both filtered by applicability and knowledge
    /// </summary>
    internal sealed class PayrollResolver(RateTable rates, CaseValueLog caseValues, PayrollContext context)
    {
        public RateVersion? Rate() =>
            rates.Versions
                .Where(x => x.Published <= context.EvaluationDate && x.ValidFrom <= context.PeriodStart)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Published)
                .LastOrDefault();

        public decimal Value(string field) =>
            caseValues.Values
                .Where(x => x.Field == field && x.Created <= context.EvaluationDate && x.Start <= context.PeriodStart)
                .MaxBy(x => x.Created)?.Value ?? 0m;
    }

    /// <summary>
    /// The calculation: employee contribution — no time logic
    /// </summary>
    internal sealed class EmployeeContribution
    {
        public decimal Calculate(PayrollResolver resolver) =>
            resolver.Value("Salary") * (resolver.Rate()?.Rate ?? 0m);
    }
}
