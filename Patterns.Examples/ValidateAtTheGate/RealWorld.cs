using System.Globalization;

namespace PayrollEngine.Patterns.ValidateAtTheGate;

/// <summary>
/// Validate at the Gate — real-world code: employment case changes validated before they are stored
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var march = new DateTime(2026, 3, 1);
        EmploymentChange[] changes =
        [
            new("anna.meyer", EntryDate: march, ExitDate: null, WeeklyHours: 42m),
            new("ben.keller", EntryDate: march, ExitDate: new DateTime(2026, 2, 15), WeeklyHours: 21m),
            new("clara.wolf", EntryDate: march, ExitDate: null, WeeklyHours: 0m)
        ];

        var store = new CaseStore(new EmploymentValidator());
        foreach (var change in changes)
        {
            output.WriteLine($"{change.Employee}: {store.Add(change) ?? "accepted"}");
        }
        Write(output, "March payrun with the gate", Payrun.Calculate(store, march));

        // the counterpart: the same changes stored without validation
        var unvalidated = new CaseStore(validator: null);
        foreach (var change in changes)
        {
            unvalidated.Add(change);
        }
        Write(output, "March payrun without the gate", Payrun.Calculate(unvalidated, march));
    }

    private static void Write(TextWriter output, string label, IEnumerable<(string Employee, decimal Salary)> results) =>
        output.WriteLine($"{label}: {string.Join(", ", results.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Employee} {x.Salary:N2}")))}");

    /// <summary>
    /// An employment case change
    /// </summary>
    internal sealed record EmploymentChange(string Employee, DateTime EntryDate, DateTime? ExitDate, decimal WeeklyHours);

    /// <summary>
    /// The 'Rule': the case validation, including rules across fields; the limits are illustrative, not statutory
    /// </summary>
    internal sealed class EmploymentValidator
    {
        private const decimal MaxWeeklyHours = 42m;

        public string? Validate(EmploymentChange change)
        {
            if (change.ExitDate < change.EntryDate)
            {
                return string.Create(CultureInfo.InvariantCulture,
                    $"rejected, ExitDate {change.ExitDate:yyyy-MM-dd} precedes EntryDate {change.EntryDate:yyyy-MM-dd}");
            }
            if (change.WeeklyHours is <= 0m or > MaxWeeklyHours)
            {
                return string.Create(CultureInfo.InvariantCulture,
                    $"rejected, WeeklyHours {change.WeeklyHours} outside 1 to {MaxWeeklyHours}");
            }
            return null;
        }
    }

    /// <summary>
    /// The 'Gate' and the 'Store': a case change is stored only when the validation passes
    /// </summary>
    internal sealed class CaseStore(EmploymentValidator? validator)
    {
        private readonly List<EmploymentChange> changes = [];

        public IReadOnlyList<EmploymentChange> Changes => changes;

        public string? Add(EmploymentChange change)
        {
            if (validator?.Validate(change) is { } error)
            {
                return error;
            }
            changes.Add(change);
            return null;
        }
    }

    /// <summary>
    /// The 'Consumer': the payrun prorates the salary by working time and days in service;
    /// the full-time salary is illustrative, not statutory
    /// </summary>
    internal static class Payrun
    {
        private const decimal FullTimeSalary = 4340m;
        private const decimal FullTimeHours = 42m;

        public static IEnumerable<(string Employee, decimal Salary)> Calculate(CaseStore store, DateTime period)
        {
            var periodEnd = period.AddMonths(1).AddDays(-1);
            var periodDays = DateTime.DaysInMonth(period.Year, period.Month);
            foreach (var change in store.Changes)
            {
                var start = change.EntryDate > period ? change.EntryDate : period;
                var end = change.ExitDate is { } exit && exit < periodEnd ? exit : periodEnd;
                var days = (end - start).Days + 1;
                yield return (change.Employee, FullTimeSalary * change.WeeklyHours / FullTimeHours * days / periodDays);
            }
        }
    }
}
