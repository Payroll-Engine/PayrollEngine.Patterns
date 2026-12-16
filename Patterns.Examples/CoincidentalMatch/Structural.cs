using System.Globalization;
using System.Text.RegularExpressions;

namespace PayrollEngine.Patterns.CoincidentalMatch;

/// <summary>
/// Coincidental Match — structural code
/// </summary>
public static partial class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var source = new Source(
        [
            "Rule 1: the rate R is 12%.",
            "Example: 15% of 200 is 30.",
            "Limit L 2025: 4,350",
            "Limit L 2026: 4,480",
            "Amount M: 3,400 from 2026."
        ]);
        // R is a typo for 0.12, L is the value of the previous year, M is correct
        Entry[] entries = [new("R", 0.15m, Year: 2026), new("L", 4350m, Year: 2026), new("M", 3400m, Year: 2026)];

        var anywhere = new AnywhereMatch(source);
        output.WriteLine($"Number anywhere in the source: {string.Join("; ", entries.Select(x => Result(x, anywhere.Verify(x))))}");
        var anchored = new AnchoredMatch(source);
        output.WriteLine($"Anchored match: {string.Join("; ", entries.Select(x => Result(x, anchored.Verify(x))))}");

        const string quote = "the rate R is 12%";
        output.WriteLine($"R 0.15 with the quote \"{quote}\": {anchored.Verify(new("R", 0.15m, Year: 2026, quote))}");
        output.WriteLine($"R 0.12 with the quote \"{quote}\": {anchored.Verify(new("R", 0.12m, Year: 2026, quote))}");
    }

    private static string Result(Entry entry, string result) =>
        string.Create(CultureInfo.InvariantCulture, $"{entry.Key} {entry.Value} {result}");

    /// <summary>
    /// The numbers of a line: percentages as rates, thousands separators removed, four-digit numbers from 1900 to 2100 as years
    /// </summary>
    private static List<Number> Numbers(string line) =>
        NumberToken().Matches(line).Select(x =>
        {
            var percent = x.Value.EndsWith('%');
            var text = x.Value.TrimEnd('%').Replace(",", string.Empty);
            var value = decimal.Parse(text, CultureInfo.InvariantCulture);
            var digits = text.Count(char.IsDigit);
            var year = !percent && !x.Value.Contains(',') && !text.Contains('.') && digits == 4 && value is >= 1900m and <= 2100m;
            return new Number(percent ? value / 100m : value, digits, year);
        }).ToList();

    [GeneratedRegex(@"\d[\d,]*(?:\.\d+)?%?")]
    private static partial Regex NumberToken();

    /// <summary>
    /// A number written in the source
    /// </summary>
    internal sealed record Number(decimal Value, int Digits, bool IsYear);

    /// <summary>
    /// The source: its text lines
    /// </summary>
    internal sealed class Source(IReadOnlyList<string> lines)
    {
        public IReadOnlyList<string> Lines => lines;
    }

    /// <summary>
    /// A value to verify: its year and, optionally, a quote of the passage that states it
    /// </summary>
    internal sealed record Entry(string Key, decimal Value, int Year, string? Quote = null);

    /// <summary>
    /// The 'AntiPattern': confirms a value when its number occurs anywhere in the source
    /// </summary>
    internal sealed class AnywhereMatch(Source source)
    {
        public string Verify(Entry entry) =>
            source.Lines.Any(x => Numbers(x).Any(n => !n.IsYear && n.Value == entry.Value)) ? "found" : "not found";
    }

    /// <summary>
    /// The 'RefactoredSolution': confirms a value only in the quoted passage, never on a short number without quote, and never next to another year only
    /// </summary>
    internal sealed class AnchoredMatch(Source source)
    {
        public string Verify(Entry entry)
        {
            var lines = entry.Quote == null
                ? source.Lines.ToList()
                : source.Lines.Where(x => x.Contains(entry.Quote, StringComparison.Ordinal)).ToList();
            if (entry.Quote != null && lines.Count == 0)
            {
                return "quote not found";
            }

            var hits = lines.Select(Numbers)
                .Where(x => x.Any(n => !n.IsYear && n.Value == entry.Value))
                .ToList();
            if (hits.Count == 0)
            {
                return entry.Quote == null ? "not found" : "not found in the quoted passage";
            }
            if (entry.Quote == null && hits.All(x => x.Where(n => !n.IsYear && n.Value == entry.Value).All(n => n.Digits <= 2)))
            {
                return "weak (short number, quote the passage or attest)";
            }
            if (hits.All(x => x.Any(n => n.IsYear) && x.Where(n => n.IsYear).All(n => n.Value != entry.Year)))
            {
                var years = hits.SelectMany(x => x.Where(n => n.IsYear)).Select(n => n.Value.ToString(CultureInfo.InvariantCulture)).Distinct();
                return $"weak (only next to {string.Join(", ", years)})";
            }
            return "found";
        }
    }
}
