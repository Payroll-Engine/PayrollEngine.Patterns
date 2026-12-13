using System.Globalization;

namespace PayrollEngine.Patterns.AuditReplay;

/// <summary>
/// Audit Replay — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var period = Date(2026, 1, 1);
        var facts = new FactLog();
        facts.Append(new Fact(10m, ValidFrom: period, Recorded: Date(2026, 1, 20)));
        var rules = new RuleLog();
        rules.Append(new RuleVersion(Factor: 2m, ValidFrom: period, Recorded: Date(2025, 12, 1)));

        var engine = new Engine(facts, rules);
        var archive = new Archive();
        var evaluated = Date(2026, 1, 31);
        archive.Store(new Payslip(period, evaluated, engine.Calculate(period, evaluated)));

        // later: a data correction and a corrected rule version, both valid for the archived period
        facts.Append(new Fact(12m, ValidFrom: period, Recorded: Date(2026, 2, 10)));
        rules.Append(new RuleVersion(Factor: 3m, ValidFrom: period, Recorded: Date(2026, 2, 15)));

        var archived = archive.Get(period);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Archived payslip {period:yyyy-MM} (evaluated {archived.EvaluationTime:yyyy-MM-dd}): {archived.Result}"));

        var replay = new Replayer(engine, archive);
        Report(output, $"Audit replay as of {archived.EvaluationTime:yyyy-MM-dd}", replay.Replay(period), archived);
        Report(output, "Rerun as of today", engine.Calculate(period, Date(2026, 12, 13)), archived);
        var currentRules = new CurrentRulesEngine(facts, rules);
        Report(output, $"Replay with data as of {archived.EvaluationTime:yyyy-MM-dd} and the current rules",
            currentRules.Calculate(period, archived.EvaluationTime), archived);
    }

    private static void Report(TextWriter output, string label, decimal result, Payslip archived) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: {result}, {(result == archived.Result ? "reproduced" : "differs")}"));

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Fact': an input value from its valid-from date, with its recording time
    /// </summary>
    internal sealed record Fact(decimal Value, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The 'RuleVersion': a version of the rule, valid from a date and deployed at its recording time
    /// </summary>
    internal sealed record RuleVersion(decimal Factor, DateTime ValidFrom, DateTime Recorded);

    /// <summary>
    /// The 'Payslip': an archived result with the evaluation time it was calculated at
    /// </summary>
    internal sealed record Payslip(DateTime Period, DateTime EvaluationTime, decimal Result);

    /// <summary>
    /// The 'FactLog': append-only input values
    /// </summary>
    internal sealed class FactLog
    {
        private readonly List<Fact> facts = [];

        public void Append(Fact fact) => facts.Add(fact);

        public decimal Value(DateTime period, DateTime evaluationTime) =>
            facts.Where(x => x.ValidFrom <= period && x.Recorded <= evaluationTime)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Recorded)
                .Select(x => x.Value)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'RuleLog': append-only rule versions, resolved like facts
    /// </summary>
    internal sealed class RuleLog
    {
        private readonly List<RuleVersion> versions = [];

        public IEnumerable<RuleVersion> Versions => versions;

        public void Append(RuleVersion version) => versions.Add(version);

        public decimal Factor(DateTime period, DateTime evaluationTime) =>
            versions.Where(x => x.ValidFrom <= period && x.Recorded <= evaluationTime)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Recorded)
                .Select(x => x.Factor)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'Engine': resolves data and rules under the same evaluation time
    /// </summary>
    internal sealed class Engine(FactLog facts, RuleLog rules)
    {
        public decimal Calculate(DateTime period, DateTime evaluationTime) =>
            facts.Value(period, evaluationTime) * rules.Factor(period, evaluationTime);
    }

    /// <summary>
    /// The 'Archive': stored payslips, never overwritten by a replay
    /// </summary>
    internal sealed class Archive
    {
        private readonly List<Payslip> payslips = [];

        public int Count => payslips.Count;

        public void Store(Payslip payslip) => payslips.Add(payslip);

        public Payslip Get(DateTime period) => payslips.Last(x => x.Period == period);
    }

    /// <summary>
    /// The 'Replayer': runs the full calculation at the evaluation time of the archived payslip, without storing
    /// </summary>
    internal sealed class Replayer(Engine engine, Archive archive)
    {
        public decimal Replay(DateTime period) =>
            engine.Calculate(period, archive.Get(period).EvaluationTime);
    }

    /// <summary>
    /// The counterpart: pins the data to the evaluation time, but always uses the newest rule version
    /// </summary>
    internal sealed class CurrentRulesEngine(FactLog facts, RuleLog rules)
    {
        public decimal Calculate(DateTime period, DateTime evaluationTime) =>
            facts.Value(period, evaluationTime) * rules.Versions
                .Where(x => x.ValidFrom <= period)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Recorded)
                .Last().Factor;
    }
}
