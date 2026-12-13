using System.Globalization;

namespace PayrollEngine.Patterns.RulesDataSeparation;

/// <summary>
/// Rules/Data Separation — real-world code: a contribution rule released once, its parameters updated by data regulations
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the ceilings and rates are illustrative, not statutory
        var data = new DataRegulation("XX.Data.SocialInsurance");
        data.Import(new LookupRelease("2026.1", ValidFrom: Month(2026, 1), MonthlyCeiling: 5000m, Rate: 0.10m));
        data.Import(new LookupRelease("2026.2", ValidFrom: Month(2026, 7), MonthlyCeiling: 5000m, Rate: 0.105m));
        data.Import(new LookupRelease("2027.1", ValidFrom: Month(2027, 1), MonthlyCeiling: 5200m, Rate: 0.105m));

        var rule = new ContributionRule("XX.Payroll 2026.1");
        const decimal salary = 5400m;
        foreach (var period in new[] { Month(2026, 1), Month(2026, 7), Month(2027, 1) })
        {
            var release = data.Release(period);
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{period:yyyy-MM}: contribution {rule.Calculate(salary, data, period):N2} (rules {rule.Release}, " +
                $"data {data.Name} {release.Name}: ceiling {release.MonthlyCeiling:N2}, rate {release.Rate:0.###})"));
        }

        var march = Month(2026, 3);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Retro recalculation of {march:yyyy-MM} in 2027: contribution {rule.Calculate(salary, data, march):N2} with data {data.Release(march).Name}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Releases in two years: rules 1, data {data.Count}"));
    }

    private static DateTime Month(int year, int month) => new(year, month, 1);

    /// <summary>
    /// The 'DataVersion': the lookup values of one data regulation release
    /// </summary>
    internal sealed record LookupRelease(string Name, DateTime ValidFrom, decimal MonthlyCeiling, decimal Rate);

    /// <summary>
    /// The 'DataRegulation': the releases of the statutory parameters, resolved by period
    /// </summary>
    internal sealed class DataRegulation(string name)
    {
        private readonly List<LookupRelease> releases = [];

        public string Name => name;

        public int Count => releases.Count;

        public void Import(LookupRelease release) => releases.Add(release);

        public LookupRelease Release(DateTime period) =>
            releases.Where(x => x.ValidFrom <= period).MaxBy(x => x.ValidFrom)
            ?? throw new InvalidOperationException($"{name} has no release for {period:yyyy-MM}");
    }

    /// <summary>
    /// The 'Rule': the contribution on the salary up to the monthly ceiling — no parameter in the code
    /// </summary>
    internal sealed class ContributionRule(string release)
    {
        public string Release => release;

        public decimal Calculate(decimal salary, DataRegulation data, DateTime period)
        {
            var parameters = data.Release(period);
            return Math.Min(salary, parameters.MonthlyCeiling) * parameters.Rate;
        }
    }
}
