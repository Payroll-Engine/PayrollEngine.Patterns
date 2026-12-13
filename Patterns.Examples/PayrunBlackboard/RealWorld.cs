using System.Globalization;

namespace PayrollEngine.Patterns.PayrunBlackboard;

/// <summary>
/// Payrun Blackboard — real-world code: an employee runtime value for the contribution category
/// and a payrun runtime value for the total employer cost
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        Employee[] employees = [new("lena.roth", 500m), new("anna.meyer", 5000m)];

        var payrun = new Payrun(sharedEmployeeRuntime: false);
        var result = payrun.Run(employees);
        foreach (var payslip in result.Payslips)
        {
            Write(output, payslip);
        }
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Payrun result TotalEmployerCost: {result.PayrunResults["TotalEmployerCost"]:N2}; " +
            $"wage type results stored: {result.Payslips.Count * 2}, runtime values stored: 0"));

        // the counterpart: one runtime for all employees
        var leaked = new Payrun(sharedEmployeeRuntime: true).Run(employees).Payslips.Last();
        output.Write("One runtime for all employees: ");
        Write(output, leaked);
    }

    private static void Write(TextWriter output, Payslip payslip) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{payslip.Employee}: category {payslip.Category}, SocialContribution {payslip.SocialContribution:N2}, " +
            $"EmployerContribution {payslip.EmployerContribution:N2}"));

    /// <summary>
    /// An employee with the monthly salary
    /// </summary>
    internal sealed record Employee(string Identifier, decimal Salary);

    /// <summary>
    /// The payslip; the category is shown for the example only and is not a wage type result
    /// </summary>
    internal sealed record Payslip(string Employee, string Category, decimal SocialContribution, decimal EmployerContribution);

    /// <summary>
    /// The payslips and the payrun results saved at the end of the payrun
    /// </summary>
    internal sealed record PayrunJobResult(IReadOnlyList<Payslip> Payslips, IReadOnlyDictionary<string, decimal> PayrunResults);

    /// <summary>
    /// The 'Blackboard': runtime values of a scope
    /// </summary>
    internal sealed class Runtime
    {
        private readonly Dictionary<string, object> values = [];

        public void SetRuntimeValue(string key, object value) => values[key] = value;

        public T GetRuntimeValue<T>(string key, T defaultValue) =>
            values.TryGetValue(key, out var value) ? (T)value : defaultValue;
    }

    /// <summary>
    /// The 'Run': a payrun runtime for the job, an employee runtime per employee;
    /// the rates and the threshold are illustrative, not statutory
    /// </summary>
    internal sealed class Payrun(bool sharedEmployeeRuntime)
    {
        private const decimal ExemptionThreshold = 1000m;

        public PayrunJobResult Run(IEnumerable<Employee> employees)
        {
            var payrunRuntime = new Runtime();
            var shared = new Runtime();
            var payslips = new List<Payslip>();
            foreach (var employee in employees)
            {
                var employeeRuntime = sharedEmployeeRuntime ? shared : new Runtime();

                // wage type 20: determines the category; posts it only for exempt employees
                if (employee.Salary <= ExemptionThreshold)
                {
                    employeeRuntime.SetRuntimeValue("Category", "Exempt");
                }

                // wage types 6000 and 6600 read the category
                var category = employeeRuntime.GetRuntimeValue("Category", "Regular");
                var social = category == "Exempt" ? 0m : employee.Salary * 0.10m;
                var employer = employee.Salary * (category == "Exempt" ? 0.30m : 0.10m);
                payslips.Add(new(employee.Identifier, category, social, employer));

                // employee end: accumulate the employer cost on the payrun runtime
                payrunRuntime.SetRuntimeValue("TotalEmployerCost",
                    payrunRuntime.GetRuntimeValue("TotalEmployerCost", 0m) + employee.Salary + employer);
            }

            // payrun end: save the runtime value as payrun result
            return new(payslips, new Dictionary<string, decimal>
            {
                ["TotalEmployerCost"] = payrunRuntime.GetRuntimeValue("TotalEmployerCost", 0m)
            });
        }
    }
}
