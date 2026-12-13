using System.Globalization;

namespace PayrollEngine.Patterns.NamedScenario;

/// <summary>
/// Named Scenario — real-world code: two salary planning forecasts beside the production payroll
/// </summary>
public static class RealWorld
{
    private const string SalaryIncrease = "SalaryIncrease2026";
    private const string BonusScenario = "BonusScenario2026";

    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var caseValues = new CaseValueStore();
        caseValues.Add(new CaseValue("Salary", 5000m, Start: Month(1)));
        caseValues.Add(new CaseValue("Salary", 6000m, Start: Month(1), Forecast: SalaryIncrease));
        caseValues.Add(new CaseValue("PlannedBonus", 500m, Start: Month(1), End: new DateTime(2026, 3, 31), Forecast: BonusScenario));

        var results = new PayrunResultStore();
        var payrun = new Payrun(caseValues, results);
        string?[] forecasts = [null, SalaryIncrease, BonusScenario];
        foreach (var forecast in forecasts)
        {
            for (var month = 1; month <= 3; month++)
            {
                payrun.Run(Month(month), forecast);
            }
        }

        foreach (var forecast in forecasts)
        {
            var january = results.Payslip(Month(1), forecast);
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"January {forecast ?? "production"}: BaseSalary {january.BaseSalary:N2}, PlannedBonus {january.PlannedBonus:N2}, " +
                $"IncomeTax {january.IncomeTax:N2}, SocialContribution {january.SocialContribution:N2}, NetSalary {january.NetSalary:N2}"));
        }

        var grossIncome = forecasts.Select(x => string.Create(CultureInfo.InvariantCulture,
            $"{x ?? "production"} {results.YearToDateGross(Month(3), x):N2}"));
        output.WriteLine($"Gross income January to March: {string.Join(", ", grossIncome)}");
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Production payslips {results.Count(forecast: null)}, forecast payslips {results.Count(SalaryIncrease) + results.Count(BonusScenario)}; " +
            $"production gross income still {results.YearToDateGross(Month(3), forecast: null):N2}"));
    }

    private static DateTime Month(int month) => new(2026, month, 1);

    /// <summary>
    /// The 'Fact': a case value from its start, optionally until its end, optionally tagged with a forecast name
    /// </summary>
    internal sealed record CaseValue(string Field, decimal Value, DateTime Start, DateTime? End = null, string? Forecast = null);

    /// <summary>
    /// The 'Result': the payslip of a period, tagged with the forecast that produced it
    /// </summary>
    internal sealed record Payslip(DateTime Period, string? Forecast, decimal BaseSalary, decimal PlannedBonus,
        decimal IncomeTax, decimal SocialContribution)
    {
        public decimal Gross => BaseSalary + PlannedBonus;
        public decimal NetSalary => Gross - IncomeTax - SocialContribution;
    }

    /// <summary>
    /// The 'FactStore': forecast values override production values only inside their forecast
    /// </summary>
    internal sealed class CaseValueStore
    {
        private readonly List<CaseValue> values = [];

        public void Add(CaseValue value) => values.Add(value);

        public decimal Value(string field, DateTime period, string? forecast) =>
            values.Where(x => x.Field == field && (x.Forecast == null || x.Forecast == forecast) &&
                              x.Start <= period && (x.End == null || x.End >= period))
                .OrderBy(x => x.Forecast != null)
                .ThenBy(x => x.Start)
                .Select(x => x.Value)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'ResultStore': production queries never see forecast payslips; a forecast reads its own payslips
    /// </summary>
    internal sealed class PayrunResultStore
    {
        private readonly List<Payslip> payslips = [];

        public void Store(Payslip payslip) => payslips.Add(payslip);

        public int Count(string? forecast) => payslips.Count(x => x.Forecast == forecast);

        public Payslip Payslip(DateTime period, string? forecast) =>
            payslips.Last(x => x.Period == period && x.Forecast == forecast);

        public decimal YearToDateGross(DateTime period, string? forecast) =>
            payslips.Where(x => x.Forecast == forecast && x.Period.Year == period.Year && x.Period <= period)
                .GroupBy(x => x.Period)
                .Sum(x => x.Last().Gross);
    }

    /// <summary>
    /// The 'Calculation': one payrun and one regulation for production and every forecast;
    /// the rates are illustrative, not statutory
    /// </summary>
    internal sealed class Payrun(CaseValueStore caseValues, PayrunResultStore results)
    {
        private const decimal IncomeTaxRate = 0.20m;
        private const decimal SocialContributionRate = 0.08m;

        public Payslip Run(DateTime period, string? forecast)
        {
            var baseSalary = caseValues.Value("Salary", period, forecast);
            var plannedBonus = caseValues.Value("PlannedBonus", period, forecast);
            var gross = baseSalary + plannedBonus;
            var payslip = new Payslip(period, forecast, baseSalary, plannedBonus,
                IncomeTax: gross * IncomeTaxRate, SocialContribution: gross * SocialContributionRate);
            results.Store(payslip);
            return payslip;
        }
    }
}
