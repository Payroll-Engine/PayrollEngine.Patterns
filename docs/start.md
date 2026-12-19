---
description: Nine paths into the payroll pattern language, each starting from a problem — corrections, time, composition, calculation, data entry, simulation and audit, testing, statutory values, and AI — with the anti-patterns it prevents and the use case that applies it.
---

# Where to Start

The [pattern map](index.md#pattern-map) shows the whole language. This page starts from a problem instead: each path is a short pattern sequence — three patterns to read in this order — with the anti-patterns it prevents and the patterns to read next. The path is for reading; its [use case](methodology.md#use-cases) is for doing — the steps of the goal, each with the patterns it applies, and an agent skill that applies them to a system.

| If you … | Path | Use case |
|:---|:---|:---|
| correct results of closed periods | [Correction](#correction) | [Correct a Closed Period](usecases/CorrectClosedPeriod.md) |
| model values that change over time | [Time](#time) | [Model Values That Change Over Time](usecases/ModelChangingValues.md) |
| combine statutory, company and customer rules | [Composition](#composition) | [Combine Statutory, Company and Customer Rules](usecases/CombineRules.md) |
| structure the calculation of a period | [Calculation](#calculation) | [Structure the Calculation of a Period](usecases/StructurePeriodCalculation.md) |
| design the data entry | [Data entry](#data-entry) | [Design the Data Entry](usecases/DesignDataEntry.md) |
| simulate forecasts or audit past payslips | [Simulation and audit](#simulation-audit) | [Simulate a Forecast](usecases/SimulateForecast.md), [Audit a Past Payslip](usecases/AuditPastPayslip.md) |
| test and release rule changes | [Testing](#testing) | [Test a Rule Change](usecases/TestRuleChange.md) |
| keep statutory values current | [Statutory values](#statutory-values) | [Keep Statutory Values Current](usecases/KeepStatutoryValuesCurrent.md) |
| use AI without losing auditable results | [AI](#ai) | [Use AI Without Losing Auditable Results](usecases/UseAi.md) |
| review an existing system | [Review](#review) | [Review an Existing System](usecases/ReviewExistingSystem.md) |

## Correct Results of Closed Periods { #correction }

A raise, a late sick note or a wrong entry reaches back into periods that are already paid. The correction must be calculated with the rules of those periods and paid once, in the current period.

1. **[Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md)** — enter the correction with the date it originates from; the affected periods are recalculated with their own rules.
2. **[Difference Settlement](patterns/DifferenceSettlement.md)** — a delta rule settles the newest value minus the value as paid, exactly once, in the current run.
3. **[Baseline Preservation](patterns/BaselinePreservation.md)** — every period result is stored, including zero results, so that a correction always finds the value as paid.

*Prevents:* [Backpay Field](antipatterns/BackpayField.md), [Retro Switch-off as Workaround](antipatterns/RetroSwitchOff.md). *Read next:* [Latest-per-Period Aggregation](patterns/LatestPerPeriodAggregation.md), [Double-Run Regression](patterns/DoubleRunRegression.md).

*Use case:* [Correct a Closed Period](usecases/CorrectClosedPeriod.md).

## Model Values That Change Over Time { #time }

A value is valid from one date, becomes known on another, and is read by a calculation on a third. A model with one date cannot tell what applied from what was known.

1. **[Tritemporal Event Sourcing](patterns/TritemporalEventSourcing.md)** — every value is an event with transaction time and valid time, and the evaluation time is an input of the calculation.
2. **[Evaluation Point](patterns/EvaluationPoint.md)** — binds a complete calculation, not only a query, to a knowledge state in the past or the future.
3. **[Stepped vs. Continuous Validity](patterns/SteppedVsContinuousValidity.md)** — rule sets and tables replace each other whole, lifecycle data start, end and overlap per field — both resolved under the same knowledge filter.

*Prevents:* [Wide Effective-Dated Row](antipatterns/WideEffectiveDatedRow.md), [Untyped EAV](antipatterns/UntypedEav.md). *Read next:* [Addressable Value](patterns/AddressableValue.md), [Temporal Value Semantics](patterns/TemporalValueSemantics.md), [Applicability vs. Knowledge](patterns/ApplicabilityVsKnowledge.md), [Period Assignment](patterns/PeriodAssignment.md), [Supplement, Never Edit](patterns/SupplementNeverEdit.md).

*Use case:* [Model Values That Change Over Time](usecases/ModelChangingValues.md).

## Combine Statutory, Company and Customer Rules { #composition }

Law, industry, provider and employer add rules to the same payroll, and each changes on its own schedule. Copying the statutory rules per employer multiplies every legal change.

1. **[Layered Regulation](patterns/LayeredRegulation.md)** — regulations are stacked as layers; a higher layer adds objects or replaces one by its override key, and a rule with nothing to say delegates to the layer below.
2. **[Rules/Data Separation](patterns/RulesDataSeparation.md)** — logic and statutory values live in separately versioned regulations: the data changes with every new value, the rules only with a new method.
3. **[Stub Wage Type](patterns/StubWageType.md)** — the base reserves an extension point with a fixed position and fixed collectors for the employer-specific calculation.

*Read next:* [Regulation Share](patterns/RegulationShare.md), [Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md), [Regulation-Driven Form](patterns/RegulationDrivenForm.md).

*Use case:* [Combine Statutory, Company and Customer Rules](usecases/CombineRules.md).

## Structure the Calculation of a Period { #calculation }

A period result is the outcome of many dependent steps — gross, contributions, caps, net. When the order is implicit, a step reads a value that is not final yet, or a cap applies to a part instead of the total.

1. **[Ordinal Pipeline](patterns/OrdinalPipeline.md)** — every step has a number that is its execution order, and a step reads the results of lower numbers only.
2. **[Constrained Accumulator](patterns/ConstrainedAccumulator.md)** — wage types feed raw amounts; caps, floors and sign inversion apply to the accumulated total only.
3. **[Single Proration](patterns/SingleProration.md)** — the proration factor is computed once, early in the pipeline, and never applied to an amount derived from a prorated amount.

*Prevents:* [Double Proration](antipatterns/DoubleProration.md), [Double Negation](antipatterns/DoubleNegation.md), [Whitelist Selection](antipatterns/WhitelistSelection.md). *Read next:* [Period Guard](patterns/PeriodGuard.md), [Payrun Blackboard](patterns/PayrunBlackboard.md), [Temporal Value Semantics](patterns/TemporalValueSemantics.md).

*Use case:* [Structure the Calculation of a Period](usecases/StructurePeriodCalculation.md).

## Design the Data Entry { #data-entry }

Every country and employer needs different fields, and many fields depend on others. A screen per country cannot keep up with the rules, and invalid input reaches the calculation.

1. **[Regulation-Driven Form](patterns/RegulationDrivenForm.md)** — the form is derived from the fields the regulation layers declare.
2. **[Progressive Availability](patterns/ProgressiveAvailability.md)** — every case and field has an availability condition over the values entered so far; only what is available is offered and accepted.
3. **[Validate at the Gate](patterns/ValidateAtTheGate.md)** — every case change is validated before it is stored, including the rules across fields.

*Prevents:* [Late Validation](antipatterns/LateValidation.md). *Read next:* [Derived Default](patterns/DerivedDefault.md), [Case Slot](patterns/CaseSlot.md), [Case Change](patterns/CaseChange.md).

*Use case:* [Design the Data Entry](usecases/DesignDataEntry.md).

## Simulate Forecasts or Audit Past Payslips { #simulation-audit }

Planning asks what a raise will cost next year; an auditor asks why a payslip from three years ago shows this amount. Both questions are answered by the regular calculation under a different knowledge state — not by a second engine.

1. **[Evaluation Point](patterns/EvaluationPoint.md)** — the observation time is an input of the whole calculation.
2. **[Named Scenario](patterns/NamedScenario.md)** — assumed values carry a scenario name; inside the scenario they override production values, and its results are stored apart from production results.
3. **[Audit Replay](patterns/AuditReplay.md)** — the full calculation runs again with the evaluation time of the original run, and a later difference is explained by the inputs that changed since.

*Prevents:* [Delete as Undo](antipatterns/DeleteAsUndo.md) — a replay is only possible if nothing was overwritten. *Read next:* [Direct Target-Period Computation](patterns/DirectTargetPeriodComputation.md), [Evaluation Context Echo](patterns/EvaluationContextEcho.md), [Supplement, Never Edit](patterns/SupplementNeverEdit.md).

*Use cases:* [Simulate a Forecast](usecases/SimulateForecast.md), [Audit a Past Payslip](usecases/AuditPastPayslip.md).

## Test and Release Rule Changes { #testing }

Payroll tests depend on dates, and their expected values are easily copied from the system under test. A test that passes today may fail next month, and a test that agrees with the system proves nothing.

1. **[Time-Pinned Test](patterns/TimePinnedTest.md)** — transaction time, valid time and evaluation time are explicit in the test data.
2. **[External Oracle](patterns/ExternalOracle.md)** — expected values come from the statute, an official calculator or a hand derivation, never from the system under test.
3. **[Double-Run Regression](patterns/DoubleRunRegression.md)** — the same period runs twice before the following period is asserted, to expose results that are counted twice.

*Prevents:* [Naive Period Sum](antipatterns/NaivePeriodSum.md). *Read next:* [Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md), [Audit Replay](patterns/AuditReplay.md).

*Use case:* [Test a Rule Change](usecases/TestRuleChange.md).

An AI coding agent writes such tests with the agent skill [`payroll-patterns-test`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-test): it applies these three patterns and the test scenario of each anti-pattern in the test framework of the system at hand.

## Keep Statutory Values Current { #statutory-values }

Rates, ceilings and allowances change every year, and authorities correct their tables in between. A value verified once becomes wrong without any change in the system — when its source changes, or when it is copied into the next year.

1. **[Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md)** — a statutory value enters the rules only from a snapshot entry with its source, its legal reference and a record of its verification.
2. **[Source Drift Detection](patterns/SourceDriftDetection.md)** — a fingerprint of each source is compared with the source on a schedule; a changed source flags its values for a new verification.
3. **[Re-Verify on Rollover](patterns/ReVerifyOnRollover.md)** — the next cycle starts with every value open, and a value enters its rules only after a verification against a source of that cycle.

*Prevents:* [Silent Carry-Forward](antipatterns/SilentCarryForward.md), [Coincidental Match](antipatterns/CoincidentalMatch.md). *Read next:* [Rules/Data Separation](patterns/RulesDataSeparation.md), [Deterministic Core, Intelligent Edge](patterns/DeterministicCoreIntelligentEdge.md), [External Oracle](patterns/ExternalOracle.md).

*Use case:* [Keep Statutory Values Current](usecases/KeepStatutoryValuesCurrent.md).

## Use AI Without Losing Auditable Results { #ai }

AI can draft rules, find changed parameters and explain results. Inside the calculation, its answers vary between calls and versions, and a payslip can no longer be reproduced.

1. **[Deterministic Core, Intelligent Edge](patterns/DeterministicCoreIntelligentEdge.md)** — the calculation core makes no model calls; AI acts from outside, through the public API, and leaves rules, data and tests behind instead of decisions.
2. **[Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md)** — a statutory value enters the rules only from a snapshot entry with its source, its legal reference and a record of its verification.
3. **[Evaluation Context Echo](patterns/EvaluationContextEcho.md)** — every result carries its period and evaluation time, so that an agent at the edge can review what the core assumed.

*Prevents:* [Model in the Calculation Path](antipatterns/ModelInCalculationPath.md), [Context Stripping](antipatterns/ContextStripping.md). *Read next:* [External Oracle](patterns/ExternalOracle.md), [Evaluation Point](patterns/EvaluationPoint.md).

*Use case:* [Use AI Without Losing Auditable Results](usecases/UseAi.md).

## Review an Existing System { #review }

The [anti-patterns](index.md#anti-patterns) serve as a checklist: compare the *Symptoms* of each anti-pattern with the system, and use its *Detection* section to find it in code or data. The *Refactored Solution* leads to the pattern that replaces it.

An AI coding agent runs this review with the agent skill [`payroll-patterns-review`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-review): it searches code, schema and data for the signals of each anti-pattern, confirms a suspicion with the page, and reports each finding with its evidence, the refactored solution and the test that detects it. The skill links the pages instead of copying them, so the agent needs web access to confirm a finding.

*Use case:* [Review an Existing System](usecases/ReviewExistingSystem.md).
