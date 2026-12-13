using System.Globalization;

namespace PayrollEngine.Patterns.ExternalOracle;

/// <summary>
/// External Oracle — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the rule: 10% up to and including 1000, 20% above
        var faulty = new Engine(inclusiveLimit: false);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Engine result for 1000: {faulty.Calculate(1000m):0.##}"));

        var recorded = new Expectation(1000m, faulty.Calculate(1000m), "recorded from the engine");
        var derived = new Expectation(1000m, 1000m * 0.1m, "derived from the rule, 1000 x 10%");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Expected {recorded.Source}: {recorded.Value:0.##}, {Verdict(faulty, recorded)}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Expected {derived.Source}: {derived.Value:0.##}, {Verdict(faulty, derived)}"));

        var fixedEngine = new Engine(inclusiveLimit: true);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Fixed engine: {fixedEngine.Calculate(1000m):0.##}; " +
            $"oracle test {Verdict(fixedEngine, derived)}, recorded test {Verdict(fixedEngine, recorded)}"));
    }

    private static string Verdict(Engine engine, Expectation expectation) =>
        expectation.Verify(engine) ? "passed" : "failed";

    /// <summary>
    /// The 'SystemUnderTest': the calculation, here with a configurable boundary fault
    /// </summary>
    internal sealed class Engine(bool inclusiveLimit)
    {
        public decimal Calculate(decimal amount)
        {
            var lowerRate = inclusiveLimit ? amount <= 1000m : amount < 1000m;
            return amount * (lowerRate ? 0.1m : 0.2m);
        }
    }

    /// <summary>
    /// The 'Expectation': an expected value with the source it comes from
    /// </summary>
    internal sealed record Expectation(decimal Input, decimal Value, string Source)
    {
        public bool Verify(Engine engine) => engine.Calculate(Input) == Value;
    }
}
