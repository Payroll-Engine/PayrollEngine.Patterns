using System.Globalization;

namespace PayrollEngine.Patterns.GlobalValueScope;

/// <summary>
/// Global Value Scope — real-world code: one salary for an employee split across two country payrolls
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var fields = new CaseFieldSchema();
        fields.Define("Salary", ValueScope.Global);
        fields.Define("EmploymentLevel", ValueScope.Division);

        var caseValues = new CaseValueStore(fields);
        caseValues.Add("lea.martin", "Salary", division: "XX", 7000m);
        caseValues.Add("lea.martin", "EmploymentLevel", division: "XX", 0.6m);
        caseValues.Add("lea.martin", "EmploymentLevel", division: "YY", 0.4m);
        Payroll[] payrolls = [new("XX", caseValues), new("YY", caseValues)];
        foreach (var payroll in payrolls)
        {
            var level = caseValues.Value("lea.martin", "EmploymentLevel", payroll.Division);
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{payroll.Division} payroll: Salary {caseValues.Value("lea.martin", "Salary", payroll.Division):N2}, " +
                $"EmploymentLevel {level * 100:0}%, BaseSalary {payroll.BaseSalary("lea.martin"):N2}"));
        }

        caseValues.Add("lea.martin", "Salary", division: "YY", 7500m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Raise to 7,500.00 entered once: XX BaseSalary {payrolls[0].BaseSalary("lea.martin"):N2}, YY BaseSalary {payrolls[1].BaseSalary("lea.martin"):N2}"));

        // the counterpart: the salary stored per division, the raise entered in XX only
        var perDivisionFields = new CaseFieldSchema();
        perDivisionFields.Define("Salary", ValueScope.Division);
        perDivisionFields.Define("EmploymentLevel", ValueScope.Division);
        var perDivision = new CaseValueStore(perDivisionFields);
        foreach (var (division, level) in new[] { ("XX", 0.6m), ("YY", 0.4m) })
        {
            perDivision.Add("lea.martin", "Salary", division, 7000m);
            perDivision.Add("lea.martin", "EmploymentLevel", division, level);
        }
        perDivision.Add("lea.martin", "Salary", division: "XX", 7500m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Salary per division, raise entered in XX only: XX BaseSalary {new Payroll("XX", perDivision).BaseSalary("lea.martin"):N2}, " +
            $"YY BaseSalary {new Payroll("YY", perDivision).BaseSalary("lea.martin"):N2}"));
    }

    /// <summary>
    /// The 'ValueScope': the value scope of a case field
    /// </summary>
    internal enum ValueScope
    {
        Division,
        Global
    }

    /// <summary>
    /// The case fields with their value scope
    /// </summary>
    internal sealed class CaseFieldSchema
    {
        private readonly Dictionary<string, ValueScope> scopes = [];

        public void Define(string field, ValueScope scope) => scopes[field] = scope;

        public ValueScope ScopeOf(string field) => scopes[field];
    }

    /// <summary>
    /// The 'ValueStore': employee case values; a global value is shared by the divisions of the employee
    /// </summary>
    internal sealed class CaseValueStore(CaseFieldSchema schema)
    {
        private readonly Dictionary<(string Employee, string Field, string? Division), decimal> values = [];

        public void Add(string employee, string field, string division, decimal value) =>
            values[Key(employee, field, division)] = value;

        public decimal Value(string employee, string field, string division) =>
            values.GetValueOrDefault(Key(employee, field, division));

        private (string, string, string?) Key(string employee, string field, string division) =>
            (employee, field, schema.ScopeOf(field) == ValueScope.Global ? null : division);
    }

    /// <summary>
    /// The 'Division': a country payroll reading the case values of its division
    /// </summary>
    internal sealed class Payroll(string division, CaseValueStore caseValues)
    {
        public string Division => division;

        public decimal BaseSalary(string employee) =>
            caseValues.Value(employee, "Salary", division) * caseValues.Value(employee, "EmploymentLevel", division);
    }
}
