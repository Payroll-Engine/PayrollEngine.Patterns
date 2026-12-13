using PayrollEngine.Patterns.ExternalOracle;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// External Oracle — expected values from outside the system reveal faults that recorded values confirm
/// </summary>
public class ExternalOracleTests
{
    [Fact]
    public void Verify_RecordedExpectation_ConfirmsTheFault()
    {
        var faulty = new Structural.Engine(inclusiveLimit: false);

        Assert.True(new Structural.Expectation(1000m, faulty.Calculate(1000m), "recorded").Verify(faulty));
    }

    [Fact]
    public void Verify_DerivedExpectation_RevealsTheFault()
    {
        var expectation = new Structural.Expectation(1000m, 100m, "rule");

        Assert.False(expectation.Verify(new Structural.Engine(inclusiveLimit: false)));
        Assert.True(expectation.Verify(new Structural.Engine(inclusiveLimit: true)));
    }

    [Fact]
    public void Calculate_IncomeOnTheUpperLimit_UsesTheLowerBracket()
    {
        var engine = new RealWorld.IncomeTaxEngine(Table(), inclusiveUpperLimits: true);

        Assert.Equal(new RealWorld.OfficialCalculator().Tax(6000m), engine.Calculate(6000m));
        Assert.Equal(1200m, engine.Calculate(6000m));
    }

    [Fact]
    public void Passed_OfficialCalculator_AgreesWithTheCorrectedEngineOnAllIncomes()
    {
        var calculator = new RealWorld.OfficialCalculator();
        decimal[] incomes = [1000m, 3000m, 3000.01m, 6000m, 9000m];
        var suite = new RealWorld.TestSuite("calculator", incomes.Select(x => new RealWorld.TestCase(x, calculator.Tax(x), "calculator")).ToList());

        Assert.Equal(incomes.Length, suite.Passed(new RealWorld.IncomeTaxEngine(Table(), inclusiveUpperLimits: true)));
    }

    private static RealWorld.Bracket[] Table() => [new(3000m, 0.10m), new(6000m, 0.20m), new(null, 0.25m)];
}
