using System.Globalization;

namespace PayrollEngine.Patterns.DifferenceSettlement;

/// <summary>
/// Difference Settlement — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var stored = new Dictionary<string, decimal> { ["P1"] = 10m, ["P2"] = 10m };
        var baseRule = new BaseRule(_ => 12m);

        var currentOnly = new Payrun(stored, baseRule, deltaInRetro: false);
        var deltas = currentOnly.Run(retroPeriods: ["P1", "P2"]);
        output.WriteLine($"Retro results: {string.Join(", ", currentOnly.RetroResults.Select(x =>
            string.Create(CultureInfo.InvariantCulture, $"{x.Key} {x.Value} (was {stored[x.Key]})")))}");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Delta in the current run only: {deltas.Single().Value}"));

        var alsoInRetro = new Payrun(stored, baseRule, deltaInRetro: true);
        var repeated = alsoInRetro.Run(retroPeriods: ["P1", "P2"]);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Delta also in retro runs: {string.Join(", ", repeated.Select(x =>
                string.Create(CultureInfo.InvariantCulture, $"{x.Period} {x.Value}")))}; settled {repeated.Sum(x => x.Value)}"));
    }

    /// <summary>
    /// A result of the delta rule in a run
    /// </summary>
    internal sealed record DeltaResult(string Period, decimal Value);

    /// <summary>
    /// The 'BaseRule': re-executed in every recalculated period
    /// </summary>
    internal sealed class BaseRule(Func<string, decimal> calculate)
    {
        public decimal Calculate(string period) => calculate(period);
    }

    /// <summary>
    /// The 'RetroBuffer': collects the differences of the recalculated periods within one payrun
    /// </summary>
    internal sealed class RetroBuffer
    {
        private readonly List<decimal> differences = [];

        public void Add(decimal difference) => differences.Add(difference);

        public decimal Sum() => differences.Sum();
    }

    /// <summary>
    /// The 'DeltaRule': settles the collected differences — newest minus previous value
    /// </summary>
    internal sealed class DeltaRule
    {
        public decimal Calculate(RetroBuffer buffer) => buffer.Sum();
    }

    /// <summary>
    /// The 'Payrun': recalculates the retro periods first, then the current period
    /// </summary>
    internal sealed class Payrun(IReadOnlyDictionary<string, decimal> stored, BaseRule baseRule, bool deltaInRetro)
    {
        private readonly DeltaRule deltaRule = new();

        public Dictionary<string, decimal> RetroResults { get; } = [];

        public IReadOnlyList<DeltaResult> Run(IEnumerable<string> retroPeriods)
        {
            var buffer = new RetroBuffer();
            var deltas = new List<DeltaResult>();
            foreach (var period in retroPeriods)
            {
                var recalculated = baseRule.Calculate(period);
                RetroResults[period] = recalculated;
                buffer.Add(recalculated - stored[period]);
                if (deltaInRetro)
                {
                    deltas.Add(new(period, deltaRule.Calculate(buffer)));
                }
            }
            deltas.Add(new("current", deltaRule.Calculate(buffer)));
            return deltas;
        }
    }
}
