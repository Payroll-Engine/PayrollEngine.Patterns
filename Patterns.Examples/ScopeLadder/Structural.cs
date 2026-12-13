using System.Globalization;

namespace PayrollEngine.Patterns.ScopeLadder;

/// <summary>
/// Scope Ladder — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var schema = new Schema();
        schema.Define("Rate", Scope.National);
        schema.Define("Factor", Scope.Company);
        schema.Define("Amount", Scope.Employee);

        var ladder = new ValueStore(schema);
        ladder.Set("Rate", Scope.National, "N1", 0.1m);
        ladder.Set("Factor", Scope.Company, "C1", 2m);
        ladder.Set("Factor", Scope.Company, "C2", 3m);
        ladder.Set("Amount", Scope.Employee, "e1", 100m);
        ladder.Set("Amount", Scope.Employee, "e2", 200m);
        ladder.Set("Amount", Scope.Employee, "e3", 100m);

        Owner[] owners = [new("e1", "C1", "N1"), new("e2", "C1", "N1"), new("e3", "C2", "N1")];
        Write(output, "Ladder", owners, ladder.Resolve);

        ladder.Set("Rate", Scope.National, "N1", 0.2m);
        Write(output, "Rate updated once on level National", owners, ladder.Resolve);

        // the counterpart: the rate copied to every employee, the update missed e3
        var copies = new Dictionary<string, decimal> { ["e1"] = 0.2m, ["e2"] = 0.2m, ["e3"] = 0.1m };
        Write(output, "Rate copied per employee, update missed e3", owners,
            (field, owner) => field == "Rate" ? copies[owner.Employee] : ladder.Resolve(field, owner));

        try
        {
            ladder.Set("Factor", Scope.Employee, "e1", 4m);
        }
        catch (InvalidOperationException exception)
        {
            output.WriteLine($"Factor set for e1: rejected, {exception.Message}");
        }
    }

    private static void Write(TextWriter output, string label, IEnumerable<Owner> owners, Func<string, Owner, decimal> resolve)
    {
        var results = owners.Select(owner => string.Create(CultureInfo.InvariantCulture,
            $"{owner.Employee} {resolve("Amount", owner) * resolve("Factor", owner) * resolve("Rate", owner):0.##}"));
        output.WriteLine($"{label}: {string.Join(", ", results)}");
    }

    /// <summary>
    /// The 'Scope': the rungs of the ladder, from the widest to the narrowest
    /// </summary>
    internal enum Scope
    {
        Global,
        National,
        Company,
        Employee
    }

    /// <summary>
    /// The 'Owner': the employee with the company and the country it belongs to
    /// </summary>
    internal sealed record Owner(string Employee, string Company, string Country)
    {
        public string For(Scope scope) => scope switch
        {
            Scope.Global => "Global",
            Scope.National => Country,
            Scope.Company => Company,
            _ => Employee
        };
    }

    /// <summary>
    /// The 'Schema': declares the one scope of every field
    /// </summary>
    internal sealed class Schema
    {
        private readonly Dictionary<string, Scope> scopes = [];

        public void Define(string field, Scope scope) => scopes[field] = scope;

        public Scope ScopeOf(string field) => scopes[field];
    }

    /// <summary>
    /// The 'ValueStore': stores a value only on the scope of its field and resolves it from there
    /// </summary>
    internal sealed class ValueStore(Schema schema)
    {
        private readonly Dictionary<(string Field, string Owner), decimal> values = [];

        public void Set(string field, Scope scope, string owner, decimal value)
        {
            if (scope != schema.ScopeOf(field))
            {
                throw new InvalidOperationException($"{field} lives on level {schema.ScopeOf(field)}");
            }
            values[(field, owner)] = value;
        }

        public decimal Resolve(string field, Owner owner) =>
            values.GetValueOrDefault((field, owner.For(schema.ScopeOf(field))));
    }
}
