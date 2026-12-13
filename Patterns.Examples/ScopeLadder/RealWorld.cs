using System.Globalization;

namespace PayrollEngine.Patterns.ScopeLadder;

/// <summary>
/// Scope Ladder — real-world code: statutory, employer and employee values on their case types
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var caseFields = new CaseFieldSchema();
        caseFields.Define("SocialRate", CaseType.National);
        caseFields.Define("PensionRate", CaseType.Company);
        caseFields.Define("Salary", CaseType.Employee);

        // the rates are illustrative, not statutory
        var caseValues = new CaseValueStore(caseFields);
        var january = Month(1);
        caseValues.Add(new CaseValue("SocialRate", CaseType.National, "XX", 0.08m, january));
        caseValues.Add(new CaseValue("PensionRate", CaseType.Company, "Acme", 0.05m, january));
        caseValues.Add(new CaseValue("PensionRate", CaseType.Company, "Globex", 0.04m, january));
        caseValues.Add(new CaseValue("Salary", CaseType.Employee, "anna.meyer", 5000m, january));
        caseValues.Add(new CaseValue("Salary", CaseType.Employee, "ben.keller", 4000m, january));
        caseValues.Add(new CaseValue("Salary", CaseType.Employee, "clara.vogt", 4500m, january));

        Employee[] employees =
        [
            new("anna.meyer", Company: "Acme", Country: "XX"),
            new("ben.keller", Company: "Acme", Country: "XX"),
            new("clara.vogt", Company: "Globex", Country: "XX")
        ];
        var calculation = new ContributionCalculation(caseValues);
        Write(output, "June", employees, employee => calculation.Calculate(employee, Month(6)));

        caseValues.Add(new CaseValue("SocialRate", CaseType.National, "XX", 0.085m, Month(7)));
        Write(output, "July, social rate updated once on the national level", employees,
            employee => calculation.Calculate(employee, Month(7)));

        // ReSharper disable once CommentTypo
        // the counterpart: the social rate stored per employee, the July update missed clara.vogt
        var copied = employees.Last();
        var (_, pension) = calculation.Calculate(copied, Month(7));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"July, social rate copied per employee, {copied.Identifier} missed: {caseValues.Value("Salary", copied, Month(7)) * 0.08m:N2} + {pension:N2}"));

        try
        {
            caseValues.Add(new CaseValue("PensionRate", CaseType.Employee, "ben.keller", 0.06m, Month(7)));
        }
        catch (InvalidOperationException exception)
        {
            output.WriteLine($"Pension rate entered for ben.keller: rejected, {exception.Message}");
        }
    }

    private static void Write(TextWriter output, string label, IEnumerable<Employee> employees,
        Func<Employee, (decimal Social, decimal Pension)> calculate)
    {
        var results = employees.Select(employee =>
        {
            var (social, pension) = calculate(employee);
            return string.Create(CultureInfo.InvariantCulture, $"{employee.Identifier} {social:N2} + {pension:N2}");
        });
        output.WriteLine($"{label}: {string.Join(", ", results)}");
    }

    private static DateTime Month(int month) => new(2026, month, 1);

    /// <summary>
    /// The 'Scope': the case types, from the widest to the narrowest
    /// </summary>
    internal enum CaseType
    {
        Global,
        National,
        Company,
        Employee
    }

    /// <summary>
    /// The 'Owner': the employee with its company and country
    /// </summary>
    internal sealed record Employee(string Identifier, string Company, string Country)
    {
        public string For(CaseType caseType) => caseType switch
        {
            CaseType.Global => "Global",
            CaseType.National => Country,
            CaseType.Company => Company,
            _ => Identifier
        };
    }

    /// <summary>
    /// A case value of a case type and its owner, valid from its start
    /// </summary>
    internal sealed record CaseValue(string Field, CaseType CaseType, string Owner, decimal Value, DateTime Start);

    /// <summary>
    /// The 'Schema': the case type of every case field
    /// </summary>
    internal sealed class CaseFieldSchema
    {
        private readonly Dictionary<string, CaseType> caseTypes = [];

        public void Define(string field, CaseType caseType) => caseTypes[field] = caseType;

        public CaseType CaseTypeOf(string field) => caseTypes[field];
    }

    /// <summary>
    /// The 'ValueStore': accepts a case value only on the case type of its field
    /// </summary>
    internal sealed class CaseValueStore(CaseFieldSchema schema)
    {
        private readonly List<CaseValue> values = [];

        public void Add(CaseValue value)
        {
            var caseType = schema.CaseTypeOf(value.Field);
            if (value.CaseType != caseType)
            {
                throw new InvalidOperationException($"{value.Field} lives on the {caseType} level");
            }
            values.Add(value);
        }

        public decimal Value(string field, Employee employee, DateTime period)
        {
            var owner = employee.For(schema.CaseTypeOf(field));
            return values.Where(x => x.Field == field && x.Owner == owner && x.Start <= period)
                .OrderBy(x => x.Start)
                .Select(x => x.Value)
                .LastOrDefault();
        }
    }

    /// <summary>
    /// The calculation: reads every value from the level it lives on
    /// </summary>
    internal sealed class ContributionCalculation(CaseValueStore caseValues)
    {
        public (decimal Social, decimal Pension) Calculate(Employee employee, DateTime period)
        {
            var salary = caseValues.Value("Salary", employee, period);
            return (salary * caseValues.Value("SocialRate", employee, period),
                salary * caseValues.Value("PensionRate", employee, period));
        }
    }
}
