using System.Globalization;

namespace PayrollEngine.Patterns.UntypedEav;

/// <summary>
/// Untyped EAV — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var untyped = new AttributeTable();
        untyped.Set("e1", "X", "12,5");
        untyped.Set("e1", "Y", "abc");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Untyped: X = \"12,5\" stored, read as {untyped.ReadDecimal("e1", "X")}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Untyped: Y = \"abc\" stored, read as {untyped.ReadDecimal("e1", "Y")}"));

        var schema = new Schema();
        schema.Define("X", ValueType.Decimal);
        var store = new ValueStore(schema);
        output.WriteLine($"Schema-governed: X = \"12,5\" {store.Set("e1", "X", "12,5", new DateTime(2026, 1, 1)) ?? "accepted"}");
        store.Set("e1", "X", "12.5", new DateTime(2026, 1, 1));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Schema-governed: X = 12.5 from 2026-01-01, read for 2025-12 as {store.Get("e1", "X", new DateTime(2025, 12, 1))} and for 2026-02 as {store.Get("e1", "X", new DateTime(2026, 2, 1))}"));
    }

    /// <summary>
    /// The 'AntiPattern': entity, attribute and value as text, without schema and without validity
    /// </summary>
    internal sealed class AttributeTable
    {
        private readonly Dictionary<(string Entity, string Attribute), string> rows = [];

        public void Set(string entity, string attribute, string value) => rows[(entity, attribute)] = value;

        public decimal ReadDecimal(string entity, string attribute) =>
            decimal.TryParse(rows.GetValueOrDefault((entity, attribute)), NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
                ? value
                : 0m;
    }

    /// <summary>
    /// The value types of the schema
    /// </summary>
    internal enum ValueType
    {
        Decimal
    }

    /// <summary>
    /// The schema: the value type of every field and its strict parsing
    /// </summary>
    internal sealed class Schema
    {
        private readonly Dictionary<string, ValueType> types = [];

        public void Define(string field, ValueType type) => types[field] = type;

        public bool TryParse(string field, string input, out decimal value) => types[field] switch
        {
            ValueType.Decimal => decimal.TryParse(input, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out value),
            _ => throw new NotSupportedException()
        };
    }

    /// <summary>
    /// The 'RefactoredSolution': typed values with a valid time, checked against the schema on entry
    /// </summary>
    internal sealed class ValueStore(Schema schema)
    {
        private readonly List<(string Entity, string Field, decimal Value, DateTime Start)> values = [];

        public string? Set(string entity, string field, string input, DateTime start)
        {
            if (!schema.TryParse(field, input, out var value))
            {
                return $"rejected, {field} expects a decimal";
            }
            values.Add((entity, field, value, start));
            return null;
        }

        public decimal Get(string entity, string field, DateTime date) =>
            values.Where(x => x.Entity == entity && x.Field == field && x.Start <= date)
                .OrderBy(x => x.Start)
                .Select(x => x.Value)
                .LastOrDefault();
    }
}
