using PayrollEngine.Patterns.ModelInCalculationPath;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Model in the Calculation Path — a model inside the payrun breaks reproducibility, a stored decision restores it
/// </summary>
public class ModelInCalculationPathTests
{
    [Fact]
    public void Calculate_ModelInPath_ReplayDiffersFromRun()
    {
        var calculation = new Structural.ModelCalculation(new Structural.Model(1.01m, 0.99m));

        Assert.NotEqual(calculation.Calculate(100m), calculation.Calculate(100m));
    }

    [Fact]
    public void Calculate_StoredFactor_ReplayEqualsRun()
    {
        var calculation = new Structural.DeterministicCalculation(factor: 1m);

        Assert.Equal(calculation.Calculate(100m), calculation.Calculate(100m));
    }

    [Fact]
    public void IncomeTax_ModelClassifiesAllowance_EveryRunCallsTheModel()
    {
        var classifier = new RealWorld.AllowanceClassifier(true, false);
        var payrun = new RealWorld.ModelPayrun(classifier);

        var run = payrun.IncomeTax(5000m, 200m);
        var replay = payrun.IncomeTax(5000m, 200m);

        Assert.Equal(1040m, run);
        Assert.Equal(1000m, replay);
        Assert.Equal(2, classifier.Calls);
    }

    [Fact]
    public void IncomeTax_ClassificationAsCaseValue_ReplayEqualsRun()
    {
        var payrun = new RealWorld.CaseValuePayrun(allowanceTaxable: true);

        Assert.Equal(1040m, payrun.IncomeTax(5000m, 200m));
        Assert.Equal(1040m, payrun.IncomeTax(5000m, 200m));
    }
}
