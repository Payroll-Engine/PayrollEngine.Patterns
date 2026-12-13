using System.Globalization;

namespace PayrollEngine.Patterns.DeterministicCoreIntelligentEdge;

/// <summary>
/// Deterministic Core, Intelligent Edge — real-world code: an agent drafts a rate change, the payrun stays deterministic
/// </summary>
/// <remarks>The rate and the source are illustrative, not statutory.</remarks>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var api = new PayrollApi(new PayrollCore(),
        [
            new Employee("E1001", 5000m),
            new Employee("E1002", 6500m),
            new Employee("E1003", 3600m)
        ]);
        var agent = new PayrollAgent();

        foreach (var proposal in agent.DraftRateChange())
        {
            var accepted = api.SubmitParameter(proposal, out var reason);
            output.WriteLine($"Agent proposal {proposal}: {(accepted ? "accepted" : $"rejected, {reason}")}");
        }

        output.WriteLine($"Payrun started by agent: {Format(api.StartPayrun())}");
        output.WriteLine($"Payrun started by console: {Format(api.StartPayrun())}");

        var test = new RegressionTest("E1002", Expected: 520m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Regression test {test.EmployeeId} (expected {test.Expected:N2}, derived by hand): {(test.Verify(api) ? "passed" : "failed")}"));
        output.WriteLine($"Agent explanation: {agent.Explain(api, "E1002")}");
    }

    private static string Format(IReadOnlyList<PayrunResult> results) =>
        string.Create(CultureInfo.InvariantCulture,
            $"{string.Join(", ", results.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.EmployeeId} {x.Contribution:N2}")))}, " +
            $"total {results.Sum(x => x.Contribution):N2}");

    /// <summary>
    /// An employee with the monthly salary
    /// </summary>
    internal sealed record Employee(string Id, decimal Salary);

    /// <summary>
    /// The 'Artifact': a rate parameter with source and legal reference
    /// </summary>
    internal sealed record RateParameter(string Name, decimal Rate, string? Source, string? LegalReference)
    {
        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture, $"{Name} {Rate * 100:N2}% (source: {Source ?? "none"})");
    }

    /// <summary>
    /// A payrun result line
    /// </summary>
    internal sealed record PayrunResult(string EmployeeId, decimal Salary, decimal Rate, decimal Contribution);

    /// <summary>
    /// The 'Core': deterministic payrun over employees and the active rate; no model inside
    /// </summary>
    internal sealed class PayrollCore
    {
        public IReadOnlyList<PayrunResult> Run(IEnumerable<Employee> employees, RateParameter rate) =>
            employees.Select(x => new PayrunResult(x.Id, x.Salary, rate.Rate, Math.Round(x.Salary * rate.Rate, 2))).ToList();
    }

    /// <summary>
    /// The 'Api': validates artifacts and starts payruns, regardless of who calls
    /// </summary>
    internal sealed class PayrollApi(PayrollCore core, IReadOnlyList<Employee> employees)
    {
        private RateParameter? rate;

        public bool SubmitParameter(RateParameter proposal, out string? reason)
        {
            reason = string.IsNullOrEmpty(proposal.Source) || string.IsNullOrEmpty(proposal.LegalReference)
                ? "source and legal reference required"
                : null;
            if (reason == null)
            {
                rate = proposal;
            }
            return reason == null;
        }

        public IReadOnlyList<PayrunResult> StartPayrun() =>
            rate == null ? [] : core.Run(employees, rate);
    }

    /// <summary>
    /// The 'Agent': drafts artifacts and explains results; it never calculates the payroll itself
    /// </summary>
    internal sealed class PayrollAgent
    {
        public IEnumerable<RateParameter> DraftRateChange() =>
        [
            new("EmployeeContributionRate", 0.081m, Source: null, LegalReference: null),
            new("EmployeeContributionRate", 0.08m, Source: "Official Gazette 2026/45", LegalReference: "Art. 12")
        ];

        public string Explain(PayrollApi api, string employeeId)
        {
            var result = api.StartPayrun().Single(x => x.EmployeeId == employeeId);
            return string.Create(CultureInfo.InvariantCulture,
                $"{result.EmployeeId} contribution {result.Contribution:N2} = salary {result.Salary:N2} x rate {result.Rate * 100:N2}%");
        }
    }

    /// <summary>
    /// The 'Test': a pinned expected value derived outside the system
    /// </summary>
    internal sealed record RegressionTest(string EmployeeId, decimal Expected)
    {
        public bool Verify(PayrollApi api) =>
            api.StartPayrun().SingleOrDefault(x => x.EmployeeId == EmployeeId)?.Contribution == Expected;
    }
}
