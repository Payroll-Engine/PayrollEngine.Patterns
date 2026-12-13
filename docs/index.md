# Payroll Patterns

A pattern language for **regulated periodic calculation**: applying effective-dated rules to effective-dated facts, period by period, with results that must be reproducible to the cent. Payroll is the primary domain; insurance premium rating, pension administration and utility billing face the same forces.

The language complements the general catalogs — the Gang of Four, Fowler's *Patterns of Enterprise Application Architecture* and his temporal and accounting patterns — with the forces specific to this domain: rules that change by effective date, corrections that reach back into closed periods, values that change in the middle of a period, and calculations that must be repeated under an earlier or a later knowledge state.

## Pattern Map

```mermaid
graph LR
  AV["Addressable Value"]
  CC["Case Change"]
  TES["Tritemporal Event Sourcing"]
  AV --> TES
  CC --> TES
  SNE["Supplement, Never Edit"] --> CC
  AV --> CC
  CC --> CS["Cancellation Strategy"]
  AV --> SLOT["Case Slot"]
  AV --> SL["Scope Ladder"]
  SL --> GVS["Global Value Scope"]
  TES --> EP["Evaluation Point"]
  TES --> SCV["Stepped vs. Continuous Validity"]
  TES --> TVS["Temporal Value Semantics"]
  SCV --> SEV["Self-Expiring Value"]
  EP --> AVK["Applicability vs. Knowledge"]
  EP --> OPR["Origin-Period Recalculation"]
  EP --> NS["Named Scenario"]
  EP --> AR["Audit Replay"]
  EP --> ECE["Evaluation Context Echo"]
  EP --> TPT["Time-Pinned Test"]
  TPT --> EO["External Oracle"]
  NS --> DTP["Direct Target-Period Computation"]
  OPR --> DS["Difference Settlement"]
  OPR --> BP["Baseline Preservation"]
  OPR --> LPA["Latest-per-Period Aggregation"]
  OPR --> RBG["Retro Boundary Guard"]
  LPA --> DRR["Double-Run Regression"]
  TVS --> SPA["Segment-Preserving Arithmetic"]
  TVS --> SP["Single Proration"]
  SCV --> RDS["Rules/Data Separation"]
  RDS --> EBP["Evidence-Backed Parameter"]
  LR["Layered Regulation"] --> STUB["Stub Wage Type"]
  LR --> RDF["Regulation-Driven Form"]
  LR --> RDS
  LR --> RS["Regulation Share"]
  RDF --> PA["Progressive Availability"]
  RDF --> VG["Validate at the Gate"]
  RDF --> DD["Derived Default"]
  OP["Ordinal Pipeline"] --> CA["Constrained Accumulator"]
  OP --> PG["Period Guard"]
  OP --> PB["Payrun Blackboard"]
  DCIE["Deterministic Core, Intelligent Edge"] --> ECE

  classDef novel fill:#2f855a,stroke:#9ae6b4,stroke-width:3px,color:#ffffff
  classDef payroll fill:#b7791f,stroke:#fbd38d,stroke-width:1px,color:#ffffff
  classDef classic fill:#2b6cb0,stroke:#90cdf4,stroke-width:1px,stroke-dasharray:4 3,color:#ffffff

  class AV,TES,EP,SCV,TVS,AVK,ECE,DTP,SPA,DCIE novel
  class LR,OP,CA,OPR,DS,CS,SLOT,LPA,SP,RDS,SL,GVS,RBG,TPT,DRR payroll
  class CC,SNE,NS,AR,BP,STUB,RDF,PG,EBP,SEV,RS,PB,PA,VG,DD,EO classic
  click AV href "patterns/AddressableValue/"
  click CC href "patterns/CaseChange/"
  click TES href "patterns/TritemporalEventSourcing/"
  click SNE href "patterns/SupplementNeverEdit/"
  click CS href "patterns/CancellationStrategy/"
  click SLOT href "patterns/CaseSlot/"
  click SL href "patterns/ScopeLadder/"
  click GVS href "patterns/GlobalValueScope/"
  click EP href "patterns/EvaluationPoint/"
  click SCV href "patterns/SteppedVsContinuousValidity/"
  click TVS href "patterns/TemporalValueSemantics/"
  click SEV href "patterns/SelfExpiringValue/"
  click AVK href "patterns/ApplicabilityVsKnowledge/"
  click OPR href "patterns/OriginPeriodRecalculation/"
  click NS href "patterns/NamedScenario/"
  click AR href "patterns/AuditReplay/"
  click ECE href "patterns/EvaluationContextEcho/"
  click TPT href "patterns/TimePinnedTest/"
  click EO href "patterns/ExternalOracle/"
  click DTP href "patterns/DirectTargetPeriodComputation/"
  click DS href "patterns/DifferenceSettlement/"
  click BP href "patterns/BaselinePreservation/"
  click LPA href "patterns/LatestPerPeriodAggregation/"
  click RBG href "patterns/RetroBoundaryGuard/"
  click DRR href "patterns/DoubleRunRegression/"
  click SPA href "patterns/SegmentPreservingArithmetic/"
  click SP href "patterns/SingleProration/"
  click RDS href "patterns/RulesDataSeparation/"
  click EBP href "patterns/EvidenceBackedParameter/"
  click LR href "patterns/LayeredRegulation/"
  click STUB href "patterns/StubWageType/"
  click RDF href "patterns/RegulationDrivenForm/"
  click RS href "patterns/RegulationShare/"
  click PA href "patterns/ProgressiveAvailability/"
  click VG href "patterns/ValidateAtTheGate/"
  click DD href "patterns/DerivedDefault/"
  click OP href "patterns/OrdinalPipeline/"
  click CA href "patterns/ConstrainedAccumulator/"
  click PG href "patterns/PeriodGuard/"
  click PB href "patterns/PayrunBlackboard/"
  click DCIE href "patterns/DeterministicCoreIntelligentEdge/"
```

| Marking | Meaning |
|:---|:---|
| Green, bold border | Novel — not covered by existing catalogs |
| Amber | Established in payroll systems, described in its payroll form |
| Blue, dashed border | Payroll application of a classic pattern |

Select a pattern on the map to open its page. The navigation marks each pattern with the same color.

The language rests on a data foundation — the single value, not the record, is the unit of storage (Addressable Value), and every value enters the system through a change set that carries its history (Case Change) — and has three roots: **time** (Tritemporal Event Sourcing), **composition** (Layered Regulation) and **pipeline** (Ordinal Pipeline).

## Page Structure

Every pattern page follows the same structure:

| Section | Content |
|:---|:---|
| **Intent** | The pattern in one sentence |
| **Context, Problem, Forces** | When the pattern applies and which concerns it balances |
| **Solution** | The resolution, independent of a specific implementation |
| **Structure** | Class diagram of the participants |
| **Participants** | The roles, with the class names of the real-world code in parentheses |
| **Structural code** | The pattern with abstract role names, runnable, with output |
| **Real-world code** | The pattern in a payroll scenario, runnable, with output |
| **Consequences** | Benefits and liabilities |
| **Known Uses** | Systems that apply the pattern |
| **Related Patterns** | Patterns in this language and in established catalogs |

## Maturity

| Level | Meaning |
|:---|:---|
| **Pattern** | At least three independent known uses |
| **Proto-pattern** | Fewer than three known uses — contributions of further known uses are welcome |

## Code Examples

All examples are plain C# (.NET 10) without dependencies. The code shown on a page is included from the compiled source, and a test asserts that each example writes exactly the output shown.

## Patterns

| Pattern | Category | Maturity |
|:---|:---|:---|
| [Addressable Value](patterns/AddressableValue.md) | Data Foundation | Proto-pattern |
| [Case Change](patterns/CaseChange.md) | Data Foundation | Proto-pattern |
| [Supplement, Never Edit](patterns/SupplementNeverEdit.md) | Data Foundation | Proto-pattern |
| [Tritemporal Event Sourcing](patterns/TritemporalEventSourcing.md) | Temporal | Proto-pattern |
| [Evaluation Point](patterns/EvaluationPoint.md) | Temporal | Proto-pattern |
| [Applicability vs. Knowledge](patterns/ApplicabilityVsKnowledge.md) | Temporal | Proto-pattern |
| [Stepped vs. Continuous Validity](patterns/SteppedVsContinuousValidity.md) | Temporal | Proto-pattern |
| [Temporal Value Semantics](patterns/TemporalValueSemantics.md) | Temporal | Proto-pattern |
| [Segment-Preserving Arithmetic](patterns/SegmentPreservingArithmetic.md) | Temporal | Proto-pattern |
| [Self-Expiring Value](patterns/SelfExpiringValue.md) | Temporal | Proto-pattern |
| [Direct Target-Period Computation](patterns/DirectTargetPeriodComputation.md) | Temporal | Proto-pattern |
| [Evaluation Context Echo](patterns/EvaluationContextEcho.md) | Temporal | Proto-pattern |
| [Layered Regulation](patterns/LayeredRegulation.md) | Structural | Proto-pattern |
| [Rules/Data Separation](patterns/RulesDataSeparation.md) | Structural | Proto-pattern |
| [Stub Wage Type](patterns/StubWageType.md) | Structural | Proto-pattern |
| [Regulation Share](patterns/RegulationShare.md) | Structural | Proto-pattern |
| [Scope Ladder](patterns/ScopeLadder.md) | Structural | Proto-pattern |
| [Ordinal Pipeline](patterns/OrdinalPipeline.md) | Calculation | Proto-pattern |
| [Constrained Accumulator](patterns/ConstrainedAccumulator.md) | Calculation | Proto-pattern |
| [Period Guard](patterns/PeriodGuard.md) | Calculation | Proto-pattern |
| [Single Proration](patterns/SingleProration.md) | Calculation | Proto-pattern |
| [Payrun Blackboard](patterns/PayrunBlackboard.md) | Calculation | Proto-pattern |
| [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md) | Correction | Proto-pattern |
| [Difference Settlement](patterns/DifferenceSettlement.md) | Correction | Proto-pattern |
| [Cancellation Strategy](patterns/CancellationStrategy.md) | Correction | Proto-pattern |
| [Baseline Preservation](patterns/BaselinePreservation.md) | Correction | Proto-pattern |
| [Latest-per-Period Aggregation](patterns/LatestPerPeriodAggregation.md) | Correction | Proto-pattern |
| [Retro Boundary Guard](patterns/RetroBoundaryGuard.md) | Correction | Proto-pattern |
| [Regulation-Driven Form](patterns/RegulationDrivenForm.md) | Data Entry | Proto-pattern |
| [Progressive Availability](patterns/ProgressiveAvailability.md) | Data Entry | Proto-pattern |
| [Validate at the Gate](patterns/ValidateAtTheGate.md) | Data Entry | Proto-pattern |
| [Case Slot](patterns/CaseSlot.md) | Data Entry | Proto-pattern |
| [Derived Default](patterns/DerivedDefault.md) | Data Entry | Proto-pattern |
| [Named Scenario](patterns/NamedScenario.md) | Simulation and Audit | Proto-pattern |
| [Audit Replay](patterns/AuditReplay.md) | Simulation and Audit | Proto-pattern |
| [Time-Pinned Test](patterns/TimePinnedTest.md) | Verification | Proto-pattern |
| [External Oracle](patterns/ExternalOracle.md) | Verification | Proto-pattern |
| [Double-Run Regression](patterns/DoubleRunRegression.md) | Verification | Proto-pattern |
| [Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md) | Governance | Proto-pattern |
| [Deterministic Core, Intelligent Edge](patterns/DeterministicCoreIntelligentEdge.md) | Governance | Proto-pattern |
| [Global Value Scope](patterns/GlobalValueScope.md) | Integration | Proto-pattern |

## Anti-Patterns

An anti-pattern is a recurring solution that looks reasonable and produces wrong results. Each anti-pattern page shows the mistake and its refactored solution side by side, in the same runnable code:

| Section | Content |
|:---|:---|
| **Symptoms** | What shows in payslips, reports and runs |
| **Causes** | The design decision that produces the symptoms |
| **Consequences** | What the anti-pattern costs over time |
| **Refactored Solution** | The pattern that removes the cause |
| **Structural code** | Anti-pattern and refactored solution with abstract role names, runnable, with output |
| **Real-world code** | Both in a payroll scenario, runnable, with output |
| **Detection** | Tests, checks and reviews that find the anti-pattern |
| **Related Patterns** | Patterns in this language and in established catalogs |

| Anti-pattern | Symptom | Refactored solution |
|:---|:---|:---|
| [Untyped EAV](antipatterns/UntypedEav.md) | Silent conversion errors, values without valid time | [Addressable Value](patterns/AddressableValue.md) |
| [Wide Effective-Dated Row](antipatterns/WideEffectiveDatedRow.md) | Independent changes overwrite each other's timelines | [Addressable Value](patterns/AddressableValue.md) |
| [Delete as Undo](antipatterns/DeleteAsUndo.md) | Earlier payslips no longer reproducible | [Case Change](patterns/CaseChange.md) with a compensating cancellation |
| [Backpay Field](antipatterns/BackpayField.md) | Contributions and tax attributed to the wrong period | [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md) |
| [Naive Period Sum](antipatterns/NaivePeriodSum.md) | Year-to-date values double count corrections | [Latest-per-Period Aggregation](patterns/LatestPerPeriodAggregation.md) |
| [Double Proration](antipatterns/DoubleProration.md) | The day ratio enters a partial period twice | [Temporal Value Semantics](patterns/TemporalValueSemantics.md), [Segment-Preserving Arithmetic](patterns/SegmentPreservingArithmetic.md) |
| [Whitelist Selection](antipatterns/WhitelistSelection.md) | Wage types silently missing in a run | Exception Blacklist (idiom) |
| [Late Validation](antipatterns/LateValidation.md) | Missing results in the run, caused by input entered long before | [Validate at the Gate](patterns/ValidateAtTheGate.md) |
| [Retro Switch-off as Workaround](antipatterns/RetroSwitchOff.md) | Pending retroactive changes are swallowed | Fix the cause, keep retro detection on |
| [Context Stripping](antipatterns/ContextStripping.md) | A result silently reflects "now" instead of the requested knowledge state | [Evaluation Context Echo](patterns/EvaluationContextEcho.md) |
| [Double Negation](antipatterns/DoubleNegation.md) | Net pay wrong by twice the deductions | [Constrained Accumulator](patterns/ConstrainedAccumulator.md) |
| [Model in the Calculation Path](antipatterns/ModelInCalculationPath.md) | Results not reproducible, cost per payslip | [Deterministic Core, Intelligent Edge](patterns/DeterministicCoreIntelligentEdge.md) |
