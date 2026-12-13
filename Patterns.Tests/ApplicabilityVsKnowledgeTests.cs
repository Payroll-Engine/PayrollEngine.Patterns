using PayrollEngine.Patterns.ApplicabilityVsKnowledge;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Applicability vs. Knowledge — edge cases of rule version selection
/// </summary>
public class ApplicabilityVsKnowledgeTests
{
    [Fact]
    public void Rule_NoVersionKnown_ReturnsNull()
    {
        var rules = new Structural.RuleStore();
        rules.Publish(new("v1", 0.10m, ValidFrom: Day(1), Recorded: Day(5)));

        Assert.Null(Resolver(rules, period: Day(6), evaluationTime: Day(4)).Rule());
    }

    [Fact]
    public void Rule_NoVersionApplicable_ReturnsNull()
    {
        var rules = new Structural.RuleStore();
        rules.Publish(new("v1", 0.10m, ValidFrom: Day(5), Recorded: Day(1)));

        Assert.Null(Resolver(rules, period: Day(4), evaluationTime: Day(9)).Rule());
    }

    [Fact]
    public void Rule_KnownButNotApplicable_KeepsPreviousVersion()
    {
        var rules = Rules();

        Assert.Equal("v1", Resolver(rules, period: Day(3), evaluationTime: Day(9)).Rule()?.Name);
    }

    [Fact]
    public void Rule_ApplicableButNotKnown_KeepsPreviousVersion()
    {
        var rules = Rules();

        Assert.Equal("v1", Resolver(rules, period: Day(5), evaluationTime: Day(2)).Rule()?.Name);
    }

    [Fact]
    public void Rule_CorrectedVersionWithSameValidFrom_LatestRecordedWins()
    {
        var rules = Rules();
        rules.Publish(new("v2 corrected", 0.11m, ValidFrom: Day(4), Recorded: Day(6)));

        Assert.Equal("v2", Resolver(rules, period: Day(5), evaluationTime: Day(5)).Rule()?.Name);
        Assert.Equal("v2 corrected", Resolver(rules, period: Day(5), evaluationTime: Day(9)).Rule()?.Name);
    }

    [Fact]
    public void Contribution_NoRateKnown_IsZero()
    {
        var rates = new RealWorld.RateTable();
        rates.Publish(new("Rates 2026", 0.05m, ValidFrom: Day(1), Published: Day(10)));
        var caseValues = new RealWorld.CaseValueLog();
        caseValues.Add(new("Salary", 5000m, Start: Day(1), Created: Day(1)));
        var resolver = new RealWorld.PayrollResolver(rates, caseValues, new(PeriodStart: Day(1), EvaluationDate: Day(5)));

        Assert.Equal(0m, new RealWorld.EmployeeContribution().Calculate(resolver));
    }

    private static Structural.RuleStore Rules()
    {
        var rules = new Structural.RuleStore();
        rules.Publish(new("v1", 0.10m, ValidFrom: Day(1), Recorded: Day(1)));
        rules.Publish(new("v2", 0.12m, ValidFrom: Day(4), Recorded: Day(3)));
        return rules;
    }

    private static Structural.Resolver Resolver(Structural.RuleStore rules, DateTime period, DateTime evaluationTime) =>
        new(rules, new Structural.FactStore(), new(period, evaluationTime));

    private static DateTime Day(int day) => new(2026, 1, day);
}
