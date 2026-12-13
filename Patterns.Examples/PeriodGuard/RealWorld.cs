using System.Globalization;

namespace PayrollEngine.Patterns.PeriodGuard;

/// <summary>
/// Period Guard — real-world code: a payrun start check for the data regulation of the payroll year
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the rates are illustrative, not statutory
        var lookups = new LookupStore();
        lookups.Set("IncomeTaxRate", 2026, 0.20m);
        lookups.Set("ContributionRate", 2026, 0.10m);
        Employee[] employees = [new("anna.meyer", 5000m), new("ben.keller", 4000m)];
        var january = new DateTime(2027, 1, 1);
        var guard = new PayrunStartGuard(["IncomeTaxRate", "ContributionRate"]);

        Write(output, $"{january:yyyy-MM} without guard", new PayrunJob(lookups, guard: null).Run(january, employees));
        Write(output, $"{january:yyyy-MM} with guard", new PayrunJob(lookups, guard).Run(january, employees));

        lookups.Set("IncomeTaxRate", 2027, 0.20m);
        lookups.Set("ContributionRate", 2027, 0.10m);
        Write(output, $"{january:yyyy-MM} after the 2027 data import", new PayrunJob(lookups, guard).Run(january, employees));
    }

    private static void Write(TextWriter output, string label, JobResult result)
    {
        if (result.AbortReason != null)
        {
            output.WriteLine($"{label}: job aborted before the first employee, {result.AbortReason}");
            return;
        }
        var payslips = result.Payslips.Select(x => string.Create(CultureInfo.InvariantCulture,
            $"{x.Employee} net {x.Net:N2} (tax {x.IncomeTax:N2}, contribution {x.Contribution:N2})"));
        output.WriteLine($"{label}: {string.Join(", ", payslips)}");
    }

    /// <summary>
    /// An employee with the monthly salary
    /// </summary>
    internal sealed record Employee(string Identifier, decimal Salary);

    /// <summary>
    /// The payslip of an employee
    /// </summary>
    internal sealed record Payslip(string Employee, decimal Gross, decimal IncomeTax, decimal Contribution)
    {
        public decimal Net => Gross - IncomeTax - Contribution;
    }

    /// <summary>
    /// The result of a payrun job: the payslips, or the abort reason
    /// </summary>
    internal sealed record JobResult(IReadOnlyList<Payslip> Payslips, string? AbortReason = null);

    /// <summary>
    /// The 'RunContext': lookup values by name and year; a missing value reads as zero
    /// </summary>
    internal sealed class LookupStore
    {
        private readonly Dictionary<(string Lookup, int Year), decimal> values = [];

        public void Set(string lookup, int year, decimal value) => values[(lookup, year)] = value;

        public bool Has(string lookup, int year) => values.ContainsKey((lookup, year));

        public decimal Value(string lookup, int year) => values.GetValueOrDefault((lookup, year));
    }

    /// <summary>
    /// The 'Guard': the payrun start check — every lookup the regulation needs exists for the payroll year
    /// </summary>
    internal sealed class PayrunStartGuard(IReadOnlyList<string> requiredLookups)
    {
        public string? Check(LookupStore lookups, DateTime period)
        {
            var missing = requiredLookups.Where(x => !lookups.Has(x, period.Year)).ToList();
            return missing.Count == 0 ? null : $"missing {string.Join(", ", missing.Select(x => $"{x} {period.Year}"))}";
        }
    }

    /// <summary>
    /// The 'Run': the payrun job runs the start guard, then calculates every employee
    /// </summary>
    internal sealed class PayrunJob(LookupStore lookups, PayrunStartGuard? guard)
    {
        public JobResult Run(DateTime period, IEnumerable<Employee> employees)
        {
            if (guard?.Check(lookups, period) is { } reason)
            {
                return new([], reason);
            }
            return new(employees.Select(x => new Payslip(x.Identifier, x.Salary,
                IncomeTax: x.Salary * lookups.Value("IncomeTaxRate", period.Year),
                Contribution: x.Salary * lookups.Value("ContributionRate", period.Year))).ToList());
        }
    }
}
