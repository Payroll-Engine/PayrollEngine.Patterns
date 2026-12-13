using PayrollEngine.Patterns.RegulationDrivenForm;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Regulation-Driven Form — the entry form is composed from the layers of the payroll
/// </summary>
public class RegulationDrivenFormTests
{
    [Fact]
    public void Build_HigherLayer_OverridesTheFieldInPlace()
    {
        var form = new Structural.FormBuilder().Build(
        [
            new Structural.Layer("L3", Level: 2, [new("B", "Choice")]),
            new Structural.Layer("L1", Level: 1, [new("A", "Text"), new("B", "Number")])
        ]);

        Assert.Equal(["A Text", "B Choice"], form.Select(x => $"{x.Name} {x.Type}"));
    }

    [Fact]
    public void Build_FieldAddedToLayer_AppearsWithoutFormChange()
    {
        var layer = new Structural.Layer("L1", Level: 1, [new("A", "Text")]);
        var builder = new Structural.FormBuilder();
        layer.Fields.Add(new("E", "Number"));

        Assert.Equal(["A", "E"], builder.Build([layer]).Select(x => x.Name));
    }

    [Fact]
    public void Build_CountryOnlyPayroll_HasNoIndustryFields()
    {
        var country = new RealWorld.Regulation("XX", Level: 1, [new("Salary", "Money")]);
        var retail = new RealWorld.Regulation("XX.Retail", Level: 2, [new("SundayHours", "Hours")]);
        var builder = new RealWorld.CaseFormBuilder();

        Assert.Equal(["Salary"], builder.Build(new RealWorld.Payroll("Globex", [country])).Select(x => x.Name));
        Assert.Equal(["Salary", "SundayHours"], builder.Build(new RealWorld.Payroll("Acme", [country, retail])).Select(x => x.Name));
    }

    [Fact]
    public void Build_FieldsFollowTheLayerLevels()
    {
        var acme = new RealWorld.Regulation("XX.Retail.Acme", Level: 3, [new("CompanyCarValue", "Money")]);
        var retail = new RealWorld.Regulation("XX.Retail", Level: 2, [new("SundayHours", "Hours"), new("NightHours", "Hours")]);

        var form = new RealWorld.CaseFormBuilder().Build(new RealWorld.Payroll("Acme", [acme, retail]));

        Assert.Equal(["SundayHours", "NightHours", "CompanyCarValue"], form.Select(x => x.Name));
    }
}
