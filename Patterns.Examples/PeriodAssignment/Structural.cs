using System.Globalization;

namespace PayrollEngine.Patterns.PeriodAssignment;

/// <summary>
/// Period Assignment — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var versions = new VersionedData();
        versions.Append(new Version("v1", ValidFrom: Day(1)));
        versions.Append(new Version("v2", ValidFrom: Day(11)));

        // cycles of ten days: P2 ends in the first cycle and is paid in the second
        Period[] periods =
        [
            new("P1", Start: Day(1), End: Day(5), PayDate: Day(7)),
            new("P2", Start: Day(6), End: Day(10), PayDate: Day(12))
        ];

        var byPayDate = new Calendar(Assignment.PayDate, FirstCycleStart: Day(1), CycleDays: 10);
        var byPeriodEnd = new Calendar(Assignment.PeriodEnd, FirstCycleStart: Day(1), CycleDays: 10);
        foreach (var period in periods)
        {
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{period.Name} {period.Start:yyyy-MM-dd}..{period.End:yyyy-MM-dd}, paid {period.PayDate:yyyy-MM-dd}"));
            output.WriteLine($"  Assigned by pay date: {new Engine(byPayDate, versions).Assign(period)}");
            output.WriteLine($"  Assigned by period end: {new Engine(byPeriodEnd, versions).Assign(period)}");
            output.WriteLine("  Undeclared (cycle by pay date, version by period start): " +
                             $"{new UndeclaredEngine(byPayDate, versions).Assign(period)}");
        }
    }

    private static DateTime Day(int day) => new(2026, 1, day);

    /// <summary>
    /// The 'Assignment': the date of a period that assigns it to its cycle and its version
    /// </summary>
    internal enum Assignment
    {
        PayDate,
        PeriodEnd
    }

    /// <summary>
    /// The 'Period': a period with its start, its end and its pay date
    /// </summary>
    internal sealed record Period(string Name, DateTime Start, DateTime End, DateTime PayDate);

    /// <summary>
    /// The 'Version': versioned data with a valid-from date
    /// </summary>
    internal sealed record Version(string Name, DateTime ValidFrom);

    /// <summary>
    /// The cycle and the version a period is assigned to
    /// </summary>
    internal sealed record Assigned(int Cycle, string? Version)
    {
        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture, $"cycle C{Cycle}, version {Version}");
    }

    /// <summary>
    /// The 'Calendar': declares the assignment once and derives the assignment date and the cycle of a period
    /// </summary>
    internal sealed record Calendar(Assignment Assignment, DateTime FirstCycleStart, int CycleDays)
    {
        public DateTime AssignmentDate(Period period) =>
            Assignment == Assignment.PayDate ? period.PayDate : period.End;

        public int Cycle(Period period) => CycleOf(AssignmentDate(period));

        public int CycleOf(DateTime date) => (date - FirstCycleStart).Days / CycleDays + 1;
    }

    /// <summary>
    /// The 'VersionedData': returns the one version valid on a date
    /// </summary>
    internal sealed class VersionedData
    {
        private readonly List<Version> versions = [];

        public void Append(Version version) => versions.Add(version);

        public Version? Active(DateTime date) =>
            versions.Where(x => x.ValidFrom <= date).MaxBy(x => x.ValidFrom);
    }

    /// <summary>
    /// The 'Engine': takes the cycle and the version of a period from the assignment date of the calendar
    /// </summary>
    internal sealed class Engine(Calendar calendar, VersionedData versions)
    {
        public Assigned Assign(Period period) =>
            new(calendar.Cycle(period), versions.Active(calendar.AssignmentDate(period))?.Name);
    }

    /// <summary>
    /// The counterpart: every lookup chooses its own date — the cycle by the pay date, the version by the period start
    /// </summary>
    internal sealed class UndeclaredEngine(Calendar calendar, VersionedData versions)
    {
        public Assigned Assign(Period period) =>
            new(calendar.CycleOf(period.PayDate), versions.Active(period.Start)?.Name);
    }
}
