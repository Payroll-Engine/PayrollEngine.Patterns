using System.Globalization;

namespace PayrollEngine.Patterns.BaselinePreservation;

/// <summary>
/// Baseline Preservation — real-world code: overtime cancelled in a second run, confirmed later in part
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var overtime = new OvertimeWageType(HourlyRate: 40m);
        var january = new DateTime(2026, 1, 1);
        var withoutEmpty = new WageTypeResultStore(storeEmptyResults: false);
        var withEmpty = new WageTypeResultStore(storeEmptyResults: true);

        Record(output, "January run 1", overtime.Calculate(hours: 10m), january, withoutEmpty, withEmpty);
        Record(output, "January run 2 (overtime cancelled)", overtime.Calculate(hours: 0m), january, withoutEmpty, withEmpty);

        var retro = overtime.Calculate(hours: 3m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"March retro for January (3 hours confirmed): Overtime {retro:N2}"));
        foreach (var (label, store) in new[] { ("Without", withoutEmpty), ("With", withEmpty) })
        {
            var baseline = store.Baseline(january);
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{label} empty results: baseline {baseline:N2}, retro {retro - baseline:N2}"));
        }
    }

    private static void Record(TextWriter output, string run, decimal value, DateTime period, params WageTypeResultStore[] stores)
    {
        foreach (var store in stores)
        {
            store.Store(period, value);
        }
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{run}: Overtime {value:N2}"));
    }

    /// <summary>
    /// The overtime wage type: hours times the hourly rate
    /// </summary>
    internal sealed record OvertimeWageType(decimal HourlyRate)
    {
        public decimal Calculate(decimal hours) => hours * HourlyRate;
    }

    /// <summary>
    /// The 'ResultStore': with empty results stored, a zero result replaces the earlier result of the period
    /// </summary>
    internal sealed class WageTypeResultStore(bool storeEmptyResults)
    {
        private readonly List<(DateTime Period, decimal Value)> results = [];

        public void Store(DateTime period, decimal value)
        {
            if (value != 0m || storeEmptyResults)
            {
                results.Add((period, value));
            }
        }

        public decimal Baseline(DateTime period) =>
            results.Where(x => x.Period == period).Select(x => x.Value).LastOrDefault();
    }
}
