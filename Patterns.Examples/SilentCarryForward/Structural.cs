using System.Globalization;

namespace PayrollEngine.Patterns.SilentCarryForward;

/// <summary>
/// Silent Carry-Forward — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var c1 = new ParameterSet([new("A", 0.1m, Verified: true), new("B", 200m, Verified: true)]);

        // the sources of C2 state A = 0.11 and B = 220; the change list names A only
        var sources = new Dictionary<string, decimal> { ["A"] = 0.11m, ["B"] = 220m };
        var changes = new Dictionary<string, decimal> { ["A"] = 0.11m };

        var carried = ChangeListCopy.Next(c1, changes);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Carry-forward with the change list (A): release check {carried.Release().Count()} findings; result {Calculation.Result(carried, 300m):0.##}"));

        var c2 = Rollover.Next(c1);
        output.WriteLine($"Rollover with open entries: release check {string.Join("; ", c2.Release())}");

        var keys = c2.Entries.Select(x => x.Key).ToList();
        var verified = keys.Select(x => c2.Verify(x, sources[x])).ToList();
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Every entry verified against the C2 sources: {string.Join(", ", verified)}; release check {c2.Release().Count()} findings; result {Calculation.Result(c2, 300m):0.##}"));
    }

    /// <summary>
    /// A parameter value and whether it has been verified for its cycle
    /// </summary>
    internal sealed record Entry(string Key, decimal Value, bool Verified);

    /// <summary>
    /// The parameters of one cycle; an unverified entry is a finding of the release check
    /// </summary>
    internal sealed class ParameterSet(IEnumerable<Entry> entries)
    {
        private readonly Dictionary<string, Entry> entries = entries.ToDictionary(x => x.Key);

        public IEnumerable<Entry> Entries => entries.Values;

        public decimal Value(string key) => entries[key].Value;

        public string Verify(string key, decimal value)
        {
            var previous = entries[key].Value;
            entries[key] = entries[key] with { Value = value, Verified = true };
            return previous == value
                ? string.Create(CultureInfo.InvariantCulture, $"{key} {value} unchanged")
                : string.Create(CultureInfo.InvariantCulture, $"{key} {previous} -> {value}");
        }

        public IEnumerable<string> Release() => entries.Values.Where(x => !x.Verified).Select(x => $"{x.Key} open");
    }

    /// <summary>
    /// The 'AntiPattern': copies the previous cycle and updates the values of the change list; every copied value still looks verified
    /// </summary>
    internal static class ChangeListCopy
    {
        public static ParameterSet Next(ParameterSet previous, IReadOnlyDictionary<string, decimal> changes) =>
            new(previous.Entries.Select(x => changes.TryGetValue(x.Key, out var value) ? x with { Value = value } : x));
    }

    /// <summary>
    /// The 'RefactoredSolution': copies the previous cycle with every entry open, to be verified against the new sources
    /// </summary>
    internal static class Rollover
    {
        public static ParameterSet Next(ParameterSet previous) =>
            new(previous.Entries.Select(x => x with { Verified = false }));
    }

    /// <summary>
    /// A rule that reads both parameters: the input up to the limit B, multiplied by the rate A
    /// </summary>
    internal static class Calculation
    {
        public static decimal Result(ParameterSet parameters, decimal input) =>
            Math.Min(input, parameters.Value("B")) * parameters.Value("A");
    }
}
