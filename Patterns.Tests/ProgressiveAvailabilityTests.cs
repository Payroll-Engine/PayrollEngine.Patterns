using PayrollEngine.Patterns.ProgressiveAvailability;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Progressive Availability — fields are offered and accepted only when their condition holds
/// </summary>
public class ProgressiveAvailabilityTests
{
    [Fact]
    public void Available_SequenceCondition_OpensAfterThePredecessor()
    {
        var form = Form();

        Assert.Equal(["A"], form.Available(new Dictionary<string, string>()));
        Assert.Contains("B", form.Available(new Dictionary<string, string> { ["A"] = "2" }));
    }

    [Fact]
    public void Enter_UnavailableField_IsRejectedAndNotStored()
    {
        var values = new Dictionary<string, string> { ["A"] = "2" };

        Assert.Throws<InvalidOperationException>(() => Form().Enter(values, "C", "x"));
        Assert.False(values.ContainsKey("C"));
    }

    [Fact]
    public void Available_Apprentice_ExcludesSalaryAndIncludesApprenticeship()
    {
        var available = Catalog().Available(new RealWorld.EmployeeValues { EmploymentType = "Apprentice" }).ToList();

        Assert.Contains("Apprenticeship", available);
        Assert.DoesNotContain("Salary", available);
    }

    [Fact]
    public void Available_NewEmployee_OffersTheEmploymentCaseOnly()
    {
        Assert.Equal(["Employment"], Catalog().Available(new RealWorld.EmployeeValues()));
    }

    private static Structural.Form Form() => new(
    [
        new Structural.Field("A", _ => true),
        new Structural.Field("B", x => x.ContainsKey("A")),
        new Structural.Field("C", x => x.GetValueOrDefault("A") == "1")
    ]);

    private static RealWorld.CaseCatalog Catalog() => new(
    [
        new RealWorld.Case("Employment", ["EmploymentType"], _ => true),
        new RealWorld.Case("Apprenticeship", ["ApprenticeshipEnd"], x => x.EmploymentType == "Apprentice"),
        new RealWorld.Case("Salary", ["Salary"], x => x.EmploymentType is not null and not "Apprentice")
    ]);
}
