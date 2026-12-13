using System.Globalization;

namespace PayrollEngine.Patterns.LayeredRegulation;

/// <summary>
/// Layered Regulation — real-world code: country, industry and employer regulations composed into one payroll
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
        var country = new Regulation("XX", Level: 1,
        [
            new WageType(1000, "BaseSalary", x => x.Employee.Salary),
            new WageType(5000, "IncomeTax", x => x.Gross * 0.20m),
            new WageType(9000, "NetSalary", x => x.Gross - x.Result(5000))
        ]);
        var industry = new Regulation("XX.Retail", Level: 2,
        [
            new WageType(1100, "SundayAllowance", x => x.Employee.SundayHours * x.Employee.HourlyRate * 0.50m)
        ]);
        var employer = new Regulation("XX.Retail.Acme", Level: 3,
        [
            new WageType(1100, "SundayAllowance", x => x.Employee.FullTime
                ? x.Employee.SundayHours * x.Employee.HourlyRate * 0.75m
                : null)
        ]);

        var payroll = new Payroll([country, industry, employer]);
        output.WriteLine("Composed payroll: " + string.Join(", ", payroll.Numbers.Select(number =>
            $"{number} {payroll.Name(number)} ({string.Join(" over ", payroll.Definitions(number))})")));

        var payrun = new Payrun(payroll);
        Employee[] employees =
        [
            new("anna.meyer", Salary: 5000m, SundayHours: 8m, FullTime: true),
            new("ben.keller", Salary: 2400m, SundayHours: 8m, FullTime: false)
        ];
        foreach (var employee in employees)
        {
            var results = payrun.Calculate(employee).Select(x => x.Number == 1100
                ? string.Create(CultureInfo.InvariantCulture, $"{x.Name} {x.Value:N2} ({x.Regulation})")
                : string.Create(CultureInfo.InvariantCulture, $"{x.Name} {x.Value:N2}"));
            output.WriteLine($"{employee.Identifier}: {string.Join(", ", results)}");
        }
    }

    /// <summary>
    /// The employee with the case values the wage types read
    /// </summary>
    internal sealed record Employee(string Identifier, decimal Salary, decimal SundayHours, bool FullTime)
    {
        public decimal HourlyRate => Salary / 160m;
    }

    /// <summary>
    /// The 'Rule': a wage type identified by its number, the override key; a null value delegates to the layer below
    /// </summary>
    internal sealed record WageType(int Number, string Name, Func<WageTypeContext, decimal?> Value);

    /// <summary>
    /// The 'Layer': a regulation on a payroll layer level
    /// </summary>
    internal sealed record Regulation(string Name, int Level, IReadOnlyList<WageType> WageTypes);

    /// <summary>
    /// A wage type result with the regulation that produced it
    /// </summary>
    internal sealed record WageTypeResult(int Number, string Name, decimal Value, string Regulation);

    /// <summary>
    /// The context of a wage type calculation: the employee and the results of lower wage type numbers
    /// </summary>
    internal sealed class WageTypeContext(Employee employee, IReadOnlyDictionary<int, decimal> results)
    {
        public Employee Employee => employee;

        public decimal Result(int number) => results.GetValueOrDefault(number);

        public decimal Gross => results.Where(x => x.Key is >= 1000 and < 5000).Sum(x => x.Value);
    }

    /// <summary>
    /// The 'Payroll': composes the regulations top-down by level
    /// </summary>
    internal sealed class Payroll(IEnumerable<Regulation> regulations)
    {
        private readonly List<Regulation> topDown = regulations.OrderByDescending(x => x.Level).ToList();

        public IEnumerable<int> Numbers => topDown.SelectMany(x => x.WageTypes).Select(x => x.Number).Distinct().Order();

        public string Name(int number) => Chain(number).First().WageType.Name;

        public IEnumerable<string> Definitions(int number) => Chain(number).Select(x => x.Regulation.Name);

        public IEnumerable<(Regulation Regulation, WageType WageType)> Chain(int number) =>
            topDown.SelectMany(regulation => regulation.WageTypes
                .Where(x => x.Number == number)
                .Select(x => (regulation, x)));
    }

    /// <summary>
    /// The payrun: calculates the composed wage types in number order
    /// </summary>
    internal sealed class Payrun(Payroll payroll)
    {
        public IReadOnlyList<WageTypeResult> Calculate(Employee employee)
        {
            var values = new Dictionary<int, decimal>();
            var results = new List<WageTypeResult>();
            foreach (var number in payroll.Numbers)
            {
                var context = new WageTypeContext(employee, values);
                foreach (var (regulation, wageType) in payroll.Chain(number))
                {
                    if (wageType.Value(context) is { } value)
                    {
                        values[number] = value;
                        results.Add(new(number, wageType.Name, value, regulation.Name));
                        break;
                    }
                }
            }
            return results;
        }
    }
}
