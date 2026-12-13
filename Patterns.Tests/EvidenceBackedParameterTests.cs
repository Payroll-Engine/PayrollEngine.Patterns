using PayrollEngine.Patterns.EvidenceBackedParameter;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Evidence-Backed Parameter — a statutory value enters the rules only from a complete, attested snapshot entry
/// </summary>
public class EvidenceBackedParameterTests
{
    [Fact]
    public void Apply_EntryWithoutSource_DoesNotReachTheLookup()
    {
        var lookup = new Structural.Lookup();
        var gate = new Structural.ParameterGate(new Structural.Snapshot([new("S", 0.2m, Source: null, LegalReference: "ref", Attested: true)]), lookup);

        Assert.StartsWith("rejected", gate.Apply("S"));
        Assert.Empty(lookup.Keys);
    }

    [Fact]
    public void Check_LookupEditedByHand_IsAFinding()
    {
        var lookup = new Structural.Lookup();
        var gate = new Structural.ParameterGate(new Structural.Snapshot([new("R", 0.1m, "src", "ref", Attested: true)]), lookup);
        gate.Apply("R");
        lookup.Set("R", 0.12m);

        Assert.Single(gate.Check());
    }

    [Fact]
    public void Apply_OpenLexEntry_IsSkipped()
    {
        var regulation = new RealWorld.DataRegulation("XX.Data");
        var snapshot = new RealWorld.LexSnapshot([new("Ceiling.2026", 5500m, ["https://gazette.example.org/1"], "Art. 1", Verification: null)]);

        Assert.StartsWith("skipped", new RealWorld.LexApply(snapshot, regulation).Apply("Ceiling.2026"));
        Assert.Empty(regulation.Keys);
    }

    [Fact]
    public void Release_LookupValueWithoutLexEntry_IsReported()
    {
        var regulation = new RealWorld.DataRegulation("XX.Data");
        regulation.SetLookupValue("EmployerRate.2026", 0.09m);

        var findings = new RealWorld.LexCheck(new RealWorld.LexSnapshot([]), regulation).Release();

        Assert.Equal(["EmployerRate.2026 has no lex entry"], findings);
    }
}
