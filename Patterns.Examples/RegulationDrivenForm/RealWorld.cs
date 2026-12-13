namespace PayrollEngine.Patterns.RegulationDrivenForm;

/// <summary>
/// Regulation-Driven Form — real-world code: the employee entry form of three payrolls, composed from their regulation layers
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var country = new Regulation("XX", Level: 1, [new("Salary", "Money"), new("TaxClass", "Standard|Reduced")]);
        var retail = new Regulation("XX.Retail", Level: 2, [new("SundayHours", "Hours")]);
        var acme = new Regulation("XX.Retail.Acme", Level: 3, [new("CompanyCarValue", "Money")]);
        var otherCountry = new Regulation("YY", Level: 1, [new("Salary", "Money"), new("ChurchMember", "Boolean")]);
        Payroll[] payrolls =
        [
            new("Acme", [country, retail, acme]),
            new("Globex", [country]),
            new("Initech", [otherCountry])
        ];

        var builder = new CaseFormBuilder();
        foreach (var payroll in payrolls)
        {
            var form = builder.Build(payroll);
            output.WriteLine($"{payroll.Name} ({string.Join(", ", payroll.Regulations.Select(x => x.Name))}): " +
                $"{string.Join(", ", form.Select(x => $"{x.Name} [{x.ValueType}]"))}");
        }

        // the counterpart: an entry screen built by hand for Acme
        var acmeScreen = new EntryScreen(["Salary", "TaxClass", "SundayHours", "CompanyCarValue"]);
        retail.CaseFields.Add(new("NightHours", "Hours"));
        output.WriteLine($"XX.Retail adds NightHours: Acme form {string.Join(", ", builder.Build(payrolls[0]).Select(x => x.Name))}; " +
            $"hand-built Acme screen {string.Join(", ", acmeScreen.Fields)}");
    }

    /// <summary>
    /// The 'FieldDefinition': a case field with its value type or choices
    /// </summary>
    internal sealed record CaseField(string Name, string ValueType);

    /// <summary>
    /// The 'Layer': a regulation with its level in the payroll
    /// </summary>
    internal sealed record Regulation(string Name, int Level, List<CaseField> CaseFields);

    /// <summary>
    /// A payroll and the regulations of its layers
    /// </summary>
    internal sealed record Payroll(string Name, IReadOnlyList<Regulation> Regulations);

    /// <summary>
    /// The 'FormBuilder': derives the entry form from the composed case fields of the payroll
    /// </summary>
    internal sealed class CaseFormBuilder
    {
        public IReadOnlyList<CaseField> Build(Payroll payroll)
        {
            var fields = new List<CaseField>();
            foreach (var field in payroll.Regulations.OrderBy(x => x.Level).SelectMany(x => x.CaseFields))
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
    /// The counterpart: an entry screen per employer with a fixed list of fields
    /// </summary>
    internal sealed class EntryScreen(IReadOnlyList<string> fields)
    {
        public IReadOnlyList<string> Fields => fields;
    }
}
