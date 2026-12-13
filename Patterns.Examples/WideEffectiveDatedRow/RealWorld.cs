using System.Globalization;

namespace PayrollEngine.Patterns.WideEffectiveDatedRow;

/// <summary>
/// Wide Effective-Dated Row — real-world code: a scheduled raise and a later department change of one employee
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
        var march = new DateTime(2026, 3, 1);
        var april = new DateTime(2026, 4, 1);

        // in January, HR schedules the raise from April; in February, it enters the move to Sales from March
        var history = new EmployeeHistory(new EmployeeRow(january, Salary: 5000m, Department: "Finance"));
        history.Change(april, x => x with { Salary = 5400m });
        history.Change(march, x => x with { Department = "Sales" });
        var row = history.At(april);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Wide employee row, April: Salary {row.Salary:N2}, Department {row.Department}; rows {history.RowCount}, attribute values {history.RowCount * 2}"));

        var caseValues = new CaseValueStore();
        caseValues.Add("Salary", "5000", january);
        caseValues.Add("Department", "Finance", january);
        caseValues.Add("Salary", "5400", april);
        caseValues.Add("Department", "Sales", march);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Case value per field, April: Salary {decimal.Parse(caseValues.At("Salary", april), CultureInfo.InvariantCulture):N2}, Department {caseValues.At("Department", april)}; values {caseValues.Count}"));
    }

    /// <summary>
    /// An effective-dated employee row with all attributes
    /// </summary>
    internal sealed record EmployeeRow(DateTime Start, decimal Salary, string Department);

    /// <summary>
    /// The 'AntiPattern': every change copies the row valid at its start
    /// </summary>
    internal sealed class EmployeeHistory(EmployeeRow first)
    {
        private readonly List<EmployeeRow> rows = [first];

        public int RowCount => rows.Count;

        public void Change(DateTime start, Func<EmployeeRow, EmployeeRow> change) =>
            rows.Add(change(At(start)) with { Start = start });

        public EmployeeRow At(DateTime date) => rows.Where(x => x.Start <= date).OrderBy(x => x.Start).Last();
    }

    /// <summary>
    /// The 'RefactoredSolution': one case value per field, each with its own start
    /// </summary>
    internal sealed class CaseValueStore
    {
        private readonly List<(string Field, string Value, DateTime Start)> values = [];

        public int Count => values.Count;

        public void Add(string field, string value, DateTime start) => values.Add((field, value, start));

        public string At(string field, DateTime date) =>
            values.Where(x => x.Field == field && x.Start <= date).OrderBy(x => x.Start).Last().Value;
    }
}
