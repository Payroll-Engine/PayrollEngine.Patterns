using System.Globalization;

namespace PayrollEngine.Patterns.ExternalOracle;

/// <summary>
/// External Oracle — real-world code: income tax tests against recorded, hand-derived and calculator values
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the tax table is illustrative, not statutory: the rate of the bracket applies to the whole income
        Bracket[] table = [new(3000m, 0.10m), new(6000m, 0.20m), new(null, 0.25m)];
        decimal[] incomes = [2500m, 6000m, 7000m];
        var faulty = new IncomeTaxEngine(table, inclusiveUpperLimits: false);
        var engine = string.Join(", ", incomes.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x:N2} taxed {faulty.Calculate(x):N2}")));
        output.WriteLine($"Engine: {engine}");

        var recorded = new TestSuite("Recorded from the engine", incomes.Select(x => new TestCase(x, faulty.Calculate(x), "engine result")).ToList());
        var handDerived = new TestSuite("Derived by hand from the tax table",
        [
            new(2500m, 250m, "2,500 x 10%, bracket up to and including 3,000"),
            new(6000m, 1200m, "6,000 x 20%, bracket up to and including 6,000"),
            new(7000m, 1750m, "7,000 x 25%, bracket above 6,000")
        ]);
        var calculator = new OfficialCalculator();
        var official = new TestSuite("Official calculator", incomes.Select(x => new TestCase(x, calculator.Tax(x), "calculator result")).ToList());

        foreach (var suite in new[] { recorded, handDerived, official })
        {
            output.WriteLine(suite.Report(faulty));
        }

        var corrected = new IncomeTaxEngine(table, inclusiveUpperLimits: true);
        output.WriteLine($"After the fix: hand derivation {handDerived.Passed(corrected)} of 3 passed, " +
            $"official calculator {official.Passed(corrected)} of 3 passed, recorded values {recorded.Passed(corrected)} of 3 passed");
    }

    /// <summary>
    /// A bracket of the tax table: upper limit and rate
    /// </summary>
    internal sealed record Bracket(decimal? UpperLimit, decimal Rate);

    /// <summary>
    /// The 'SystemUnderTest': the income tax wage type, here with a configurable boundary fault
    /// </summary>
    internal sealed class IncomeTaxEngine(IReadOnlyList<Bracket> table, bool inclusiveUpperLimits)
    {
        public decimal Calculate(decimal income)
        {
            var bracket = table.First(x => x.UpperLimit is not { } limit || (inclusiveUpperLimits ? income <= limit : income < limit));
            return income * bracket.Rate;
        }
    }

    /// <summary>
    /// The 'Oracle': a fictional official calculator, implemented independently of the engine
    /// </summary>
    internal sealed class OfficialCalculator
    {
        public decimal Tax(decimal income) => income switch
        {
            <= 3000m => income * 0.10m,
            <= 6000m => income * 0.20m,
            _ => income * 0.25m
        };
    }

    /// <summary>
    /// The 'Expectation': an expected value with its derivation
    /// </summary>
    internal sealed record TestCase(decimal Income, decimal Expected, string Derivation);

    /// <summary>
    /// A set of expectations from one source
    /// </summary>
    internal sealed record TestSuite(string Source, IReadOnlyList<TestCase> Cases)
    {
        public int Passed(IncomeTaxEngine engine) => Cases.Count(x => engine.Calculate(x.Income) == x.Expected);

        public string Report(IncomeTaxEngine engine)
        {
            var failures = Cases.Where(x => engine.Calculate(x.Income) != x.Expected)
                .Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Income:N2} expected {x.Expected:N2} ({x.Derivation})"));
            var details = string.Join("; ", failures);
            return details.Length == 0
                ? $"{Source}: {Passed(engine)} of {Cases.Count} passed"
                : $"{Source}: {Passed(engine)} of {Cases.Count} passed; {details}";
        }
    }
}
