using System.Globalization;

namespace PayrollEngine.Patterns.CaseChange;

/// <summary>
/// Case Change — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var log = new ChangeLog(new Dictionary<string, ICancellationStrategy>
        {
            ["A"] = new RestorePrevious(),
            ["B"] = new Reset()
        });
        log.Submit("u1", "initial", Day(1), new("A", 10m, Day(1)), new("B", 2m, Day(1)));
        var update = log.Submit("u1", "update", Day(3), new("A", 12m, Day(3)), new("B", 5m, Day(3)));
        var cancellation = log.Cancel(update, "u2", "mistake", Day(4), out _)!;
        if (log.Cancel(cancellation, "u2", "undo", Day(5), out var error) == null)
        {
            output.WriteLine($"Rejected: {error}");
        }

        foreach (var change in log.Changes)
        {
            output.WriteLine(change);
        }
        foreach (var day in new[] { 3, 5 })
        {
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"State {Day(day):yyyy-MM-dd}: A={log.Resolve("A", Day(day))}, B={log.Resolve("B", Day(day))}"));
        }
        output.WriteLine($"Stored values: {log.Changes.Sum(x => x.Values.Count)}");
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The 'Value': a value with its valid-from date; never modified
    /// </summary>
    internal sealed record Value(string Key, decimal Amount, DateTime ValidFrom);

    /// <summary>
    /// The 'ChangeSet': values entered together, with author, reason and recording time
    /// </summary>
    internal sealed class ChangeSet(int id, string author, string reason, DateTime recorded,
        IReadOnlyList<Value> values, ChangeSet? cancels = null)
    {
        public int Id { get; } = id;
        public DateTime Recorded { get; } = recorded;
        public IReadOnlyList<Value> Values { get; } = values;
        public ChangeSet? Cancels { get; } = cancels;
        public ChangeSet? CancelledBy { get; private set; }

        // compensating values take the position of the cancelled values, so later changes keep their effect
        public DateTime Position => Cancels?.Recorded ?? Recorded;

        // the only update in the log: it marks the change set, never its values
        public void MarkCancelled(ChangeSet cancellation) => CancelledBy = cancellation;

        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture,
                $"#{Id} {Recorded:yyyy-MM-dd} {author} {reason}") +
            (Cancels == null ? string.Empty : $", cancels #{Cancels.Id}") + ": " +
            string.Join(", ", Values.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Key}={x.Amount}"))) +
            (CancelledBy == null ? string.Empty : $" [cancelled by #{CancelledBy.Id} on {CancelledBy.Recorded:yyyy-MM-dd}]");
    }

    /// <summary>
    /// The 'CancellationStrategy': the compensating value for a cancelled value
    /// </summary>
    internal interface ICancellationStrategy
    {
        Value Compensate(Value cancelled, Value? previous);
    }

    /// <summary>
    /// A 'ConcreteStrategy': restore the value valid before the cancelled change
    /// </summary>
    internal sealed class RestorePrevious : ICancellationStrategy
    {
        public Value Compensate(Value cancelled, Value? previous) =>
            cancelled with { Amount = previous?.Amount ?? 0m };
    }

    /// <summary>
    /// A 'ConcreteStrategy': reset to the default value
    /// </summary>
    internal sealed class Reset : ICancellationStrategy
    {
        public Value Compensate(Value cancelled, Value? previous) =>
            cancelled with { Amount = 0m };
    }

    /// <summary>
    /// The 'ChangeLog': the only entry point for values; the history is the sequence of change sets
    /// </summary>
    internal sealed class ChangeLog(IReadOnlyDictionary<string, ICancellationStrategy> strategies)
    {
        private readonly List<ChangeSet> changes = [];

        public IEnumerable<ChangeSet> Changes => changes;

        public ChangeSet Submit(string author, string reason, DateTime recorded, params Value[] values) =>
            Add(new ChangeSet(changes.Count + 1, author, reason, recorded, values));

        public ChangeSet? Cancel(ChangeSet change, string author, string reason, DateTime recorded, out string? error)
        {
            error = change.Cancels != null ? $"#{change.Id} is a cancellation and cannot be cancelled"
                : change.CancelledBy != null ? $"#{change.Id} is already cancelled"
                : null;
            if (error != null)
            {
                return null;
            }
            var compensating = change.Values
                .Select(x => strategies[x.Key].Compensate(x, Previous(x, change)))
                .ToList();
            var cancellation = Add(new ChangeSet(changes.Count + 1, author, reason, recorded, compensating, change));
            change.MarkCancelled(cancellation);
            return cancellation;
        }

        public decimal Resolve(string key, DateTime date) =>
            Latest(key, x => x.Change.Recorded <= date && x.Value.ValidFrom <= date)?.Amount ?? 0m;

        private Value? Previous(Value value, ChangeSet change) =>
            Latest(value.Key, x => x.Change.Position < change.Recorded && x.Value.ValidFrom <= value.ValidFrom);

        private Value? Latest(string key, Func<(ChangeSet Change, Value Value), bool> filter) =>
            changes.SelectMany(change => change.Values
                    .Where(value => value.Key == key)
                    .Select(value => (Change: change, Value: value)))
                .Where(filter)
                .OrderBy(x => x.Change.Position)
                .ThenBy(x => x.Change.Id)
                .Select(x => x.Value)
                .LastOrDefault();

        private ChangeSet Add(ChangeSet change)
        {
            changes.Add(change);
            return change;
        }
    }
}
