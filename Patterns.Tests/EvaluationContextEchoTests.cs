using PayrollEngine.Patterns.EvaluationContextEcho;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Evaluation Context Echo — the resolved evaluation time travels with every result
/// </summary>
public class EvaluationContextEchoTests
{
    [Fact]
    public void Query_WithoutEvaluationTime_EchoesTheDefault()
    {
        var service = new Structural.QueryService(Store(), new Structural.Clock { Now = Day(4) });

        var result = service.Query("A", period: Day(3));

        Assert.Equal(Day(4), result.Identity.EvaluationTime);
        Assert.True(result.Defaulted);
    }

    [Fact]
    public void Query_WithEvaluationTime_EchoesTheRequest()
    {
        var service = new Structural.QueryService(Store(), new Structural.Clock { Now = Day(9) });

        var result = service.Query("A", period: Day(3), evaluationTime: Day(2));

        Assert.Equal(Day(2), result.Identity.EvaluationTime);
        Assert.False(result.Defaulted);
    }

    [Fact]
    public void Query_EchoedEvaluationTime_ReproducesTheResultAfterLaterFacts()
    {
        var store = Store();
        var clock = new Structural.Clock { Now = Day(4) };
        var service = new Structural.QueryService(store, clock);
        var first = service.Query("A", period: Day(3));

        store.Append(new Structural.Fact("A", 12m, ValidFrom: Day(1), Recorded: Day(5)));
        clock.Now = Day(6);

        Assert.Equal(12m, service.Query("A", period: Day(3)).Value);
        Assert.Equal(first.Value, service.Query("A", period: Day(3), evaluationTime: first.Identity.EvaluationTime).Value);
    }

    [Fact]
    public void Identify_ClockMoves_IdentityChanges()
    {
        var clock = new Structural.Clock { Now = Day(4) };
        var service = new Structural.QueryService(Store(), clock);
        var before = service.Identify("A", period: Day(3));

        clock.Now = Day(6);

        Assert.NotEqual(before, service.Identify("A", period: Day(3)));
    }

    [Fact]
    public void GetCaseValue_ValueCreatedLater_IsInvisibleAtTheEchoedDate()
    {
        var caseValues = new RealWorld.CaseValueLog();
        caseValues.Add(new RealWorld.CaseValue("Salary", 5000m, Start: new(2026, 2, 1), Created: new(2026, 1, 15)));
        caseValues.Add(new RealWorld.CaseValue("Salary", 5200m, Start: new(2026, 3, 1), Created: new(2027, 1, 15)));
        var api = new RealWorld.CaseValueApi(caseValues, new RealWorld.SystemClock { Today = new(2027, 2, 1) });

        var current = api.GetCaseValue("Salary", valueDate: new(2026, 3, 1));
        var replay = api.GetCaseValue("Salary", valueDate: new(2026, 3, 1), evaluationDate: new(2026, 12, 13));

        Assert.Equal((5200m, true), (current.Value, current.EvaluationDateDefaulted));
        Assert.Equal((5000m, false), (replay.Value, replay.EvaluationDateDefaulted));
    }

    private static Structural.FactStore Store()
    {
        var store = new Structural.FactStore();
        store.Append(new Structural.Fact("A", 10m, ValidFrom: Day(1), Recorded: Day(1)));
        return store;
    }

    private static DateTime Day(int day) => new(2026, 1, day);
}
