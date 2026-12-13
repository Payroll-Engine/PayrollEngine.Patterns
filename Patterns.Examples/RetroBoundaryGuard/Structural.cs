namespace PayrollEngine.Patterns.RetroBoundaryGuard;

/// <summary>
/// Retro Boundary Guard — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var guard = new RetroGuard([new ClosedBoundary(ClosedThrough: 2), new LockedBoundary(Locked: [4])]);

        foreach (var from in new[] { 5, 1, 3 })
        {
            var plan = guard.Plan(from, current: 6);
            output.WriteLine(plan.Reason == null
                ? $"Correction from P{from}: recalculate {string.Join(", ", plan.Periods.Select(x => $"P{x}"))}"
                : $"Correction from P{from}: aborted, {plan.Reason}");
        }
    }

    /// <summary>
    /// The 'RetroPlan': the periods to recalculate, or the reason why the recalculation is aborted
    /// </summary>
    internal sealed record RetroPlan(IReadOnlyList<int> Periods, string? Reason);

    /// <summary>
    /// The 'Boundary': a period that a recalculation must not cross
    /// </summary>
    internal interface IBoundary
    {
        string? Violation(int period);
    }

    /// <summary>
    /// A 'ConcreteBoundary': periods up to a closing point are closed
    /// </summary>
    internal sealed record ClosedBoundary(int ClosedThrough) : IBoundary
    {
        public string? Violation(int period) => period <= ClosedThrough ? $"P{period} is closed" : null;
    }

    /// <summary>
    /// A 'ConcreteBoundary': individual periods are locked
    /// </summary>
    internal sealed record LockedBoundary(IReadOnlyCollection<int> Locked) : IBoundary
    {
        public string? Violation(int period) => Locked.Contains(period) ? $"P{period} is locked" : null;
    }

    /// <summary>
    /// The 'RetroGuard': checks every affected period before anything is recalculated
    /// </summary>
    internal sealed class RetroGuard(IReadOnlyList<IBoundary> boundaries)
    {
        public RetroPlan Plan(int from, int current)
        {
            var periods = Enumerable.Range(from, current - from).ToList();
            var reason = periods.SelectMany(period => boundaries.Select(x => x.Violation(period)))
                .FirstOrDefault(x => x != null);
            return reason == null ? new(periods, null) : new([], reason);
        }
    }
}
