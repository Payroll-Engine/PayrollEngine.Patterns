using System.Globalization;

namespace PayrollEngine.Patterns.SegmentPreservingArithmetic;

/// <summary>
/// Segment-Preserving Arithmetic — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var provider = new ValueProvider();
        provider.Define("X", TimeType.CalendarPeriod, new TimeValue(100m, Start: Day(1)), new TimeValue(200m, Start: Day(6)));
        provider.Define("Y", TimeType.Period, new TimeValue(0.5m, Start: Day(1)), new TimeValue(1.0m, Start: Day(4)));

        var values = provider.Get(Day(1), Day(10), "X", "Y");
        var x = values["X"];
        var y = values["Y"];
        var product = x * y;

        output.WriteLine($"Segments: {string.Join(", ", product.Segments.Select(s => $"{s.Start:yyyy-MM-dd}..{s.End:yyyy-MM-dd}"))}");
        output.WriteLine($"X: {x}");
        output.WriteLine($"Y: {y}");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"X * Y: {product} = {product.Sum():N2}"));

        // multiplying the period values loses the change dates
        var xTotal = x.Sum();
        var yAverage = y.WeightedAverage();
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Product of period values: {xTotal:N2} * {yAverage:N2} = {xTotal * yAverage:N2}"));
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    internal enum TimeType
    {
        Period,
        CalendarPeriod
    }

    /// <summary>
    /// The 'TimeValue': a value with its start, in recording order
    /// </summary>
    internal sealed record TimeValue(decimal Value, DateTime Start);

    /// <summary>
    /// A 'Segment': a part of the period in which no operand changes
    /// </summary>
    internal sealed record Segment(DateTime Start, DateTime End, decimal Value)
    {
        public int Days => (End - Start).Days + 1;
    }

    /// <summary>
    /// The 'SegmentedValue': a value per segment; operators apply per segment
    /// </summary>
    internal sealed class SegmentedValue(IReadOnlyList<Segment> segments, int periodDays)
    {
        public IReadOnlyList<Segment> Segments { get; } = segments;
        public int PeriodDays { get; } = periodDays;

        public decimal Sum() => Segments.Sum(x => x.Value);

        public decimal WeightedAverage() => Segments.Sum(x => x.Value * x.Days / PeriodDays);

        public static SegmentedValue operator *(SegmentedValue left, SegmentedValue right) =>
            Combine(left, right, (a, b) => a * b);

        public override string ToString() =>
            string.Join(", ", Segments.Select(x => x.Value.ToString("N2", CultureInfo.InvariantCulture)));

        // operands of one request share the segment boundaries
        private static SegmentedValue Combine(SegmentedValue left, SegmentedValue right, Func<decimal, decimal, decimal> operation) =>
            new(left.Segments.Zip(right.Segments, (a, b) => a with { Value = operation(a.Value, b.Value) }).ToList(),
                left.PeriodDays);
    }

    /// <summary>
    /// The 'ValueProvider': splits the period at every value boundary of all requested fields
    /// </summary>
    internal sealed class ValueProvider
    {
        private readonly Dictionary<string, (TimeType TimeType, TimeValue[] Values)> fields = [];

        public void Define(string name, TimeType timeType, params TimeValue[] values) =>
            fields[name] = (timeType, values);

        public IReadOnlyDictionary<string, SegmentedValue> Get(DateTime start, DateTime end, params string[] names)
        {
            var periodDays = (end - start).Days + 1;
            var bounds = names.SelectMany(name => fields[name].Values.Select(x => x.Start))
                .Where(x => x > start && x <= end)
                .Append(start)
                .Append(end.AddDays(1))
                .Distinct()
                .Order()
                .ToList();
            return names.ToDictionary(name => name, name =>
            {
                var (timeType, values) = fields[name];
                var segments = new List<Segment>();
                for (var i = 0; i < bounds.Count - 1; i++)
                {
                    var segment = new Segment(bounds[i], bounds[i + 1].AddDays(-1), 0m);
                    var value = values.LastOrDefault(x => x.Start <= segment.Start)?.Value ?? 0m;
                    segments.Add(segment with
                    {
                        Value = timeType == TimeType.CalendarPeriod ? value * segment.Days / periodDays : value
                    });
                }
                return new SegmentedValue(segments, periodDays);
            });
        }
    }
}
