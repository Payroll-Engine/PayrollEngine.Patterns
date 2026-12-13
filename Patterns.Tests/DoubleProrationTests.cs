using PayrollEngine.Patterns.DoubleProration;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Double Proration — prorating every value of a partial period, refactored into value semantics with one proration
/// </summary>
public class DoubleProrationTests
{
    [Fact]
    public void ProrateAll_AmountAndLevel_ProductIsProratedTwice()
    {
        var segment = new Structural.Segment(days: 15, periodDays: 30);

        Assert.Equal(375m, segment.ProrateAll(3000m) * segment.ProrateAll(0.5m));
    }

    [Fact]
    public void Value_MomentValue_IsNotProrated()
    {
        var segment = new Structural.Segment(days: 15, periodDays: 30);

        Assert.Equal(0.5m, segment.Value(0.5m, Structural.Semantics.Moment));
        Assert.Equal(1500m, segment.Value(3000m, Structural.Semantics.Period));
    }

    [Fact]
    public void Salary_JoinerWithProratedLevel_PaysLessThanHalfTheDueAmount()
    {
        var caseValues = new RealWorld.ProratingCaseValues(new DateTime(2026, 1, 1), new DateTime(2026, 1, 16));

        var baseSalary = caseValues.Salary(6200m) * caseValues.EmploymentLevel(0.8m);

        Assert.Equal(1321.29m, Math.Round(baseSalary, 2));
    }

    [Fact]
    public void BaseSalary_Joiner_IsProratedOnce()
    {
        var caseValues = new RealWorld.SemanticCaseValues(new DateTime(2026, 1, 1), new DateTime(2026, 1, 16));

        Assert.Equal(16, caseValues.Days);
        Assert.Equal(2560m, caseValues.BaseSalary(6200m, 0.8m));
    }
}
