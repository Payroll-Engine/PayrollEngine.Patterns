using System.Globalization;

namespace PayrollEngine.Patterns.DeleteAsUndo;

/// <summary>
/// Delete as Undo — real-world code: a salary typo paid in January, then removed or cancelled
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var paidOn = new DateTime(2026, 1, 31);
        var typoEntered = new DateTime(2026, 1, 10);

        var deleted = SalaryHistory();
        var paid = deleted.SalaryAsOf(paidOn);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"January paid: BaseSalary {paid:N2} (typo for 5,000.00)"));

        deleted.DeleteCaseChange(typoEntered);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Typo deleted: January reproduced {deleted.SalaryAsOf(paidOn):N2} instead of {paid:N2} paid; history entries {deleted.Count}"));

        var cancelled = SalaryHistory();
        cancelled.CancelCaseChange(typoEntered, cancelledOn: new DateTime(2026, 2, 3));
        var reproduced = cancelled.SalaryAsOf(paidOn);
        var recalculated = cancelled.SalaryAsOf(new DateTime(2026, 2, 28));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Typo cancelled: January reproduced {reproduced:N2}, recalculated {recalculated:N2}, difference {recalculated - reproduced:N2}; history entries {cancelled.Count}"));
    }

    private static CaseChangeHistory SalaryHistory()
    {
        var history = new CaseChangeHistory();
        history.AddCaseChange(5000m, new DateTime(2025, 12, 15));
        history.AddCaseChange(50000m, new DateTime(2026, 1, 10));
        return history;
    }

    /// <summary>
    /// The case changes of the January salary of one employee
    /// </summary>
    internal sealed class CaseChangeHistory
    {
        private readonly List<(decimal Salary, DateTime Created)> changes = [];

        public int Count => changes.Count;

        public void AddCaseChange(decimal salary, DateTime created) => changes.Add((salary, created));

        public decimal SalaryAsOf(DateTime evaluationDate) =>
            changes.Where(x => x.Created <= evaluationDate).OrderBy(x => x.Created).Select(x => x.Salary).LastOrDefault();

        /// <summary>
        /// The 'AntiPattern': the case change with the typo is deleted
        /// </summary>
        public void DeleteCaseChange(DateTime created) => changes.RemoveAll(x => x.Created == created);

        /// <summary>
        /// The 'RefactoredSolution': a cancellation case change restores the previous value
        /// </summary>
        public void CancelCaseChange(DateTime created, DateTime cancelledOn) =>
            AddCaseChange(SalaryAsOf(created.AddTicks(-1)), cancelledOn);
    }
}
