using System.Globalization;

namespace PayrollEngine.Patterns.SupplementNeverEdit;

/// <summary>
/// Supplement, Never Edit — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var editing = new EditingStore();
        editing.Write("A", new Entry(100m, ValidFrom: Day(1), Recorded: Day(1)));
        editing.Write("A", new Entry(120m, ValidFrom: Day(10), Recorded: Day(12)));

        var supplementing = new SupplementingStore();
        supplementing.Append("A", new Entry(100m, ValidFrom: Day(1), Recorded: Day(1)));
        supplementing.Append("A", new Entry(120m, ValidFrom: Day(10), Recorded: Day(12)));

        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Editing store: day 5 = {editing.Value("A", Day(5))}, day 15 = {editing.Value("A", Day(15))}, " +
            $"entries {editing.Count}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Supplementing store: day 5 = {supplementing.Value("A", Day(5), Day(31))}, " +
            $"day 15 = {supplementing.Value("A", Day(15), Day(31))}, " +
            $"day 15 as known on day 11 = {supplementing.Value("A", Day(15), Day(11))}, entries {supplementing.Count}"));
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The 'Entry': a value from its valid-from date, with its recording time
    /// </summary>
    internal sealed record Entry(decimal Value, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The counterpart: one entry per key, overwritten by every change
    /// </summary>
    internal sealed class EditingStore
    {
        private readonly Dictionary<string, Entry> entries = [];

        public int Count => entries.Count;

        public void Write(string key, Entry entry) => entries[key] = entry;

        public decimal Value(string key, DateTime date) =>
            entries.TryGetValue(key, out var entry) && entry.ValidFrom <= date ? entry.Value : 0m;
    }

    /// <summary>
    /// The 'SupplementingStore': every change is a new entry; no entry is modified or removed
    /// </summary>
    internal sealed class SupplementingStore
    {
        private readonly List<(string Key, Entry Entry)> entries = [];

        public int Count => entries.Count;

        public void Append(string key, Entry entry) => entries.Add((key, entry));

        public decimal Value(string key, DateTime date, DateTime evaluationTime) =>
            entries.Where(x => x.Key == key && x.Entry.Recorded <= evaluationTime && x.Entry.ValidFrom <= date)
                .OrderBy(x => x.Entry.ValidFrom)
                .ThenBy(x => x.Entry.Recorded)
                .Select(x => x.Entry.Value)
                .LastOrDefault();
    }
}
