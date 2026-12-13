using PayrollEngine.Patterns.DeterministicCoreIntelligentEdge;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Deterministic Core, Intelligent Edge — the boundary admits only evidenced artifacts, the core repeats exactly
/// </summary>
public class DeterministicCoreIntelligentEdgeTests
{
    [Fact]
    public void Submit_WithoutEvidence_KeepsTheActiveParameter()
    {
        var api = new Structural.Api(new Structural.Core());
        api.Submit(new Structural.Parameter(0.08m, "Source S1"), out _);

        var accepted = api.Submit(new Structural.Parameter(0.09m, Evidence: null), out var reason);

        Assert.False(accepted);
        Assert.Equal("evidence required", reason);
        Assert.Equal(0.08m, api.Parameter?.Value);
    }

    [Fact]
    public void Run_WithoutParameter_YieldsZero()
    {
        Assert.Equal(0m, new Structural.Api(new Structural.Core()).Run(5000m));
    }

    [Fact]
    public void Calculate_SameInput_SameResult()
    {
        var core = new Structural.Core();
        var parameter = new Structural.Parameter(0.08m, "Source S1");

        Assert.Equal(core.Calculate(1234.56m, parameter), core.Calculate(1234.56m, parameter));
    }

    [Fact]
    public void SubmitParameter_WithoutLegalReference_IsRejected()
    {
        var api = Api();

        var accepted = api.SubmitParameter(new RealWorld.RateParameter("Rate", 0.08m, "Official Gazette 2026/45", LegalReference: null), out var reason);

        Assert.False(accepted);
        Assert.Equal("source and legal reference required", reason);
        Assert.Empty(api.StartPayrun());
    }

    [Fact]
    public void StartPayrun_Repeated_IdenticalResults()
    {
        var api = Api();
        api.SubmitParameter(Rate(0.08m), out _);

        Assert.Equal(api.StartPayrun(), api.StartPayrun());
    }

    [Fact]
    public void Verify_DifferentRate_Fails()
    {
        var api = Api();
        api.SubmitParameter(Rate(0.081m), out _);

        Assert.False(new RealWorld.RegressionTest("E1002", Expected: 520m).Verify(api));
    }

    private static RealWorld.PayrollApi Api() =>
        new(new RealWorld.PayrollCore(), [new RealWorld.Employee("E1001", 5000m), new RealWorld.Employee("E1002", 6500m)]);

    private static RealWorld.RateParameter Rate(decimal rate) =>
        new("EmployeeContributionRate", rate, "Official Gazette 2026/45", "Art. 12");
}
