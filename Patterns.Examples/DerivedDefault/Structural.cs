using System.Globalization;

namespace PayrollEngine.Patterns.DerivedDefault;

/// <summary>
/// Derived Default — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var form = new Form([new BuildRule("B", x => x.Value("A") * 2)]);
        form.Enter("A", 5m);
        Write(output, "A = 5", form);
        form.Enter("A", 7m);
        Write(output, "A = 7", form);
        form.Enter("B", 12m);
        form.Enter("A", 8m);
        Write(output, "B = 12, A = 8", form);

        var source = new Form([]);
        source.Enter("A", 5m);
        var target = new Form([]);
        new Relation("A", "A").Build(source, target);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Relation S to T: T.A {target.Value("A")} ({target.Source("A")})"));

        // the counterpart: the default copied once, when the field is first filled
        var copied = new Form([new BuildRule("B", x => x.Value("A") * 2)], rebuild: false);
        copied.Enter("A", 5m);
        copied.Enter("A", 7m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Default copied once, A = 7: B {copied.Value("B")}"));
    }

    private static void Write(TextWriter output, string label, Form form) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{label}: B {form.Value("B")} ({form.Source("B")})"));

    /// <summary>
    /// The 'BuildRule': derives the default of a target field from other fields
    /// </summary>
    internal sealed record BuildRule(string Target, Func<Form, decimal> Derive);

    /// <summary>
    /// The 'Form': entered values win; derived values are rebuilt whenever an input changes
    /// </summary>
    internal sealed class Form(IReadOnlyList<BuildRule> rules, bool rebuild = true)
    {
        private readonly Dictionary<string, (decimal Value, string Source)> values = [];

        public decimal Value(string field) => values.GetValueOrDefault(field).Value;

        public string Source(string field) => values.GetValueOrDefault(field).Source;

        public void Enter(string field, decimal value)
        {
            values[field] = (value, "entered");
            Build();
        }

        public void Derive(string field, decimal value)
        {
            if (Source(field) != "entered")
            {
                values[field] = (value, "derived");
            }
        }

        private void Build()
        {
            foreach (var rule in rules.Where(x => rebuild || !values.ContainsKey(x.Target)))
            {
                Derive(rule.Target, rule.Derive(this));
            }
        }
    }

    /// <summary>
    /// The 'Relation': transfers a value from a source form to a target form
    /// </summary>
    internal sealed class Relation(string sourceField, string targetField)
    {
        public void Build(Form source, Form target) => target.Derive(targetField, source.Value(sourceField));
    }
}
