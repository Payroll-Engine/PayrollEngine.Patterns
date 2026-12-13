using System.Globalization;

namespace PayrollEngine.Patterns.WhitelistSelection;

/// <summary>
/// Whitelist Selection — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        Step[] steps =
        [
            new(10, "Main"),
            new(20, "Main"),
            // added later, without a tag
            new(30, null),
            new(40, "Statistic")
        ];
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Whitelist including Main: steps {string.Join(", ", Selection.Include(steps, "Main").Select(x => x.Number))}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Blacklist excluding Statistic: steps {string.Join(", ", Selection.Exclude(steps, "Statistic").Select(x => x.Number))}"));
    }

    /// <summary>
    /// A step with an optional tag
    /// </summary>
    internal sealed record Step(int Number, string? Tag);

    /// <summary>
    /// The selection of the steps of a run
    /// </summary>
    internal static class Selection
    {
        /// <summary>
        /// The 'AntiPattern': only tagged steps run, an untagged step is silently left out
        /// </summary>
        public static IEnumerable<Step> Include(IEnumerable<Step> steps, string tag) =>
            steps.Where(x => x.Tag == tag);

        /// <summary>
        /// The 'RefactoredSolution': every step runs unless it carries the excluded tag
        /// </summary>
        public static IEnumerable<Step> Exclude(IEnumerable<Step> steps, string tag) =>
            steps.Where(x => x.Tag != tag);
    }
}
