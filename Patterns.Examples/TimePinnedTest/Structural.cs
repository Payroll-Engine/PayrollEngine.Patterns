using System.Globalization;

namespace PayrollEngine.Patterns.TimePinnedTest;

/// <summary>
/// Time-Pinned Test — structural code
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
        var evaluation = new DateTime(2026, 2, 1);
        var correction = new Row(12m, Start: january, Created: new DateTime(2026, 3, 10));
        DateTime[] runDates = [new(2026, 2, 1), new(2027, 3, 1)];

        TestCase[] tests =
        [
            new("Pinned times", [new Row(10m, january, Created: new DateTime(2026, 1, 5)), correction], evaluation),
            new("Evaluation time from the clock", [new Row(10m, january, Created: new DateTime(2026, 1, 5)), correction], EvaluationDate: null),
            new("Created time from the clock", [new Row(10m, january, Created: null), correction], evaluation)
        ];
        foreach (var test in tests)
        {
            var runs = runDates.Select(x =>
            {
                var actual = test.Execute(new Clock(x), period: january);
                return string.Create(CultureInfo.InvariantCulture,
                    $"run on {x:yyyy-MM-dd} {(actual == 10m ? "passed" : "failed")} ({actual})");
            });
            output.WriteLine($"{test.Name}: {string.Join(", ", runs)}");
        }
    }

    /// <summary>
    /// The 'Clock': the wall clock of the test run
    /// </summary>
    internal sealed record Clock(DateTime Now);

    /// <summary>
    /// A test data row: value, valid time and an optional transaction time
    /// </summary>
    internal sealed record Row(decimal Value, DateTime Start, DateTime? Created);

    /// <summary>
    /// The 'SystemUnderTest': resolves the value of a period as known at the evaluation time
    /// </summary>
    internal sealed class ValueStore
    {
        private readonly List<(decimal Value, DateTime Start, DateTime Created)> facts = [];

        public void Add(decimal value, DateTime start, DateTime created) => facts.Add((value, start, created));

        public decimal Resolve(DateTime period, DateTime evaluation) =>
            facts.Where(x => x.Start <= period && x.Created <= evaluation)
                .OrderBy(x => x.Created)
                .Select(x => x.Value)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'TestCase': rows and evaluation time; a missing time is taken from the clock
    /// </summary>
    internal sealed record TestCase(string Name, IReadOnlyList<Row> Rows, DateTime? EvaluationDate)
    {
        public decimal Execute(Clock clock, DateTime period)
        {
            var store = new ValueStore();
            foreach (var row in Rows)
            {
                store.Add(row.Value, row.Start, row.Created ?? clock.Now);
            }
            return store.Resolve(period, EvaluationDate ?? clock.Now);
        }
    }
}
