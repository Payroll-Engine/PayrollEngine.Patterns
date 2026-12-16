using PayrollEngine.Patterns.ReVerifyOnRollover;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Re-Verify on Rollover — a new cycle keeps the values but takes none of them into the rules before it is verified again
/// </summary>
public class ReVerifyOnRolloverTests
{
    [Fact]
    public void Next_VerifiedInPreviousCycle_IsOpenAgainInTheFollowingCycle()
    {
        var c2 = Structural.Rollover.Next(new Structural.Cycle("C1", [new("A", 0.1m, Verified: true)]), "C2");
        c2.Verify("A", 0.11m);

        var c3 = Structural.Rollover.Next(c2, "C3");

        Assert.Equal(["A open"], c3.Release());
        Assert.Equal(0.11m, c3.Value("A"));
    }

    [Fact]
    public void Release_EveryEntryVerified_HasNoFinding()
    {
        var c2 = Structural.Rollover.Next(new Structural.Cycle("C1", [new("A", 0.1m, Verified: true), new("B", 200m, Verified: true)]), "C2");
        c2.Verify("A", 0.1m);
        c2.Verify("B", 210m);

        Assert.Empty(c2.Release());
    }

    [Fact]
    public void Next_SetsValidFromAndYearTag_KeepsLegalReference()
    {
        var previous = new RealWorld.LexManifest("XX.Data.Tax.2026", new DateTime(2026, 1, 1),
            [new("Rate", 0.2m, "Art. 3 Tax Act", new RealWorld.Verification("manual", new DateTime(2025, 12, 1)))]);

        var next = RealWorld.LexRollover.Next(previous, new DateTime(2027, 1, 1));

        Assert.Equal("XX.Data.Tax.2027", next.Name);
        Assert.Equal(new DateTime(2027, 1, 1), next.ValidFrom);
        Assert.Equal("Art. 3 Tax Act", next.Find("Rate").LegalReference);
        Assert.True(next.Find("Rate").Open);
    }

    [Fact]
    public void Apply_AllEntriesOpen_WritesNothing()
    {
        var previous = new RealWorld.LexManifest("XX.Data.Tax.2026", new DateTime(2026, 1, 1),
            [new("Rate", 0.2m, "Art. 3 Tax Act", new RealWorld.Verification("manual", new DateTime(2025, 12, 1)))]);
        var regulation = new RealWorld.DataRegulation("XX.Data.Tax.2027");

        var results = new RealWorld.LexApply(RealWorld.LexRollover.Next(previous, new DateTime(2027, 1, 1)), regulation).Apply().ToList();

        Assert.Equal(["Rate skipped, open"], results);
        Assert.Empty(regulation.Keys);
    }
}
