using PayrollEngine.Patterns.PeriodGuard;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Period Guard — a run whose context is incomplete aborts before the first subject instead of producing zeros
/// </summary>
public class PeriodGuardTests
{
    [Fact]
    public void Execute_MissingTableWithoutGuard_ProducesSilentZeros()
    {
        var result = new Structural.BatchRun(Tables(), guard: null).Execute(2027, [new Structural.Subject("e1", 100m)]);

        Assert.Null(result.Aborted);
        Assert.Equal(0m, result.Results["e1"]);
    }

    [Fact]
    public void Execute_MissingTableWithGuard_AbortsWithoutResults()
    {
        var result = new Structural.BatchRun(Tables(), new Structural.TableGuard()).Execute(2027, [new Structural.Subject("e1", 100m)]);

        Assert.Equal("no table for 2027", result.Aborted);
        Assert.Empty(result.Results);
    }

    [Fact]
    public void Run_MissingLookups_AreAllNamedInTheAbortReason()
    {
        var lookups = new RealWorld.LookupStore();
        lookups.Set("IncomeTaxRate", 2027, 0.20m);
        var guard = new RealWorld.PayrunStartGuard(["IncomeTaxRate", "ContributionRate"]);

        var result = new RealWorld.PayrunJob(lookups, guard).Run(new DateTime(2027, 1, 1), [new RealWorld.Employee("anna", 5000m)]);

        Assert.Equal("missing ContributionRate 2027", result.AbortReason);
        Assert.Empty(result.Payslips);
    }

    [Fact]
    public void Run_CompleteLookups_PassesTheGuard()
    {
        var lookups = new RealWorld.LookupStore();
        lookups.Set("IncomeTaxRate", 2027, 0.20m);
        lookups.Set("ContributionRate", 2027, 0.10m);
        var guard = new RealWorld.PayrunStartGuard(["IncomeTaxRate", "ContributionRate"]);

        var result = new RealWorld.PayrunJob(lookups, guard).Run(new DateTime(2027, 1, 1), [new RealWorld.Employee("anna", 5000m)]);

        Assert.Null(result.AbortReason);
        Assert.Equal(3500m, result.Payslips.Single().Net);
    }

    private static Structural.Tables Tables()
    {
        var tables = new Structural.Tables();
        tables.Add(2026, rate: 0.1m);
        return tables;
    }
}
