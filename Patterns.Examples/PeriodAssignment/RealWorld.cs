using System.Globalization;

namespace PayrollEngine.Patterns.PeriodAssignment;

/// <summary>
/// Period Assignment — real-world code: a December salary paid in January, against an annual contribution ceiling
/// </summary>
/// <remarks>The contribution rates and the ceiling are illustrative, not statutory.</remarks>
public static class RealWorld
{
    private const decimal AnnualCeiling = 70000m;

    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var rates = new RateTable();
        rates.Publish(new RateVersion(0.10m, ValidFrom: Date(2026, 1, 1)));
        rates.Publish(new RateVersion(0.11m, ValidFrom: Date(2027, 1, 1)));

        // monthly periods paid on the 5th of the following month: December 2025 to November 2026
        var history = Enumerable.Range(0, 12)
            .Select(month => Job(Date(2025, 12, 1).AddMonths(month)))
            .ToList();
        var december = Job(Date(2026, 12, 1));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{december.PeriodStart:MMMM yyyy} ({december.PeriodStart:yyyy-MM-dd}..{december.PeriodEnd:yyyy-MM-dd}), " +
            $"paid {december.PayDate:yyyy-MM-dd}, salary {december.Salary:N2}"));

        var periodEndPayroll = new Payroll(new PayCalendar(CycleAssignment.PeriodEnd), rates, AnnualCeiling);
        var payDatePayroll = new Payroll(new PayCalendar(CycleAssignment.PayDate), rates, AnnualCeiling);
        var byPeriodEnd = periodEndPayroll.Calculate(december, history);
        var byPayDate = payDatePayroll.Calculate(december, history);
        Print(output, "By period end", byPeriodEnd);
        Print(output, "By pay date", byPayDate);

        var ruleChosen = new RuleChosenDates(rates, AnnualCeiling).Calculate(december, history);
        var verdict = ruleChosen.Contribution == byPeriodEnd.Contribution || ruleChosen.Contribution == byPayDate.Contribution
            ? "matches an assignment"
            : "matches neither assignment";
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Rule-chosen dates: tax year {ruleChosen.TaxYear} by pay date, rate {ruleChosen.Rate * 100:N2}% by period start, " +
            $"contributory {ruleChosen.Base:N2}, contribution {ruleChosen.Contribution:N2}; {verdict}"));

        // the December salary is paid before the holidays: the stored pay date moves the period into the tax year 2026
        var early = december with { PayDate = Date(2026, 12, 30) };
        Print(output,
            string.Create(CultureInfo.InvariantCulture,
                $"{early.PeriodStart:MMMM yyyy} paid early on {early.PayDate:yyyy-MM-dd}, by pay date"),
            payDatePayroll.Calculate(early, history));
    }

    private static void Print(TextWriter output, string label, ContributionResult result) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: tax year {result.TaxYear}, rate {result.Rate * 100:N2}%, " +
            $"year-to-date before {result.YearToDateBefore:N2}, contributory {result.Base:N2}, " +
            $"contribution {result.Contribution:N2}"));

    private static PayrunJob Job(DateTime periodStart) =>
        new(periodStart, PayCalendar.PayDate(periodStart), Salary: 6000m);

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Assignment': the date that assigns a period to its tax year and to the regulation date
    /// </summary>
    internal enum CycleAssignment
    {
        PayDate,
        PeriodEnd
    }

    /// <summary>
    /// The 'Period': a payrun job with its monthly period, its stored pay date and the salary of the period
    /// </summary>
    internal sealed record PayrunJob(DateTime PeriodStart, DateTime PayDate, decimal Salary)
    {
        public DateTime PeriodEnd => PeriodStart.AddMonths(1).AddDays(-1);
    }

    /// <summary>
    /// The 'Version': a contribution rate, valid as a whole from its valid-from date
    /// </summary>
    internal sealed record RateVersion(decimal Rate, DateTime ValidFrom);

    /// <summary>
    /// The period result with the tax year and the rate it was calculated with
    /// </summary>
    internal sealed record ContributionResult(int TaxYear, decimal Rate, decimal YearToDateBefore, decimal Base,
        decimal Contribution);

    /// <summary>
    /// The 'Calendar': declares the cycle assignment and derives the regulation date and the tax year of a job
    /// </summary>
    internal sealed record PayCalendar(CycleAssignment Assignment)
    {
        /// <summary>
        /// The calendar pay date of a period: the 5th of the following month
        /// </summary>
        public static DateTime PayDate(DateTime periodStart) => periodStart.AddMonths(1).AddDays(4);

        public DateTime RegulationDate(PayrunJob job) =>
            Assignment == CycleAssignment.PayDate ? job.PayDate : job.PeriodEnd;

        public int TaxYear(PayrunJob job) => RegulationDate(job).Year;
    }

    /// <summary>
    /// The 'VersionedData': the contribution rates, one version per regulation date
    /// </summary>
    internal sealed class RateTable
    {
        private readonly List<RateVersion> versions = [];

        public void Publish(RateVersion version) => versions.Add(version);

        public decimal Active(DateTime regulationDate) =>
            versions.Where(x => x.ValidFrom <= regulationDate).MaxBy(x => x.ValidFrom)?.Rate ?? 0m;
    }

    /// <summary>
    /// The 'Engine': contribution up to an annual ceiling; tax year and rate both follow the regulation date
    /// </summary>
    internal sealed class Payroll(PayCalendar calendar, RateTable rates, decimal annualCeiling)
    {
        public ContributionResult Calculate(PayrunJob job, IEnumerable<PayrunJob> history)
        {
            var taxYear = calendar.TaxYear(job);
            var rate = rates.Active(calendar.RegulationDate(job));
            var yearToDateBefore = history.Where(x => calendar.TaxYear(x) == taxYear).Sum(x => x.Salary);
            return Contribution.Calculate(taxYear, rate, yearToDateBefore, job.Salary, annualCeiling);
        }
    }

    /// <summary>
    /// The counterpart: every rule chooses its own date — the tax year by the pay date, the rate by the period start
    /// </summary>
    internal sealed class RuleChosenDates(RateTable rates, decimal annualCeiling)
    {
        public ContributionResult Calculate(PayrunJob job, IEnumerable<PayrunJob> history)
        {
            var taxYear = job.PayDate.Year;
            var rate = rates.Active(job.PeriodStart);
            var yearToDateBefore = history.Where(x => x.PayDate.Year == taxYear).Sum(x => x.Salary);
            return Contribution.Calculate(taxYear, rate, yearToDateBefore, job.Salary, annualCeiling);
        }
    }

    /// <summary>
    /// The contribution rule: the salary is contributory up to the part of the annual ceiling still open
    /// </summary>
    private static class Contribution
    {
        public static ContributionResult Calculate(int taxYear, decimal rate, decimal yearToDateBefore, decimal salary,
            decimal annualCeiling)
        {
            var contributoryBase = Math.Min(yearToDateBefore + salary, annualCeiling) - Math.Min(yearToDateBefore, annualCeiling);
            return new(taxYear, rate, yearToDateBefore, contributoryBase, contributoryBase * rate);
        }
    }
}
