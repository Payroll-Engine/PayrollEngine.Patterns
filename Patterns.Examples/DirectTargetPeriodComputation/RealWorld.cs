using System.Globalization;

namespace PayrollEngine.Patterns.DirectTargetPeriodComputation;

/// <summary>
/// Direct Target-Period Computation — real-world code: a December forecast against an annual contribution ceiling
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var log = new CaseValueLog();
        log.Add(new CaseValue(5000m, Start: Date(2027, 1, 1), Created: Date(2026, 11, 20)));
        // planned raise: visible only inside the forecast scenario
        log.Add(new CaseValue(6000m, Start: Date(2027, 7, 1), Created: Date(2026, 12, 10), Scenario: "Raise2027"));

        var rule = new ContributionRule(AnnualCeiling: 63000m, Rate: 0.10m);
        var today = Date(2026, 12, 13);
        var december = Date(2027, 12, 1);

        Forecast(output, log, rule, new ForecastContext(december, today, Scenario: null));
        Forecast(output, log, rule, new ForecastContext(december, today, Scenario: "Raise2027"));

        var replay = new SequentialReplay(log, rule);
        var replayed = replay.Calculate(new ForecastContext(december, today, Scenario: "Raise2027"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Same forecast by sequential replay: contribution {replayed:N2}, period calculations {replay.Calculations}"));
    }

    private static void Forecast(TextWriter output, CaseValueLog log, ContributionRule rule, ForecastContext context)
    {
        var forecast = new DirectForecast(log, rule);
        var result = forecast.Calculate(context);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Forecast {context.Period:yyyy-MM} {context.Scenario ?? "production"}: salary {result.Salary:N2}, " +
            $"year-to-date before {result.YearToDateBefore:N2}, contributory base {result.Base:N2}, " +
            $"contribution {result.Contribution:N2}, period calculations {forecast.Calculations}"));
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The 'Fact': a monthly salary from its start, optionally tagged with a forecast scenario
    /// </summary>
    internal sealed record CaseValue(decimal Value, DateTime Start, DateTime Created, string? Scenario = null);

    /// <summary>
    /// The 'TargetContext': target period, evaluation date and optional scenario
    /// </summary>
    internal sealed record ForecastContext(DateTime Period, DateTime EvaluationDate, string? Scenario);

    /// <summary>
    /// The period result of the contribution rule
    /// </summary>
    internal sealed record ContributionResult(decimal Salary, decimal YearToDateBefore, decimal Base, decimal Contribution);

    /// <summary>
    /// The 'EventLog': salary values; scenario values override production values only inside their scenario
    /// </summary>
    internal sealed class CaseValueLog
    {
        private readonly List<CaseValue> values = [];

        public void Add(CaseValue value) => values.Add(value);

        public decimal Salary(DateTime period, ForecastContext context) =>
            values.Where(x => (x.Scenario == null || x.Scenario == context.Scenario) &&
                              x.Created <= context.EvaluationDate && x.Start <= period)
                .OrderBy(x => x.Scenario != null)
                .ThenBy(x => x.Start)
                .ThenBy(x => x.Created)
                .Select(x => x.Value)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'Rule': contribution on the salary up to an annual ceiling
    /// </summary>
    internal sealed record ContributionRule(decimal AnnualCeiling, decimal Rate)
    {
        public ContributionResult Calculate(decimal salary, decimal yearToDateBefore)
        {
            var contributoryBase = Math.Min(yearToDateBefore + salary, AnnualCeiling) - Math.Min(yearToDateBefore, AnnualCeiling);
            return new(salary, yearToDateBefore, contributoryBase, contributoryBase * Rate);
        }
    }

    /// <summary>
    /// The 'SequentialEngine': runs every month of the year to carry the year-to-date salary forward
    /// </summary>
    internal sealed class SequentialReplay(CaseValueLog log, ContributionRule rule)
    {
        public int Calculations { get; private set; }

        public decimal Calculate(ForecastContext context)
        {
            var yearToDate = 0m;
            var contribution = 0m;
            for (var period = new DateTime(context.Period.Year, 1, 1); period <= context.Period; period = period.AddMonths(1))
            {
                var salary = log.Salary(period, context);
                contribution = rule.Calculate(salary, yearToDate).Contribution;
                yearToDate += salary;
                Calculations++;
            }
            return contribution;
        }
    }

    /// <summary>
    /// The 'DirectEngine': derives the year-to-date salary from the log and calculates the target period only
    /// </summary>
    internal sealed class DirectForecast(CaseValueLog log, ContributionRule rule)
    {
        public int Calculations { get; private set; }

        public ContributionResult Calculate(ForecastContext context)
        {
            var yearToDateBefore = Enumerable.Range(1, context.Period.Month - 1)
                .Sum(month => log.Salary(new DateTime(context.Period.Year, month, 1), context));
            Calculations++;
            return rule.Calculate(log.Salary(context.Period, context), yearToDateBefore);
        }
    }
}
