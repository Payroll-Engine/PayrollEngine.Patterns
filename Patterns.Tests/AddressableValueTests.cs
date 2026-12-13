using PayrollEngine.Patterns.AddressableValue;
using Xunit;

namespace PayrollEngine.Patterns.Tests;

/// <summary>
/// Addressable Value — edge cases of schema validation and projection
/// </summary>
public class AddressableValueTests
{
    [Fact]
    public void TryAppend_UndefinedField_IsRejectedAndNotStored()
    {
        var store = new Structural.ValueStore(new Structural.Schema());

        var appended = store.TryAppend(Value("S1", "A", 10m, Day(1)), out var error);

        Assert.False(appended);
        Assert.Equal("field not defined in the schema", error);
        Assert.Empty(store.Values);
    }

    [Fact]
    public void TryAppend_WrongValueType_IsRejected()
    {
        var schema = new Structural.Schema();
        schema.Define("B", typeof(string));
        var store = new Structural.ValueStore(schema);

        var appended = store.TryAppend(Value("S1", "B", 10m, Day(1)), out var error);

        Assert.False(appended);
        Assert.Equal("Decimal is not a String", error);
    }

    [Fact]
    public void Record_OtherScope_IsExcluded()
    {
        var (schema, store) = Setup();
        store.TryAppend(Value("S1", "A", 10m, Day(1)), out _);
        store.TryAppend(Value("S2", "A", 20m, Day(1)), out _);

        var record = new Structural.Projection(schema, store).Record("S1", Day(2)).ToList();

        Assert.Equal(10m, Assert.Single(record).Content);
    }

    [Fact]
    public void Record_BeforeFirstValidFrom_IsEmpty()
    {
        var (schema, store) = Setup();
        store.TryAppend(Value("S1", "A", 10m, Day(5)), out _);

        Assert.Empty(new Structural.Projection(schema, store).Record("S1", Day(4)));
    }

    [Fact]
    public void Record_SlotChange_LeavesOtherSlotUntouched()
    {
        var (schema, store) = Setup();
        store.TryAppend(Value("S1", "A", 1m, Day(1), slot: "1"), out _);
        store.TryAppend(Value("S1", "A", 2m, Day(1), slot: "2"), out _);
        store.TryAppend(Value("S1", "A", 3m, Day(3), slot: "1"), out _);

        var record = new Structural.Projection(schema, store).Record("S1", Day(4))
            .ToDictionary(x => x.Address.Slot!, x => x.Content);

        Assert.Equal(3m, record["1"]);
        Assert.Equal(2m, record["2"]);
    }

    [Fact]
    public void Record_FieldsFollowSchemaOrder()
    {
        var schema = new Structural.Schema();
        schema.Define("B", typeof(decimal));
        schema.Define("A", typeof(decimal));
        var store = new Structural.ValueStore(schema);
        store.TryAppend(Value("S1", "A", 1m, Day(1)), out _);
        store.TryAppend(Value("S1", "B", 2m, Day(1)), out _);

        var fields = new Structural.Projection(schema, store).Record("S1", Day(2)).Select(x => x.Address.Field);

        Assert.Equal(["B", "A"], fields);
    }

    [Fact]
    public void Validate_TextForDateField_IsRejected()
    {
        var schema = new RealWorld.CaseFieldSchema();
        schema.Define("Child.BirthDate", RealWorld.ValueType.Date);
        var value = new RealWorld.CaseValue(new("E1", "Child.BirthDate"), "2019-05-12", Created: Day(1), Start: Day(1));

        var valid = schema.Validate(value, out var error);

        Assert.False(valid);
        Assert.Equal("not a Date value", error);
    }

    private static (Structural.Schema Schema, Structural.ValueStore Store) Setup()
    {
        var schema = new Structural.Schema();
        schema.Define("A", typeof(decimal));
        return (schema, new Structural.ValueStore(schema));
    }

    private static Structural.Value Value(string scope, string field, object content, DateTime validFrom, string? slot = null) =>
        new(new(scope, field, slot), content, Recorded: validFrom, ValidFrom: validFrom);

    private static DateTime Day(int day) => new(2026, 1, day);
}
