using System.Globalization;

namespace PayrollEngine.Patterns.DoubleProration;

/// <summary>
/// Double Proration — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var segment = new Segment(days: 15, periodDays: 30);
        const decimal amount = 3000m;
        const decimal level = 0.5m;

        var twiceAmount = segment.ProrateAll(amount);
        var twiceLevel = segment.ProrateAll(level);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Prorated twice: {twiceAmount:0.##} x {twiceLevel:0.##} = {twiceAmount * twiceLevel:0.##}"));

        var once = segment.Value(amount, Semantics.Period) * segment.Value(level, Semantics.Moment);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Prorated once: {amount:0.##} x {level:0.##} x 15/30 = {once:0.##}"));
    }

    /// <summary>
    /// The time semantics of a value
    /// </summary>
    internal enum Semantics
    {
        /// <summary>An amount for the whole period</summary>
        Period,
        /// <summary>A state that holds at each moment</summary>
        Moment
    }

    /// <summary>
    /// A segment of a period
    /// </summary>
    internal sealed class Segment(int days, int periodDays)
    {
        private decimal Factor => (decimal)days / periodDays;

        /// <summary>
        /// The 'AntiPattern': every value of the segment is prorated, whatever it means
        /// </summary>
        public decimal ProrateAll(decimal value) => value * Factor;

        /// <summary>
        /// The 'RefactoredSolution': only period amounts are prorated, moment values are taken as they are
        /// </summary>
        public decimal Value(decimal value, Semantics semantics) =>
            semantics == Semantics.Period ? value * Factor : value;
    }
}
