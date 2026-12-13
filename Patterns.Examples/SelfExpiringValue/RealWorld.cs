using System.Globalization;

namespace PayrollEngine.Patterns.SelfExpiringValue;

/// <summary>
/// Self-Expiring Value — real-world code: a temporary acting allowance, extended to the middle of a month
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var allowance = new CaseValueHistory();
        allowance.Add(new CaseValue(300m, Start: Date(2026, 2, 1), End: Date(2026, 4, 30), Created: Date(2026, 1, 20)));
        Print(output, "Acting allowance until 2026-04-30", allowance, evaluationDate: Date(2026, 4, 19));

        // the extension is a new value with a later end; nobody has to remember to stop the payment
        allowance.Add(new CaseValue(300m, Start: Date(2026, 2, 1), End: Date(2026, 5, 15), Created: Date(2026, 4, 20)));
        Print(output, "Extended until 2026-05-15 (recorded 2026-04-20)", allowance, evaluationDate: Date(2026, 4, 30));
    }

    private static void Print(TextWriter output, string name, CaseValueHistory allowance, DateTime evaluationDate)
    {
        var months = Enumerable.Range(1, 6).Select(month =>
        {
            var period = Date(2026, month, 1);
            return string.Create(CultureInfo.InvariantCulture,
                $"{period:MMM} {allowance.MonthValue(period, evaluationDate):N2}");
        });
        output.WriteLine($"{name}: {string.Join(", ", months)}");
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'TimeValue': a monthly amount from its start until its end, with its creation date
    /// </summary>
    internal sealed record CaseValue(decimal Value, DateTime Start, DateTime? End, DateTime Created)
    {
        public bool Covers(DateTime day) => Start <= day && (End == null || day <= End);
    }

    /// <summary>
    /// The 'ValueStore': per day the newest value that covers it; the month amount is distributed by calendar days
    /// </summary>
    internal sealed class CaseValueHistory
    {
        private readonly List<CaseValue> values = [];

        public void Add(CaseValue value) => values.Add(value);

        public decimal MonthValue(DateTime period, DateTime evaluationDate)
        {
            var days = DateTime.DaysInMonth(period.Year, period.Month);
            var total = Enumerable.Range(0, days)
                .Select(offset => period.AddDays(offset))
                .Sum(day => values.Where(x => x.Created <= evaluationDate && x.Covers(day))
                    .MaxBy(x => x.Created)?.Value ?? 0m);
            return total / days;
        }
    }
}
