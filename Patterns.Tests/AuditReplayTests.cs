using PayrollEngine.Patterns.AuditReplay;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Audit Replay — data and rules are resolved at the evaluation time of the archived payslip
/// </summary>
public class AuditReplayTests
{
    private static readonly DateTime January = new(2026, 1, 1);
    private static readonly DateTime Evaluated = new(2026, 1, 31);

    [Fact]
    public void Replay_RuleVersionForALaterPeriod_DoesNotApply()
    {
        var (facts, rules, archive) = Setup();
        rules.Append(new Structural.RuleVersion(Factor: 5m, ValidFrom: new(2026, 2, 1), Recorded: new(2026, 1, 10)));

        var replayed = new Structural.Replayer(new Structural.Engine(facts, rules), archive).Replay(January);

        Assert.Equal(20m, replayed);
    }

    [Fact]
    public void Replay_DoesNotStoreAResult()
    {
        var (facts, rules, archive) = Setup();

        new Structural.Replayer(new Structural.Engine(facts, rules), archive).Replay(January);

        Assert.Equal(1, archive.Count);
    }

    [Fact]
    public void Explain_NoLaterChange_IsReproducedWithoutDifferences()
    {
        var (payrun, archive) = RealWorldSetup();
        var replay = new RealWorld.PayslipReplay(payrun, archive);

        Assert.True(replay.Replay(new(2026, 3, 1)).Reproduced);
        Assert.Empty(replay.Explain(new(2026, 3, 1), new(2026, 12, 13)));
    }

    [Fact]
    public void Explain_OnlyTheRateChanged_ReportsTheRateOnly()
    {
        var lookups = new RealWorld.LookupLog();
        var (payrun, archive) = RealWorldSetup(lookups);
        lookups.Add(new RealWorld.LookupValue("ContributionRate", 0.085m, ValidFrom: new(2026, 1, 1), Created: new(2026, 5, 4)));

        var change = Assert.Single(new RealWorld.PayslipReplay(payrun, archive).Explain(new(2026, 3, 1), new(2026, 12, 13)));

        Assert.Equal("ContributionRate", change.Name);
        Assert.Equal(new DateTime(2026, 5, 4), change.Recorded);
    }

    private static (Structural.FactLog, Structural.RuleLog, Structural.Archive) Setup()
    {
        var facts = new Structural.FactLog();
        facts.Append(new Structural.Fact(10m, ValidFrom: January, Recorded: new(2026, 1, 20)));
        var rules = new Structural.RuleLog();
        rules.Append(new Structural.RuleVersion(Factor: 2m, ValidFrom: January, Recorded: new(2025, 12, 1)));
        var archive = new Structural.Archive();
        archive.Store(new Structural.Payslip(January, Evaluated, new Structural.Engine(facts, rules).Calculate(January, Evaluated)));
        return (facts, rules, archive);
    }

    private static (RealWorld.Payrun, RealWorld.PayslipArchive) RealWorldSetup(RealWorld.LookupLog? lookups = null)
    {
        var caseValues = new RealWorld.CaseValueLog();
        caseValues.Add(new RealWorld.CaseValue("Salary", 5000m, Start: new(2026, 1, 1), Created: new(2025, 12, 15)));
        lookups ??= new RealWorld.LookupLog();
        lookups.Add(new RealWorld.LookupValue("ContributionRate", 0.08m, ValidFrom: new(2026, 1, 1), Created: new(2025, 12, 1)));
        var payrun = new RealWorld.Payrun(caseValues, lookups);
        var archive = new RealWorld.PayslipArchive();
        archive.Store(payrun.Calculate(new(2026, 3, 1), evaluationDate: new(2026, 3, 31)).Payslip);
        return (payrun, archive);
    }
}
