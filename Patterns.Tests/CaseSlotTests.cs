using PayrollEngine.Patterns.CaseSlot;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Case Slot — the slot is part of the address; slots never replace each other
/// </summary>
public class CaseSlotTests
{
    [Fact]
    public void Set_SameSlotTwice_KeepsTheLatestValue()
    {
        var store = new Structural.ValueStore();
        store.Set(new Structural.Address("X", Slot: "s1"), "a");
        store.Set(new Structural.Address("X", Slot: "s1"), "c");

        Assert.Equal("c", store.Get(new Structural.Address("X", Slot: "s1")));
        Assert.Equal(1, store.Count);
    }

    [Fact]
    public void Slots_FieldWithUnslottedValue_ListsOnlyTheSlots()
    {
        var store = new Structural.ValueStore();
        store.Set(new Structural.Address("X"), "plain");
        store.Set(new Structural.Address("X", Slot: "s2"), "b");
        store.Set(new Structural.Address("X", Slot: "s1"), "a");

        Assert.Equal(["s1", "s2"], store.Slots("X").Select(x => x.Slot));
    }

    [Fact]
    public void Get_UnknownSlot_ReturnsNothing()
    {
        var store = new Structural.ValueStore();
        store.Set(new Structural.Address("X", Slot: "s1"), "a");

        Assert.Null(store.Get(new Structural.Address("X", Slot: "s9")));
    }

    [Fact]
    public void IsEligible_BirthdayOnPeriodStart_IsNotEligible()
    {
        var allowance = new RealWorld.ChildAllowance(AmountPerChild: 200m, AgeLimit: 18);

        Assert.False(allowance.IsEligible(new DateTime(2008, 4, 1), new DateTime(2026, 4, 1)));
        Assert.True(allowance.IsEligible(new DateTime(2008, 4, 2), new DateTime(2026, 4, 1)));
    }
}
