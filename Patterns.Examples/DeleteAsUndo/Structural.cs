using System.Globalization;

namespace PayrollEngine.Patterns.DeleteAsUndo;

/// <summary>
/// Delete as Undo — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var paidOn = new DateTime(2026, 1, 31);
        var deleting = History();
        var paid = deleting.ValueAsOf(paidOn);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Paid on {paidOn:yyyy-MM-dd}: X {paid}"));

        deleting.Delete(new DateTime(2026, 1, 20));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Delete as undo: X as of {paidOn:yyyy-MM-dd} replayed {deleting.ValueAsOf(paidOn)} instead of {paid} paid; history entries {deleting.Count}"));

        var cancelling = History();
        cancelling.Cancel(new DateTime(2026, 1, 20), cancelled: new DateTime(2026, 2, 10));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Cancellation: X as of {paidOn:yyyy-MM-dd} replayed {cancelling.ValueAsOf(paidOn)}, current {cancelling.ValueAsOf(DateTime.MaxValue)}; history entries {cancelling.Count}"));
    }

    private static ChangeHistory History()
    {
        var history = new ChangeHistory();
        history.Add(100m, new DateTime(2026, 1, 5));
        // the mistake
        history.Add(110m, new DateTime(2026, 1, 20));
        return history;
    }

    /// <summary>
    /// The change history of X; the value as of a date is the latest change created until then
    /// </summary>
    internal sealed class ChangeHistory
    {
        private readonly List<(decimal Value, DateTime Created)> changes = [];

        public int Count => changes.Count;

        public void Add(decimal value, DateTime created) => changes.Add((value, created));

        public decimal ValueAsOf(DateTime date) =>
            changes.Where(x => x.Created <= date).OrderBy(x => x.Created).Select(x => x.Value).LastOrDefault();

        /// <summary>
        /// The 'AntiPattern': the mistake is removed from the history
        /// </summary>
        public void Delete(DateTime created) => changes.RemoveAll(x => x.Created == created);

        /// <summary>
        /// The 'RefactoredSolution': a compensating change restores the value before the mistake
        /// </summary>
        public void Cancel(DateTime created, DateTime cancelled) =>
            Add(ValueAsOf(created.AddTicks(-1)), cancelled);
    }
}
