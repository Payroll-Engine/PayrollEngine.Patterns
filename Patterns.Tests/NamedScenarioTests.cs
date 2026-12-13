using PayrollEngine.Patterns.NamedScenario;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Named Scenario — scenario values overlay production values only inside their scenario
/// </summary>
public class NamedScenarioTests
{
    [Fact]
    public void Value_ScenarioValue_IsInvisibleToProductionAndOtherScenarios()
    {
        var store = new Structural.FactStore();
        store.Append(new Structural.Fact("A", 10m));
        store.Append(new Structural.Fact("A", 12m, Scenario: "S1"));

        Assert.Equal(12m, store.Value("A", "S1"));
        Assert.Equal(10m, store.Value("A", scenario: null));
        Assert.Equal(10m, store.Value("A", "S2"));
    }

    [Fact]
    public void Value_ScenarioValueRecordedBeforeProductionValue_StillOverrides()
    {
        var store = new Structural.FactStore();
        store.Append(new Structural.Fact("A", 12m, Scenario: "S1"));
        store.Append(new Structural.Fact("A", 10m));

        Assert.Equal(12m, store.Value("A", "S1"));
    }

    [Fact]
    public void Run_AfterTheForecastValueEnds_FallsBackToProduction()
    {
        var caseValues = new RealWorld.CaseValueStore();
        caseValues.Add(new RealWorld.CaseValue("Salary", 5000m, Start: new(2026, 1, 1)));
        caseValues.Add(new RealWorld.CaseValue("PlannedBonus", 500m, Start: new(2026, 1, 1), End: new(2026, 3, 31), Forecast: "Bonus"));
        var payrun = new RealWorld.Payrun(caseValues, new RealWorld.PayrunResultStore());

        var april = payrun.Run(new(2026, 4, 1), "Bonus");

        Assert.Equal(0m, april.PlannedBonus);
        Assert.Equal(5000m, april.Gross);
    }

    [Fact]
    public void YearToDateGross_ProductionQuery_IgnoresForecastPayslips()
    {
        var caseValues = new RealWorld.CaseValueStore();
        caseValues.Add(new RealWorld.CaseValue("Salary", 5000m, Start: new(2026, 1, 1)));
        caseValues.Add(new RealWorld.CaseValue("Salary", 6000m, Start: new(2026, 1, 1), Forecast: "Raise"));
        var results = new RealWorld.PayrunResultStore();
        var payrun = new RealWorld.Payrun(caseValues, results);

        payrun.Run(new(2026, 1, 1), forecast: null);
        payrun.Run(new(2026, 1, 1), "Raise");

        Assert.Equal(5000m, results.YearToDateGross(new(2026, 1, 1), forecast: null));
        Assert.Equal(6000m, results.YearToDateGross(new(2026, 1, 1), "Raise"));
    }
}
