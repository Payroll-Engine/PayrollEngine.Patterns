using System.Globalization;

namespace PayrollEngine.Patterns.CancellationStrategy;

/// <summary>
/// Cancellation Strategy — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        Cancel(output, "X (latest)", Resolution.Latest, new Previous());
        Cancel(output, "X (latest)", Resolution.Latest, new Reset(Default: 0m));
        Cancel(output, "X (latest)", Resolution.Latest, new Keep());
        Cancel(output, "M (sum)", Resolution.Sum, new Invert());
        Cancel(output, "Mismatch X (latest)", Resolution.Latest, new Invert());
        Cancel(output, "Mismatch M (sum)", Resolution.Sum, new Previous());
    }

    private static void Cancel(TextWriter output, string label, Resolution resolution, ICancellationStrategy strategy)
    {
        var field = new Field(resolution, strategy);
        field.Add(10m);
        var wrong = field.Add(15m);
        var compensating = field.Cancel(wrong);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label} {strategy.Name}: compensating {compensating}, value {field.Value()}"));
    }

    /// <summary>
    /// How a field resolves its values: the latest value or the sum of all values
    /// </summary>
    internal enum Resolution
    {
        Latest,
        Sum
    }

    /// <summary>
    /// The 'Strategy': derives the compensating value from the values before the cancelled one
    /// </summary>
    internal interface ICancellationStrategy
    {
        string Name { get; }

        decimal Compensate(IReadOnlyList<decimal> before, decimal cancelled);
    }

    /// <summary>
    /// A 'ConcreteStrategy': restores the value before the cancelled one
    /// </summary>
    internal sealed class Previous : ICancellationStrategy
    {
        public string Name => nameof(Previous);

        public decimal Compensate(IReadOnlyList<decimal> before, decimal cancelled) => before.LastOrDefault();
    }

    /// <summary>
    /// A 'ConcreteStrategy': resets the field to its default
    /// </summary>
    internal sealed record Reset(decimal Default) : ICancellationStrategy
    {
        public string Name => nameof(Reset);

        public decimal Compensate(IReadOnlyList<decimal> before, decimal cancelled) => Default;
    }

    /// <summary>
    /// A 'ConcreteStrategy': negates the cancelled value, so that a sum drops it
    /// </summary>
    internal sealed class Invert : ICancellationStrategy
    {
        public string Name => nameof(Invert);

        public decimal Compensate(IReadOnlyList<decimal> before, decimal cancelled) => -cancelled;
    }

    /// <summary>
    /// A 'ConcreteStrategy': keeps the cancelled value in effect
    /// </summary>
    internal sealed class Keep : ICancellationStrategy
    {
        public string Name => nameof(Keep);

        public decimal Compensate(IReadOnlyList<decimal> before, decimal cancelled) => cancelled;
    }

    /// <summary>
    /// The 'Context': a field with its resolution and its cancellation strategy; values are only appended
    /// </summary>
    internal sealed class Field(Resolution resolution, ICancellationStrategy strategy)
    {
        private readonly List<decimal> values = [];

        public int Add(decimal value)
        {
            values.Add(value);
            return values.Count - 1;
        }

        public decimal Cancel(int index)
        {
            var compensating = strategy.Compensate(values.Take(index).ToList(), values[index]);
            values.Add(compensating);
            return compensating;
        }

        public decimal Value() => resolution == Resolution.Sum ? values.Sum() : values.LastOrDefault();
    }
}
