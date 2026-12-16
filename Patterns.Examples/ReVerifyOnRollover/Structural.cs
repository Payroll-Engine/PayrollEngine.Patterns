using System.Globalization;

namespace PayrollEngine.Patterns.ReVerifyOnRollover;

/// <summary>
/// Re-Verify on Rollover — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var c1 = new Cycle("C1", [new("A", 0.1m, Verified: true), new("B", 200m, Verified: true), new("C", 5m, Verified: true)]);

        // the sources of C2 state A = 0.11 and B unchanged; C is not published yet
        var copy = Rollover.Copy(c1, "C2");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Plain copy to {copy.Name}: release check {copy.Release().Count()} findings; A {copy.Value("A")}"));

        var c2 = Rollover.Next(c1, "C2");
        output.WriteLine($"Rollover to {c2.Name}: release check {string.Join("; ", c2.Release())}");

        c2.Verify("A", 0.11m);
        c2.Verify("B", 200m);
        output.WriteLine($"A verified as 0.11, B as unchanged: release check {string.Join("; ", c2.Release())}");

        var gate = new Gate(c2);
        output.WriteLine($"Rules of C2: {string.Join(", ", gate.Applied())}; {string.Join(", ", gate.Skipped())} skipped, open");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"C1 unchanged: A {c1.Value("A")}, B {c1.Value("B")}, C {c1.Value("C")}; release check {c1.Release().Count()} findings"));
    }

    /// <summary>
    /// The 'Entry': a value and whether it has been verified for its cycle
    /// </summary>
    internal sealed record Entry(string Key, decimal Value, bool Verified);

    /// <summary>
    /// The 'Cycle': the entries of one cycle; an open entry is a finding of the release check
    /// </summary>
    internal sealed class Cycle(string name, IEnumerable<Entry> entries)
    {
        private readonly Dictionary<string, Entry> entries = entries.ToDictionary(x => x.Key);

        public string Name => name;

        public IEnumerable<Entry> Entries => entries.Values;

        public decimal Value(string key) => entries[key].Value;

        public void Verify(string key, decimal value) => entries[key] = entries[key] with { Value = value, Verified = true };

        public IEnumerable<string> Release() => entries.Values.Where(x => !x.Verified).Select(x => $"{x.Key} open");
    }

    /// <summary>
    /// The 'Rollover': creates the next cycle from the previous one
    /// </summary>
    internal static class Rollover
    {
        /// <summary>
        /// Keeps keys and values, opens every entry; the previous cycle stays as it is
        /// </summary>
        public static Cycle Next(Cycle previous, string name) =>
            new(name, previous.Entries.Select(x => x with { Verified = false }));

        /// <summary>
        /// The counterpart: a plain copy keeps the verification of the previous cycle
        /// </summary>
        public static Cycle Copy(Cycle previous, string name) =>
            new(name, previous.Entries);
    }

    /// <summary>
    /// The 'Gate': transfers only verified entries into the rules of the cycle
    /// </summary>
    internal sealed class Gate(Cycle cycle)
    {
        public IEnumerable<string> Applied() =>
            cycle.Entries.Where(x => x.Verified).Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Key} {x.Value}"));

        public IEnumerable<string> Skipped() =>
            cycle.Entries.Where(x => !x.Verified).Select(x => x.Key);
    }
}
