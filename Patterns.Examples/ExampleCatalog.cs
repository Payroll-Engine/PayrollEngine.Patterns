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
            ["ApplicabilityVsKnowledge.Structural"] = ApplicabilityVsKnowledge.Structural.Run,
            ["ApplicabilityVsKnowledge.RealWorld"] = ApplicabilityVsKnowledge.RealWorld.Run,
            ["CaseChange.Structural"] = CaseChange.Structural.Run,
            ["CaseChange.RealWorld"] = CaseChange.RealWorld.Run,
            ["DeterministicCoreIntelligentEdge.Structural"] = DeterministicCoreIntelligentEdge.Structural.Run,
            ["DeterministicCoreIntelligentEdge.RealWorld"] = DeterministicCoreIntelligentEdge.RealWorld.Run,
            ["DirectTargetPeriodComputation.Structural"] = DirectTargetPeriodComputation.Structural.Run,
            ["DirectTargetPeriodComputation.RealWorld"] = DirectTargetPeriodComputation.RealWorld.Run,
            ["EvaluationContextEcho.Structural"] = EvaluationContextEcho.Structural.Run,
            ["EvaluationContextEcho.RealWorld"] = EvaluationContextEcho.RealWorld.Run,
            ["EvaluationPoint.Structural"] = EvaluationPoint.Structural.Run,
            ["EvaluationPoint.RealWorld"] = EvaluationPoint.RealWorld.Run,
            ["SegmentPreservingArithmetic.Structural"] = SegmentPreservingArithmetic.Structural.Run,
            ["SegmentPreservingArithmetic.RealWorld"] = SegmentPreservingArithmetic.RealWorld.Run,
            ["SteppedVsContinuousValidity.Structural"] = SteppedVsContinuousValidity.Structural.Run,
            ["SteppedVsContinuousValidity.RealWorld"] = SteppedVsContinuousValidity.RealWorld.Run,
            ["TemporalValueSemantics.Structural"] = TemporalValueSemantics.Structural.Run,
            ["TemporalValueSemantics.RealWorld"] = TemporalValueSemantics.RealWorld.Run
        };
}
