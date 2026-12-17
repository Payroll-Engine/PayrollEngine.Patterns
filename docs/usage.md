---
description: How to use the payroll pattern language — run the C# examples and their tests, and apply the language with AI agents through llms.txt and agent skills.
---

# Usage

The language can be used in two ways: by running its code examples and tests, and by letting an AI agent apply it to an existing system.

## Code Examples

All examples are plain C# (.NET 10) without dependencies. The code shown on a page is included from the compiled source. Clone the repository to run the tests and the examples.

### Tests

The tests are in [`Patterns.Tests`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/Patterns.Tests): an output test asserts that each example writes exactly the output shown on its page, and the tests of each pattern and anti-pattern assert its rules on the example code. Run all tests:

```
dotnet run --project Patterns.Tests
```

### Examples

The examples are in [`Patterns.Examples`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/Patterns.Examples), one folder per pattern or anti-pattern. Each pattern and anti-pattern has two runnable examples:

- `<Example>.Structural` — the structure with abstract names, shown in the section *Structural code* of its page
- `<Example>.RealWorld` — the structure in a payroll scenario, shown in the section *Real-world code*

[`Patterns.Runner`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/Patterns.Runner) runs one example by its name; without a name it lists all examples. The two examples of [Case Slot](patterns/CaseSlot.md):

```
dotnet run --project Patterns.Runner -- CaseSlot.Structural
```

**Output**

```text
--8<-- "Patterns.Examples/CaseSlot/Structural.output.txt"
```

```
dotnet run --project Patterns.Runner -- CaseSlot.RealWorld
```

**Output**

```text
--8<-- "Patterns.Examples/CaseSlot/RealWorld.output.txt"
```

| Pattern | Example |
|:--|:--|
| [Addressable Value](patterns/AddressableValue.md) | `AddressableValue` |
| [Case Change](patterns/CaseChange.md) | `CaseChange` |
| [Supplement, Never Edit](patterns/SupplementNeverEdit.md) | `SupplementNeverEdit` |
| [Tritemporal Event Sourcing](patterns/TritemporalEventSourcing.md) | `TritemporalEventSourcing` |
| [Evaluation Point](patterns/EvaluationPoint.md) | `EvaluationPoint` |
| [Applicability vs. Knowledge](patterns/ApplicabilityVsKnowledge.md) | `ApplicabilityVsKnowledge` |
| [Stepped vs. Continuous Validity](patterns/SteppedVsContinuousValidity.md) | `SteppedVsContinuousValidity` |
| [Period Assignment](patterns/PeriodAssignment.md) | `PeriodAssignment` |
| [Temporal Value Semantics](patterns/TemporalValueSemantics.md) | `TemporalValueSemantics` |
| [Segment-Preserving Arithmetic](patterns/SegmentPreservingArithmetic.md) | `SegmentPreservingArithmetic` |
| [Self-Expiring Value](patterns/SelfExpiringValue.md) | `SelfExpiringValue` |
| [Direct Target-Period Computation](patterns/DirectTargetPeriodComputation.md) | `DirectTargetPeriodComputation` |
| [Evaluation Context Echo](patterns/EvaluationContextEcho.md) | `EvaluationContextEcho` |
| [Layered Regulation](patterns/LayeredRegulation.md) | `LayeredRegulation` |
| [Rules/Data Separation](patterns/RulesDataSeparation.md) | `RulesDataSeparation` |
| [Stub Wage Type](patterns/StubWageType.md) | `StubWageType` |
| [Regulation Share](patterns/RegulationShare.md) | `RegulationShare` |
| [Scope Ladder](patterns/ScopeLadder.md) | `ScopeLadder` |
| [Ordinal Pipeline](patterns/OrdinalPipeline.md) | `OrdinalPipeline` |
| [Constrained Accumulator](patterns/ConstrainedAccumulator.md) | `ConstrainedAccumulator` |
| [Period Guard](patterns/PeriodGuard.md) | `PeriodGuard` |
| [Single Proration](patterns/SingleProration.md) | `SingleProration` |
| [Payrun Blackboard](patterns/PayrunBlackboard.md) | `PayrunBlackboard` |
| [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md) | `OriginPeriodRecalculation` |
| [Difference Settlement](patterns/DifferenceSettlement.md) | `DifferenceSettlement` |
| [Cancellation Strategy](patterns/CancellationStrategy.md) | `CancellationStrategy` |
| [Baseline Preservation](patterns/BaselinePreservation.md) | `BaselinePreservation` |
| [Latest-per-Period Aggregation](patterns/LatestPerPeriodAggregation.md) | `LatestPerPeriodAggregation` |
| [Retro Boundary Guard](patterns/RetroBoundaryGuard.md) | `RetroBoundaryGuard` |
| [Regulation-Driven Form](patterns/RegulationDrivenForm.md) | `RegulationDrivenForm` |
| [Progressive Availability](patterns/ProgressiveAvailability.md) | `ProgressiveAvailability` |
| [Validate at the Gate](patterns/ValidateAtTheGate.md) | `ValidateAtTheGate` |
| [Case Slot](patterns/CaseSlot.md) | `CaseSlot` |
| [Derived Default](patterns/DerivedDefault.md) | `DerivedDefault` |
| [Named Scenario](patterns/NamedScenario.md) | `NamedScenario` |
| [Audit Replay](patterns/AuditReplay.md) | `AuditReplay` |
| [Time-Pinned Test](patterns/TimePinnedTest.md) | `TimePinnedTest` |
| [External Oracle](patterns/ExternalOracle.md) | `ExternalOracle` |
| [Double-Run Regression](patterns/DoubleRunRegression.md) | `DoubleRunRegression` |
| [Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md) | `EvidenceBackedParameter` |
| [Source Drift Detection](patterns/SourceDriftDetection.md) | `SourceDriftDetection` |
| [Re-Verify on Rollover](patterns/ReVerifyOnRollover.md) | `ReVerifyOnRollover` |
| [Deterministic Core, Intelligent Edge](patterns/DeterministicCoreIntelligentEdge.md) | `DeterministicCoreIntelligentEdge` |
| [Global Value Scope](patterns/GlobalValueScope.md) | `GlobalValueScope` |
| [Untyped EAV](antipatterns/UntypedEav.md) | `UntypedEav` |
| [Wide Effective-Dated Row](antipatterns/WideEffectiveDatedRow.md) | `WideEffectiveDatedRow` |
| [Delete as Undo](antipatterns/DeleteAsUndo.md) | `DeleteAsUndo` |
| [Double Proration](antipatterns/DoubleProration.md) | `DoubleProration` |
| [Context Stripping](antipatterns/ContextStripping.md) | `ContextStripping` |
| [Double Negation](antipatterns/DoubleNegation.md) | `DoubleNegation` |
| [Whitelist Selection](antipatterns/WhitelistSelection.md) | `WhitelistSelection` |
| [Backpay Field](antipatterns/BackpayField.md) | `BackpayField` |
| [Naive Period Sum](antipatterns/NaivePeriodSum.md) | `NaivePeriodSum` |
| [Retro Switch-off as Workaround](antipatterns/RetroSwitchOff.md) | `RetroSwitchOff` |
| [Late Validation](antipatterns/LateValidation.md) | `LateValidation` |
| [Coincidental Match](antipatterns/CoincidentalMatch.md) | `CoincidentalMatch` |
| [Silent Carry-Forward](antipatterns/SilentCarryForward.md) | `SilentCarryForward` |
| [Model in the Calculation Path](antipatterns/ModelInCalculationPath.md) | `ModelInCalculationPath` |

## AI Agents

Language models find the site index in [`llms.txt`](https://patterns.payrollengine.org/llms.txt) and the text of all pages in one file in [`llms-full.txt`](https://patterns.payrollengine.org/llms-full.txt).

Agent skills apply the language to an existing system:

- [`payroll-patterns-review`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-review) — reviews the system for the anti-patterns ([Review an Existing System](start.md#review))
- [`payroll-patterns-test`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-test) — writes its regression tests ([Test and Release Rule Changes](start.md#testing))
- [`payroll-patterns-known-use`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-known-use) — drafts the report of a known use ([Maturity](index.md#maturity))

Copy the folder of a skill into the skill folder of your agent, for example `.cursor/skills/` or `.claude/skills/`.
