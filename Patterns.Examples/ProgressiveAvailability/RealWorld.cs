namespace PayrollEngine.Patterns.ProgressiveAvailability;

/// <summary>
/// Progressive Availability — real-world code: the employment cases offered by employment type
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        var catalog = new CaseCatalog(
        [
            new Case("Employment", ["EmploymentType"], _ => true),
            new Case("PartTime", ["WeeklyHours"], x => x.EmploymentType == "PartTime"),
            new Case("Apprenticeship", ["ApprenticeshipEnd", "TrainingAllowance"], x => x.EmploymentType == "Apprentice"),
            new Case("Salary", ["Salary"], x => x.EmploymentType is not null and not "Apprentice")
        ]);

        output.WriteLine($"New employee: {string.Join(", ", catalog.Available(new EmployeeValues()))}");
        foreach (var type in new[] { "FullTime", "PartTime", "Apprentice" })
        {
            output.WriteLine($"{type}: {string.Join(", ", catalog.Available(new EmployeeValues { EmploymentType = type }))}");
        }
        output.WriteLine($"Without availability: {string.Join(", ", catalog.Cases.Select(x => x.Name))} for every employee");

        try
        {
            catalog.AddCaseChange(new EmployeeValues { EmploymentType = "Apprentice" }, "Salary");
        }
        catch (InvalidOperationException exception)
        {
            output.WriteLine($"Salary for an apprentice: rejected, {exception.Message}");
        }
    }

    /// <summary>
    /// The employee values entered so far
    /// </summary>
    internal sealed record EmployeeValues
    {
        public string? EmploymentType { get; init; }
    }

    /// <summary>
    /// The 'Field': a case with its fields and its availability condition
    /// </summary>
    internal sealed record Case(string Name, IReadOnlyList<string> Fields, Func<EmployeeValues, bool> Available);

    /// <summary>
    /// The 'Form': offers the available cases and accepts case changes for them only
    /// </summary>
    internal sealed class CaseCatalog(IReadOnlyList<Case> cases)
    {
        public IReadOnlyList<Case> Cases => cases;

        public IEnumerable<string> Available(EmployeeValues values) =>
            cases.Where(x => x.Available(values)).Select(x => x.Name);

        public void AddCaseChange(EmployeeValues values, string caseName)
        {
            if (!Available(values).Contains(caseName))
            {
                throw new InvalidOperationException($"case {caseName} is not available");
            }
        }
    }
}
