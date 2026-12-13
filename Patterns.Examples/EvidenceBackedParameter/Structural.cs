using System.Globalization;

namespace PayrollEngine.Patterns.EvidenceBackedParameter;

/// <summary>
/// Evidence-Backed Parameter — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var snapshot = new Snapshot(
        [
            new("R.2026", 0.1m, Source: "source-r", LegalReference: "ref-r", Attested: true),
            new("S.2026", 0.2m, Source: null, LegalReference: "ref-s", Attested: true),
            new("T.2026", 0.3m, Source: "source-t", LegalReference: "ref-t", Attested: false)
        ]);
        var lookup = new Lookup();
        var gate = new ParameterGate(snapshot, lookup);

        output.WriteLine($"R.2026 with source, reference and attestation: {gate.Apply("R.2026")}");
        output.WriteLine($"S.2026 without source: {gate.Apply("S.2026")}");
        output.WriteLine($"T.2026 not attested: {gate.Apply("T.2026")}");
        output.WriteLine($"U.2026 proposed as 0.4 without snapshot entry: {gate.Apply("U.2026")}");

        // the counterpart: a value edited in the lookup, bypassing the snapshot
        lookup.Set("R.2026", 0.12m);
        output.WriteLine($"Lookup edited by hand, R.2026 = 0.12: {string.Join("; ", gate.Check())}");
    }

    /// <summary>
    /// The 'Entry': a value with its source, legal reference and attestation
    /// </summary>
    internal sealed record Entry(string Key, decimal Value, string? Source, string? LegalReference, bool Attested);

    /// <summary>
    /// The 'Snapshot': the frozen entries; the only origin of parameter values
    /// </summary>
    internal sealed class Snapshot(IEnumerable<Entry> entries)
    {
        private readonly Dictionary<string, Entry> entries = entries.ToDictionary(x => x.Key);

        public Entry? Find(string key) => entries.GetValueOrDefault(key);
    }

    /// <summary>
    /// The 'Parameter': the lookup the rules read
    /// </summary>
    internal sealed class Lookup
    {
        private readonly Dictionary<string, decimal> values = [];

        public IEnumerable<string> Keys => values.Keys;

        public void Set(string key, decimal value) => values[key] = value;

        public decimal Get(string key) => values[key];
    }

    /// <summary>
    /// The 'Gate': writes a value only from a complete snapshot entry and reports values that differ from the snapshot
    /// </summary>
    internal sealed class ParameterGate(Snapshot snapshot, Lookup lookup)
    {
        public string Apply(string key)
        {
            var entry = snapshot.Find(key);
            if (entry == null)
            {
                return "rejected, no snapshot entry";
            }
            if (entry.Source == null || entry.LegalReference == null)
            {
                return "rejected, no source or legal reference";
            }
            if (!entry.Attested)
            {
                return "skipped, not attested";
            }
            lookup.Set(key, entry.Value);
            return string.Create(CultureInfo.InvariantCulture, $"applied {entry.Value}");
        }

        public IEnumerable<string> Check() =>
            lookup.Keys
                .Select(x => (Key: x, Value: lookup.Get(x), Entry: snapshot.Find(x)))
                .Where(x => x.Entry == null || x.Entry.Value != x.Value)
                .Select(x => x.Entry == null
                    ? $"finding, {x.Key} has no snapshot entry"
                    : string.Create(CultureInfo.InvariantCulture, $"finding, {x.Key} differs from the snapshot value {x.Entry.Value}"));
    }
}
