using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace PayrollEngine.Patterns.SourceDriftDetection;

/// <summary>
/// Source Drift Detection — real-world code: an authority corrects a contribution ceiling after the values were verified
/// </summary>
public static partial class RealWorld
{
    private const string Gazette = "https://gazette.example.org/2025/412";
    private const string Ceilings = "https://authority.example.org/ceilings";
    private const string Decree = "https://authority.example.org/decree-77.pdf";

    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the values, the act and the pages are fictional; the decree is a scan without text layer
        var sources = new PublishedSources();
        sources.Publish(Gazette, "Art. 12 Social Insurance Act\nThe contribution rate is 8.0 percent.\nPublished 2025-11-03");
        sources.Publish(Ceilings, "Contribution ceilings\n2026: 5,500 per month\nLast updated 2025-11-18");
        sources.Publish(Decree, text: null);
        var snapshot = LexSnapshot.Freeze(sources,
        [
            new("ContributionRate.2026", 0.08m, Gazette),
            new("ContributionCeiling.2026", 5500m, Ceilings),
            new("AccidentRate.2026", 0.012m, Decree)
        ]);

        // March 2026: the gazette page is redesigned, the authority corrects the ceiling
        sources.Publish(Gazette, "Published 2025-11-03\nArt. 12  Social Insurance Act\nThe contribution rate is 8.0 percent.\nRelated: Pension reform consultation");
        sources.Publish(Ceilings, "Contribution ceilings\n2026: 5,600 per month (corrected)\nLast updated 2026-03-10");

        output.WriteLine($"Drift check, March 2026: {string.Join("; ", new LexUrlCheck(snapshot, sources).Check())}");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Snapshot value unchanged by the check: ContributionCeiling.2026 = {snapshot.Find("ContributionCeiling.2026").Value}"));

        // the value is verified against the corrected page, applied, and the evidence is frozen anew
        var renewed = LexSnapshot.Freeze(sources, snapshot.Entries.Select(x => x.Key == "ContributionCeiling.2026" ? x with { Value = 5600m } : x));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Verified again and frozen anew: ContributionCeiling.2026 = {renewed.Find("ContributionCeiling.2026").Value}; drift check: {string.Join("; ", new LexUrlCheck(renewed, sources).Check())}"));
    }

    /// <summary>
    /// The 'Source': the published pages and documents; a scan without text layer cannot be read
    /// </summary>
    internal sealed class PublishedSources
    {
        private readonly Dictionary<string, string?> texts = [];

        public void Publish(string url, string? text) => texts[url] = text;

        public string? Read(string url) => texts.GetValueOrDefault(url);
    }

    /// <summary>
    /// The 'Entry': a verified statutory value and the source URL that states it
    /// </summary>
    internal sealed record LexEntry(string Key, decimal Value, string SourceUrl);

    /// <summary>
    /// The 'Fingerprint': the hash of the source text lines that carry numbers, without dates, whitespace and line order
    /// </summary>
    internal static partial class SourceTextHash
    {
        public static string Of(string text) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", text.Split('\n')
                .Select(x => Whitespace().Replace(IsoDate().Replace(x, string.Empty), string.Empty))
                .Where(x => x.Any(char.IsDigit))
                .Order(StringComparer.Ordinal)))));

        [GeneratedRegex(@"\d{4}-\d{2}-\d{2}")]
        private static partial Regex IsoDate();

        [GeneratedRegex(@"\s+")]
        private static partial Regex Whitespace();
    }

    /// <summary>
    /// The 'Snapshot': the frozen lex entries with the text hash of every readable source
    /// </summary>
    internal sealed class LexSnapshot(IReadOnlyList<LexEntry> entries, IReadOnlyDictionary<string, string?> textHashes)
    {
        public IReadOnlyList<LexEntry> Entries => entries;

        public LexEntry Find(string key) => entries.Single(x => x.Key == key);

        public string? TextHash(string url) => textHashes[url];

        public static LexSnapshot Freeze(PublishedSources sources, IEnumerable<LexEntry> entries)
        {
            var list = entries.ToList();
            var hashes = list.Select(x => x.SourceUrl).Distinct()
                .ToDictionary(x => x, x => sources.Read(x) is { } text ? SourceTextHash.Of(text) : null);
            return new(list, hashes);
        }
    }

    /// <summary>
    /// The 'DriftCheck': loads every source URL, compares its text hash with the snapshot and reports the values to verify again
    /// </summary>
    internal sealed class LexUrlCheck(LexSnapshot snapshot, PublishedSources sources)
    {
        public IEnumerable<string> Check() =>
            snapshot.Entries
                .Select(x => (x.Key, Status: Status(x.SourceUrl)))
                .Where(x => x.Status != null)
                .Select(x => $"{x.Key} {x.Status}");

        private string? Status(string url)
        {
            var source = new Uri(url);
            var name = source.Host + source.AbsolutePath;
            if (snapshot.TextHash(url) is not { } frozen)
            {
                return $"not comparable ({name} unreadable), verify manually";
            }
            if (sources.Read(url) is not { } text)
            {
                return $"{name} unreachable, verify manually";
            }
            return SourceTextHash.Of(text) == frozen ? null : $"{name} changed, verify again";
        }
    }
}
