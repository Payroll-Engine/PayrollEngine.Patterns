using System.Globalization;

namespace PayrollEngine.Patterns.DoubleProration;

/// <summary>
/// Double Proration — real-world code: a joiner on 2026-01-16 with an employment level of 80%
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
        var joined = new DateTime(2026, 1, 16);
        const decimal salary = 6200m;
        const decimal employmentLevel = 0.8m;

        var naive = new ProratingCaseValues(january, joined);
        var proratedSalary = naive.Salary(salary);
        var proratedLevel = naive.EmploymentLevel(employmentLevel);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Every value prorated: Salary {proratedSalary:N2} x level {proratedLevel:0.0000} = {proratedSalary * proratedLevel:N2}"));

        var semantic = new SemanticCaseValues(january, joined);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Salary prorated once: {salary:N2} x {employmentLevel:0.00} x {semantic.Days}/{semantic.PeriodDays} = {semantic.BaseSalary(salary, employmentLevel):N2}"));
    }

    /// <summary>
    /// The 'AntiPattern': the case value reader prorates every value of the partial month,
    /// and the wage type multiplies the prorated values
    /// </summary>
    internal sealed class ProratingCaseValues(DateTime period, DateTime start)
    {
        private readonly decimal factor = (decimal)(DateTime.DaysInMonth(period.Year, period.Month) - start.Day + 1) /
                                          DateTime.DaysInMonth(period.Year, period.Month);

        public decimal Salary(decimal monthly) => monthly * factor;

        public decimal EmploymentLevel(decimal level) => level * factor;
    }

    /// <summary>
    /// The 'RefactoredSolution': the salary is a period value and is prorated once,
    /// the employment level is a moment value and is read as it is
    /// </summary>
    internal sealed class SemanticCaseValues(DateTime period, DateTime start)
    {
        public int PeriodDays { get; } = DateTime.DaysInMonth(period.Year, period.Month);

        public int Days => PeriodDays - start.Day + 1;

        public decimal BaseSalary(decimal monthly, decimal level) => monthly * level * Days / PeriodDays;
    }
}
