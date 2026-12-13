using System.Globalization;

namespace PayrollEngine.Patterns.TritemporalEventSourcing;

/// <summary>
/// Tritemporal Event Sourcing — real-world code: five payroll questions, one calculation path
/// </summary>
/// <remarks>The contribution rates are illustrative, not statutory.</remarks>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var store = new TimeCube();
        store.AddSalary(new CaseValue(5000m, Start: Date(2026, 2, 1), Created: Date(2026, 1, 15)));
        // retroactive correction: recorded in May, effective April
        store.AddSalary(new CaseValue(5500m, Start: Date(2026, 4, 1), Created: Date(2026, 5, 20)));
        // planned raise: recorded in September, effective December
        store.AddSalary(new CaseValue(6000m, Start: Date(2026, 12, 1), Created: Date(2026, 9, 10)));
        store.AddRate(new RateVersion(0.10m, ValidFrom: Date(2026, 1, 1), Created: Date(2025, 12, 1)));
        store.AddRate(new RateVersion(0.12m, ValidFrom: Date(2026, 7, 1), Created: Date(2026, 6, 1)));

        var engine = new CalculationEngine(store);
        var today = Date(2026, 9, 15);

        Print(output, "Current September", engine.Calculate(Date(2026, 9, 1), today));
        var asPaid = engine.Calculate(Date(2026, 4, 1), Date(2026, 4, 30));
        Print(output, "April payslip as calculated", asPaid);
        var asKnown = engine.Calculate(Date(2026, 4, 1), today);
        Print(output, "April as known today", asKnown,
            string.Create(CultureInfo.InvariantCulture, $", retro correction {asKnown.Contribution - asPaid.Contribution:N2}"));
        Print(output, "September as predicted in February", engine.Calculate(Date(2026, 9, 1), Date(2026, 2, 28)));
        Print(output, "Forecast December", engine.Calculate(Date(2026, 12, 1), Date(2026, 12, 31)));
    }

    private static void Print(TextWriter output, string question, ContributionResult result, string suffix = "") =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{question} (evaluation {result.EvaluationDate:yyyy-MM-dd}): " +
            $"{result.Salary:N2} x {result.Rate * 100:N2}% = {result.Contribution:N2}{suffix}"));

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Event' of the lifecycle data: a salary from its start, with its creation date
    /// </summary>
    internal sealed record CaseValue(decimal Value, DateTime Start, DateTime Created);

    /// <summary>
    /// The 'Event' of the rule data: a rate version from its valid-from date, with its creation date
    /// </summary>
    internal sealed record RateVersion(decimal Rate, DateTime ValidFrom, DateTime Created);

    /// <summary>
    /// The result with the coordinates it was calculated for
    /// </summary>
    internal sealed record ContributionResult(DateTime Period, DateTime EvaluationDate, decimal Salary, decimal Rate,
        decimal Contribution);

    /// <summary>
    /// The 'EventLog': lifecycle data and rule data, both resolved under the same coordinates
    /// </summary>
    internal sealed class TimeCube
    {
        private readonly List<CaseValue> salaries = [];
        private readonly List<RateVersion> rates = [];

        public void AddSalary(CaseValue value) => salaries.Add(value);

        public void AddRate(RateVersion version) => rates.Add(version);

        public decimal Salary(DateTime period, DateTime evaluationDate) =>
            salaries.Where(x => x.Created <= evaluationDate && x.Start <= period)
                .OrderBy(x => x.Start)
                .ThenBy(x => x.Created)
                .Select(x => x.Value)
                .LastOrDefault();

        public decimal Rate(DateTime period, DateTime evaluationDate) =>
            rates.Where(x => x.Created <= evaluationDate && x.ValidFrom <= period)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Created)
                .Select(x => x.Rate)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'Engine': the formula knows nothing about time; the coordinates constrain every lookup
    /// </summary>
    internal sealed class CalculationEngine(TimeCube store)
    {
        public ContributionResult Calculate(DateTime period, DateTime evaluationDate)
        {
            var salary = store.Salary(period, evaluationDate);
            var rate = store.Rate(period, evaluationDate);
            return new(period, evaluationDate, salary, rate, salary * rate);
        }
    }
}
