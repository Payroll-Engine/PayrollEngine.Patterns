using PayrollEngine.Patterns.ContextStripping;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Context Stripping — a boundary that drops the evaluation date answers silently as of now, an echo exposes it
/// </summary>
public class ContextStrippingTests
{
    private static readonly DateTime AsOf = new(2026, 2, 1);
    private static readonly DateTime Now = new(2026, 6, 30);

    [Fact]
    public void Query_StrippingBoundary_ReturnsTheValueAsOfNow()
    {
        Assert.Equal(12m, new Structural.StrippingBoundary(Store(), Now).Query(AsOf));
    }

    [Fact]
    public void Query_EchoOnStrippingBoundary_ExposesTheUsedDate()
    {
        var echo = new Structural.EchoingBoundary(Store(), Now, forward: false).Query(AsOf);

        Assert.NotEqual(AsOf, echo.EvaluationDate);
    }

    [Fact]
    public void Query_AdapterWithoutEcho_ReturnsNoContext()
    {
        var response = new RealWorld.Adapter(History(), Now, forwardEvaluationDate: false).Query(new DateTime(2026, 1, 31));

        Assert.Null(response.EvaluationDate);
        Assert.Equal(5400m, response.Value);
    }

    [Fact]
    public void QueryWithEcho_ForwardingAdapter_EchoesTheRequestedDate()
    {
        var evaluationDate = new DateTime(2026, 1, 31);

        var response = new RealWorld.Adapter(History(), Now, forwardEvaluationDate: true).QueryWithEcho(evaluationDate);

        Assert.Equal(evaluationDate, response.EvaluationDate);
        Assert.Equal(5000m, response.Value);
    }

    private static Structural.ValueStore Store()
    {
        var store = new Structural.ValueStore();
        store.Add(10m, new DateTime(2026, 1, 20));
        store.Add(12m, new DateTime(2026, 3, 10));
        return store;
    }

    private static RealWorld.CaseValueHistory History()
    {
        var history = new RealWorld.CaseValueHistory();
        history.Add(5000m, created: new DateTime(2025, 12, 20));
        history.Add(5400m, created: new DateTime(2026, 3, 15));
        return history;
    }
}
