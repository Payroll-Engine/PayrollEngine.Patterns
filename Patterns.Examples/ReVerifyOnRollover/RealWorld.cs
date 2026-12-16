using System.Globalization;

namespace PayrollEngine.Patterns.ReVerifyOnRollover;

/// <summary>
/// Re-Verify on Rollover — real-world code: the statutory values of a data regulation are carried into the next year as open entries
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the values and the act are fictional
        var verification = new Verification("manual", new DateTime(2025, 11, 20));
        var cycle2026 = new LexManifest("XX.Data.SocialInsurance.2026", new DateTime(2026, 1, 1),
        [
            new("ContributionRate", 0.08m, "Art. 12 Social Insurance Act", verification),
            new("ContributionCeiling", 5500m, "Art. 14 Social Insurance Act", verification),
            new("MinimumContribution", 40m, "Art. 15 Social Insurance Act", verification)
        ]);

        var cycle2027 = LexRollover.Next(cycle2026, validFrom: new DateTime(2027, 1, 1));
        output.WriteLine($"LexRollover {cycle2026.Name} -> {cycle2027.Name}: {cycle2027.Entries.Count(x => x.Open)} entries open, values and legal references kept");

        // the gazette of December 2026 states the rate unchanged and a new ceiling; the minimum contribution is not published yet
        var verifiedOn = new DateTime(2026, 12, 15);
        output.WriteLine($"Verified against the 2027 gazette: {cycle2027.Verify("ContributionRate", 0.08m, verifiedOn)}, {cycle2027.Verify("ContributionCeiling", 5700m, verifiedOn)}");

        var regulation = new DataRegulation(cycle2027.Name);
        output.WriteLine($"LexApply {regulation.Name}: {string.Join("; ", new LexApply(cycle2027, regulation).Apply())}");
        output.WriteLine($"LexCheck /release: {string.Join("; ", new LexCheck(cycle2027).Release())}");

        var ceiling = cycle2026.Find("ContributionCeiling");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{cycle2026.Name} unchanged: ContributionCeiling {ceiling.Value}, {ceiling.Verification?.Mode} verification on {ceiling.Verification?.VerifiedOn:yyyy-MM-dd}"));
    }

    /// <summary>
    /// How a value was confirmed against a source of its cycle
    /// </summary>
    internal sealed record Verification(string Mode, DateTime VerifiedOn);

    /// <summary>
    /// The 'Entry': a statutory value with its legal reference; without verification record it is open
    /// </summary>
    internal sealed record LexEntry(string Key, decimal Value, string LegalReference, Verification? Verification)
    {
        public bool Open => Verification == null;
    }

    /// <summary>
    /// The 'Cycle': the lex manifest of one year of a data regulation
    /// </summary>
    internal sealed class LexManifest(string name, DateTime validFrom, IEnumerable<LexEntry> entries)
    {
        private readonly Dictionary<string, LexEntry> entries = entries.ToDictionary(x => x.Key);

        public string Name => name;

        public DateTime ValidFrom => validFrom;

        public IEnumerable<LexEntry> Entries => entries.Values;

        public LexEntry Find(string key) => entries[key];

        public string Verify(string key, decimal value, DateTime verifiedOn)
        {
            var previous = entries[key].Value;
            entries[key] = entries[key] with { Value = value, Verification = new("manual", verifiedOn) };
            return previous == value
                ? string.Create(CultureInfo.InvariantCulture, $"{key} {value} (unchanged)")
                : string.Create(CultureInfo.InvariantCulture, $"{key} {previous} -> {value}");
        }
    }

    /// <summary>
    /// The 'Rollover': creates the manifest of the next cycle; values and legal references stay, every verification is removed
    /// </summary>
    internal static class LexRollover
    {
        public static LexManifest Next(LexManifest previous, DateTime validFrom) =>
            new(string.Create(CultureInfo.InvariantCulture, $"{previous.Name[..previous.Name.LastIndexOf('.')]}.{validFrom.Year}"),
                validFrom,
                previous.Entries.Select(x => x with { Verification = null }));
    }

    /// <summary>
    /// The lookup values of the data regulation the rules read
    /// </summary>
    internal sealed class DataRegulation(string name)
    {
        private readonly Dictionary<string, decimal> lookupValues = [];

        public string Name => name;

        public IEnumerable<string> Keys => lookupValues.Keys;

        public void SetLookupValue(string key, decimal value) => lookupValues[key] = value;
    }

    /// <summary>
    /// The 'Gate': writes verified entries into the data regulation and skips open entries
    /// </summary>
    internal sealed class LexApply(LexManifest manifest, DataRegulation regulation)
    {
        public IEnumerable<string> Apply()
        {
            foreach (var entry in manifest.Entries)
            {
                if (entry.Open)
                {
                    yield return $"{entry.Key} skipped, open";
                    continue;
                }
                regulation.SetLookupValue(entry.Key, entry.Value);
                yield return string.Create(CultureInfo.InvariantCulture, $"{entry.Key} {entry.Value}");
            }
        }
    }

    /// <summary>
    /// The release check: an open entry blocks the release of the cycle
    /// </summary>
    internal sealed class LexCheck(LexManifest manifest)
    {
        public IEnumerable<string> Release() =>
            manifest.Entries.Where(x => x.Open).Select(x => $"{x.Key} is open");
    }
}
