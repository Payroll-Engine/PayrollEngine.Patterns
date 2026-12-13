using System.Globalization;

namespace PayrollEngine.Patterns.RegulationShare;

/// <summary>
/// Regulation Share — real-world code: a payroll bureau shares an insurance regulation with its client tenants
/// </summary>
public static class RealWorld
{
    private const string Insurance = "XX.Insurance";

    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the insurance rates are illustrative, not statutory
        var backend = new Backend();
        var insurance = backend.Import(new Regulation(Insurance, tenant: "PayrollBureau", sharedRegulation: true));
        insurance.AddVersion(new RegulationVersion(Rate: 0.012m, ValidFrom: Month(2026, 1)));
        backend.AddShare(new RegulationShare("PayrollBureau", Insurance, ConsumerTenant: "Acme"));
        backend.AddShare(new RegulationShare("PayrollBureau", Insurance, ConsumerTenant: "Globex", ConsumerDivision: "Retail"));
        var copy = backend.Import(new Regulation(Insurance, tenant: "Initech", sharedRegulation: false));
        copy.AddVersion(new RegulationVersion(Rate: 0.012m, ValidFrom: Month(2026, 1)));

        // one new version with a new effective date, published by the provider only
        insurance.AddVersion(new RegulationVersion(Rate: 0.013m, ValidFrom: Month(2027, 1)));

        var january = Month(2027, 1);
        const decimal salary = 5000m;
        (string Tenant, string Division)[] payrolls =
            [("Acme", "HeadOffice"), ("Globex", "Retail"), ("Globex", "Logistics"), ("Initech", "Main")];
        foreach (var (tenant, division) in payrolls)
        {
            var regulation = backend.Resolve(tenant, division, Insurance);
            if (regulation == null)
            {
                output.WriteLine($"{january:yyyy-MM} {tenant}/{division}: {Insurance} is not shared with this division");
                continue;
            }
            var origin = regulation.Tenant == tenant ? "own copy of" : "shared";
            var rate = regulation.Rate(january);
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{january:yyyy-MM} {tenant}/{division}: {origin} {Insurance}, rate {rate:0.###}, contribution {salary * rate:N2}"));
        }
        output.WriteLine($"Provider versions: {insurance.VersionCount}, consumers served: {backend.ConsumerCount(insurance)}; " +
                         "the copy needs its own update");
    }

    private static DateTime Month(int year, int month) => new(year, month, 1);

    /// <summary>
    /// A regulation version with its effective date
    /// </summary>
    internal sealed record RegulationVersion(decimal Rate, DateTime ValidFrom);

    /// <summary>
    /// The 'Regulation': owned by a tenant, marked as shared regulation or not
    /// </summary>
    internal sealed class Regulation(string name, string tenant, bool sharedRegulation)
    {
        private readonly List<RegulationVersion> versions = [];

        public string Name => name;
        public string Tenant => tenant;
        public bool SharedRegulation => sharedRegulation;
        public int VersionCount => versions.Count;

        public void AddVersion(RegulationVersion version) => versions.Add(version);

        public decimal Rate(DateTime period) =>
            versions.Where(x => x.ValidFrom <= period).MaxBy(x => x.ValidFrom)!.Rate;
    }

    /// <summary>
    /// The 'Share': provider tenant and regulation, consumer tenant and optional consumer division
    /// </summary>
    internal sealed record RegulationShare(string ProviderTenant, string ProviderRegulation,
        string ConsumerTenant, string? ConsumerDivision = null);

    /// <summary>
    /// The 'Registry': regulations of all tenants and the shares between them
    /// </summary>
    internal sealed class Backend
    {
        private readonly List<Regulation> regulations = [];
        private readonly List<RegulationShare> shares = [];

        public Regulation Import(Regulation regulation)
        {
            regulations.Add(regulation);
            return regulation;
        }

        public void AddShare(RegulationShare share)
        {
            var regulation = Find(share.ProviderTenant, share.ProviderRegulation);
            if (!regulation.SharedRegulation)
            {
                throw new InvalidOperationException($"{regulation.Name} is not marked as shared regulation");
            }
            shares.Add(share);
        }

        public Regulation? Resolve(string tenant, string division, string name) =>
            regulations.SingleOrDefault(x => x.Tenant == tenant && x.Name == name)
            ?? shares
                .Where(x => x.ConsumerTenant == tenant && x.ProviderRegulation == name &&
                            (x.ConsumerDivision == null || x.ConsumerDivision == division))
                .Select(x => Find(x.ProviderTenant, x.ProviderRegulation))
                .FirstOrDefault();

        public int ConsumerCount(Regulation regulation) =>
            shares.Where(x => x.ProviderTenant == regulation.Tenant && x.ProviderRegulation == regulation.Name)
                .Select(x => x.ConsumerTenant)
                .Distinct()
                .Count();

        private Regulation Find(string tenant, string name) =>
            regulations.Single(x => x.Tenant == tenant && x.Name == name);
    }
}
