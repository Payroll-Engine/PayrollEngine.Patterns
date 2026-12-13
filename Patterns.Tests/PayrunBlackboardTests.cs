using PayrollEngine.Patterns.PayrunBlackboard;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Payrun Blackboard — scoped intermediate state: per employee, per payrun, never stored as a result
/// </summary>
public class PayrunBlackboardTests
{
    [Fact]
    public void Execute_FreshSubjectBoard_DoesNotLeakToTheNextSubject()
    {
        var results = new Structural.Payrun(sharedSubjectBoard: false).Execute([new("e1", Flagged: true), new("e2", Flagged: false)]);

        Assert.Equal(0, results.Last().Consumer);
    }

    [Fact]
    public void Execute_SharedSubjectBoard_LeaksToTheNextSubject()
    {
        var results = new Structural.Payrun(sharedSubjectBoard: true).Execute([new("e1", Flagged: true), new("e2", Flagged: false)]);

        Assert.Equal(1, results.Last().Consumer);
    }

    [Fact]
    public void Run_PayrunRuntime_AccumulatesAcrossEmployees()
    {
        var result = new RealWorld.Payrun(sharedEmployeeRuntime: false).Run([new("lena.roth", 500m), new("anna.meyer", 5000m)]);

        Assert.Equal(6150m, result.PayrunResults["TotalEmployerCost"]);
    }

    [Fact]
    public void Run_EmployeeRuntime_DefaultsToRegularWithoutAnEntry()
    {
        var payslip = new RealWorld.Payrun(sharedEmployeeRuntime: false).Run([new("anna.meyer", 5000m)]).Payslips.Single();

        Assert.Equal("Regular", payslip.Category);
        Assert.Equal(500m, payslip.SocialContribution);
    }
}
