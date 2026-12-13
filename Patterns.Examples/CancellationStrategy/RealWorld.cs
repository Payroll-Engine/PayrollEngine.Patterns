using System.Globalization;

namespace PayrollEngine.Patterns.CancellationStrategy;

/// <summary>
/// Cancellation Strategy — real-world code: cancelling a change set entered for the wrong employee
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        output.WriteLine("Cancelled change set 2026-03-10: entered for the wrong employee");
        var log = Build(advancePaymentOverride: new ResetToDefault());
        foreach (var (field, compensating) in log.Cancel(WrongChangeSet))
        {
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{field.Name} ({field.TimeType}, {field.Strategy.Name}): compensating {compensating:N2}, March {log.MarchValue(field):N2}"));
        }

        var withPrevious = Build(advancePaymentOverride: null);
        var (advance, revived) = withPrevious.Cancel(WrongChangeSet).Single(x => x.Field.Name == "AdvancePayment");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"AdvancePayment with {advance.Strategy.Name}: compensating {revived:N2}, " +
            $"March {withPrevious.MarchValue(advance):N2} (settled January advance revived)"));
    }

    private const int WrongChangeSet = 3;

    private static CaseChangeLog Build(ICancellationMode? advancePaymentOverride)
    {
        var salary = new CaseField("Salary", TimeType.Period);
        var bonus = new CaseField("Bonus", TimeType.Moment);
        var advancePayment = new CaseField("AdvancePayment", TimeType.Period, advancePaymentOverride);

        var log = new CaseChangeLog();
        log.Add(1, new CaseValue(salary, 5000m, Start: Date(2026, 1, 1)),
            new CaseValue(advancePayment, 300m, Start: Date(2026, 1, 1), End: Date(2026, 1, 31)));
        log.Add(2, new CaseValue(bonus, 500m, Start: Date(2026, 3, 2)));
        log.Add(WrongChangeSet, new CaseValue(salary, 5800m, Start: Date(2026, 3, 1)),
            new CaseValue(bonus, 1000m, Start: Date(2026, 3, 10)),
            new CaseValue(advancePayment, 800m, Start: Date(2026, 3, 1), End: Date(2026, 3, 31)));
        return log;
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The time type of a case field
    /// </summary>
    internal enum TimeType
    {
        Period,
        Moment
    }

    /// <summary>
    /// The 'Strategy': the cancellation mode of a case field
    /// </summary>
    internal interface ICancellationMode
    {
        string Name { get; }

        decimal Compensate(IReadOnlyList<CaseValue> before, CaseValue cancelled);
    }

    /// <summary>
    /// A 'ConcreteStrategy': restores the previous value of the field
    /// </summary>
    internal sealed class RestorePrevious : ICancellationMode
    {
        public string Name => "Previous";

        public decimal Compensate(IReadOnlyList<CaseValue> before, CaseValue cancelled) =>
            before.LastOrDefault()?.Value ?? 0m;
    }

    /// <summary>
    /// A 'ConcreteStrategy': resets the field to its default
    /// </summary>
    internal sealed class ResetToDefault : ICancellationMode
    {
        public string Name => "Reset";

        public decimal Compensate(IReadOnlyList<CaseValue> before, CaseValue cancelled) => 0m;
    }

    /// <summary>
    /// A 'ConcreteStrategy': negates the cancelled moment value
    /// </summary>
    internal sealed class InvertValue : ICancellationMode
    {
        public string Name => "Invert";

        public decimal Compensate(IReadOnlyList<CaseValue> before, CaseValue cancelled) => -cancelled.Value;
    }

    /// <summary>
    /// The 'Context': a case field; without an override its time type selects the cancellation mode
    /// </summary>
    internal sealed record CaseField(string Name, TimeType TimeType, ICancellationMode? Override = null)
    {
        public ICancellationMode Strategy { get; } =
            Override ?? (TimeType == TimeType.Moment ? new InvertValue() : new RestorePrevious());
    }

    /// <summary>
    /// A case value of a field from its start, optionally until its end
    /// </summary>
    internal sealed record CaseValue(CaseField Field, decimal Value, DateTime Start, DateTime? End = null);

    /// <summary>
    /// Append-only log of case values by change set; a cancellation adds one compensating value per field
    /// </summary>
    internal sealed class CaseChangeLog
    {
        private readonly List<(int ChangeSet, CaseValue Value)> values = [];

        public void Add(int changeSet, params CaseValue[] caseValues) =>
            values.AddRange(caseValues.Select(x => (changeSet, x)));

        public IReadOnlyList<(CaseField Field, decimal Compensating)> Cancel(int changeSet)
        {
            var cancelled = values.Where(x => x.ChangeSet == changeSet).Select(x => x.Value).ToList();
            var result = new List<(CaseField, decimal)>();
            foreach (var value in cancelled)
            {
                var before = values.TakeWhile(x => x.ChangeSet != changeSet)
                    .Where(x => x.Value.Field == value.Field)
                    .Select(x => x.Value)
                    .ToList();
                var compensating = value.Field.Strategy.Compensate(before, value);
                values.Add((-changeSet, value with { Value = compensating }));
                result.Add((value.Field, compensating));
            }
            return result;
        }

        public decimal MarchValue(CaseField field)
        {
            var start = new DateTime(2026, 3, 1);
            var end = new DateTime(2026, 3, 31);
            var fieldValues = values.Select(x => x.Value).Where(x => x.Field == field).ToList();
            return field.TimeType == TimeType.Moment
                ? fieldValues.Where(x => x.Start >= start && x.Start <= end).Sum(x => x.Value)
                : fieldValues.Where(x => x.Start <= end && (x.End == null || x.End >= start)).Select(x => x.Value).LastOrDefault();
        }
    }
}
