using System.Globalization;

namespace PayrollEngine.Patterns.UntypedEav;

/// <summary>
/// Untyped EAV — real-world code: employee attributes as text compared with typed, effective-dated case fields
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var january = new DateTime(2026, 1, 1);
        var july = new DateTime(2026, 7, 1);

        var attributes = new EmployeeAttributes();
        attributes.Set("anna", "Salary", "5000");
        attributes.Set("anna", "WeeklyHours", "40h");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Attribute table: WeeklyHours \"40h\" read as {attributes.Number("anna", "WeeklyHours")}, January BaseSalary {Payslip.BaseSalary(attributes.Number("anna", "Salary"), attributes.Number("anna", "WeeklyHours")):N2}"));
        attributes.Set("anna", "WeeklyHours", "40");
        attributes.Set("anna", "Salary", "5400");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Attribute table, July raise overwrites Salary: January recalculated {Payslip.BaseSalary(attributes.Number("anna", "Salary"), attributes.Number("anna", "WeeklyHours")):N2}"));

        var caseValues = new CaseValueStore(new Dictionary<string, string> { ["Salary"] = "Money", ["WeeklyHours"] = "Decimal" });
        output.WriteLine($"Case fields: WeeklyHours \"40h\" {caseValues.Add("anna", "WeeklyHours", "40h", january) ?? "accepted"}");
        caseValues.Add("anna", "WeeklyHours", "40", january);
        caseValues.Add("anna", "Salary", "5000", january);
        caseValues.Add("anna", "Salary", "5400", july);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Case fields: January BaseSalary {Payslip.BaseSalary(caseValues.Value("anna", "Salary", january), caseValues.Value("anna", "WeeklyHours", january)):N2}, " +
            $"July BaseSalary {Payslip.BaseSalary(caseValues.Value("anna", "Salary", july), caseValues.Value("anna", "WeeklyHours", july)):N2}"));
    }

    /// <summary>
    /// The base salary by working time; the full-time hours are illustrative, not statutory
    /// </summary>
    internal static class Payslip
    {
        public static decimal BaseSalary(decimal salary, decimal weeklyHours) => salary * weeklyHours / 40m;
    }

    /// <summary>
    /// The 'AntiPattern': one text value per employee and attribute; a new value replaces the old one
    /// </summary>
    internal sealed class EmployeeAttributes
    {
        private readonly Dictionary<(string Employee, string Attribute), string> rows = [];

        public void Set(string employee, string attribute, string value) => rows[(employee, attribute)] = value;

        public decimal Number(string employee, string attribute) =>
            decimal.TryParse(rows.GetValueOrDefault((employee, attribute)), NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
                ? value
                : 0m;
    }

    /// <summary>
    /// The 'RefactoredSolution': case values typed by their case field, each with its own start
    /// </summary>
    internal sealed class CaseValueStore(IReadOnlyDictionary<string, string> valueTypes)
    {
        private readonly List<(string Employee, string Field, decimal Value, DateTime Start)> values = [];

        public string? Add(string employee, string field, string input, DateTime start)
        {
            if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
            {
                return $"rejected, {field} expects {valueTypes[field]}";
            }
            values.Add((employee, field, value, start));
            return null;
        }

        public decimal Value(string employee, string field, DateTime period) =>
            values.Where(x => x.Employee == employee && x.Field == field && x.Start <= period)
                .OrderBy(x => x.Start)
                .Select(x => x.Value)
                .LastOrDefault();
    }
}
