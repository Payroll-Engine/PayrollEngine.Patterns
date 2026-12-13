using System.Globalization;

namespace PayrollEngine.Patterns.TemporalValueSemantics;

/// <summary>
/// Temporal Value Semantics — real-world code: four case fields changing within March
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var salary = new CaseField("MonthlySalary", new CalendarPeriod());
        salary.Add(new CaseValue(5000m, Start: Date(2026, 1, 1)));
        salary.Add(new CaseValue(6000m, Start: Date(2026, 3, 15)));

        var workingTime = new CaseField("WorkingTime", new Period());
        workingTime.Add(new CaseValue(1.0m, Start: Date(2026, 1, 1)));
        workingTime.Add(new CaseValue(0.8m, Start: Date(2026, 3, 20)));

        var bonus = new CaseField("Bonus", new Moment());
        bonus.Add(new CaseValue(200m, Start: Date(2026, 2, 10)));
        bonus.Add(new CaseValue(300m, Start: Date(2026, 3, 5)));
        bonus.Add(new CaseValue(500m, Start: Date(2026, 3, 20)));

        // a contract-fixed rate: renegotiated, but never segmented
        var pensionRate = new CaseField("PensionRate", new Timeless());
        pensionRate.Add(new CaseValue(0.05m, Start: Date(2026, 1, 1)));
        pensionRate.Add(new CaseValue(0.06m, Start: Date(2026, 3, 15)));

        var periodStart = Date(2026, 3, 1);
        var periodEnd = Date(2026, 3, 31);
        foreach (var field in new[] { salary, workingTime, bonus, pensionRate })
        {
            var values = string.Join(", ", field.Distribute(periodStart, periodEnd).Select(x =>
                string.Create(CultureInfo.InvariantCulture, $"{x.Start:yyyy-MM-dd}..{x.End:yyyy-MM-dd} {x.Value:N2}")));
            output.WriteLine($"{field.Name} ({field.TimeType.GetType().Name}): {values}");
        }

        var salaryTotal = salary.Total(periodStart, periodEnd);
        var bonusTotal = bonus.Total(periodStart, periodEnd);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Gross March: salary {salaryTotal:N2} + bonus {bonusTotal:N2} = {salaryTotal + bonusTotal:N2}"));
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'TimeValue': a case value with its start, in recording order
    /// </summary>
    internal sealed record CaseValue(decimal Value, DateTime Start);

    /// <summary>
    /// The 'PeriodValue': the value of a case field for a part of the period
    /// </summary>
    internal sealed record CasePeriodValue(DateTime Start, DateTime End, decimal Value);

    /// <summary>
    /// The 'TimeField': a case field with its time type
    /// </summary>
    internal sealed class CaseField(string name, ITimeType timeType)
    {
        private readonly List<CaseValue> values = [];

        public string Name { get; } = name;
        public ITimeType TimeType { get; } = timeType;

        public void Add(CaseValue value) => values.Add(value);

        public IReadOnlyList<CasePeriodValue> Distribute(DateTime periodStart, DateTime periodEnd) =>
            TimeType.Distribute(values, periodStart, periodEnd);

        // meaningful for amounts only: calendar period and moment values
        public decimal Total(DateTime periodStart, DateTime periodEnd) =>
            Distribute(periodStart, periodEnd).Sum(x => x.Value);
    }

    /// <summary>
    /// The 'TimeType': distributes the case values of a field over a period
    /// </summary>
    internal interface ITimeType
    {
        IReadOnlyList<CasePeriodValue> Distribute(IReadOnlyList<CaseValue> values, DateTime periodStart, DateTime periodEnd);
    }

    /// <summary>
    /// A 'ConcreteTimeType': no period reference, e.g. date of birth or a contract-fixed rate
    /// </summary>
    internal sealed class Timeless : ITimeType
    {
        public IReadOnlyList<CasePeriodValue> Distribute(IReadOnlyList<CaseValue> values, DateTime periodStart, DateTime periodEnd) =>
            values.Count == 0 ? [] : [new(periodStart, periodEnd, values[^1].Value)];
    }

    /// <summary>
    /// A 'ConcreteTimeType': one-time events such as a bonus, aggregated per period
    /// </summary>
    internal sealed class Moment : ITimeType
    {
        public IReadOnlyList<CasePeriodValue> Distribute(IReadOnlyList<CaseValue> values, DateTime periodStart, DateTime periodEnd)
        {
            var events = values.Where(x => x.Start >= periodStart && x.Start <= periodEnd).ToList();
            return events.Count == 0 ? [] : [new(periodStart, periodEnd, events.Sum(x => x.Value))];
        }
    }

    /// <summary>
    /// Splits the period at every start; the latest recorded value covering a segment wins
    /// </summary>
    internal abstract class SegmentedTimeType : ITimeType
    {
        public IReadOnlyList<CasePeriodValue> Distribute(IReadOnlyList<CaseValue> values, DateTime periodStart, DateTime periodEnd)
        {
            var bounds = values.Select(x => x.Start)
                .Where(x => x > periodStart && x <= periodEnd)
                .Append(periodStart)
                .Append(periodEnd.AddDays(1))
                .Distinct()
                .Order()
                .ToList();
            var result = new List<CasePeriodValue>();
            for (var i = 0; i < bounds.Count - 1; i++)
            {
                var start = bounds[i];
                var end = bounds[i + 1].AddDays(-1);
                var value = values.LastOrDefault(x => x.Start <= start);
                if (value != null)
                {
                    result.Add(new(start, end, Scale(value.Value, Days(start, end), Days(periodStart, periodEnd))));
                }
            }
            return result;
        }

        protected abstract decimal Scale(decimal value, int segmentDays, int periodDays);

        private static int Days(DateTime start, DateTime end) => (end - start).Days + 1;
    }

    /// <summary>
    /// A 'ConcreteTimeType': a rate, factor or working time that holds from its start
    /// </summary>
    internal sealed class Period : SegmentedTimeType
    {
        protected override decimal Scale(decimal value, int segmentDays, int periodDays) => value;
    }

    /// <summary>
    /// A 'ConcreteTimeType': a monthly amount, prorated by calendar days
    /// </summary>
    internal sealed class CalendarPeriod : SegmentedTimeType
    {
        protected override decimal Scale(decimal value, int segmentDays, int periodDays) =>
            value * segmentDays / periodDays;
    }
}
