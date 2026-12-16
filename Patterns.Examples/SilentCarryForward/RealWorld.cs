using System.Globalization;

namespace PayrollEngine.Patterns.SilentCarryForward;

/// <summary>
/// Silent Carry-Forward — real-world code: the parameters of the new year are copied with a newsletter's change list, and a raised ceiling is missed
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        const decimal salary = 6000m;

        // the values, the act and the newsletter are fictional
        var verification = new Verification(new DateTime(2025, 11, 20));
        var year2026 = new ParameterSet(
        [
            new("ContributionRate", 0.08m, verification),
            new("ContributionCeiling", 5500m, verification)
        ]);
        // the 2027 gazette raises the rate to 8.2% and the ceiling to 5,700; the newsletter reports the rate only
        var gazette2027 = new Dictionary<string, decimal> { ["ContributionRate"] = 0.082m, ["ContributionCeiling"] = 5700m };
        var newsletter = new Dictionary<string, decimal> { ["ContributionRate"] = 0.082m };

        var copied = NewsletterCopy.Next(year2026, newsletter, changedOn: new DateTime(2026, 12, 10));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"2027 copied with the newsletter changes (ContributionRate): release check {copied.Release().Count()} findings; ContributionCeiling {copied.Find("ContributionCeiling").Value} verified on {copied.Find("ContributionCeiling").Verification?.VerifiedOn:yyyy-MM-dd}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"January 2027, salary {salary:N2}: contribution {Contribution.Of(copied, salary):N2}"));

        var year2027 = LexRollover.Next(year2026);
        output.WriteLine($"LexRollover with open entries: release check {string.Join("; ", year2027.Release())}");

        var verifiedOn = new DateTime(2026, 12, 15);
        var keys = year2027.Entries.Select(x => x.Key).ToList();
        var verified = keys.Select(x => year2027.Verify(x, gazette2027[x], verifiedOn)).ToList();
        output.WriteLine($"Verified against the 2027 gazette: {string.Join(", ", verified)}; release check {year2027.Release().Count()} findings");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"January 2027, salary {salary:N2}: contribution {Contribution.Of(year2027, salary):N2}"));
    }

    /// <summary>
    /// When a value was confirmed against its source
    /// </summary>
    internal sealed record Verification(DateTime VerifiedOn);

    /// <summary>
    /// A statutory value; without verification record it is open
    /// </summary>
    internal sealed record LexEntry(string Key, decimal Value, Verification? Verification);

    /// <summary>
    /// The statutory values of one year
    /// </summary>
    internal sealed class ParameterSet(IEnumerable<LexEntry> entries)
    {
        private readonly Dictionary<string, LexEntry> entries = entries.ToDictionary(x => x.Key);

        public IEnumerable<LexEntry> Entries => entries.Values;

        public LexEntry Find(string key) => entries[key];

        public string Verify(string key, decimal value, DateTime verifiedOn)
        {
            var previous = entries[key].Value;
            entries[key] = entries[key] with { Value = value, Verification = new(verifiedOn) };
            return previous == value
                ? string.Create(CultureInfo.InvariantCulture, $"{key} {value} unchanged")
                : string.Create(CultureInfo.InvariantCulture, $"{key} {previous} -> {value}");
        }

        public IEnumerable<string> Release() =>
            entries.Values.Where(x => x.Verification == null).Select(x => $"{x.Key} is open");
    }

    /// <summary>
    /// The 'AntiPattern': copies the previous year and updates the values the newsletter reports; the other values keep the verification of the previous year
    /// </summary>
    internal static class NewsletterCopy
    {
        public static ParameterSet Next(ParameterSet previous, IReadOnlyDictionary<string, decimal> changes, DateTime changedOn) =>
            new(previous.Entries.Select(x => changes.TryGetValue(x.Key, out var value)
                ? x with { Value = value, Verification = new(changedOn) }
                : x));
    }

    /// <summary>
    /// The 'RefactoredSolution': carries every value into the new year as an open entry
    /// </summary>
    internal static class LexRollover
    {
        public static ParameterSet Next(ParameterSet previous) =>
            new(previous.Entries.Select(x => x with { Verification = null }));
    }

    /// <summary>
    /// The contribution: the rate applied to the salary up to the ceiling
    /// </summary>
    internal static class Contribution
    {
        public static decimal Of(ParameterSet parameters, decimal salary) =>
            Math.Round(parameters.Find("ContributionRate").Value * Math.Min(salary, parameters.Find("ContributionCeiling").Value), 2);
    }
}
