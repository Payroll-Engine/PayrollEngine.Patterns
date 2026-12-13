using System.Globalization;

namespace PayrollEngine.Patterns.RetroSwitchOff;

/// <summary>
/// Retro Switch-off as Workaround — real-world code: a raise from February entered in April, while the February lookup is missing
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var workaround = new Payroll(lookupMonths: [1, 3, 4, 5]);
        workaround.EnterRaise(raise: 300m, fromMonth: 2, enteredMonth: 4);
        var failed = workaround.Run(month: 4, retro: true);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Raise of 300.00 from February entered in April; April payrun: {failed.Issue}"));

        var april = workaround.Run(month: 4, retro: false);
        var pending = workaround.PendingCount;
        var may = workaround.Run(month: 5, retro: true);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Retro switched off in April: back pay {april.BackPay:N2}, pending changes {pending}; May back pay {may.BackPay:N2}, raise for February and March lost"));

        var fixedCause = new Payroll(lookupMonths: [1, 2, 3, 4, 5]);
        fixedCause.EnterRaise(raise: 300m, fromMonth: 2, enteredMonth: 4);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Cause fixed, retro kept on: April back pay {fixedCause.Run(month: 4, retro: true).BackPay:N2}"));
    }

    /// <summary>
    /// The result of a payrun
    /// </summary>
    internal sealed record PayrunResult(decimal BackPay, string? Issue);

    /// <summary>
    /// A payroll whose retro runs need the lookup of the recalculated month
    /// </summary>
    internal sealed class Payroll(HashSet<int> lookupMonths)
    {
        private readonly List<(int Month, decimal Delta)> pending = [];

        public int PendingCount => pending.Count;

        public void EnterRaise(decimal raise, int fromMonth, int enteredMonth)
        {
            for (var month = fromMonth; month < enteredMonth; month++)
            {
                pending.Add((month, raise));
            }
        }

        /// <summary>
        /// The 'AntiPattern' answers a failing retro run with retro off, which consumes the pending changes;
        /// the 'RefactoredSolution' fixes the cause, here the missing lookup, and keeps retro on
        /// </summary>
        public PayrunResult Run(int month, bool retro)
        {
            if (retro && pending.FirstOrDefault(x => !lookupMonths.Contains(x.Month)) is { Month: > 0 } failing)
            {
                var monthName = new DateTime(2026, failing.Month, 1).ToString("MMMM", CultureInfo.InvariantCulture);
                return new(BackPay: 0m, Issue: string.Create(CultureInfo.InvariantCulture, $"retro run of {monthName} fails, lookup missing"));
            }
            var backPay = retro ? pending.Where(x => x.Month < month).Sum(x => x.Delta) : 0m;
            pending.Clear();
            return new(BackPay: backPay, Issue: null);
        }
    }
}
