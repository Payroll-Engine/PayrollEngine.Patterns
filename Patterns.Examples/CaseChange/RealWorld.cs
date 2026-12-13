using System.Globalization;

namespace PayrollEngine.Patterns.CaseChange;

/// <summary>
/// Case Change — real-world code: a salary review entered, rejected and cancelled without losing history
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var log = new CaseChangeLog(new Dictionary<string, CaseField>
        {
            ["Salary"] = new(new RestorePrevious()),
            ["WorkingTime"] = new(new RestorePrevious(), Maximum: 1.0m),
            // a one-time bonus is a moment value: all values of the period add up
            ["Bonus"] = new(new Invert(), Moment: true)
        });

        Submit(output, log, "hr.anna", "Hire", Date(2026, 1, 10),
            new("Salary", 5000m, Date(2026, 1, 1)), new("WorkingTime", 1.0m, Date(2026, 1, 1)));
        var review = Submit(output, log, "hr.anna", "Annual review", Date(2026, 4, 3),
            new("Salary", 5500m, Date(2026, 4, 1)), new("Bonus", 800m, Date(2026, 4, 1)))!;
        // values entered together are validated together: none of them is stored
        Submit(output, log, "hr.anna", "Contract extension", Date(2026, 4, 5),
            new("Salary", 6000m, Date(2026, 5, 1)), new("WorkingTime", 1.2m, Date(2026, 5, 1)));
        var cancellation = Cancel(output, log, review, "hr.ben", "Review not approved", Date(2026, 4, 8))!;
        Cancel(output, log, cancellation, "hr.ben", "Undo cancellation", Date(2026, 4, 9));

        foreach (var change in log.Changes)
        {
            output.WriteLine(change);
        }
        foreach (var evaluationDate in new[] { Date(2026, 4, 5), Date(2026, 4, 30) })
        {
            var salary = log.Resolve("Salary", Date(2026, 4, 1), Date(2026, 4, 30), evaluationDate);
            var bonus = log.Resolve("Bonus", Date(2026, 4, 1), Date(2026, 4, 30), evaluationDate);
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"April as known on {evaluationDate:yyyy-MM-dd}: salary {salary:N2}, bonus {bonus:N2}"));
        }
        output.WriteLine($"Stored values: {log.Changes.Sum(x => x.Values.Count)}");
    }

    private static CaseChange? Submit(TextWriter output, CaseChangeLog log, string userId, string reason,
        DateTime created, params CaseValue[] values)
    {
        var change = log.Submit(userId, reason, created, values, out var error);
        if (change == null)
        {
            output.WriteLine($"Rejected change '{reason}': {error}; no value stored");
        }
        return change;
    }

    private static CaseChange? Cancel(TextWriter output, CaseChangeLog log, CaseChange change, string userId,
        string reason, DateTime created)
    {
        var cancellation = log.Cancel(change, userId, reason, created, out var error);
        if (cancellation == null)
        {
            output.WriteLine($"Rejected cancellation of #{change.Id}: {error}");
        }
        return cancellation;
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Value': a case value with its start date; never modified
    /// </summary>
    internal sealed record CaseValue(string Field, decimal Value, DateTime Start);

    /// <summary>
    /// The case field definition: cancellation strategy, time behavior and validation
    /// </summary>
    internal sealed record CaseField(ICancellationStrategy Cancellation, bool Moment = false, decimal? Maximum = null);

    /// <summary>
    /// The 'ChangeSet': case values entered together, with user, reason and creation date
    /// </summary>
    internal sealed class CaseChange(int id, string userId, string reason, DateTime created,
        IReadOnlyList<CaseValue> values, CaseChange? cancellationOf = null)
    {
        public int Id { get; } = id;
        public DateTime Created { get; } = created;
        public IReadOnlyList<CaseValue> Values { get; } = values;
        public CaseChange? CancellationOf { get; } = cancellationOf;
        public CaseChange? CancelledBy { get; private set; }

        // compensating values take the position of the cancelled values, so later changes keep their effect
        public DateTime Position => CancellationOf?.Created ?? Created;

        // the only update in the log: it marks the case change, never its values
        public void MarkCancelled(CaseChange cancellation) => CancelledBy = cancellation;

        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture, $"#{Id} {Created:yyyy-MM-dd} by {userId} ({reason})") +
            (CancellationOf == null ? string.Empty : $", cancels #{CancellationOf.Id}") + ": " +
            string.Join(", ", Values.Select(x =>
                string.Create(CultureInfo.InvariantCulture, $"{x.Field} {x.Value:N2} from {x.Start:yyyy-MM-dd}"))) +
            (CancelledBy == null ? string.Empty
                : string.Create(CultureInfo.InvariantCulture, $" [cancelled by #{CancelledBy.Id} on {CancelledBy.Created:yyyy-MM-dd}]"));
    }

    /// <summary>
    /// The 'CancellationStrategy': the compensating case value for a cancelled case value
    /// </summary>
    internal interface ICancellationStrategy
    {
        CaseValue Compensate(CaseValue cancelled, CaseValue? previous);
    }

    /// <summary>
    /// A 'ConcreteStrategy': restore the value valid before the cancelled change
    /// </summary>
    internal sealed class RestorePrevious : ICancellationStrategy
    {
        public CaseValue Compensate(CaseValue cancelled, CaseValue? previous) =>
            cancelled with { Value = previous?.Value ?? 0m };
    }

    /// <summary>
    /// A 'ConcreteStrategy': offset the cancelled value
    /// </summary>
    internal sealed class Invert : ICancellationStrategy
    {
        public CaseValue Compensate(CaseValue cancelled, CaseValue? previous) =>
            cancelled with { Value = -cancelled.Value };
    }

    /// <summary>
    /// The 'ChangeLog': the only entry point for case values; the history is the sequence of case changes
    /// </summary>
    internal sealed class CaseChangeLog(IReadOnlyDictionary<string, CaseField> fields)
    {
        private readonly List<CaseChange> changes = [];

        public IEnumerable<CaseChange> Changes => changes;

        public CaseChange? Submit(string userId, string reason, DateTime created,
            IReadOnlyList<CaseValue> values, out string? error)
        {
            var invalid = values.FirstOrDefault(x => x.Value > fields[x.Field].Maximum);
            error = invalid == null ? null
                : string.Create(CultureInfo.InvariantCulture, $"{invalid.Field} {invalid.Value:N2} exceeds {fields[invalid.Field].Maximum:N2}");
            return error == null ? Add(new(changes.Count + 1, userId, reason, created, values)) : null;
        }

        public CaseChange? Cancel(CaseChange change, string userId, string reason, DateTime created, out string? error)
        {
            error = change.CancellationOf != null ? "a cancellation cannot be cancelled"
                : change.CancelledBy != null ? "already cancelled"
                : null;
            if (error != null)
            {
                return null;
            }
            var compensating = change.Values
                .Select(x => fields[x.Field].Cancellation.Compensate(x, Previous(x, change)))
                .ToList();
            var cancellation = Add(new(changes.Count + 1, userId, reason, created, compensating, change));
            change.MarkCancelled(cancellation);
            return cancellation;
        }

        public decimal Resolve(string field, DateTime periodStart, DateTime periodEnd, DateTime evaluationDate)
        {
            var known = Entries(field).Where(x => x.Change.Created <= evaluationDate).ToList();
            if (fields[field].Moment)
            {
                return known
                    .Where(x => x.Value.Start >= periodStart && x.Value.Start <= periodEnd)
                    .Sum(x => x.Value.Value);
            }
            return known
                .Where(x => x.Value.Start <= periodStart)
                .OrderBy(x => x.Change.Position)
                .ThenBy(x => x.Change.Id)
                .Select(x => x.Value.Value)
                .LastOrDefault();
        }

        private CaseValue? Previous(CaseValue value, CaseChange change) =>
            Entries(value.Field)
                .Where(x => x.Change.Position < change.Created && x.Value.Start <= value.Start)
                .OrderBy(x => x.Change.Position)
                .ThenBy(x => x.Change.Id)
                .Select(x => x.Value)
                .LastOrDefault();

        private IEnumerable<(CaseChange Change, CaseValue Value)> Entries(string field) =>
            changes.SelectMany(change => change.Values
                .Where(value => value.Field == field)
                .Select(value => (change, value)));

        private CaseChange Add(CaseChange change)
        {
            changes.Add(change);
            return change;
        }
    }
}
