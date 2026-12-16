using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace PayrollEngine.Patterns.SourceDriftDetection;

/// <summary>
/// Source Drift Detection — structural code
/// </summary>
public static partial class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var sources = new Sources();
        sources.Publish("source-a", "Rate R: 10%\nUpdated 2026-01-05");
        sources.Publish("source-b", "Limit S: 400\nUpdated 2026-01-05");
        sources.Publish("source-c", text: null);
        Entry[] entries =
        [
            new("R", 0.1m, "source-a"),
            new("S", 400m, "source-b"),
            new("T", 7m, "source-c")
        ];
        var rawSnapshot = Snapshot.Freeze(sources, new RawFingerprint(), entries);
        var snapshot = Snapshot.Freeze(sources, new NumberFingerprint(), entries);

        // source A changes its layout only, source B changes its number
        sources.Publish("source-a", "Updated 2026-03-02\n  Rate R:   10%");
        sources.Publish("source-b", "Limit S: 450\nUpdated 2026-03-02");

        output.WriteLine($"Raw text hash: {string.Join("; ", new DriftCheck(rawSnapshot, sources, new RawFingerprint()).Check())}");
        output.WriteLine($"Number fingerprint: {string.Join("; ", new DriftCheck(snapshot, sources, new NumberFingerprint()).Check())}");
        output.WriteLine($"Values after the check: {string.Join(", ", snapshot.Entries.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Key} {x.Value}")))}");
    }

    private static string Sha256(string text) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    /// <summary>
    /// The 'Source': the published texts, which keep changing after a value was verified; an unreadable source has no text
    /// </summary>
    internal sealed class Sources
    {
        private readonly Dictionary<string, string?> texts = [];

        public void Publish(string source, string? text) => texts[source] = text;

        public string? Read(string source) => texts.GetValueOrDefault(source);
    }

    /// <summary>
    /// The 'Entry': a verified value and the source that states it
    /// </summary>
    internal sealed record Entry(string Key, decimal Value, string Source);

    /// <summary>
    /// The 'Fingerprint': reduces a source text to a hash
    /// </summary>
    internal interface IFingerprint
    {
        string Hash(string text);
    }

    /// <summary>
    /// A hash of the raw text: every change of layout or date is a change
    /// </summary>
    internal sealed class RawFingerprint : IFingerprint
    {
        public string Hash(string text) => Sha256(text);
    }

    /// <summary>
    /// The 'Fingerprint': a hash of the lines that carry numbers, without dates, whitespace and line order
    /// </summary>
    internal sealed partial class NumberFingerprint : IFingerprint
    {
        public string Hash(string text) =>
            Sha256(string.Join("\n", text.Split('\n')
                .Select(x => Whitespace().Replace(IsoDate().Replace(x, string.Empty), string.Empty))
                .Where(x => x.Any(char.IsDigit))
                .Order(StringComparer.Ordinal)));

        [GeneratedRegex(@"\d{4}-\d{2}-\d{2}")]
        private static partial Regex IsoDate();

        [GeneratedRegex(@"\s+")]
        private static partial Regex Whitespace();
    }

    /// <summary>
    /// The 'Snapshot': the verified entries with the fingerprint of each source as it was read
    /// </summary>
    internal sealed class Snapshot(IReadOnlyList<Entry> entries, IReadOnlyDictionary<string, string?> sourceHashes)
    {
        public IReadOnlyList<Entry> Entries => entries;

        public string? SourceHash(string source) => sourceHashes[source];

        public static Snapshot Freeze(Sources sources, IFingerprint fingerprint, IEnumerable<Entry> entries)
        {
            var list = entries.ToList();
            var hashes = list.Select(x => x.Source).Distinct()
                .ToDictionary(x => x, x => sources.Read(x) is { } text ? fingerprint.Hash(text) : null);
            return new(list, hashes);
        }
    }

    /// <summary>
    /// The 'DriftCheck': reads every source again and flags the values of a changed source; it never changes a value
    /// </summary>
    internal sealed class DriftCheck(Snapshot snapshot, Sources sources, IFingerprint fingerprint)
    {
        public IEnumerable<string> Check() =>
            snapshot.Entries
                .Select(x => (x.Key, Status: Status(x.Source)))
                .Where(x => x.Status != null)
                .Select(x => $"{x.Key} {x.Status}");

        private string? Status(string source)
        {
            if (snapshot.SourceHash(source) is not { } frozen)
            {
                return $"not comparable ({source} unreadable), verify manually";
            }
            if (sources.Read(source) is not { } text)
            {
                return $"{source} unreachable, verify manually";
            }
            return fingerprint.Hash(text) == frozen ? null : $"{source} changed, verify again";
        }
    }
}
