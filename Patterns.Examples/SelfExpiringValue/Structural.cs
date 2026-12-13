using System.Globalization;

namespace PayrollEngine.Patterns.SelfExpiringValue;

/// <summary>
/// Self-Expiring Value — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var forgotten = new ValueStore();
        forgotten.Add(new TimeValue(200m, Start: Month(2)));

        var stopped = new ValueStore();
        stopped.Add(new TimeValue(200m, Start: Month(2)));
        stopped.Add(new TimeValue(0m, Start: Month(5)));

        var expiring = new ValueStore();
        expiring.Add(new TimeValue(200m, Start: Month(2), End: new DateTime(2026, 4, 30)));

        Print(output, "Open-ended, stop forgotten", forgotten);
        Print(output, "Open-ended, stop recorded", stopped);
        Print(output, "Self-expiring", expiring);
    }

    private static void Print(TextWriter output, string name, ValueStore store) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{name}: {string.Join(", ", Enumerable.Range(1, 6).Select(x => store.Value(Month(x))))} (values {store.Count})"));

    private static DateTime Month(int month) => new(2026, month, 1);

    /// <summary>
    /// The 'TimeValue': a value from its start, optionally until its end
    /// </summary>
    internal sealed record TimeValue(decimal Value, DateTime Start, DateTime? End = null)
    {
        public bool Covers(DateTime date) => Start <= date && (End == null || date <= End);
    }

    /// <summary>
    /// The 'ValueStore': resolves the latest value that covers the date; a value past its end resolves to nothing
    /// </summary>
    internal sealed class ValueStore
    {
        private readonly List<TimeValue> values = [];

        public int Count => values.Count;

        public void Add(TimeValue value) => values.Add(value);

        public decimal Value(DateTime date) =>
            values.Where(x => x.Covers(date)).OrderBy(x => x.Start).Select(x => x.Value).LastOrDefault();
    }
}
