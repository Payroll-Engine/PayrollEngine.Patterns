using PayrollEngine.Patterns.RegulationShare;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Regulation Share — authorize use instead of copying
/// </summary>
public class RegulationShareTests
{
    [Fact]
    public void Resolve_TenantWithoutShare_GetsNothing()
    {
        var registry = new Structural.Registry();
        registry.Add(new Structural.Regulation("R", owner: "P", shared: true));

        Assert.Null(registry.Resolve("T9", "D1", "R"));
    }

    [Fact]
    public void Resolve_ShareWithoutDivision_CoversEveryDivision()
    {
        var registry = new Structural.Registry();
        var regulation = registry.Add(new Structural.Regulation("R", owner: "P", shared: true));
        registry.Share(new Structural.Share("P", "R", Consumer: "T1"));

        Assert.Same(regulation, registry.Resolve("T1", "D1", "R"));
        Assert.Same(regulation, registry.Resolve("T1", "D7", "R"));
    }

    [Fact]
    public void AddShare_RegulationNotMarkedShared_IsRejected()
    {
        var backend = new RealWorld.Backend();
        backend.Import(new RealWorld.Regulation("XX.Private", tenant: "PayrollBureau", sharedRegulation: false));

        Assert.Throws<InvalidOperationException>(() =>
            backend.AddShare(new RealWorld.RegulationShare("PayrollBureau", "XX.Private", ConsumerTenant: "Acme")));
    }

    [Fact]
    public void Resolve_ProviderVersionWithFutureDate_KeepsCurrentRateForConsumers()
    {
        var backend = new RealWorld.Backend();
        var insurance = backend.Import(new RealWorld.Regulation("XX.Insurance", tenant: "PayrollBureau", sharedRegulation: true));
        insurance.AddVersion(new RealWorld.RegulationVersion(Rate: 0.012m, ValidFrom: new(2026, 1, 1)));
        insurance.AddVersion(new RealWorld.RegulationVersion(Rate: 0.013m, ValidFrom: new(2027, 1, 1)));
        backend.AddShare(new RealWorld.RegulationShare("PayrollBureau", "XX.Insurance", ConsumerTenant: "Acme"));

        Assert.Equal(0.012m, backend.Resolve("Acme", "HeadOffice", "XX.Insurance")!.Rate(new(2026, 12, 1)));
    }
}
