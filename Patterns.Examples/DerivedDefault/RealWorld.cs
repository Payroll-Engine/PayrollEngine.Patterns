using System.Globalization;

namespace PayrollEngine.Patterns.DerivedDefault;

/// <summary>
/// Derived Default — real-world code: a case build rule for the vacation days and a case relation for the tax region
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // five weeks of vacation are illustrative, not statutory
        var vacationDays = new CaseBuildRule("VacationDays", x => x.Value<decimal>("WorkingDaysPerWeek") * 5m);

        var employment = new CaseForm("Employment", [vacationDays]);
        employment.Enter("WorkingDaysPerWeek", 5m);
        Write(output, "WorkingDaysPerWeek 5", employment, "VacationDays");
        employment.Enter("WorkingDaysPerWeek", 4m);
        Write(output, "WorkingDaysPerWeek 4", employment, "VacationDays");
        employment.Enter("VacationDays", 22m);
        employment.Enter("WorkingDaysPerWeek", 3m);
        Write(output, "VacationDays entered as 22, WorkingDaysPerWeek 3", employment, "VacationDays");

        var address = new CaseForm("PrivateAddress", []);
        var taxResidence = new CaseForm("TaxResidence", []);
        var relation = new CaseRelation(address, taxResidence, sourceField: "Region", targetField: "TaxRegion");
        address.Enter("Region", "North");
        relation.Build();
        Write(output, "Case relation PrivateAddress to TaxResidence, Region North", taxResidence, "TaxRegion");
        address.Enter("Region", "South");
        relation.Build();
        Write(output, "After the move to South", taxResidence, "TaxRegion");

        // the counterpart: the default copied once, when the case is created
        var copied = new CaseForm("Employment", [vacationDays], rebuild: false);
        copied.Enter("WorkingDaysPerWeek", 5m);
        copied.Enter("WorkingDaysPerWeek", 4m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Default copied once at creation, WorkingDaysPerWeek 4: VacationDays {copied.Value<decimal>("VacationDays")}"));
    }

    private static void Write(TextWriter output, string label, CaseForm form, string field) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: {field} {form.Value<object>(field)} ({form.Source(field)})"));

    /// <summary>
    /// The 'BuildRule': the case build rule deriving the default of a case field
    /// </summary>
    internal sealed record CaseBuildRule(string Target, Func<CaseForm, object> Derive);

    /// <summary>
    /// The 'Form': the case being entered; entered values win, derived values are rebuilt on every change
    /// </summary>
    internal sealed class CaseForm(string name, IReadOnlyList<CaseBuildRule> rules, bool rebuild = true)
    {
        private readonly Dictionary<string, (object Value, string Source)> values = [];

        public string Name => name;

        public T Value<T>(string field) => (T)values[field].Value;

        public string Source(string field) => values[field].Source;

        public void Enter(string field, object value)
        {
            values[field] = (value, "entered");
            Build();
        }

        public void Derive(string field, object value)
        {
            if (!values.TryGetValue(field, out var current) || current.Source != "entered")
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
    /// The 'Relation': the case relation transferring a value from the source case to the target case
    /// </summary>
    internal sealed class CaseRelation(CaseForm source, CaseForm target, string sourceField, string targetField)
    {
        public void Build() => target.Derive(targetField, source.Value<object>(sourceField));
    }
}
