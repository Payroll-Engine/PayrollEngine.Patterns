using System.Globalization;

namespace PayrollEngine.Patterns.EvaluationContextEcho;

/// <summary>
/// Evaluation Context Echo — real-world code: a case value API answering an agent without an evaluation date
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var clock = new SystemClock { Today = Date(2026, 12, 13) };
        var caseValues = new CaseValueLog();
        caseValues.Add(new CaseValue("Salary", 5000m, Start: Date(2026, 2, 1), Created: Date(2026, 1, 15)));
        var api = new CaseValueApi(caseValues, clock);

        var answer = api.GetCaseValue("Salary", valueDate: Date(2026, 3, 1));
        output.WriteLine($"Agent question 'salary in March': {answer}");
        var reportCache = new Dictionary<(string, DateTime), CaseValueResponse> { [("Salary", Date(2026, 3, 1))] = answer };

        caseValues.Add(new CaseValue("Salary", 5200m, Start: Date(2026, 3, 1), Created: Date(2027, 1, 15)));
        clock.Today = Date(2027, 2, 1);
        output.WriteLine("Correction recorded 2027-01-15: salary from March 5,200.00");

        output.WriteLine($"Report cache by field and value date: {reportCache[("Salary", Date(2026, 3, 1))]}");
        output.WriteLine($"Same question today: {api.GetCaseValue("Salary", valueDate: Date(2026, 3, 1))}");
        output.WriteLine("Audit replay of the first answer: " +
            $"{api.GetCaseValue("Salary", valueDate: Date(2026, 3, 1), evaluationDate: answer.EvaluationDate)}");
    }

    private static DateTime Date(int year, int month, int day) => new(year, month, day);

    /// <summary>
    /// The source of today's date for defaulted evaluation dates
    /// </summary>
    internal sealed class SystemClock
    {
        public DateTime Today { get; set; }
    }

    /// <summary>
    /// A case value with its start and creation date
    /// </summary>
    internal sealed record CaseValue(string Field, decimal Value, DateTime Start, DateTime Created);

    /// <summary>
    /// The 'Result': the case value with the resolved value date and evaluation date
    /// </summary>
    internal sealed record CaseValueResponse(string Field, decimal Value, DateTime ValueDate, DateTime EvaluationDate,
        bool EvaluationDateDefaulted)
    {
        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture,
                $"{Field} {Value:N2} | valueDate {ValueDate:yyyy-MM-dd}, evaluationDate {EvaluationDate:yyyy-MM-dd} " +
                $"({(EvaluationDateDefaulted ? "default: today" : "requested")})");
    }

    /// <summary>
    /// Append-only log of case values
    /// </summary>
    internal sealed class CaseValueLog
    {
        private readonly List<CaseValue> values = [];

        public IEnumerable<CaseValue> Values => values;

        public void Add(CaseValue value) => values.Add(value);
    }

    /// <summary>
    /// The 'QueryService': resolves an omitted evaluation date to today and echoes it in the response
    /// </summary>
    internal sealed class CaseValueApi(CaseValueLog caseValues, SystemClock clock)
    {
        public CaseValueResponse GetCaseValue(string field, DateTime valueDate, DateTime? evaluationDate = null)
        {
            var resolvedEvaluationDate = evaluationDate ?? clock.Today;
            var value = caseValues.Values
                .Where(x => x.Field == field && x.Created <= resolvedEvaluationDate && x.Start <= valueDate)
                .MaxBy(x => x.Created)?.Value ?? 0m;
            return new(field, value, valueDate, resolvedEvaluationDate, EvaluationDateDefaulted: evaluationDate == null);
        }
    }
}
