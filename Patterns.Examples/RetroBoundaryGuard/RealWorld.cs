using System.Globalization;

namespace PayrollEngine.Patterns.RetroBoundaryGuard;

/// <summary>
/// Retro Boundary Guard — real-world code: corrections into a closed tax year and into a one-time payment
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var guard = new RetroGuard(
        [
            new ClosedTaxYear(LastClosedYear: 2025),
            new OneTimePayment(Field: "Bonus", PaidIn: [Date(2026, 1)])
        ]);
        var current = Date(2026, 3);

        foreach (var request in new[]
                 {
                     new RetroRequest("Salary", Start: Date(2026, 2)),
                     new RetroRequest("Salary", Start: Date(2025, 11)),
                     new RetroRequest("Bonus", Start: Date(2026, 1))
                 })
        {
            var plan = guard.Plan(request, current);
            var head = string.Create(CultureInfo.InvariantCulture, $"{request.Field} correction from {request.Start:yyyy-MM}");
            output.WriteLine(plan.Reason == null
                ? $"{head}: recalculate {string.Join(", ", plan.Periods.Select(x => x.ToString("yyyy-MM", CultureInfo.InvariantCulture)))}"
                : $"{head}: aborted, {plan.Reason}");
        }
    }

    private static DateTime Date(int year, int month) => new(year, month, 1);

    /// <summary>
    /// A correction of a field from its start period
    /// </summary>
    internal sealed record RetroRequest(string Field, DateTime Start);

    /// <summary>
    /// The 'RetroPlan': the periods to recalculate, or the reason why the recalculation is aborted
    /// </summary>
    internal sealed record RetroPlan(IReadOnlyList<DateTime> Periods, string? Reason);

    /// <summary>
    /// The 'Boundary': a condition under which a period must not be recalculated
    /// </summary>
    internal interface IRetroBoundary
    {
        string? Violation(RetroRequest request, DateTime period);
    }

    /// <summary>
    /// A 'ConcreteBoundary': the periods of a closed tax year are reported and final
    /// </summary>
    internal sealed record ClosedTaxYear(int LastClosedYear) : IRetroBoundary
    {
        public string? Violation(RetroRequest request, DateTime period) =>
            period.Year <= LastClosedYear
                ? string.Create(CultureInfo.InvariantCulture, $"{period:yyyy-MM} lies in the closed tax year {period.Year}")
                : null;
    }

    /// <summary>
    /// A 'ConcreteBoundary': a paid one-time payment is taxed separately and not recalculated
    /// </summary>
    internal sealed record OneTimePayment(string Field, IReadOnlyCollection<DateTime> PaidIn) : IRetroBoundary
    {
        public string? Violation(RetroRequest request, DateTime period) =>
            request.Field == Field && PaidIn.Contains(period)
                ? string.Create(CultureInfo.InvariantCulture,
                    $"the one-time payment of {period:yyyy-MM} is taxed separately and not recalculated")
                : null;
    }

    /// <summary>
    /// The 'RetroGuard': checks the affected periods before the payrun recalculates any of them
    /// </summary>
    internal sealed class RetroGuard(IReadOnlyList<IRetroBoundary> boundaries)
    {
        public RetroPlan Plan(RetroRequest request, DateTime current)
        {
            var periods = new List<DateTime>();
            for (var period = request.Start; period < current; period = period.AddMonths(1))
            {
                periods.Add(period);
            }
            var reason = periods.SelectMany(period => boundaries.Select(x => x.Violation(request, period)))
                .FirstOrDefault(x => x != null);
            return reason == null ? new(periods, null) : new([], reason);
        }
    }
}
