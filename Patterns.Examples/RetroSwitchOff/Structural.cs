using System.Globalization;

namespace PayrollEngine.Patterns.RetroSwitchOff;

/// <summary>
/// Retro Switch-off as Workaround — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        output.WriteLine("Pending change: P1 +10");

        var switchedOff = new Payroll();
        switchedOff.Change("P1", 10m);
        var p3 = switchedOff.Run(retro: false);
        var pendingAfter = switchedOff.PendingCount;
        var p4 = switchedOff.Run(retro: true);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Retro off: P3 settles {p3:0.##}, pending changes {pendingAfter}; P4 settles {p4:0.##}, the change is lost"));

        var kept = new Payroll();
        kept.Change("P1", 10m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Retro on: P3 settles {kept.Run(retro: true):0.##}, pending changes {kept.PendingCount}"));
    }

    /// <summary>
    /// A payroll with pending changes of earlier periods
    /// </summary>
    internal sealed class Payroll
    {
        private readonly List<(string Period, decimal Delta)> pending = [];

        public int PendingCount => pending.Count;

        public void Change(string period, decimal delta) => pending.Add((period, delta));

        /// <summary>
        /// Every run consumes the pending changes: the 'AntiPattern' runs with retro off and settles nothing,
        /// the 'RefactoredSolution' keeps retro on and settles the differences
        /// </summary>
        public decimal Run(bool retro)
        {
            var settled = retro ? pending.Sum(x => x.Delta) : 0m;
            pending.Clear();
            return settled;
        }
    }
}
