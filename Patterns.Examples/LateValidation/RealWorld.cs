using System.Globalization;

namespace PayrollEngine.Patterns.LateValidation;

/// <summary>
/// Late Validation — real-world code: an invalid tax identification number found by the March payrun
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var entered = new DateTime(2026, 1, 5);
        const string taxId = "12345";

        var employee = new EmployeeCase();
        employee.SetTaxId(taxId, entered);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"TaxId \"{taxId}\" stored on {entered:yyyy-MM-dd} without validation"));

        var march = new Payrun().Calculate(employee, salary: 5000m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"March payrun: IncomeTax {(march.IncomeTax.HasValue ? "calculated" : "missing")} ({march.Issue}), NetSalary {march.NetSalary:N2} paid"));

        var rejection = new CaseChangeValidator(new EmployeeCase()).SetTaxId(taxId, entered);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Validated at the case change: TaxId \"{taxId}\" on {entered:yyyy-MM-dd} {rejection}"));
    }

    private static string? ValidateTaxId(string taxId) =>
        taxId.Length == 11 && taxId.All(char.IsAsciiDigit) ? null : "TaxId expects 11 digits";

    /// <summary>
    /// The case values of an employee
    /// </summary>
    internal sealed class EmployeeCase
    {
        public string TaxId { get; private set; } = string.Empty;

        public DateTime Entered { get; private set; }

        public void SetTaxId(string taxId, DateTime entered) => (TaxId, Entered) = (taxId, entered);
    }

    /// <summary>
    /// The result of a payrun
    /// </summary>
    internal sealed record PayrunResult(decimal? IncomeTax, decimal NetSalary, string? Issue);

    /// <summary>
    /// The 'AntiPattern': the payrun is the first to check the tax identification number and skips the tax
    /// </summary>
    internal sealed class Payrun
    {
        // the rate is illustrative, not statutory
        private const decimal TaxRate = 0.20m;

        public PayrunResult Calculate(EmployeeCase employee, decimal salary)
        {
            if (ValidateTaxId(employee.TaxId) is { } issue)
            {
                return new(IncomeTax: null, NetSalary: salary, Issue: issue);
            }
            var tax = salary * TaxRate;
            return new(IncomeTax: tax, NetSalary: salary - tax, Issue: null);
        }
    }

    /// <summary>
    /// The 'RefactoredSolution': the case change is validated before the value is stored
    /// </summary>
    internal sealed class CaseChangeValidator(EmployeeCase employee)
    {
        public string? SetTaxId(string taxId, DateTime entered)
        {
            if (ValidateTaxId(taxId) is { } issue)
            {
                return string.Create(CultureInfo.InvariantCulture, $"rejected, {issue}");
            }
            employee.SetTaxId(taxId, entered);
            return null;
        }
    }
}
