using System.Globalization;

namespace PayrollEngine.Patterns.RulesDataSeparation;

/// <summary>
/// Rules/Data Separation — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var data = new DataRegulation();
        data.Publish(new DataVersion("2026.1", ValidFrom: Month(2026, 1), new Dictionary<string, decimal> { ["Rate"] = 0.10m }));
        data.Publish(new DataVersion("2026.2", ValidFrom: Month(2026, 7), new Dictionary<string, decimal> { ["Rate"] = 0.12m }));
        data.Publish(new DataVersion("2027.1", ValidFrom: Month(2027, 1), new Dictionary<string, decimal> { ["Rate"] = 0.11m }));

        var rule = new Rule(Version: "1");
        foreach (var period in new[] { Month(2026, 1), Month(2026, 7), Month(2027, 1) })
        {
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{period:yyyy-MM}: rule {rule.Version}, data {data.Version(period).Name}, result {rule.Calculate(100m, data, period):0.##}"));
        }

        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Releases: rules 1, data {data.Count}"));
        var hardCoded = new HardCodedRule(Rate: 0.11m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Hard-coded rate, current release: 2026-01 recalculated to {hardCoded.Calculate(100m):0.##} instead of {rule.Calculate(100m, data, Month(2026, 1)):0.##}"));
    }

    private static DateTime Month(int year, int month) => new(year, month, 1);

    /// <summary>
    /// The 'DataVersion': named parameter values, valid from a date
    /// </summary>
    internal sealed record DataVersion(string Name, DateTime ValidFrom, IReadOnlyDictionary<string, decimal> Values);

    /// <summary>
    /// The 'DataRegulation': versioned values; a new version supplements the previous ones
    /// </summary>
    internal sealed class DataRegulation
    {
        private readonly List<DataVersion> versions = [];

        public int Count => versions.Count;

        public void Publish(DataVersion version) => versions.Add(version);

        public DataVersion Version(DateTime period) =>
            versions.Where(x => x.ValidFrom <= period).MaxBy(x => x.ValidFrom)
            ?? throw new InvalidOperationException($"No data version for {period:yyyy-MM}");

        public decimal Value(string key, DateTime period) => Version(period).Values[key];
    }

    /// <summary>
    /// The 'Rule': the logic, reading every parameter from the data regulation of the period
    /// </summary>
    internal sealed record Rule(string Version)
    {
        public decimal Calculate(decimal input, DataRegulation data, DateTime period) =>
            input * data.Value("Rate", period);
    }

    /// <summary>
    /// The counterpart: the parameter is part of the logic, so every value change replaces the rule
    /// </summary>
    internal sealed record HardCodedRule(decimal Rate)
    {
        public decimal Calculate(decimal input) => input * Rate;
    }
}
