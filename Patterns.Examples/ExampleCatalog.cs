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
            ["AuditReplay.Structural"] = AuditReplay.Structural.Run,
            ["AuditReplay.RealWorld"] = AuditReplay.RealWorld.Run,
            ["BaselinePreservation.Structural"] = BaselinePreservation.Structural.Run,
            ["BaselinePreservation.RealWorld"] = BaselinePreservation.RealWorld.Run,
            ["CancellationStrategy.Structural"] = CancellationStrategy.Structural.Run,
            ["CancellationStrategy.RealWorld"] = CancellationStrategy.RealWorld.Run,
            ["CaseChange.Structural"] = CaseChange.Structural.Run,
            ["CaseChange.RealWorld"] = CaseChange.RealWorld.Run,
            ["CaseSlot.Structural"] = CaseSlot.Structural.Run,
            ["CaseSlot.RealWorld"] = CaseSlot.RealWorld.Run,
            ["ConstrainedAccumulator.Structural"] = ConstrainedAccumulator.Structural.Run,
            ["ConstrainedAccumulator.RealWorld"] = ConstrainedAccumulator.RealWorld.Run,
            ["DeterministicCoreIntelligentEdge.Structural"] = DeterministicCoreIntelligentEdge.Structural.Run,
            ["DeterministicCoreIntelligentEdge.RealWorld"] = DeterministicCoreIntelligentEdge.RealWorld.Run,
            ["DifferenceSettlement.Structural"] = DifferenceSettlement.Structural.Run,
            ["DifferenceSettlement.RealWorld"] = DifferenceSettlement.RealWorld.Run,
            ["DirectTargetPeriodComputation.Structural"] = DirectTargetPeriodComputation.Structural.Run,
            ["DirectTargetPeriodComputation.RealWorld"] = DirectTargetPeriodComputation.RealWorld.Run,
            ["EvaluationContextEcho.Structural"] = EvaluationContextEcho.Structural.Run,
            ["EvaluationContextEcho.RealWorld"] = EvaluationContextEcho.RealWorld.Run,
            ["EvaluationPoint.Structural"] = EvaluationPoint.Structural.Run,
            ["EvaluationPoint.RealWorld"] = EvaluationPoint.RealWorld.Run,
            ["LatestPerPeriodAggregation.Structural"] = LatestPerPeriodAggregation.Structural.Run,
            ["LatestPerPeriodAggregation.RealWorld"] = LatestPerPeriodAggregation.RealWorld.Run,
            ["LayeredRegulation.Structural"] = LayeredRegulation.Structural.Run,
            ["LayeredRegulation.RealWorld"] = LayeredRegulation.RealWorld.Run,
            ["NamedScenario.Structural"] = NamedScenario.Structural.Run,
            ["NamedScenario.RealWorld"] = NamedScenario.RealWorld.Run,
            ["OrdinalPipeline.Structural"] = OrdinalPipeline.Structural.Run,
            ["OrdinalPipeline.RealWorld"] = OrdinalPipeline.RealWorld.Run,
            ["OriginPeriodRecalculation.Structural"] = OriginPeriodRecalculation.Structural.Run,
            ["OriginPeriodRecalculation.RealWorld"] = OriginPeriodRecalculation.RealWorld.Run,
            ["PayrunBlackboard.Structural"] = PayrunBlackboard.Structural.Run,
            ["PayrunBlackboard.RealWorld"] = PayrunBlackboard.RealWorld.Run,
            ["PeriodGuard.Structural"] = PeriodGuard.Structural.Run,
            ["PeriodGuard.RealWorld"] = PeriodGuard.RealWorld.Run,
            ["RegulationShare.Structural"] = RegulationShare.Structural.Run,
            ["RegulationShare.RealWorld"] = RegulationShare.RealWorld.Run,
            ["RetroBoundaryGuard.Structural"] = RetroBoundaryGuard.Structural.Run,
            ["RetroBoundaryGuard.RealWorld"] = RetroBoundaryGuard.RealWorld.Run,
            ["RulesDataSeparation.Structural"] = RulesDataSeparation.Structural.Run,
            ["RulesDataSeparation.RealWorld"] = RulesDataSeparation.RealWorld.Run,
            ["ScopeLadder.Structural"] = ScopeLadder.Structural.Run,
            ["ScopeLadder.RealWorld"] = ScopeLadder.RealWorld.Run,
            ["SegmentPreservingArithmetic.Structural"] = SegmentPreservingArithmetic.Structural.Run,
            ["SegmentPreservingArithmetic.RealWorld"] = SegmentPreservingArithmetic.RealWorld.Run,
            ["SelfExpiringValue.Structural"] = SelfExpiringValue.Structural.Run,
            ["SelfExpiringValue.RealWorld"] = SelfExpiringValue.RealWorld.Run,
            ["SingleProration.Structural"] = SingleProration.Structural.Run,
            ["SingleProration.RealWorld"] = SingleProration.RealWorld.Run,
            ["SteppedVsContinuousValidity.Structural"] = SteppedVsContinuousValidity.Structural.Run,
            ["SteppedVsContinuousValidity.RealWorld"] = SteppedVsContinuousValidity.RealWorld.Run,
            ["StubWageType.Structural"] = StubWageType.Structural.Run,
            ["StubWageType.RealWorld"] = StubWageType.RealWorld.Run,
            ["SupplementNeverEdit.Structural"] = SupplementNeverEdit.Structural.Run,
            ["SupplementNeverEdit.RealWorld"] = SupplementNeverEdit.RealWorld.Run,
            ["TemporalValueSemantics.Structural"] = TemporalValueSemantics.Structural.Run,
            ["TemporalValueSemantics.RealWorld"] = TemporalValueSemantics.RealWorld.Run,
            ["TritemporalEventSourcing.Structural"] = TritemporalEventSourcing.Structural.Run,
            ["TritemporalEventSourcing.RealWorld"] = TritemporalEventSourcing.RealWorld.Run
        };
}
