using System.Globalization;

namespace PayrollEngine.Patterns.AddressableValue;

/// <summary>
/// Addressable Value — real-world code: employee records projected from single case values
/// </summary>
public static class RealWorld
{
    private const string Employee = "E1001";

    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // case fields of the base regulation
        var schema = new CaseFieldSchema();
        schema.Define("Salary.MonthlySalary", ValueType.Money);
        schema.Define("Employment.WorkingTime", ValueType.Decimal);
        schema.Define("Address.City", ValueType.Text);
        schema.Define("Child.BirthDate", ValueType.Date);

        var store = new CaseValueStore(schema);
        // hire: recorded in December, effective January
        Add(output, store, Value("Salary.MonthlySalary", 5000m, created: Date(2025, 12, 15), start: Date(2026, 1, 1)));
        Add(output, store, Value("Employment.WorkingTime", 1.0m, created: Date(2025, 12, 15), start: Date(2026, 1, 1)));
        Add(output, store, Value("Address.City", "Zurich", created: Date(2025, 12, 15), start: Date(2026, 1, 1)));
        Add(output, store, Value("Child.BirthDate", Date(2019, 5, 12), created: Date(2025, 12, 15), start: Date(2019, 5, 12), slot: "1"));
        // reduced working time from mid-February: one value, no other field is copied
        Add(output, store, Value("Employment.WorkingTime", "80%", created: Date(2026, 2, 10), start: Date(2026, 2, 15)));
        Add(output, store, Value("Employment.WorkingTime", 0.8m, created: Date(2026, 2, 10), start: Date(2026, 2, 15)));
        // move to another city
        Add(output, store, Value("Address.City", "Basel", created: Date(2026, 2, 20), start: Date(2026, 3, 1)));
        // second child: a new slot of the same field, not a new column
        Add(output, store, Value("Child.BirthDate", Date(2026, 3, 20), created: Date(2026, 3, 25), start: Date(2026, 3, 20), slot: "2"));
        // an employer layer adds a case field: no database migration
        schema.Define("Benefit.CompanyCarPrice", ValueType.Money);
        Add(output, store, Value("Benefit.CompanyCarPrice", 45000m, created: Date(2026, 3, 28), start: Date(2026, 4, 1)));

        var projection = new EmployeeRecordProjection(schema, store);
        foreach (var date in new[] { Date(2026, 1, 31), Date(2026, 3, 31), Date(2026, 4, 30) })
        {
            output.WriteLine($"Employee {Employee} on {date:yyyy-MM-dd}");
            foreach (var value in projection.Record(Employee, date))
            {
                output.WriteLine($"  {value.Address,-26}{schema.Format(value)}");
            }
        }
        output.WriteLine($"Stored values: {store.Values.Count()}");
    }

    private static CaseValue Value(string field, object value, DateTime created, DateTime start, string? slot = null) =>
        new(new(Employee, field, slot), value, created, start);

    private static void Add(TextWriter output, CaseValueStore store, CaseValue value)
    {
        if (!store.TryAdd(value, out var error))
        {
            output.WriteLine($"Rejected {value.Address} = '{value.Value}': {error}");
        }
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    internal enum ValueType
    {
        Money,
        Decimal,
        Text,
        Date
    }

    /// <summary>
    /// The 'Address': employee, case field and optional case slot
    /// </summary>
    internal sealed record CaseValueAddress(string EmployeeId, string CaseField, string? CaseSlot = null)
    {
        public override string ToString() =>
            CaseSlot == null ? CaseField : $"{CaseField}[{CaseSlot}]";
    }

    /// <summary>
    /// The 'Value': one typed case value with its creation and start date; never modified
    /// </summary>
    internal sealed record CaseValue(CaseValueAddress Address, object Value, DateTime Created, DateTime Start);

    /// <summary>
    /// The 'Schema': case fields and their value types, defined by the regulation layers
    /// </summary>
    internal sealed class CaseFieldSchema
    {
        private readonly OrderedDictionary<string, ValueType> fields = [];

        public IEnumerable<string> Fields => fields.Keys;

        public void Define(string caseField, ValueType valueType) => fields.Add(caseField, valueType);

        public bool Validate(CaseValue value, out string? error)
        {
            if (!fields.TryGetValue(value.Address.CaseField, out var valueType))
            {
                error = "case field not defined";
                return false;
            }
            var valid = valueType switch
            {
                ValueType.Money or ValueType.Decimal => value.Value is decimal,
                ValueType.Text => value.Value is string,
                ValueType.Date => value.Value is DateTime,
                _ => false
            };
            error = valid ? null : $"not a {valueType} value";
            return valid;
        }

        public string Format(CaseValue value) =>
            (fields[value.Address.CaseField], value.Value) switch
            {
                (ValueType.Money, decimal money) => money.ToString("N2", CultureInfo.InvariantCulture),
                (ValueType.Date, DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                var (_, other) => Convert.ToString(other, CultureInfo.InvariantCulture) ?? string.Empty
            };
    }

    /// <summary>
    /// The 'ValueStore': append-only store of case values, validated at the gate
    /// </summary>
    internal sealed class CaseValueStore(CaseFieldSchema schema)
    {
        private readonly List<CaseValue> values = [];

        public IEnumerable<CaseValue> Values => values;

        public bool TryAdd(CaseValue value, out string? error)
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
    /// The 'Projection': the employee record on a date, assembled from the case values valid on that date
    /// </summary>
    internal sealed class EmployeeRecordProjection(CaseFieldSchema schema, CaseValueStore store)
    {
        public IEnumerable<CaseValue> Record(string employeeId, DateTime date) =>
            schema.Fields.SelectMany(field => store.Values
                .Where(x => x.Address.EmployeeId == employeeId && x.Address.CaseField == field && x.Start <= date)
                .GroupBy(x => x.Address)
                .Select(x => x.MaxBy(value => value.Created)!));
    }
}
