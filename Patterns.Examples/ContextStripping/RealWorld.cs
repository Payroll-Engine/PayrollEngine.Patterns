using System.Globalization;

namespace PayrollEngine.Patterns.ContextStripping;

/// <summary>
/// Context Stripping — real-world code: an integration adapter queries the January salary after a retro raise
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var salary = new CaseValueHistory();
        salary.Add(5000m, created: new DateTime(2025, 12, 20));
        // a raise from January, entered in March
        salary.Add(5400m, created: new DateTime(2026, 3, 15));
        var evaluationDate = new DateTime(2026, 1, 31);
        var now = new DateTime(2026, 6, 30);

        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Direct query, January as of {evaluationDate:yyyy-MM-dd}: BaseSalary {salary.ValueAsOf(evaluationDate):N2}"));

        var stripped = new Adapter(salary, now, forwardEvaluationDate: false).Query(evaluationDate);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Adapter stripping the evaluation date: BaseSalary {stripped.Value:N2} (no context returned)"));

        Write(output, "Adapter stripping the evaluation date, with echo", new Adapter(salary, now, forwardEvaluationDate: false).QueryWithEcho(evaluationDate), evaluationDate);
        Write(output, "Adapter forwarding the evaluation date, with echo", new Adapter(salary, now, forwardEvaluationDate: true).QueryWithEcho(evaluationDate), evaluationDate);
    }

    private static void Write(TextWriter output, string label, AdapterResponse response, DateTime requested) =>
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{label}: BaseSalary {response.Value:N2}, echoed evaluation date {response.EvaluationDate:yyyy-MM-dd}{(response.EvaluationDate == requested ? string.Empty : ", mismatch detected")}"));

    /// <summary>
    /// The case value history of the January salary
    /// </summary>
    internal sealed class CaseValueHistory
    {
        private readonly List<(decimal Value, DateTime Created)> values = [];

        public void Add(decimal value, DateTime created) => values.Add((value, created));

        public decimal ValueAsOf(DateTime evaluationDate) =>
            values.Where(x => x.Created <= evaluationDate).OrderBy(x => x.Created).Select(x => x.Value).LastOrDefault();
    }

    /// <summary>
    /// The response of the adapter
    /// </summary>
    internal sealed record AdapterResponse(decimal Value, DateTime? EvaluationDate);

    /// <summary>
    /// An integration adapter in front of the payroll API
    /// </summary>
    internal sealed class Adapter(CaseValueHistory history, DateTime now, bool forwardEvaluationDate)
    {
        private DateTime Used(DateTime evaluationDate) => forwardEvaluationDate ? evaluationDate : now;

        /// <summary>
        /// The 'AntiPattern': the response carries the value only, the evaluation context is gone
        /// </summary>
        public AdapterResponse Query(DateTime evaluationDate) =>
            new(history.ValueAsOf(Used(evaluationDate)), EvaluationDate: null);

        /// <summary>
        /// The 'RefactoredSolution': the response echoes the evaluation date it was evaluated as of
        /// </summary>
        public AdapterResponse QueryWithEcho(DateTime evaluationDate)
        {
            var used = Used(evaluationDate);
            return new(history.ValueAsOf(used), used);
        }
    }
}
