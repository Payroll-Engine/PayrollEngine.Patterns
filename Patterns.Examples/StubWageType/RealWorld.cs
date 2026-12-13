using System.Globalization;

namespace PayrollEngine.Patterns.StubWageType;

/// <summary>
/// Stub Wage Type — real-world code: a pre-tax pension contribution whose scheme is defined by the employer
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the income tax rate is illustrative, not statutory
        var country = new CountryRegulation(
        [
            new WageType(1000, "BaseSalary", x => x.Salary, ["GrossIncome"]),
            new WageType(2100, "PensionContribution", _ => 0m, ["PreTaxDeductions", "Deductions"]),
            new WageType(4900, "TaxableIncome", x => x.Collector("GrossIncome") - x.Collector("PreTaxDeductions"), []),
            new WageType(5000, "IncomeTax", x => x.Value(4900) * 0.20m, ["Deductions"]),
            new WageType(9000, "NetSalary", x => x.Collector("GrossIncome") - x.Collector("Deductions"), [])
        ]);
        const decimal salary = 5000m;

        var countryOnly = Payrun.Run(country.Compose([]), salary);
        Write(output, "Country regulation", countryOnly, 2100);

        // the employer scheme: 5% of the base salary, deducted before tax
        var overridden = Payrun.Run(country.Compose([new WageTypeOverride(2100, x => x.Value(1000) * 0.05m)]), salary);
        Write(output, "Acme overrides the stub", overridden, 2100);

        var ownWageType = Payrun.Run(country.Compose([],
            [new WageType(6100, "AcmePension", x => x.Value(1000) * 0.05m, ["PreTaxDeductions", "Deductions"])]), salary);
        Write(output, "Acme adds wage type 6100", ownWageType, 6100);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Income tax with own wage type {ownWageType.Value(5000) - overridden.Value(5000):N2} too high: the tax ran before the contribution existed"));
    }

    private static void Write(TextWriter output, string label, PayrunResults results, int pension) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: pension {results.Value(pension):N2}, taxable income {results.Value(4900):N2}, " +
            $"income tax {results.Value(5000):N2}, net salary {results.Value(9000):N2}"));

    /// <summary>
    /// The 'WageType': the number fixes the position in the payrun, the collectors the accumulation
    /// </summary>
    internal sealed record WageType(int Number, string Name, Func<PayrunResults, decimal> Value, IReadOnlyList<string> Collectors);

    /// <summary>
    /// The 'Override': the employer regulation replaces the value of a wage type with the same number
    /// </summary>
    internal sealed record WageTypeOverride(int Number, Func<PayrunResults, decimal> Value);

    /// <summary>
    /// The 'BaseRegulation': the country regulation with the stub, composed with an employer regulation
    /// </summary>
    internal sealed class CountryRegulation(IReadOnlyList<WageType> wageTypes)
    {
        public IReadOnlyList<WageType> Compose(IEnumerable<WageTypeOverride> overrides, IEnumerable<WageType>? additions = null)
        {
            var values = overrides.ToDictionary(x => x.Number, x => x.Value);
            return wageTypes
                .Select(x => values.TryGetValue(x.Number, out var value) ? x with { Value = value } : x)
                .Concat(additions ?? [])
                .OrderBy(x => x.Number)
                .ToList();
        }
    }

    /// <summary>
    /// The wage type results and collector totals of an employee
    /// </summary>
    internal sealed class PayrunResults(decimal salary)
    {
        private readonly Dictionary<int, decimal> values = [];
        private readonly Dictionary<string, decimal> collectors = [];

        public decimal Salary => salary;

        public void Add(WageType wageType, decimal value)
        {
            values[wageType.Number] = value;
            foreach (var collector in wageType.Collectors)
            {
                collectors[collector] = Collector(collector) + value;
            }
        }

        public decimal Value(int number) => values.GetValueOrDefault(number);

        public decimal Collector(string name) => collectors.GetValueOrDefault(name);
    }

    /// <summary>
    /// The payrun: wage types in number order, collectors fed as each wage type completes
    /// </summary>
    internal static class Payrun
    {
        public static PayrunResults Run(IReadOnlyList<WageType> wageTypes, decimal salary)
        {
            var results = new PayrunResults(salary);
            foreach (var wageType in wageTypes)
            {
                results.Add(wageType, wageType.Value(results));
            }
            return results;
        }
    }
}
