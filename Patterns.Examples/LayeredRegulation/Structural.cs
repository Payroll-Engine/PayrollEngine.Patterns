using System.Globalization;

namespace PayrollEngine.Patterns.LayeredRegulation;

/// <summary>
/// Layered Regulation — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var payroll = new Payroll(
        [
            new Layer("Base", Level: 1, new Dictionary<string, Func<Context, decimal?>>
            {
                ["A"] = _ => 10m,
                ["B"] = _ => 20m
            }),
            new Layer("Middle", Level: 2, new Dictionary<string, Func<Context, decimal?>>
            {
                ["C"] = _ => 5m
            }),
            // the top layer replaces B for variant x and delegates to the lower layers otherwise
            new Layer("Top", Level: 3, new Dictionary<string, Func<Context, decimal?>>
            {
                ["B"] = context => context.Variant == "x" ? 25m : null
            })
        ]);

        foreach (var variant in new[] { "x", "y" })
        {
            var context = new Context(variant);
            var values = payroll.Keys.Select(key =>
            {
                var (value, source) = payroll.Evaluate(key, context);
                return string.Create(CultureInfo.InvariantCulture, $"{key} {value} ({source})");
            });
            output.WriteLine($"Variant {variant}: {string.Join(", ", values)}");
        }
    }

    /// <summary>
    /// The evaluation context
    /// </summary>
    internal sealed record Context(string Variant);

    /// <summary>
    /// The 'Layer': rules by override key; a rule returning null delegates to the layer below
    /// </summary>
    internal sealed record Layer(string Name, int Level, IReadOnlyDictionary<string, Func<Context, decimal?>> Rules);

    /// <summary>
    /// The 'Payroll': composes the layers — a higher layer adds keys or replaces a key of a lower layer
    /// </summary>
    internal sealed class Payroll(IEnumerable<Layer> layers)
    {
        private readonly List<Layer> topDown = layers.OrderByDescending(x => x.Level).ToList();

        public IEnumerable<string> Keys =>
            topDown.SelectMany(x => x.Rules.Keys).Distinct().Order(StringComparer.Ordinal);

        public (decimal? Value, string? Source) Evaluate(string key, Context context)
        {
            foreach (var layer in topDown)
            {
                if (layer.Rules.TryGetValue(key, out var rule) && rule(context) is { } value)
                {
                    return (value, layer.Name);
                }
            }
            return (null, null);
        }
    }
}
