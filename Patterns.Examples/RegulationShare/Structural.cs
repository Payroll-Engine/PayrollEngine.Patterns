using System.Globalization;

namespace PayrollEngine.Patterns.RegulationShare;

/// <summary>
/// Regulation Share — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var registry = new Registry();
        var shared = registry.Add(new Regulation("R", owner: "P", shared: true));
        shared.Publish(10m, validFrom: 1);
        registry.Add(new Regulation("R2", owner: "P", shared: false));
        registry.Share(new Share("P", "R", Consumer: "T1"));
        registry.Share(new Share("P", "R", Consumer: "T2", Division: "D1"));
        var copy = registry.Add(new Regulation("R", owner: "T3", shared: false));
        copy.Publish(10m, validFrom: 1);

        Write(output, "Before the update", registry, period: 1);
        shared.Publish(12m, validFrom: 2);
        Write(output, "After one update of R", registry, period: 2);

        output.WriteLine($"T2/D2: {Describe(registry.Resolve("T2", "D2", "R"), period: 2)}");
        try
        {
            registry.Share(new Share("P", "R2", Consumer: "T1"));
        }
        catch (InvalidOperationException exception)
        {
            output.WriteLine($"Sharing R2: rejected, {exception.Message}");
        }
    }

    private static void Write(TextWriter output, string label, Registry registry, int period) =>
        output.WriteLine($"{label}: T1 {Describe(registry.Resolve("T1", "D1", "R"), period)}, " +
                         $"T2/D1 {Describe(registry.Resolve("T2", "D1", "R"), period)}, " +
                         $"copy in T3 {Describe(registry.Resolve("T3", "D1", "R"), period)}");

    private static string Describe(Regulation? regulation, int period) =>
        regulation == null
            ? "R is not shared with this division"
            : regulation.Value(period).ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// The 'Regulation': owned by one tenant; versions supplement each other
    /// </summary>
    internal sealed class Regulation(string name, string owner, bool shared)
    {
        private readonly List<(int ValidFrom, decimal Value)> versions = [];

        public string Name => name;
        public string Owner => owner;
        public bool Shared => shared;

        public void Publish(decimal value, int validFrom) => versions.Add((validFrom, value));

        public decimal Value(int period) => versions.Where(x => x.ValidFrom <= period).MaxBy(x => x.ValidFrom).Value;
    }

    /// <summary>
    /// The 'Share': authorizes a consumer tenant, optionally a single division, to use a regulation of a provider
    /// </summary>
    internal sealed record Share(string Provider, string Regulation, string Consumer, string? Division = null);

    /// <summary>
    /// The 'Registry': resolves a regulation for a consumer — its own, or one shared with it
    /// </summary>
    internal sealed class Registry
    {
        private readonly List<Regulation> regulations = [];
        private readonly List<Share> shares = [];

        public Regulation Add(Regulation regulation)
        {
            regulations.Add(regulation);
            return regulation;
        }

        public void Share(Share share)
        {
            var regulation = regulations.Single(x => x.Owner == share.Provider && x.Name == share.Regulation);
            if (!regulation.Shared)
            {
                throw new InvalidOperationException($"{regulation.Name} is not marked as shared");
            }
            shares.Add(share);
        }

        public Regulation? Resolve(string tenant, string division, string name) =>
            regulations.SingleOrDefault(x => x.Owner == tenant && x.Name == name)
            ?? shares
                .Where(x => x.Consumer == tenant && x.Regulation == name && (x.Division == null || x.Division == division))
                .Select(x => regulations.Single(r => r.Owner == x.Provider && r.Name == x.Regulation))
                .FirstOrDefault();
    }
}
