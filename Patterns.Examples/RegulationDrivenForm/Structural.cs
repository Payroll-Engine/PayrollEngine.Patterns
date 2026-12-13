namespace PayrollEngine.Patterns.RegulationDrivenForm;

/// <summary>
/// Regulation-Driven Form — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var l1 = new Layer("L1", Level: 1, [new("A", "Text"), new("B", "Number")]);
        var l2 = new Layer("L2", Level: 2, [new("C", "Date")]);
        var l3 = new Layer("L3", Level: 2, [new("B", "Choice"), new("D", "Number")]);
        var builder = new FormBuilder();
        Write(output, "Form P1 (L1, L2)", builder.Build([l1, l2]));
        Write(output, "Form P2 (L1, L3)", builder.Build([l1, l3]));

        // the counterpart: a screen built by hand for P1
        var screen = new HandBuiltScreen(["A", "B", "C"]);
        l2.Fields.Add(new("E", "Number"));
        output.WriteLine($"L2 adds E: form P1 {Names(builder.Build([l1, l2]))}; hand-built screen for P1 {string.Join(", ", screen.Fields)}");
    }

    private static void Write(TextWriter output, string label, IEnumerable<FieldDefinition> fields) =>
        output.WriteLine($"{label}: {string.Join(", ", fields.Select(x => $"{x.Name} {x.Type}"))}");

    private static string Names(IEnumerable<FieldDefinition> fields) => string.Join(", ", fields.Select(x => x.Name));

    /// <summary>
    /// The 'FieldDefinition': a field declared by a layer
    /// </summary>
    internal sealed record FieldDefinition(string Name, string Type);

    /// <summary>
    /// The 'Layer': a rule set contributing field definitions on its level
    /// </summary>
    internal sealed record Layer(string Name, int Level, List<FieldDefinition> Fields);

    /// <summary>
    /// The 'FormBuilder': composes the form from the layers; a higher level overrides a field of the same name
    /// </summary>
    internal sealed class FormBuilder
    {
        public IReadOnlyList<FieldDefinition> Build(IEnumerable<Layer> layers)
        {
            var fields = new List<FieldDefinition>();
            foreach (var field in layers.OrderBy(x => x.Level).SelectMany(x => x.Fields))
            {
                var index = fields.FindIndex(x => x.Name == field.Name);
                if (index >= 0)
                {
                    fields[index] = field;
                }
                else
                {
                    fields.Add(field);
                }
            }
            return fields;
        }
    }

    /// <summary>
    /// The counterpart: a screen with a fixed list of fields
    /// </summary>
    internal sealed class HandBuiltScreen(IReadOnlyList<string> fields)
    {
        public IReadOnlyList<string> Fields => fields;
    }
}
