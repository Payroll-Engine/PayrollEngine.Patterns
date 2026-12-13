using System.Globalization;

namespace PayrollEngine.Patterns.OrdinalPipeline;

/// <summary>
/// Ordinal Pipeline — real-world code: wage types from income to net salary in number order
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // the income tax rate is illustrative, not statutory
        WageType[] wageTypes =
        [
            new(6500, "NetSalary", x => x.Value(5000) - x.Value(5100)),
            new(1000, "BaseSalary", x => x.Employee.Salary),
            new(5100, "IncomeTax", x => x.Value(5000) * 0.20m),
            new(1100, "Overtime", x => x.Employee.OvertimeHours * 40m),
            new(5000, "GrossSalary", x => x.Range(1000, 4999))
        ];
        var employee = new Employee(Salary: 5000m, OvertimeHours: 10m);

        var payrun = new Payrun(wageTypes);
        output.WriteLine($"Execution order: {string.Join(", ", payrun.Order.Select(x => $"{x.Number} {x.Name}"))}");
        var results = payrun.Calculate(employee);
        var values = results.Select(x => string.Create(CultureInfo.InvariantCulture, $"{x.Name} {x.Value:N2}"));
        output.WriteLine($"Results: {string.Join(", ", values)}");

        try
        {
            new Payrun([.. wageTypes, new WageType(1200, "Bonus", x => x.Value(5000) * 0.10m)]).Calculate(employee);
        }
        catch (InvalidOperationException exception)
        {
            output.WriteLine($"Bonus 1200 on 10% of GrossSalary: rejected, {exception.Message}");
        }
    }

    /// <summary>
    /// The employee case values
    /// </summary>
    internal sealed record Employee(decimal Salary, decimal OvertimeHours);

    /// <summary>
    /// The 'Step': a wage type; its number is its position in the payrun
    /// </summary>
    internal sealed record WageType(int Number, string Name, Func<WageTypeView, decimal> Value);

    /// <summary>
    /// A calculated wage type result
    /// </summary>
    internal sealed record WageTypeResult(int Number, string Name, decimal Value);

    /// <summary>
    /// The 'View': the employee and the results of lower wage type numbers
    /// </summary>
    internal sealed class WageTypeView(int current, Employee employee, IReadOnlyDictionary<int, decimal> results)
    {
        public Employee Employee => employee;

        public decimal Value(int number) =>
            number < current
                ? results.GetValueOrDefault(number)
                : throw new InvalidOperationException($"wage type {current} reads {number}, which runs later");

        public decimal Range(int from, int to) =>
            to < current
                ? results.Where(x => x.Key >= from && x.Key <= to).Sum(x => x.Value)
                : throw new InvalidOperationException($"wage type {current} reads up to {to}, which runs later");
    }

    /// <summary>
    /// The 'Pipeline': the payrun executes the wage types in ascending number order
    /// </summary>
    internal sealed class Payrun(IEnumerable<WageType> wageTypes)
    {
        private readonly List<WageType> ordered = wageTypes.OrderBy(x => x.Number).ToList();

        public IReadOnlyList<WageType> Order => ordered;

        public IReadOnlyList<WageTypeResult> Calculate(Employee employee)
        {
            var values = new Dictionary<int, decimal>();
            var results = new List<WageTypeResult>();
            foreach (var wageType in ordered)
            {
                var value = wageType.Value(new WageTypeView(wageType.Number, employee, values));
                values[wageType.Number] = value;
                results.Add(new(wageType.Number, wageType.Name, value));
            }
            return results;
        }
    }
}
