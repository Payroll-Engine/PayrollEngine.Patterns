using System.Globalization;

namespace PayrollEngine.Patterns.TemporalValueSemantics;

/// <summary>
/// Temporal Value Semantics — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the same two entries under four time types
        ITimeType[] timeTypes = [new Timeless(), new Moment(), new Period(), new CalendarPeriod()];
        foreach (var timeType in timeTypes)
        {
            var field = new TimeField("X", timeType);
            field.Add(new TimeValue(100m, Start: Day(1)));
            field.Add(new TimeValue(200m, Start: Day(6)));

            var values = string.Join(", ", field.Distribute(Day(1), Day(10)).Select(x =>
                string.Create(CultureInfo.InvariantCulture, $"{x.Start:yyyy-MM-dd}..{x.End:yyyy-MM-dd} {x.Value:0.##}")));
            output.WriteLine($"{field.Name} {timeType.GetType().Name}: {values}");
        }
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The 'TimeValue': a value with its start, in recording order
    /// </summary>
    internal sealed record TimeValue(decimal Value, DateTime Start);

    /// <summary>
    /// The 'PeriodValue': the value of a field for a part of the period
    /// </summary>
    internal sealed record PeriodValue(DateTime Start, DateTime End, decimal Value);

    /// <summary>
    /// The 'TimeField': a field whose time type decides how its values fill a period
    /// </summary>
    internal sealed class TimeField(string name, ITimeType timeType)
    {
        private readonly List<TimeValue> values = [];

        public string Name { get; } = name;

        public void Add(TimeValue value) => values.Add(value);

        public IReadOnlyList<PeriodValue> Distribute(DateTime start, DateTime end) =>
            timeType.Distribute(values, start, end);
    }

    /// <summary>
    /// The 'TimeType': distributes the values of a field over a period
    /// </summary>
    internal interface ITimeType
    {
        IReadOnlyList<PeriodValue> Distribute(IReadOnlyList<TimeValue> values, DateTime start, DateTime end);
    }

    /// <summary>
    /// A 'ConcreteTimeType': no period reference — the latest value holds for the whole period
    /// </summary>
    internal sealed class Timeless : ITimeType
    {
        public IReadOnlyList<PeriodValue> Distribute(IReadOnlyList<TimeValue> values, DateTime start, DateTime end) =>
            values.Count == 0 ? [] : [new(start, end, values[^1].Value)];
    }

    /// <summary>
    /// A 'ConcreteTimeType': point-in-time events — the values within the period add up
    /// </summary>
    internal sealed class Moment : ITimeType
    {
        public IReadOnlyList<PeriodValue> Distribute(IReadOnlyList<TimeValue> values, DateTime start, DateTime end)
        {
            var events = values.Where(x => x.Start >= start && x.Start <= end).ToList();
            return events.Count == 0 ? [] : [new(start, end, events.Sum(x => x.Value))];
        }
    }

    /// <summary>
    /// Splits the period at every start; the latest recorded value covering a segment wins
    /// </summary>
    internal abstract class SegmentedTimeType : ITimeType
    {
        public IReadOnlyList<PeriodValue> Distribute(IReadOnlyList<TimeValue> values, DateTime start, DateTime end)
        {
            var bounds = values.Select(x => x.Start)
                .Where(x => x > start && x <= end)
                .Append(start)
                .Append(end.AddDays(1))
                .Distinct()
                .Order()
                .ToList();
            var result = new List<PeriodValue>();
            for (var i = 0; i < bounds.Count - 1; i++)
            {
                var segmentStart = bounds[i];
                var segmentEnd = bounds[i + 1].AddDays(-1);
                var value = values.LastOrDefault(x => x.Start <= segmentStart);
                if (value != null)
                {
                    result.Add(new(segmentStart, segmentEnd, Scale(value.Value, Days(segmentStart, segmentEnd), Days(start, end))));
                }
            }
            return result;
        }

        protected abstract decimal Scale(decimal value, int segmentDays, int periodDays);

        private static int Days(DateTime start, DateTime end) => (end - start).Days + 1;
    }

    /// <summary>
    /// A 'ConcreteTimeType': holds from its start — the raw value per segment
    /// </summary>
    internal sealed class Period : SegmentedTimeType
    {
        protected override decimal Scale(decimal value, int segmentDays, int periodDays) => value;
    }

    /// <summary>
    /// A 'ConcreteTimeType': distributed over the calendar — the value prorated by days
    /// </summary>
    internal sealed class CalendarPeriod : SegmentedTimeType
    {
        protected override decimal Scale(decimal value, int segmentDays, int periodDays) =>
            value * segmentDays / periodDays;
    }
}
