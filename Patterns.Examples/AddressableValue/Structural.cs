using System.Globalization;

namespace PayrollEngine.Patterns.AddressableValue;

/// <summary>
/// Addressable Value — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var schema = new Schema();
        schema.Define("A", typeof(decimal));
        schema.Define("B", typeof(string));

        var store = new ValueStore(schema);
        Append(output, store, new Value(new("S1", "A"), 10m, Recorded: Day(1), ValidFrom: Day(1)));
        Append(output, store, new Value(new("S1", "B"), "x", Recorded: Day(1), ValidFrom: Day(1)));
        Append(output, store, new Value(new("S1", "A"), 12m, Recorded: Day(3), ValidFrom: Day(3)));
        Append(output, store, new Value(new("S1", "B", Slot: "2"), "y", Recorded: Day(4), ValidFrom: Day(4)));
        Append(output, store, new Value(new("S1", "C"), 5m, Recorded: Day(5), ValidFrom: Day(5)));

        // extending the schema leaves the stored values untouched
        schema.Define("C", typeof(decimal));
        Append(output, store, new Value(new("S1", "C"), 5m, Recorded: Day(5), ValidFrom: Day(5)));

        var projection = new Projection(schema, store);
        foreach (var day in new[] { 2, 4, 6 })
        {
            var record = projection.Record("S1", Day(day));
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"Record S1 {Day(day):yyyy-MM-dd}: {string.Join(", ", record.Select(x => $"{x.Address}={x.Content}"))}"));
        }
        output.WriteLine($"Stored values: {store.Values.Count()}");
    }

    private static void Append(TextWriter output, ValueStore store, Value value)
    {
        if (!store.TryAppend(value, out var error))
        {
            output.WriteLine($"Rejected {value.Address}: {error}");
        }
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The 'Address': scope, field and optional slot
    /// </summary>
    internal sealed record Address(string Scope, string Field, string? Slot = null)
    {
        public override string ToString() =>
            Slot == null ? Field : $"{Field}[{Slot}]";
    }

    /// <summary>
    /// The 'Value': one typed value with its own coordinates; never modified
    /// </summary>
    internal sealed record Value(Address Address, object Content, DateTime Recorded, DateTime ValidFrom);

    /// <summary>
    /// The 'Schema': the fields and their value types; extended without touching stored values
    /// </summary>
    internal sealed class Schema
    {
        private readonly OrderedDictionary<string, Type> fields = [];

        public IEnumerable<string> Fields => fields.Keys;

        public void Define(string field, Type type) => fields.Add(field, type);

        public bool Validate(Value value, out string? error)
        {
            if (!fields.TryGetValue(value.Address.Field, out var type))
            {
                error = "field not defined in the schema";
                return false;
            }
            error = value.Content.GetType() == type ? null : $"{value.Content.GetType().Name} is not a {type.Name}";
            return error == null;
        }
    }

    /// <summary>
    /// The 'ValueStore': append-only store of addressable values, validated against the schema
    /// </summary>
    internal sealed class ValueStore(Schema schema)
    {
        private readonly List<Value> values = [];

        public IEnumerable<Value> Values => values;

        public bool TryAppend(Value value, out string? error)
        {
            if (!schema.Validate(value, out error))
            {
                return false;
            }
            values.Add(value);
            return true;
        }
    }

    /// <summary>
    /// The 'Projection': assembles a record from the values valid on a date
    /// </summary>
    internal sealed class Projection(Schema schema, ValueStore store)
    {
        public IEnumerable<Value> Record(string scope, DateTime date) =>
            schema.Fields.SelectMany(field => store.Values
                .Where(x => x.Address.Scope == scope && x.Address.Field == field && x.ValidFrom <= date)
                .GroupBy(x => x.Address)
                .Select(x => x.MaxBy(value => value.Recorded)!));
    }
}
