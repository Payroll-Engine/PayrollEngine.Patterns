using System.Globalization;

namespace PayrollEngine.Patterns.ModelInCalculationPath;

/// <summary>
/// Model in the Calculation Path — structural code
/// </summary>
public static class Structural
{
    /// <summary>
    /// Run the example
    /// </summary>
    /// <param name="output">The output writer</param>
    public static void Run(TextWriter output)
    {
        // a model answers the same question differently on each call
        var model = new Model(1.01m, 0.99m);
        var inPath = new ModelCalculation(model);
        var run = inPath.Calculate(100m);
        var replay = inPath.Calculate(100m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Model in the calculation path: run {run:0.##}, replay {replay:0.##}; model calls {model.Calls}"));

        var edgeModel = new Model(1.01m, 0.99m);
        var core = new DeterministicCalculation(factor: 1m);
        output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"Deterministic core: run {core.Calculate(100m):0.##}, replay {core.Calculate(100m):0.##}; model calls {edgeModel.Calls}"));
    }

    /// <summary>
    /// A model whose answers vary between calls
    /// </summary>
    internal sealed class Model(params decimal[] answers)
    {
        public int Calls { get; private set; }

        public decimal Factor() => answers[Calls++ % answers.Length];
    }

    /// <summary>
    /// The 'AntiPattern': the calculation asks the model on every run
    /// </summary>
    internal sealed class ModelCalculation(Model model)
    {
        public decimal Calculate(decimal value) => value * model.Factor();
    }

    /// <summary>
    /// The 'RefactoredSolution': the calculation reads a factor that was decided and stored before the run
    /// </summary>
    internal sealed class DeterministicCalculation(decimal factor)
    {
        public decimal Calculate(decimal value) => value * factor;
    }
}
