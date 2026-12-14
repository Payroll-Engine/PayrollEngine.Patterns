using System.Globalization;

namespace PayrollEngine.Patterns.SteppedVsContinuousValidity;

/// <summary>
/// Stepped vs. Continuous Validity — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var versions = new VersionedData();
        versions.Append(new Version("v1", ValidFrom: Day(1), Recorded: Day(1)));
        versions.Append(new Version("v2", ValidFrom: Day(11), Recorded: Day(8)));

        var timeData = new TimeData();
        timeData.Append(new TimeValue("A", 10m, Start: Day(1), End: null, Recorded: Day(1)));
        timeData.Append(new TimeValue("B", 1m, Start: Day(1), End: Day(6), Recorded: Day(1)));
        timeData.Append(new TimeValue("A", 12m, Start: Day(4), End: null, Recorded: Day(3)));

        Print(output, versions, timeData, Day(1), Day(10), new Knowledge(Day(20)));
        Print(output, versions, timeData, Day(11), Day(20), new Knowledge(Day(20)));
        Print(output, versions, timeData, Day(11), Day(20), new Knowledge(Day(2)));
    }

    private static void Print(TextWriter output, VersionedData versions, TimeData timeData,
        DateTime start, DateTime end, Knowledge knowledge)
    {
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Period {start:yyyy-MM-dd}..{end:yyyy-MM-dd}, evaluation {knowledge.EvaluationTime:yyyy-MM-dd}: " +
            $"version {versions.Active(end, knowledge)?.Name}"));
        foreach (var segment in timeData.Segments(start, end, knowledge))
        {
            var values = string.Join(", ", segment.Values.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Field}={x.Value}")));
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"  {segment.Start:yyyy-MM-dd}..{segment.End:yyyy-MM-dd}: {values}"));
        }
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The 'Version': versioned data with a valid-from date only
    /// </summary>
    internal sealed record Version(string Name, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The 'TimeValue': time data with start and optional end
    /// </summary>
    internal sealed record TimeValue(string Field, decimal Value, DateTime Start, DateTime? End, DateTime Recorded);

    /// <summary>
    /// A 'Segment': a part of the period in which no time value changes
    /// </summary>
    internal sealed record Segment(DateTime Start, DateTime End, IReadOnlyList<TimeValue> Values);

    /// <summary>
    /// The 'Knowledge': the shared knowledge filter of both kinds of data
    /// </summary>
    internal sealed record Knowledge(DateTime EvaluationTime)
    {
        public bool Includes(DateTime recorded) => recorded <= EvaluationTime;
    }

    /// <summary>
    /// The 'VersionedData': stepped validity — exactly one version is active per period,
    /// the latest one valid at the period end
    /// </summary>
    internal sealed class VersionedData
    {
        private readonly List<Version> versions = [];

        public void Append(Version version) => versions.Add(version);

        public Version? Active(DateTime periodEnd, Knowledge knowledge) =>
            versions
                .Where(x => knowledge.Includes(x.Recorded) && x.ValidFrom <= periodEnd)
                .MaxBy(x => x.ValidFrom);
    }

    /// <summary>
    /// The 'TimeData': continuous validity — values per field may overlap and split the period into segments
    /// </summary>
    internal sealed class TimeData
    {
        private readonly List<TimeValue> values = [];

        public void Append(TimeValue value) => values.Add(value);

        public IEnumerable<Segment> Segments(DateTime start, DateTime end, Knowledge knowledge)
        {
            var known = values.Where(x => knowledge.Includes(x.Recorded)).ToList();
            var bounds = known.Select(x => x.Start)
                .Concat(known.Where(x => x.End.HasValue).Select(x => x.End!.Value.AddDays(1)))
                .Where(x => x > start && x <= end)
                .Append(start)
                .Append(end.AddDays(1))
                .Distinct()
                .Order()
                .ToList();
            for (var i = 0; i < bounds.Count - 1; i++)
            {
                var segmentStart = bounds[i];
                var segmentEnd = bounds[i + 1].AddDays(-1);
                var segmentValues = known
                    .Where(x => x.Start <= segmentStart && (x.End == null || x.End >= segmentEnd))
                    .GroupBy(x => x.Field)
                    .Select(x => x.MaxBy(value => value.Recorded)!)
                    .ToList();
                yield return new Segment(segmentStart, segmentEnd, segmentValues);
            }
        }
    }
}
