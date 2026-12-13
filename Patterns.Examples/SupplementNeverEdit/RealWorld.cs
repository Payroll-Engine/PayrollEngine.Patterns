using System.Globalization;

namespace PayrollEngine.Patterns.SupplementNeverEdit;

/// <summary>
/// Supplement, Never Edit — real-world code: correcting a raise after it has been paid
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var april = Date(2026, 4, 1);

        var table = new SalaryTable();
        table.Insert(Date(2026, 1, 1), 5000m);
        table.Insert(april, 5500m);
        // the raise should have been 5,400: the row is edited
        table.Update(april, 5400m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Editing: April salary {table.Salary(april):N2}, April as paid: not available, " +
            $"correction for April: not available, rows {table.Count}"));

        var history = new SalaryHistory();
        history.Add(new SalaryValue(5000m, Start: Date(2026, 1, 1), Created: Date(2025, 12, 20)));
        history.Add(new SalaryValue(5500m, Start: april, Created: Date(2026, 3, 25)));
        // the correction is a new value with the same start
        history.Add(new SalaryValue(5400m, Start: april, Created: Date(2026, 5, 10)));
        var current = history.Salary(april, evaluationDate: Date(2026, 5, 31));
        var paid = history.Salary(april, evaluationDate: Date(2026, 4, 30));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Supplementing: April salary {current:N2}, April as paid {paid:N2}, " +
            $"correction for April {current - paid:N2}, entries {history.Count}"));
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The counterpart: a salary table whose rows are updated in place
    /// </summary>
    internal sealed class SalaryTable
    {
        private readonly SortedDictionary<DateTime, decimal> rows = [];

        public int Count => rows.Count;

        public void Insert(DateTime start, decimal salary) => rows.Add(start, salary);

        public void Update(DateTime start, decimal salary) => rows[start] = salary;

        public decimal Salary(DateTime date) =>
            rows.Where(x => x.Key <= date).Select(x => x.Value).LastOrDefault();
    }

    /// <summary>
    /// The 'Entry': a salary from its start, with its creation date
    /// </summary>
    internal sealed record SalaryValue(decimal Salary, DateTime Start, DateTime Created);

    /// <summary>
    /// The 'SupplementingStore': salary values are only added; a correction is one more value
    /// </summary>
    internal sealed class SalaryHistory
    {
        private readonly List<SalaryValue> values = [];

        public int Count => values.Count;

        public void Add(SalaryValue value) => values.Add(value);

        public decimal Salary(DateTime date, DateTime evaluationDate) =>
            values.Where(x => x.Created <= evaluationDate && x.Start <= date)
                .OrderBy(x => x.Start)
                .ThenBy(x => x.Created)
                .Select(x => x.Salary)
                .LastOrDefault();
    }
}
