using System.Globalization;

namespace PayrollEngine.Patterns.ModelInCalculationPath;

/// <summary>
/// Model in the Calculation Path — real-world code: a language model classifies an allowance as taxable or tax-free
/// </summary>
public static class RealWorld
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        const decimal salary = 5000m;
        const decimal allowance = 200m;

        var model = new AllowanceClassifier(true, false);
        var inPath = new ModelPayrun(model);
        var payrun = inPath.IncomeTax(salary, allowance);
        var replay = inPath.IncomeTax(salary, allowance);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Model classifies the allowance in the payrun: IncomeTax {payrun:N2}; audit replay {replay:N2}; model calls {model.Calls}"));

        // the classification was suggested at the edge, reviewed and stored as a case value
        var reviewed = new AllowanceClassifier(true, false);
        var core = new CaseValuePayrun(allowanceTaxable: true);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Classification stored as a case value: IncomeTax {core.IncomeTax(salary, allowance):N2}; audit replay {core.IncomeTax(salary, allowance):N2}; model calls during calculation {reviewed.Calls}"));
    }

    // the rate is illustrative, not statutory
    private const decimal TaxRate = 0.20m;

    /// <summary>
    /// A language model whose classification varies between calls
    /// </summary>
    internal sealed class AllowanceClassifier(params bool[] answers)
    {
        public int Calls { get; private set; }

        public bool IsTaxable(decimal allowance) => allowance > 0m && answers[Calls++ % answers.Length];
    }

    /// <summary>
    /// The 'AntiPattern': the payrun asks the model whether the allowance is taxable
    /// </summary>
    internal sealed class ModelPayrun(AllowanceClassifier classifier)
    {
        public decimal IncomeTax(decimal salary, decimal allowance) =>
            (salary + (classifier.IsTaxable(allowance) ? allowance : 0m)) * TaxRate;
    }

    /// <summary>
    /// The 'RefactoredSolution': the payrun reads the reviewed classification from a case value
    /// </summary>
    internal sealed class CaseValuePayrun(bool allowanceTaxable)
    {
        public decimal IncomeTax(decimal salary, decimal allowance) =>
            (salary + (allowanceTaxable ? allowance : 0m)) * TaxRate;
    }
}
