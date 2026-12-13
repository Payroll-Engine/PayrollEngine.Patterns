using PayrollEngine.Patterns.DerivedDefault;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Derived Default — defaults are derived and rebuilt on every change until the user enters a value
/// </summary>
public class DerivedDefaultTests
{
    [Fact]
    public void Enter_InputChanges_RebuildsTheDerivedValue()
    {
        var form = new Structural.Form([new Structural.BuildRule("B", x => x.Value("A") * 2)]);
        form.Enter("A", 5m);
        form.Enter("A", 7m);

        Assert.Equal(14m, form.Value("B"));
        Assert.Equal("derived", form.Source("B"));
    }

    [Fact]
    public void Enter_EnteredValue_IsNotOverwrittenByTheRule()
    {
        var form = new Structural.Form([new Structural.BuildRule("B", x => x.Value("A") * 2)]);
        form.Enter("B", 12m);
        form.Enter("A", 8m);

        Assert.Equal(12m, form.Value("B"));
    }

    [Fact]
    public void Build_CaseRelation_FollowsTheSourceCase()
    {
        var address = new RealWorld.CaseForm("PrivateAddress", []);
        var taxResidence = new RealWorld.CaseForm("TaxResidence", []);
        var relation = new RealWorld.CaseRelation(address, taxResidence, sourceField: "Region", targetField: "TaxRegion");
        address.Enter("Region", "North");
        relation.Build();
        address.Enter("Region", "South");
        relation.Build();

        Assert.Equal("South", taxResidence.Value<string>("TaxRegion"));
    }

    [Fact]
    public void Enter_DefaultCopiedOnce_GoesStale()
    {
        var form = new RealWorld.CaseForm("Employment",
            [new RealWorld.CaseBuildRule("VacationDays", x => x.Value<decimal>("WorkingDaysPerWeek") * 5m)], rebuild: false);
        form.Enter("WorkingDaysPerWeek", 5m);
        form.Enter("WorkingDaysPerWeek", 4m);

        Assert.Equal(25m, form.Value<decimal>("VacationDays"));
    }
}
