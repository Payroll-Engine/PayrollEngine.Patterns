namespace PayrollEngine.Patterns.ProgressiveAvailability;

/// <summary>
/// Progressive Availability — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var form = new Form(
        [
            new Field("A", _ => true),
            // sequence: B follows A
            new Field("B", x => x.ContainsKey("A")),
            // exclusion: C and D depend on different values of A
            new Field("C", x => x.GetValueOrDefault("A") == "1"),
            // inclusion: D requires B
            new Field("D", x => x.GetValueOrDefault("A") == "2" && x.GetValueOrDefault("B") == "yes")
        ]);

        Write(output, "No input", form, []);
        Write(output, "A = 1", form, new() { ["A"] = "1" });
        Write(output, "A = 2", form, new() { ["A"] = "2" });
        Write(output, "A = 2, B = yes", form, new() { ["A"] = "2", ["B"] = "yes" });
        output.WriteLine($"Flat form: {string.Join(", ", form.Fields.Select(x => x.Name))}");

        try
        {
            form.Enter(new() { ["A"] = "2" }, "C", "x");
        }
        catch (InvalidOperationException exception)
        {
            output.WriteLine($"Entering C with A = 2: rejected, {exception.Message}");
        }
    }

    private static void Write(TextWriter output, string label, Form form, Dictionary<string, string> values) =>
        output.WriteLine($"{label}: {string.Join(", ", form.Available(values))}");

    /// <summary>
    /// The 'Field': an input with its availability condition over the values entered so far
    /// </summary>
    internal sealed record Field(string Name, Func<IReadOnlyDictionary<string, string>, bool> Available);

    /// <summary>
    /// The 'Form': offers and accepts the available fields only
    /// </summary>
    internal sealed class Form(IReadOnlyList<Field> fields)
    {
        public IReadOnlyList<Field> Fields => fields;

        public IEnumerable<string> Available(IReadOnlyDictionary<string, string> values) =>
            fields.Where(x => x.Available(values)).Select(x => x.Name);

        public void Enter(Dictionary<string, string> values, string field, string value)
        {
            if (!Available(values).Contains(field))
            {
                throw new InvalidOperationException($"{field} is not available");
            }
            values[field] = value;
        }
    }
}
