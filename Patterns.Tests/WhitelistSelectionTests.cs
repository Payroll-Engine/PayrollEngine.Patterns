using PayrollEngine.Patterns.WhitelistSelection;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Whitelist Selection — an included set silently skips untagged additions, an excluded set keeps them
/// </summary>
public class WhitelistSelectionTests
{
    private static readonly Structural.Step[] Steps = [new(10, "Main"), new(30, null), new(40, "Statistic")];

    [Fact]
    public void Include_UntaggedStep_IsSkipped()
    {
        Assert.Equal([10], Structural.Selection.Include(Steps, "Main").Select(x => x.Number));
    }

    [Fact]
    public void Exclude_UntaggedStep_Runs()
    {
        Assert.Equal([10, 30], Structural.Selection.Exclude(Steps, "Statistic").Select(x => x.Number));
    }

    [Fact]
    public void Run_IncludedClusterSet_NewDeductionMissingFromNetSalary()
    {
        var results = RealWorld.Payrun.Run(WageTypes(), RealWorld.ClusterSet.Include("Payslip"));

        Assert.False(results.ContainsKey(6100));
        Assert.Equal(4500m, results[9000]);
    }

    [Fact]
    public void Run_ExcludedClusterSet_NewDeductionInNetSalary()
    {
        var results = RealWorld.Payrun.Run(WageTypes(), RealWorld.ClusterSet.Exclude("Statistic"));

        Assert.Equal(250m, results[6100]);
        Assert.Equal(4250m, results[9000]);
        Assert.False(results.ContainsKey(9900));
    }

    private static RealWorld.WageType[] WageTypes() =>
    [
        new(1000, "BaseSalary", ["Payslip"], _ => 5000m),
        new(6000, "IncomeTax", ["Payslip"], r => r[1000] * 0.10m),
        new(6100, "Pension", [], r => r[1000] * 0.05m),
        new(9000, "NetSalary", ["Payslip"], r => r[1000] - r.GetValueOrDefault(6000) - r.GetValueOrDefault(6100)),
        new(9900, "HeadcountStatistic", ["Statistic"], _ => 1m)
    ];
}
