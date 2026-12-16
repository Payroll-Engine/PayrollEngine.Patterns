using System.Globalization;
using System.Text.RegularExpressions;

namespace PayrollEngine.Patterns.CoincidentalMatch;

/// <summary>
/// Coincidental Match — real-world code: proposed contribution parameters are verified against a gazette page
/// </summary>
public static partial class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the act, the page and the values are fictional
        var page = new GazettePage(
        [
            "Art. 12 The employee contribution rate is 8% of the insured wage.",
            "Art. 13 The employer contribution rate is 9% of the insured wage.",
            "Art. 14 The monthly contribution ceiling is 5,700 from 1 January 2026.",
            "Annex: previous ceilings 5,500 (2025) and 5,300 (2024).",
            "Example: a wage of 1,000 gives an employee contribution of 80."
        ]);
        // the employer rate was copied from the employee rate, the ceiling is the value of the previous year
        LexEntry[] proposed =
        [
            new("EmployeeRate.2026", 0.08m, Year: 2026, SourceQuote: "The employee contribution rate is 8%"),
            new("EmployerRate.2026", 0.08m, Year: 2026),
            new("ContributionCeiling.2026", 5500m, Year: 2026)
        ];

        var anywhere = new AnywhereLookup(page);
        output.WriteLine($"Number anywhere on the page: {string.Join("; ", proposed.Select(x => Result(x, anywhere.Verify(x))))}");
        var verify = new LexVerifySource(page);
        output.WriteLine($"Anchored match: {string.Join("; ", proposed.Select(x => Result(x, verify.Verify(x))))}");

        const string quote = "The employer contribution rate is 9%";
        output.WriteLine($"EmployerRate.2026 0.08 with the quote \"{quote}\": {verify.Verify(proposed[1] with { SourceQuote = quote })}");
        output.WriteLine($"ContributionCeiling.2026 corrected to 5700: {verify.Verify(proposed[2] with { Value = 5700m })}");
    }

    private static string Result(LexEntry entry, string result) =>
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
    /// A number written on the page
    /// </summary>
    internal sealed record Number(decimal Value, int Digits, bool IsYear);

    /// <summary>
    /// The source: the text lines of an official page
    /// </summary>
    internal sealed class GazettePage(IReadOnlyList<string> lines)
    {
        public IReadOnlyList<string> Lines => lines;
    }

    /// <summary>
    /// A statutory value to verify, with the year of its cycle and an optional quote of its passage
    /// </summary>
    internal sealed record LexEntry(string Key, decimal Value, int Year, string? SourceQuote = null);

    /// <summary>
    /// The 'AntiPattern': confirms a value when its number occurs anywhere on the page
    /// </summary>
    internal sealed class AnywhereLookup(GazettePage page)
    {
        public string Verify(LexEntry entry) =>
            page.Lines.Any(x => Numbers(x).Any(n => !n.IsYear && n.Value == entry.Value)) ? "found" : "not found";
    }

    /// <summary>
    /// The 'RefactoredSolution': confirms a value only in its quoted passage, rates a short number without quote and a number next to another year as weak
    /// </summary>
    internal sealed class LexVerifySource(GazettePage page)
    {
        public string Verify(LexEntry entry)
        {
            var lines = entry.SourceQuote == null
                ? page.Lines.ToList()
                : page.Lines.Where(x => x.Contains(entry.SourceQuote, StringComparison.Ordinal)).ToList();
            if (entry.SourceQuote != null && lines.Count == 0)
            {
                return "quote not found";
            }

            var hits = lines.Select(Numbers)
                .Where(x => x.Any(n => !n.IsYear && n.Value == entry.Value))
                .ToList();
            if (hits.Count == 0)
            {
                return entry.SourceQuote == null ? "not found" : "not found in the quoted passage";
            }
            if (entry.SourceQuote == null && hits.All(x => x.Where(n => !n.IsYear && n.Value == entry.Value).All(n => n.Digits <= 2)))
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
