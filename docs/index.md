# Payroll Patterns

A pattern language for **regulated periodic calculation**: applying effective-dated rules to effective-dated facts, period by period, with results that must be reproducible to the cent. Payroll is the primary domain; insurance premium rating, pension administration and utility billing face the same forces.

The language complements the general catalogs — the Gang of Four, Fowler's *Patterns of Enterprise Application Architecture* and his temporal and accounting patterns — with the forces specific to this domain: rules that change by effective date, corrections that reach back into closed periods, values that change in the middle of a period, and calculations that must be repeated under an earlier or a later knowledge state.

## Why a Pattern Language

- **A shared vocabulary.** Payroll consultants, developers and auditors describe the same problems in different words. A pattern gives a recurring problem and its solution a name — [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md), [Evaluation Point](patterns/EvaluationPoint.md), [Single Proration](patterns/SingleProration.md) — so that a design discussion, a review or a specification can refer to it in one term instead of a paragraph.
- **The Payroll Engine concepts, described and placed.** Case values and case changes, the evaluation date, layered regulations, collectors, retro runs: each concept of the Payroll Engine appears as a pattern with its problem, its forces and its consequences, and the *Known Uses* section of each page links the concept in the Payroll Engine documentation. The map shows how the concepts depend on each other.
- **Applicable to your own solution.** The patterns describe the domain, not a product. The examples are plain C# without dependencies, and each pattern can be applied to any system that calculates periodic, regulated results. The anti-patterns serve as a checklist for reviewing an existing system.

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

### Data Foundation

How values are stored and changed: the single value is the unit of storage, and every change is a new entry with its own history.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Addressable Value](patterns/AddressableValue.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Case Change](patterns/CaseChange.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Supplement, Never Edit](patterns/SupplementNeverEdit.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |

### Temporal

How values and rules behave over time: valid time, knowledge time and evaluation time, and values that change within a period.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Tritemporal Event Sourcing](patterns/TritemporalEventSourcing.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Evaluation Point](patterns/EvaluationPoint.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Applicability vs. Knowledge](patterns/ApplicabilityVsKnowledge.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Stepped vs. Continuous Validity](patterns/SteppedVsContinuousValidity.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Temporal Value Semantics](patterns/TemporalValueSemantics.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Segment-Preserving Arithmetic](patterns/SegmentPreservingArithmetic.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Self-Expiring Value](patterns/SelfExpiringValue.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Direct Target-Period Computation](patterns/DirectTargetPeriodComputation.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Evaluation Context Echo](patterns/EvaluationContextEcho.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |

### Structural

How a regulation is composed: layers, rules separated from data, extension points, sharing, and the level at which a value lives.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Layered Regulation](patterns/LayeredRegulation.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Rules/Data Separation](patterns/RulesDataSeparation.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Stub Wage Type](patterns/StubWageType.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Regulation Share](patterns/RegulationShare.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Scope Ladder](patterns/ScopeLadder.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |

### Calculation

How a payrun calculates a period: ordered steps, accumulators, preconditions, proration and shared intermediate state.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Ordinal Pipeline](patterns/OrdinalPipeline.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Constrained Accumulator](patterns/ConstrainedAccumulator.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Period Guard](patterns/PeriodGuard.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Single Proration](patterns/SingleProration.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Payrun Blackboard](patterns/PayrunBlackboard.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |

### Correction

How earlier periods are corrected: recalculation in the origin period, settlement of the difference, and protection against double counting.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Difference Settlement](patterns/DifferenceSettlement.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Cancellation Strategy](patterns/CancellationStrategy.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Baseline Preservation](patterns/BaselinePreservation.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Latest-per-Period Aggregation](patterns/LatestPerPeriodAggregation.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Retro Boundary Guard](patterns/RetroBoundaryGuard.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |

### Data Entry

How data enters the system: forms derived from the regulation, conditional fields, validation at entry, multiple instances and derived values.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Regulation-Driven Form](patterns/RegulationDrivenForm.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Progressive Availability](patterns/ProgressiveAvailability.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Validate at the Gate](patterns/ValidateAtTheGate.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Case Slot](patterns/CaseSlot.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [Derived Default](patterns/DerivedDefault.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |

### Simulation and Audit

How a calculation is repeated under another knowledge state: what-if scenarios and the exact reproduction of an earlier payslip.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Named Scenario](patterns/NamedScenario.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Audit Replay](patterns/AuditReplay.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |

### Verification

How calculations are tested: pinned times, independent expected values, and runs repeated to expose double counting.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Time-Pinned Test](patterns/TimePinnedTest.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |
| [External Oracle](patterns/ExternalOracle.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Double-Run Regression](patterns/DoubleRunRegression.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |

### Governance

How values and results stay trustworthy: evidence for every statutory parameter, and models kept out of the calculation.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Deterministic Core, Intelligent Edge](patterns/DeterministicCoreIntelligentEdge.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |

### Integration

How payrolls work together: values shared across the payrolls of one employee.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Global Value Scope](patterns/GlobalValueScope.md) | <span class="pe-marking pe-marking--payroll"></span> Established | Proto-pattern |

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
