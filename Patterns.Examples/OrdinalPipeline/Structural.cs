using System.Globalization;

namespace PayrollEngine.Patterns.OrdinalPipeline;

/// <summary>
/// Ordinal Pipeline — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // registered in any order; the number decides the execution order
        var pipeline = new Pipeline(
        [
            new Step(30, x => x.Result(10) + x.Result(20)),
            new Step(10, _ => 5m),
            new Step(20, x => x.Result(10) * 2)
        ]);
        output.WriteLine($"Execution order: {string.Join(", ", pipeline.Order)}");
        var results = pipeline.Run();
        var values = results.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Key} = {x.Value}"));
        output.WriteLine($"Results: {string.Join(", ", values)}");

        try
        {
            new Pipeline([new Step(10, _ => 5m), new Step(15, x => x.Result(20)), new Step(20, _ => 1m)]).Run();
        }
        catch (InvalidOperationException exception)
        {
            output.WriteLine($"Step 15 reading 20: rejected, {exception.Message}");
        }
    }

    /// <summary>
    /// The 'Step': a calculation identified by its number
    /// </summary>
    internal sealed record Step(int Number, Func<View, decimal> Calculate);

    /// <summary>
    /// The 'View': the results visible to a step — those of lower numbers only
    /// </summary>
    internal sealed class View(int current, IReadOnlyDictionary<int, decimal> results)
    {
        public decimal Result(int number) =>
            number < current && results.TryGetValue(number, out var value)
                ? value
                : throw new InvalidOperationException($"step {current} reads {number}, which has not run before {current}");
    }

    /// <summary>
    /// The 'Pipeline': runs the steps in ascending number order
    /// </summary>
    internal sealed class Pipeline(IEnumerable<Step> steps)
    {
        private readonly List<Step> ordered = steps.OrderBy(x => x.Number).ToList();

        public IEnumerable<int> Order => ordered.Select(x => x.Number);

        public SortedDictionary<int, decimal> Run()
        {
            var results = new SortedDictionary<int, decimal>();
            foreach (var step in ordered)
            {
                results[step.Number] = step.Calculate(new View(step.Number, results));
            }
            return results;
        }
    }
}
