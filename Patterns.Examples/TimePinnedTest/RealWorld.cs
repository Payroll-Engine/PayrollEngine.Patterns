using System.Globalization;

namespace PayrollEngine.Patterns.TimePinnedTest;

/// <summary>
/// Time-Pinned Test — real-world code: an employee payrun test with created object date and evaluation dates
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var january = new DateTime(2026, 1, 1);
        CaseValue[] caseValues =
        [
            new("Salary", 5000m, Start: january, Created: null),
            // the retroactive raise, entered in February
            new("Salary", 5400m, Start: january, Created: new DateTime(2026, 2, 20))
        ];
        PayrunJob[] pinnedJobs =
        [
            new("Jan26 as paid", january, EvaluationDate: new DateTime(2026, 1, 31), ExpectedBaseSalary: 5000m),
            new("Jan26 recalculated", january, EvaluationDate: new DateTime(2026, 2, 28), ExpectedBaseSalary: 5400m)
        ];
        var unpinnedJobs = pinnedJobs.Select(x => x with { EvaluationDate = null }).ToList();

        var pinned = new EmployeeTest(CreatedObjectDate: new DateTime(2025, 12, 1), caseValues, pinnedJobs);
        Write(output, "Pinned test", pinned, new DateTime(2026, 3, 2));
        Write(output, "Pinned test", pinned, new DateTime(2027, 1, 15));
        Write(output, "Without createdObjectDate", pinned with { CreatedObjectDate = null }, new DateTime(2027, 1, 15));
        Write(output, "Without evaluation dates", pinned with { Jobs = unpinnedJobs }, new DateTime(2026, 3, 2));
    }

    private static void Write(TextWriter output, string label, EmployeeTest test, DateTime runDate)
    {
        var results = test.Run(runDate).Select(x => string.Create(CultureInfo.InvariantCulture,
            $"{x.Job} {x.Actual:N2} {(x.Passed ? "passed" : "failed")}"));
        output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{label}, run on {runDate:yyyy-MM-dd}: {string.Join(", ", results)}"));
    }

    /// <summary>
    /// A case value of the test file; without created, the created object date or the import time applies
    /// </summary>
    internal sealed record CaseValue(string Field, decimal Value, DateTime Start, DateTime? Created);

    /// <summary>
    /// A payrun job of the test file with its evaluation date and the expected base salary
    /// </summary>
    internal sealed record PayrunJob(string Name, DateTime Period, DateTime? EvaluationDate, decimal ExpectedBaseSalary);

    /// <summary>
    /// The result of a job: calculated value and verdict
    /// </summary>
    internal sealed record JobResult(string Job, decimal Actual, bool Passed);

    /// <summary>
    /// The 'SystemUnderTest': the payrun reads the salary of the period as known at the evaluation date
    /// </summary>
    internal sealed class Payrun(IReadOnlyList<(CaseValue Value, DateTime Created)> caseValues)
    {
        public decimal BaseSalary(DateTime period, DateTime evaluationDate) =>
            caseValues.Where(x => x.Value.Field == "Salary" && x.Value.Start <= period && x.Created <= evaluationDate)
                .OrderBy(x => x.Created)
                .Select(x => x.Value.Value)
                .LastOrDefault();
    }

    /// <summary>
    /// The 'TestCase': the employee test file; the run date is the 'Clock'
    /// </summary>
    internal sealed record EmployeeTest(DateTime? CreatedObjectDate, IReadOnlyList<CaseValue> CaseValues, IReadOnlyList<PayrunJob> Jobs)
    {
        public IEnumerable<JobResult> Run(DateTime runDate)
        {
            var imported = CaseValues.Select(x => (x, x.Created ?? CreatedObjectDate ?? runDate)).ToList();
            var payrun = new Payrun(imported);
            foreach (var job in Jobs)
            {
                var actual = payrun.BaseSalary(job.Period, job.EvaluationDate ?? runDate);
                yield return new(job.Name, actual, actual == job.ExpectedBaseSalary);
            }
        }
    }
}
