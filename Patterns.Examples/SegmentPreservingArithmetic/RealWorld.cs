using System.Globalization;

namespace PayrollEngine.Patterns.SegmentPreservingArithmetic;

/// <summary>
/// Segment-Preserving Arithmetic — real-world code: a risk bonus on a salary that changes within the month
/// </summary>
public static class RealWorld
{
    private static readonly DateTime PeriodStart = new(2026, 3, 1);
    private static readonly DateTime PeriodEnd = new(2026, 3, 31);

    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var values = Provider(TimeType.CalendarPeriod, TimeType.Period).Get(PeriodStart, PeriodEnd, "Salary", "RiskBonusRate");
        var salary = values["Salary"];
        var rate = values["RiskBonusRate"];
        output.WriteLine($"Segments: {string.Join(", ", salary.Segments.Select(s => $"{s.Start:yyyy-MM-dd}..{s.End:yyyy-MM-dd}"))}");

        // the time types of the operands decide whether the segment product is correct
        RiskBonus(output, TimeType.CalendarPeriod, TimeType.Period, "prorated once");
        RiskBonus(output, TimeType.CalendarPeriod, TimeType.CalendarPeriod, "prorated twice");
        RiskBonus(output, TimeType.Period, TimeType.Period, "no day weighting");

        var salaryTotal = salary.Sum();
        var rateAverage = rate.WeightedAverage();
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Product of period values: {salaryTotal:N2} * {rateAverage:N4} = {salaryTotal * rateAverage:N2}; change dates lost"));
    }

    private static void RiskBonus(TextWriter output, TimeType salaryType, TimeType rateType, string verdict)
    {
        var values = Provider(salaryType, rateType).Get(PeriodStart, PeriodEnd, "Salary", "RiskBonusRate");
        var riskBonus = values["Salary"] * values["RiskBonusRate"];
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Salary {salaryType} * RiskBonusRate {rateType}: {riskBonus.Sum():N2}; {verdict}"));
    }

    private static CaseValueProvider Provider(TimeType salaryType, TimeType rateType)
    {
        var provider = new CaseValueProvider();
        // raise on the 15th, risk bonus from the 10th
        provider.Define("Salary", salaryType,
            new CaseValue(5000m, Start: new(2026, 1, 1)), new CaseValue(6000m, Start: new(2026, 3, 15)));
        provider.Define("RiskBonusRate", rateType,
            new CaseValue(0.10m, Start: new(2026, 3, 10)));
        return provider;
    }

    internal enum TimeType
    {
        Period,
        CalendarPeriod
    }

    /// <summary>
    /// The 'TimeValue': a case value with its start, in recording order
    /// </summary>
    internal sealed record CaseValue(decimal Value, DateTime Start);

    /// <summary>
    /// A 'Segment': a part of the period in which no case value changes
    /// </summary>
    internal sealed record PeriodSegment(DateTime Start, DateTime End, decimal Value)
    {
        public int Days => (End - Start).Days + 1;
    }

    /// <summary>
    /// The 'SegmentedValue': case values per segment; operators apply per segment
    /// </summary>
    internal sealed class PeriodValues(IReadOnlyList<PeriodSegment> segments, int periodDays)
    {
        public IReadOnlyList<PeriodSegment> Segments { get; } = segments;
        public int PeriodDays { get; } = periodDays;

        public decimal Sum() => Segments.Sum(x => x.Value);

        public decimal WeightedAverage() => Segments.Sum(x => x.Value * x.Days / PeriodDays);

        public static PeriodValues operator *(PeriodValues left, PeriodValues right) =>
            Combine(left, right, (a, b) => a * b);

        // operands of one request share the segment boundaries
        private static PeriodValues Combine(PeriodValues left, PeriodValues right, Func<decimal, decimal, decimal> operation) =>
            new(left.Segments.Zip(right.Segments, (a, b) => a with { Value = operation(a.Value, b.Value) }).ToList(),
                left.PeriodDays);
    }

    /// <summary>
    /// The 'ValueProvider': splits the period at every value boundary of all requested case fields
    /// </summary>
    internal sealed class CaseValueProvider
    {
        private readonly Dictionary<string, (TimeType TimeType, CaseValue[] Values)> fields = [];

        public void Define(string name, TimeType timeType, params CaseValue[] values) =>
            fields[name] = (timeType, values);

        public IReadOnlyDictionary<string, PeriodValues> Get(DateTime periodStart, DateTime periodEnd, params string[] names)
        {
            var periodDays = (periodEnd - periodStart).Days + 1;
            var bounds = names.SelectMany(name => fields[name].Values.Select(x => x.Start))
                .Where(x => x > periodStart && x <= periodEnd)
                .Append(periodStart)
                .Append(periodEnd.AddDays(1))
                .Distinct()
                .Order()
                .ToList();
            return names.ToDictionary(name => name, name =>
            {
                var (timeType, values) = fields[name];
                var segments = new List<PeriodSegment>();
                for (var i = 0; i < bounds.Count - 1; i++)
                {
                    var segment = new PeriodSegment(bounds[i], bounds[i + 1].AddDays(-1), 0m);
                    var value = values.LastOrDefault(x => x.Start <= segment.Start)?.Value ?? 0m;
                    segments.Add(segment with
                    {
                        Value = timeType == TimeType.CalendarPeriod ? value * segment.Days / periodDays : value
                    });
                }
                return new PeriodValues(segments, periodDays);
            });
        }
    }
}
