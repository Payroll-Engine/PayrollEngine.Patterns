using System.Globalization;

namespace PayrollEngine.Patterns.DoubleNegation;

/// <summary>
/// Double Negation — real-world code: income tax and social contribution in a negated Deductions collector
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        const decimal gross = 5000m;
        // the deduction amounts are illustrative, not statutory
        var twice = Payslip.Calculate(gross, incomeTax: -1000m, socialContribution: -500m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Sign set twice: IncomeTax {twice.IncomeTax:N2}, SocialContribution {twice.SocialContribution:N2}, Deductions {twice.Deductions:N2}, NetSalary {twice.NetSalary:N2}"));

        var once = Payslip.Calculate(gross, incomeTax: 1000m, socialContribution: 500m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Sign set once: IncomeTax {once.IncomeTax:N2}, SocialContribution {once.SocialContribution:N2}, Deductions {once.Deductions:N2}, NetSalary {once.NetSalary:N2}; " +
            $"difference {twice.NetSalary - once.NetSalary:N2}, twice the deductions"));
    }

    /// <summary>
    /// The payslip results
    /// </summary>
    internal sealed record PayslipResult(decimal IncomeTax, decimal SocialContribution, decimal Deductions, decimal NetSalary);

    /// <summary>
    /// The payslip: the Deductions collector is negated, NetSalary adds it to the gross
    /// </summary>
    internal static class Payslip
    {
        /// <summary>
        /// The 'AntiPattern' passes negative wage type values into the negated collector,
        /// the 'RefactoredSolution' passes positive amounts, so the sign is set in one place
        /// </summary>
        public static PayslipResult Calculate(decimal gross, decimal incomeTax, decimal socialContribution)
        {
            var deductions = -(incomeTax + socialContribution);
            return new(incomeTax, socialContribution, deductions, gross + deductions);
        }
    }
}
