using System.Globalization;

namespace PayrollEngine.Patterns.EvidenceBackedParameter;

/// <summary>
/// Evidence-Backed Parameter — real-world code: statutory values applied to a data regulation from a source-traced snapshot
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the values, the act and the gazette are fictional
        var snapshot = new LexSnapshot(
        [
            new("ContributionRate.2026", 0.08m, ["https://gazette.example.org/2025/412"], "Art. 12 Social Insurance Act",
                new Verification("manual", new DateTime(2025, 11, 20))),
            new("ContributionCeiling.2026", 5500m, ["https://gazette.example.org/2025/413"], "Art. 14 Social Insurance Act",
                Verification: null)
        ]);
        var regulation = new DataRegulation("XX.Data.SocialInsurance");
        regulation.SetLookupValue("EmployerRate.2026", 0.09m);
        var apply = new LexApply(snapshot, regulation);

        output.WriteLine($"Apply ContributionRate.2026: {apply.Apply("ContributionRate.2026")}");
        output.WriteLine($"Apply ContributionCeiling.2026: {apply.Apply("ContributionCeiling.2026")}");
        output.WriteLine($"Proposed MinimumWage.2026 from a model estimate: {apply.Apply("MinimumWage.2026")}");

        var findings = new LexCheck(snapshot, regulation).Release().ToList();
        output.WriteLine($"Release check: {findings.Count} findings; {string.Join("; ", findings)}");
    }

    /// <summary>
    /// How a value was confirmed against its source
    /// </summary>
    internal sealed record Verification(string Mode, DateTime VerifiedOn);

    /// <summary>
    /// The 'Entry': a statutory value with source URLs, legal reference and verification record
    /// </summary>
    internal sealed record LexEntry(string Key, decimal Value, IReadOnlyList<string> SourceUrls, string? LegalReference, Verification? Verification);

    /// <summary>
    /// The 'Snapshot': the frozen lex entries
    /// </summary>
    internal sealed class LexSnapshot(IEnumerable<LexEntry> entries)
    {
        private readonly Dictionary<string, LexEntry> entries = entries.ToDictionary(x => x.Key);

        public IEnumerable<LexEntry> Entries => entries.Values;

        public LexEntry? Find(string key) => entries.GetValueOrDefault(key);
    }

    /// <summary>
    /// The 'Parameter': the lookup values of the data regulation
    /// </summary>
    internal sealed class DataRegulation(string name)
    {
        private readonly Dictionary<string, decimal> lookupValues = [];

        public string Name => name;

        public IEnumerable<string> Keys => lookupValues.Keys;

        public void SetLookupValue(string key, decimal value) => lookupValues[key] = value;
    }

    /// <summary>
    /// The 'Gate': transfers a value only from a complete and verified lex entry
    /// </summary>
    internal sealed class LexApply(LexSnapshot snapshot, DataRegulation regulation)
    {
        public string Apply(string key)
        {
            var entry = snapshot.Find(key);
            if (entry == null)
            {
                return "rejected, no lex entry";
            }
            if (entry.SourceUrls.Count == 0 || entry.LegalReference == null)
            {
                return "rejected, no source or legal reference";
            }
            if (entry.Verification is not { } verification)
            {
                return "skipped, open entry without verification";
            }
            regulation.SetLookupValue(key, entry.Value);
            var source = new Uri(entry.SourceUrls[0]);
            return string.Create(CultureInfo.InvariantCulture,
                $"applied {entry.Value} ({entry.LegalReference}, {source.Host}{source.AbsolutePath}, {verification.Mode} verification on {verification.VerifiedOn:yyyy-MM-dd})");
        }
    }

    /// <summary>
    /// The release check: every lookup value has a lex entry, every entry is verified
    /// </summary>
    internal sealed class LexCheck(LexSnapshot snapshot, DataRegulation regulation)
    {
        public IEnumerable<string> Release() =>
            regulation.Keys.Where(x => snapshot.Find(x) == null).Select(x => $"{x} has no lex entry")
                .Concat(snapshot.Entries.Where(x => x.Verification == null).Select(x => $"{x.Key} is not verified"));
    }
}
