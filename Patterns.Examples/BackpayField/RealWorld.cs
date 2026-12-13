using System.Globalization;

namespace PayrollEngine.Patterns.BackpayField;

/// <summary>
/// Backpay Field — real-world code: a raise of 300 from January, entered in April, under a monthly contribution ceiling
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the ceiling and the rate are illustrative, not statutory
        var contribution = new SocialContribution(monthlyCeiling: 5000m, rate: 0.10m);
        decimal[] paidSalaries = [4800m, 4800m, 4800m];
        const decimal aprilSalary = 5100m;
        const decimal raise = 300m;

        var field = new BackpayFieldPayrun(contribution).April(paidSalaries, aprilSalary, raise);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Back pay field: April base {field.AprilBase:N2} capped at 5,000.00, contribution {field.AprilContribution:N2}, " +
            $"of which on the back pay {field.BackPayContribution:N2}; total January to April {field.Total:N2}"));

        var recalculation = new RecalculatingPayrun(contribution).April(paidSalaries, aprilSalary, raise);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Origin-period recalculation: January to March contribution {contribution.Calculate(paidSalaries[0] + raise):N2} instead of {contribution.Calculate(paidSalaries[0]):N2}, " +
            $"back pay contribution {recalculation.BackPayContribution:N2}, April contribution {recalculation.AprilContribution:N2}; total January to April {recalculation.Total:N2}"));
    }

    /// <summary>
    /// The social contribution of a month, capped at the monthly ceiling
    /// </summary>
    internal sealed class SocialContribution(decimal monthlyCeiling, decimal rate)
    {
        public decimal Calculate(decimal monthlyBase) => Math.Min(monthlyBase, monthlyCeiling) * rate;
    }

    /// <summary>
    /// The April result and the contributions of January to April
    /// </summary>
    internal sealed record AprilResult(decimal AprilBase, decimal AprilContribution, decimal BackPayContribution, decimal Total);

    /// <summary>
    /// The 'AntiPattern': the back pay is a wage type of April and meets the ceiling of April
    /// </summary>
    internal sealed class BackpayFieldPayrun(SocialContribution contribution)
    {
        public AprilResult April(IReadOnlyList<decimal> paidSalaries, decimal aprilSalary, decimal raise)
        {
            var aprilBase = aprilSalary + raise * paidSalaries.Count;
            var aprilContribution = contribution.Calculate(aprilBase);
            var backPayContribution = aprilContribution - contribution.Calculate(aprilSalary);
            return new(aprilBase, aprilContribution, backPayContribution, paidSalaries.Sum(contribution.Calculate) + aprilContribution);
        }
    }

    /// <summary>
    /// The 'RefactoredSolution': January to March are recalculated with the raise; April pays the differences
    /// </summary>
    internal sealed class RecalculatingPayrun(SocialContribution contribution)
    {
        public AprilResult April(IReadOnlyList<decimal> paidSalaries, decimal aprilSalary, decimal raise)
        {
            var backPayContribution = paidSalaries.Sum(x => contribution.Calculate(x + raise) - contribution.Calculate(x));
            var aprilContribution = contribution.Calculate(aprilSalary);
            return new(aprilSalary, aprilContribution, backPayContribution,
                paidSalaries.Sum(contribution.Calculate) + backPayContribution + aprilContribution);
        }
    }
}
