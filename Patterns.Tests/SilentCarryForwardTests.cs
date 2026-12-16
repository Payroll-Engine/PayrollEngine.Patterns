using PayrollEngine.Patterns.SilentCarryForward;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Silent Carry-Forward — a copy with a change list passes every check, a rollover with open entries blocks until each value is verified
/// </summary>
public class SilentCarryForwardTests
{
    [Fact]
    public void ChangeListCopy_EmptyChangeList_PassesTheReleaseCheck()
    {
        var previous = new Structural.ParameterSet([new("A", 0.1m, Verified: true), new("B", 200m, Verified: true)]);

        Assert.Empty(Structural.ChangeListCopy.Next(previous, new Dictionary<string, decimal>()).Release());
    }

    [Fact]
    public void Rollover_OneEntryVerified_OtherEntryBlocksTheRelease()
    {
        var next = Structural.Rollover.Next(new Structural.ParameterSet([new("A", 0.1m, Verified: true), new("B", 200m, Verified: true)]));
        next.Verify("A", 0.11m);

        Assert.Equal(["B open"], next.Release());
    }

    [Fact]
    public void Contribution_SalaryBelowBothCeilings_HidesTheMissedCeiling()
    {
        var previous = new RealWorld.ParameterSet(
        [
            new("ContributionRate", 0.08m, new RealWorld.Verification(new DateTime(2025, 11, 20))),
            new("ContributionCeiling", 5500m, new RealWorld.Verification(new DateTime(2025, 11, 20)))
        ]);
        var copied = RealWorld.NewsletterCopy.Next(previous, new Dictionary<string, decimal> { ["ContributionRate"] = 0.082m }, new DateTime(2026, 12, 10));
        var verified = RealWorld.LexRollover.Next(previous);
        verified.Verify("ContributionRate", 0.082m, new DateTime(2026, 12, 15));
        verified.Verify("ContributionCeiling", 5700m, new DateTime(2026, 12, 15));

        Assert.Equal(410m, RealWorld.Contribution.Of(copied, 5000m));
        Assert.Equal(RealWorld.Contribution.Of(copied, 5000m), RealWorld.Contribution.Of(verified, 5000m));
    }

    [Fact]
    public void NewsletterCopy_ChangedValue_GetsANewRecordWhileTheUnchangedKeepsTheOld()
    {
        var previous = new RealWorld.ParameterSet(
        [
            new("ContributionRate", 0.08m, new RealWorld.Verification(new DateTime(2025, 11, 20))),
            new("ContributionCeiling", 5500m, new RealWorld.Verification(new DateTime(2025, 11, 20)))
        ]);

        var copied = RealWorld.NewsletterCopy.Next(previous, new Dictionary<string, decimal> { ["ContributionRate"] = 0.082m }, new DateTime(2026, 12, 10));

        Assert.Equal(new DateTime(2026, 12, 10), copied.Find("ContributionRate").Verification?.VerifiedOn);
        Assert.Equal(new DateTime(2025, 11, 20), copied.Find("ContributionCeiling").Verification?.VerifiedOn);
    }
}
