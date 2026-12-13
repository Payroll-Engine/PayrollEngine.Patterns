using PayrollEngine.Patterns.DoubleNegation;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Double Negation — a negative value in a negated collector turns deductions into additions
/// </summary>
public class DoubleNegationTests
{
    [Fact]
    public void Value_NegativeInputInNegatedCollector_TurnsPositive()
    {
        var deductions = new Structural.Collector(negated: true);
        deductions.Add(-10m);

        Assert.Equal(10m, deductions.Value);
    }

    [Fact]
    public void Value_PositiveInputInNegatedCollector_IsNegative()
    {
        var deductions = new Structural.Collector(negated: true);
        deductions.Add(10m);

        Assert.Equal(-10m, deductions.Value);
    }

    [Fact]
    public void Calculate_SignSetTwice_NetExceedsGross()
    {
        var result = RealWorld.Payslip.Calculate(5000m, incomeTax: -1000m, socialContribution: -500m);

        Assert.Equal(6500m, result.NetSalary);
    }

    [Fact]
    public void Calculate_SignSetOnce_NetIsGrossLessDeductions()
    {
        var result = RealWorld.Payslip.Calculate(5000m, incomeTax: 1000m, socialContribution: 500m);

        Assert.Equal(-1500m, result.Deductions);
        Assert.Equal(3500m, result.NetSalary);
    }
}
