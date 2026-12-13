using System.Globalization;

namespace PayrollEngine.Patterns.PeriodGuard;

/// <summary>
/// Period Guard — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var tables = new Tables();
        tables.Add(2026, rate: 0.1m);
        Subject[] subjects = [new("e1", 100m), new("e2", 200m)];

        Write(output, "Run 2026", new BatchRun(tables, guard: null).Execute(2026, subjects));
        Write(output, "Run 2027 without guard", new BatchRun(tables, guard: null).Execute(2027, subjects));
        Write(output, "Run 2027 with guard", new BatchRun(tables, new TableGuard()).Execute(2027, subjects));
    }

    private static void Write(TextWriter output, string label, RunResult result) =>
        output.WriteLine(result.Aborted is { } reason
            ? $"{label}: aborted before any calculation, {reason}"
            : $"{label}: {string.Join(", ", result.Results.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Key} {x.Value:0.##}")))}");

    /// <summary>
    /// A subject of the run with its input
    /// </summary>
    internal sealed record Subject(string Name, decimal Input);

    /// <summary>
    /// The result of a run: the results per subject, or the reason of the abort
    /// </summary>
    internal sealed record RunResult(IReadOnlyDictionary<string, decimal> Results, string? Aborted = null);

    /// <summary>
    /// The 'RunContext': the tables of each year; a missing year reads as zero
    /// </summary>
    internal sealed class Tables
    {
        private readonly Dictionary<int, decimal> rates = [];

        public void Add(int year, decimal rate) => rates[year] = rate;

        public bool Has(int year) => rates.ContainsKey(year);

        public decimal Rate(int year) => rates.GetValueOrDefault(year);
    }

    /// <summary>
    /// The 'Guard': checks the run context, not the subjects
    /// </summary>
    internal sealed class TableGuard
    {
        public string? Check(Tables tables, int year) => tables.Has(year) ? null : $"no table for {year}";
    }

    /// <summary>
    /// The 'Run': asks the guard first; a violation stops the run before the first subject
    /// </summary>
    internal sealed class BatchRun(Tables tables, TableGuard? guard)
    {
        public RunResult Execute(int year, IEnumerable<Subject> subjects)
        {
            if (guard?.Check(tables, year) is { } reason)
            {
                return new(new Dictionary<string, decimal>(), reason);
            }
            return new(subjects.ToDictionary(x => x.Name, x => x.Input * tables.Rate(year)));
        }
    }
}
