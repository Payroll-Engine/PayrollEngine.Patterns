using System.Globalization;

namespace PayrollEngine.Patterns.AuditReplay;

/// <summary>
/// Audit Replay — real-world code: an auditor reproduces an archived March payslip in December
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var caseValues = new CaseValueLog();
        caseValues.Add(new CaseValue("Salary", 5000m, Start: Date(2026, 1, 1), Created: Date(2025, 12, 15)));
        // the contribution rate is illustrative, not statutory
        var lookups = new LookupLog();
        lookups.Add(new LookupValue("ContributionRate", 0.08m, ValidFrom: Date(2026, 1, 1), Created: Date(2025, 12, 1)));

        var payrun = new Payrun(caseValues, lookups);
        var archive = new PayslipArchive();
        var march = Date(2026, 3, 1);
        archive.Store(payrun.Calculate(march, evaluationDate: Date(2026, 3, 31)).Payslip);

        // after the March payroll: a retroactive salary correction and a corrected data regulation
        caseValues.Add(new CaseValue("Salary", 5200m, Start: march, Created: Date(2026, 4, 10)));
        lookups.Add(new LookupValue("ContributionRate", 0.085m, ValidFrom: Date(2026, 1, 1), Created: Date(2026, 5, 4)));

        var audit = new PayslipReplay(payrun, archive);
        var replay = audit.Replay(march);
        Write(output, $"Archived payslip {march:yyyy-MM} (evaluated {replay.Archived.EvaluationDate:yyyy-MM-dd})", replay.Archived);
        Write(output, $"Replay as of {replay.Archived.EvaluationDate:yyyy-MM-dd}", replay.Replayed,
            replay.Reproduced ? "reproduced" : "differs");

        var today = Date(2026, 12, 13);
        var rerun = payrun.Calculate(march, today).Payslip;
        Write(output, $"Rerun as of {today:yyyy-MM-dd}", rerun,
            rerun.SameAmounts(replay.Archived) ? "reproduced" : "differs from the archived payslip");

        output.WriteLine("Difference explained by: " + string.Join(", ", audit.Explain(march, today).Select(x =>
            string.Create(CultureInfo.InvariantCulture,
                $"{x.Name} {x.Before:#,##0.00##} -> {x.After:#,##0.00##} (recorded {x.Recorded:yyyy-MM-dd})"))));
    }

    private static void Write(TextWriter output, string label, Payslip payslip, string? verdict = null)
    {
        var suffix = verdict == null ? string.Empty : $", {verdict}";
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: gross {payslip.Gross:N2}, contribution {payslip.Contribution:N2}, net {payslip.Net:N2}{suffix}"));
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Fact': an employee case value from its start, with its creation date
    /// </summary>
    internal sealed record CaseValue(string Field, decimal Value, DateTime Start, DateTime Created);

    /// <summary>
    /// The 'RuleVersion': a lookup value of the data regulation, valid from a date and created at a date
    /// </summary>
    internal sealed record LookupValue(string Key, decimal Value, DateTime ValidFrom, DateTime Created);

    /// <summary>
    /// The 'Payslip': archived amounts with the evaluation date of their calculation
    /// </summary>
    internal sealed record Payslip(DateTime Period, DateTime EvaluationDate, decimal Gross, decimal Contribution)
    {
        public decimal Net => Gross - Contribution;

        public bool SameAmounts(Payslip other) => Gross == other.Gross && Contribution == other.Contribution;
    }

    /// <summary>
    /// An input the payrun used, with the recording time of its source
    /// </summary>
    internal sealed record PayrunInput(string Name, decimal Value, DateTime Recorded);

    /// <summary>
    /// The payslip together with the inputs it was calculated from
    /// </summary>
    internal sealed record PayrunResult(Payslip Payslip, IReadOnlyList<PayrunInput> Inputs);

    /// <summary>
    /// A changed input between two evaluation dates
    /// </summary>
    internal sealed record InputChange(string Name, decimal Before, decimal After, DateTime Recorded);

    /// <summary>
    /// The verdict of a replay
    /// </summary>
    internal sealed record ReplayResult(Payslip Archived, Payslip Replayed)
    {
        public bool Reproduced => Replayed.SameAmounts(Archived);
    }

    /// <summary>
    /// The 'FactLog': append-only case values
    /// </summary>
    internal sealed class CaseValueLog
    {
        private readonly List<CaseValue> values = [];

        public void Add(CaseValue value) => values.Add(value);

        public CaseValue Value(string field, DateTime period, DateTime evaluationDate) =>
            values.Where(x => x.Field == field && x.Start <= period && x.Created <= evaluationDate)
                .OrderBy(x => x.Start)
                .ThenBy(x => x.Created)
                .Last();
    }

    /// <summary>
    /// The 'RuleLog': append-only lookup values of the data regulation
    /// </summary>
    internal sealed class LookupLog
    {
        private readonly List<LookupValue> values = [];

        public void Add(LookupValue value) => values.Add(value);

        public LookupValue Value(string key, DateTime regulationDate, DateTime evaluationDate) =>
            values.Where(x => x.Key == key && x.ValidFrom <= regulationDate && x.Created <= evaluationDate)
                .OrderBy(x => x.ValidFrom)
                .ThenBy(x => x.Created)
                .Last();
    }

    /// <summary>
    /// The 'Engine': resolves case values and lookup values under the same evaluation date
    /// and reports the inputs it used
    /// </summary>
    internal sealed class Payrun(CaseValueLog caseValues, LookupLog lookups)
    {
        public PayrunResult Calculate(DateTime period, DateTime evaluationDate)
        {
            var salary = caseValues.Value("Salary", period, evaluationDate);
            var rate = lookups.Value("ContributionRate", period.AddMonths(1).AddDays(-1), evaluationDate);
            var payslip = new Payslip(period, evaluationDate, salary.Value, salary.Value * rate.Value);
            return new(payslip,
            [
                new PayrunInput("Salary", salary.Value, salary.Created),
                new PayrunInput("ContributionRate", rate.Value, rate.Created)
            ]);
        }
    }

    /// <summary>
    /// The 'Archive': payslips as they were issued, never overwritten by a replay
    /// </summary>
    internal sealed class PayslipArchive
    {
        private readonly List<Payslip> payslips = [];

        public int Count => payslips.Count;

        public void Store(Payslip payslip) => payslips.Add(payslip);

        public Payslip Get(DateTime period) => payslips.Last(x => x.Period == period);
    }

    /// <summary>
    /// The 'Replayer': reproduces an archived payslip and explains a later difference by its inputs
    /// </summary>
    internal sealed class PayslipReplay(Payrun payrun, PayslipArchive archive)
    {
        public ReplayResult Replay(DateTime period)
        {
            var archived = archive.Get(period);
            return new(archived, payrun.Calculate(period, archived.EvaluationDate).Payslip);
        }

        public IReadOnlyList<InputChange> Explain(DateTime period, DateTime evaluationDate)
        {
            var archived = archive.Get(period);
            var before = payrun.Calculate(period, archived.EvaluationDate).Inputs;
            var after = payrun.Calculate(period, evaluationDate).Inputs;
            return before.Zip(after)
                .Where(x => x.First.Value != x.Second.Value)
                .Select(x => new InputChange(x.First.Name, x.First.Value, x.Second.Value, x.Second.Recorded))
                .ToList();
        }
    }
}
