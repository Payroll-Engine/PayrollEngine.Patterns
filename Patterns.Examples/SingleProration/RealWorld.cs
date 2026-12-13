using System.Globalization;

namespace PayrollEngine.Patterns.SingleProration;

/// <summary>
/// Single Proration — real-world code: a joiner on 16 March, prorated by one calendar-day factor
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var period = new DateTime(2026, 3, 1);
        var entry = new DateTime(2026, 3, 16);
        // the amounts and the pension rate are illustrative, not statutory
        var contract = new Contract(MonthlySalary: 4650m, MonthlyMealAllowance: 310m, PensionRate: 0.05m);

        var payrun = new Payrun();
        var payslip = payrun.Calculate(contract, period, entry);
        output.WriteLine($"ProrationFactor: {payslip.Factor} calendar days");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"BaseSalary {payslip.BaseSalary:N2}, MealAllowance {payslip.MealAllowance:N2}, PensionContribution {payslip.PensionContribution:N2}"));

        // the counterparts: the derived contribution prorated again, the allowance prorated by its own working-day rule
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"PensionContribution prorated again: {payslip.Factor.Apply(payslip.PensionContribution):N2}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"MealAllowance with its own working-day factor 12/22: {new ProrationFactor(12, 22).Apply(contract.MonthlyMealAllowance):N2} instead of {payslip.MealAllowance:N2}"));
    }

    /// <summary>
    /// The monthly amounts of the employment contract
    /// </summary>
    internal sealed record Contract(decimal MonthlySalary, decimal MonthlyMealAllowance, decimal PensionRate);

    /// <summary>
    /// The 'Factor': days in service of the period days
    /// </summary>
    internal sealed record ProrationFactor(int Days, int PeriodDays)
    {
        public decimal Apply(decimal amount) => amount * Days / PeriodDays;

        public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Days}/{PeriodDays}");
    }

    /// <summary>
    /// The payslip with the factor it was prorated with
    /// </summary>
    internal sealed record Payslip(ProrationFactor Factor, decimal BaseSalary, decimal MealAllowance, decimal PensionContribution);

    /// <summary>
    /// The 'Pipeline': an early technical wage type computes the factor; monthly amounts multiply with it,
    /// amounts derived from prorated amounts do not
    /// </summary>
    internal sealed class Payrun
    {
        public Payslip Calculate(Contract contract, DateTime period, DateTime entry)
        {
            var periodDays = DateTime.DaysInMonth(period.Year, period.Month);
            var days = entry <= period ? periodDays : periodDays - entry.Day + 1;
            var factor = new ProrationFactor(days, periodDays);

            var baseSalary = factor.Apply(contract.MonthlySalary);
            var mealAllowance = factor.Apply(contract.MonthlyMealAllowance);
            var pension = baseSalary * contract.PensionRate;
            return new(factor, baseSalary, mealAllowance, pension);
        }
    }
}
