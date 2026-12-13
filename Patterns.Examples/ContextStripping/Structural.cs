using System.Globalization;

namespace PayrollEngine.Patterns.ContextStripping;

/// <summary>
/// Context Stripping — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var store = new ValueStore();
        store.Add(10m, new DateTime(2026, 1, 20));
        // a later correction of P1
        store.Add(12m, new DateTime(2026, 3, 10));
        var asOf = new DateTime(2026, 2, 1);
        var now = new DateTime(2026, 6, 30);

        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Direct query, P1 as of {asOf:yyyy-MM-dd}: X {store.ValueAsOf(asOf):0.##}"));

        var stripped = new StrippingBoundary(store, now).Query(asOf);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Stripping boundary: X {stripped:0.##}, no context returned"));

        var echoed = new EchoingBoundary(store, now, forward: false).Query(asOf);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Stripping boundary with echo: X {echoed.Value:0.##}, echoed evaluation date {echoed.EvaluationDate:yyyy-MM-dd}, {(echoed.EvaluationDate == asOf ? "match" : "mismatch detected")}"));
    }

    /// <summary>
    /// The values of P1; the value as of a date is the latest value created until then
    /// </summary>
    internal sealed class ValueStore
    {
        private readonly List<(decimal Value, DateTime Created)> values = [];

        public void Add(decimal value, DateTime created) => values.Add((value, created));

        public decimal ValueAsOf(DateTime date) =>
            values.Where(x => x.Created <= date).OrderBy(x => x.Created).Select(x => x.Value).LastOrDefault();
    }

    /// <summary>
    /// The 'AntiPattern': the boundary drops the evaluation date, evaluates as of now and returns the bare value
    /// </summary>
    internal sealed class StrippingBoundary(ValueStore store, DateTime now)
    {
        public decimal Query(DateTime evaluationDate) => store.ValueAsOf(now);
    }

    /// <summary>
    /// A value with the evaluation date it was evaluated as of
    /// </summary>
    internal sealed record Echo(decimal Value, DateTime EvaluationDate);

    /// <summary>
    /// The 'RefactoredSolution': the boundary echoes the evaluation context, so a dropped date becomes visible
    /// </summary>
    internal sealed class EchoingBoundary(ValueStore store, DateTime now, bool forward)
    {
        public Echo Query(DateTime evaluationDate)
        {
            var used = forward ? evaluationDate : now;
            return new(store.ValueAsOf(used), used);
        }
    }
}
