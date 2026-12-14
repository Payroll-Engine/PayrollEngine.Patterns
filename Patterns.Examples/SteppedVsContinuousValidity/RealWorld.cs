using System.Globalization;

namespace PayrollEngine.Patterns.SteppedVsContinuousValidity;

/// <summary>
/// Stepped vs. Continuous Validity — real-world code: tax table versions next to employee time data
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var taxTables = new TaxTables();
        taxTables.Publish(new TaxTableVersion("Tax table 2026", ValidFrom: Date(2026, 1, 1), Published: Date(2025, 12, 1)));
        taxTables.Publish(new TaxTableVersion("Tax table 2026 mid-year", ValidFrom: Date(2026, 7, 1), Published: Date(2026, 6, 10)));

        var caseValues = new CaseTimeData();
        caseValues.Add(new CaseValue("Salary", 6000m, Start: Date(2026, 1, 1), End: null, Created: Date(2025, 12, 15)));
        caseValues.Add(new CaseValue("WorkingTime", 1.0m, Start: Date(2026, 1, 1), End: null, Created: Date(2025, 12, 15)));
        // a temporary allowance ends by itself
        caseValues.Add(new CaseValue("Allowance", 300m, Start: Date(2026, 3, 1), End: Date(2026, 3, 10), Created: Date(2026, 2, 25)));
        // raise on the 15th, reduced working time on the 20th
        caseValues.Add(new CaseValue("Salary", 6600m, Start: Date(2026, 3, 15), End: null, Created: Date(2026, 3, 12)));
        caseValues.Add(new CaseValue("WorkingTime", 0.8m, Start: Date(2026, 3, 20), End: null, Created: Date(2026, 3, 18)));

        Print(output, taxTables, caseValues, Date(2026, 3, 1), new Knowledge(Date(2026, 3, 31)));
        Print(output, taxTables, caseValues, Date(2026, 3, 1), new Knowledge(Date(2026, 3, 16)));
        Print(output, taxTables, caseValues, Date(2026, 7, 1), new Knowledge(Date(2026, 7, 31)));
        Print(output, taxTables, caseValues, Date(2026, 7, 1), new Knowledge(Date(2026, 5, 31)));
    }

    private static void Print(TextWriter output, TaxTables taxTables, CaseTimeData caseValues,
        DateTime periodStart, Knowledge knowledge)
    {
        var periodEnd = periodStart.AddMonths(1).AddDays(-1);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{periodStart:MMMM yyyy} as known on {knowledge.EvaluationDate:yyyy-MM-dd}: " +
            $"{taxTables.Active(periodEnd, knowledge)?.Name}"));
        foreach (var segment in caseValues.Segments(periodStart, periodEnd, knowledge))
        {
            var values = string.Join(", ", segment.Values.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Field} {x.Value:N2}")));
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"  {segment.Start:yyyy-MM-dd}..{segment.End:yyyy-MM-dd}: {values}"));
        }
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Version': a tax table version, valid as a whole from its valid-from date
    /// </summary>
    internal sealed record TaxTableVersion(string Name, DateTime ValidFrom, DateTime Published);

    /// <summary>
    /// The 'TimeValue': a case value with start and optional end
    /// </summary>
    internal sealed record CaseValue(string Field, decimal Value, DateTime Start, DateTime? End, DateTime Created);

    /// <summary>
    /// A 'Segment': a part of the period in which no case value changes
    /// </summary>
    internal sealed record PeriodSegment(DateTime Start, DateTime End, IReadOnlyList<CaseValue> Values);

    /// <summary>
    /// The 'Knowledge': the evaluation date, applied to tax tables and case values alike
    /// </summary>
    internal sealed record Knowledge(DateTime EvaluationDate)
    {
        public bool Includes(DateTime recorded) => recorded <= EvaluationDate;
    }

    /// <summary>
    /// The 'VersionedData': stepped validity — one tax table version per period,
    /// the latest one valid at the period end
    /// </summary>
    internal sealed class TaxTables
    {
        private readonly List<TaxTableVersion> versions = [];

        public void Publish(TaxTableVersion version) => versions.Add(version);

        public TaxTableVersion? Active(DateTime periodEnd, Knowledge knowledge) =>
            versions
                .Where(x => knowledge.Includes(x.Published) && x.ValidFrom <= periodEnd)
                .MaxBy(x => x.ValidFrom);
    }

    /// <summary>
    /// The 'TimeData': continuous validity — case values split the period into segments
    /// </summary>
    internal sealed class CaseTimeData
    {
        private readonly List<CaseValue> values = [];

        public void Add(CaseValue value) => values.Add(value);

        public IEnumerable<PeriodSegment> Segments(DateTime periodStart, DateTime periodEnd, Knowledge knowledge)
        {
            var known = values.Where(x => knowledge.Includes(x.Created)).ToList();
            var bounds = known.Select(x => x.Start)
                .Concat(known.Where(x => x.End.HasValue).Select(x => x.End!.Value.AddDays(1)))
                .Where(x => x > periodStart && x <= periodEnd)
                .Append(periodStart)
                .Append(periodEnd.AddDays(1))
                .Distinct()
                .Order()
                .ToList();
            for (var i = 0; i < bounds.Count - 1; i++)
            {
                var start = bounds[i];
                var end = bounds[i + 1].AddDays(-1);
                var segmentValues = known
                    .Where(x => x.Start <= start && (x.End == null || x.End >= end))
                    .GroupBy(x => x.Field)
                    .Select(x => x.MaxBy(value => value.Created)!)
                    .ToList();
                yield return new PeriodSegment(start, end, segmentValues);
            }
        }
    }
}
