namespace PayrollEngine.Patterns;

/// <summary>
/// Registry of all runnable pattern examples
/// </summary>
public static class ExampleCatalog
{
    /// <summary>
    /// Examples by name: <c>Pattern.Example</c>, e.g. <c>EvaluationPoint.Structural</c>
    /// </summary>
    public static IReadOnlyDictionary<string, Action<TextWriter>> Examples { get; } =
        new Dictionary<string, Action<TextWriter>>
        {
            ["EvaluationPoint.Structural"] = EvaluationPoint.Structural.Run,
            ["EvaluationPoint.RealWorld"] = EvaluationPoint.RealWorld.Run
        };
}
