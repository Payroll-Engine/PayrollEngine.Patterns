using System.Globalization;

namespace PayrollEngine.Patterns.WhitelistSelection;

/// <summary>
/// Whitelist Selection — real-world code: a pension wage type added without a cluster
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the rates are illustrative, not statutory
        WageType[] wageTypes =
        [
            new(1000, "BaseSalary", ["Payslip"], _ => 5000m),
            new(6000, "IncomeTax", ["Payslip"], r => r[1000] * 0.10m),
            new(6100, "Pension", [], r => r[1000] * 0.05m),
            new(9000, "NetSalary", ["Payslip"], r => r[1000] - r.GetValueOrDefault(6000) - r.GetValueOrDefault(6100)),
            new(9900, "HeadcountStatistic", ["Statistic"], _ => 1m)
        ];

        Write(output, "Included cluster set Payslip", Payrun.Run(wageTypes, ClusterSet.Include("Payslip")));
        Write(output, "Excluded cluster set Statistic", Payrun.Run(wageTypes, ClusterSet.Exclude("Statistic")));
    }

    private static void Write(TextWriter output, string label, IReadOnlyDictionary<int, decimal> results) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: wage types {string.Join(", ", results.Keys)}; NetSalary {results[9000]:N2}"));

    /// <summary>
    /// A wage type with its clusters
    /// </summary>
    internal sealed record WageType(int Number, string Name, string[] Clusters, Func<IReadOnlyDictionary<int, decimal>, decimal> Value);

    /// <summary>
    /// The cluster set that selects the wage types of a payrun
    /// </summary>
    internal sealed record ClusterSet(Func<WageType, bool> Selects)
    {
        /// <summary>
        /// The 'AntiPattern': only wage types of the included cluster are calculated
        /// </summary>
        public static ClusterSet Include(string cluster) => new(x => x.Clusters.Contains(cluster));

        /// <summary>
        /// The 'RefactoredSolution': all wage types are calculated except those of the excluded cluster
        /// </summary>
        public static ClusterSet Exclude(string cluster) => new(x => !x.Clusters.Contains(cluster));
    }

    /// <summary>
    /// The payrun calculating the selected wage types in number order
    /// </summary>
    internal static class Payrun
    {
        public static IReadOnlyDictionary<int, decimal> Run(IEnumerable<WageType> wageTypes, ClusterSet clusterSet)
        {
            var results = new Dictionary<int, decimal>();
            foreach (var wageType in wageTypes.Where(clusterSet.Selects).OrderBy(x => x.Number))
            {
                results[wageType.Number] = wageType.Value(results);
            }
            return results;
        }
    }
}
