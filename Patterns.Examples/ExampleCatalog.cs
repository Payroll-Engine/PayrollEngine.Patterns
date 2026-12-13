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
            ["AddressableValue.Structural"] = AddressableValue.Structural.Run,
            ["AddressableValue.RealWorld"] = AddressableValue.RealWorld.Run,
            ["CaseChange.Structural"] = CaseChange.Structural.Run,
            ["CaseChange.RealWorld"] = CaseChange.RealWorld.Run,
            ["EvaluationPoint.Structural"] = EvaluationPoint.Structural.Run,
            ["EvaluationPoint.RealWorld"] = EvaluationPoint.RealWorld.Run
        };
}
