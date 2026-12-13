namespace PayrollEngine.Patterns.WideEffectiveDatedRow;

/// <summary>
/// Wide Effective-Dated Row — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var january = new DateTime(2026, 1, 1);
        var february = new DateTime(2026, 2, 1);
        var march = new DateTime(2026, 3, 1);

        // the change of A from March is entered first, the change of B from February afterwards
        var rows = new RowTable(january, new Dictionary<string, int> { ["A"] = 1, ["B"] = 1 });
        rows.Change("A", 2, march);
        rows.Change("B", 2, february);
        var row = rows.At(march);
        output.WriteLine($"Wide row, March: A {row["A"]}, B {row["B"]}; rows {rows.RowCount}, attribute values {rows.ValueCount}");

        var values = new ValueTable();
        values.Set("A", 1, january);
        values.Set("B", 1, january);
        values.Set("A", 2, march);
        values.Set("B", 2, february);
        output.WriteLine($"Value per attribute, March: A {values.At("A", march)}, B {values.At("B", march)}; values {values.Count}");
    }

    /// <summary>
    /// The 'AntiPattern': one valid-time interval per row; a change copies the row valid at its start
    /// </summary>
    internal sealed class RowTable
    {
        private readonly List<(DateTime Start, Dictionary<string, int> Values)> rows = [];

        public RowTable(DateTime start, Dictionary<string, int> values) => rows.Add((start, values));

        public int RowCount => rows.Count;

        public int ValueCount => rows.Sum(x => x.Values.Count);

        public void Change(string attribute, int value, DateTime start)
        {
            var copy = new Dictionary<string, int>(At(start)) { [attribute] = value };
            rows.Add((start, copy));
        }

        public IReadOnlyDictionary<string, int> At(DateTime date) =>
            rows.Where(x => x.Start <= date).OrderBy(x => x.Start).Last().Values;
    }

    /// <summary>
    /// The 'RefactoredSolution': one timeline per attribute
    /// </summary>
    internal sealed class ValueTable
    {
        private readonly List<(string Attribute, int Value, DateTime Start)> values = [];

        public int Count => values.Count;

        public void Set(string attribute, int value, DateTime start) => values.Add((attribute, value, start));

        public int At(string attribute, DateTime date) =>
            values.Where(x => x.Attribute == attribute && x.Start <= date).OrderBy(x => x.Start).Last().Value;
    }
}
