using PayrollEngine.Patterns.TimePinnedTest;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Time-Pinned Test — a test with explicit transaction, valid and evaluation times is independent of the run date
/// </summary>
public class TimePinnedTestTests
{
    private static readonly DateTime January = new(2026, 1, 1);

    [Fact]
    public void Execute_PinnedTimes_SameResultOnEveryRunDate()
    {
        var test = new Structural.TestCase("pinned", Rows(created: new DateTime(2026, 1, 5)), EvaluationDate: new DateTime(2026, 2, 1));

        Assert.Equal(10m, test.Execute(new Structural.Clock(new DateTime(2026, 2, 1)), January));
        Assert.Equal(10m, test.Execute(new Structural.Clock(new DateTime(2030, 1, 1)), January));
    }

    [Fact]
    public void Execute_EvaluationFromClock_SeesLaterCorrections()
    {
        var test = new Structural.TestCase("clock", Rows(created: new DateTime(2026, 1, 5)), EvaluationDate: null);

        Assert.Equal(12m, test.Execute(new Structural.Clock(new DateTime(2027, 3, 1)), January));
    }

    [Fact]
    public void Run_WithoutCreatedObjectDate_LaterRunLosesTheCaseValue()
    {
        var test = EmployeeTest(createdObjectDate: null);

        var result = test.Run(new DateTime(2027, 1, 15)).First();

        Assert.Equal(0m, result.Actual);
        Assert.False(result.Passed);
    }

    [Fact]
    public void Run_CreatedObjectDate_AsPaidAndRecalculatedBothPass()
    {
        var test = EmployeeTest(createdObjectDate: new DateTime(2025, 12, 1));

        Assert.All(test.Run(new DateTime(2027, 1, 15)), x => Assert.True(x.Passed));
    }

    private static Structural.Row[] Rows(DateTime created) =>
        [new(10m, January, created), new(12m, January, new DateTime(2026, 3, 10))];

    private static RealWorld.EmployeeTest EmployeeTest(DateTime? createdObjectDate) => new(createdObjectDate,
        [new("Salary", 5000m, January, Created: null), new("Salary", 5400m, January, new DateTime(2026, 2, 20))],
        [
            new("as paid", January, new DateTime(2026, 1, 31), ExpectedBaseSalary: 5000m),
            new("recalculated", January, new DateTime(2026, 2, 28), ExpectedBaseSalary: 5400m)
        ]);
}
