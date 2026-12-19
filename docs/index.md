---
title: A Pattern Language for Payroll
---

# Payroll Patterns

A pattern language for **regulated periodic calculation**: applying effective-dated rules to effective-dated facts, period by period, with results that must be reproducible to the cent. Payroll is the primary domain; insurance premium rating, pension administration and utility billing face the same forces.

The language complements the general catalogs — the Gang of Four ([*Design Patterns*](https://www.informit.com/store/design-patterns-elements-of-reusable-object-oriented-9780201633610)), Fowler's [*Patterns of Enterprise Application Architecture*](https://martinfowler.com/eaaCatalog/) and his [temporal](https://martinfowler.com/eaaDev/timeNarrative.html) and [accounting](https://martinfowler.com/eaaDev/AccountingNarrative.html) patterns — with the forces specific to this domain: rules that change by effective date, corrections that reach back into closed periods, values that change in the middle of a period, and calculations that must be repeated under an earlier or a later knowledge state. The time patterns build on [*Time Travel: A Pattern Language for Values That Change*](http://manfred-lange.com/publications/TimeTravel.pdf) (EuroPLoP 1999), which already used payroll as its running example for values that change over time.

!!! example "Runnable code and tests"

    Every pattern and anti-pattern comes with runnable C# code — once with abstract roles, once in a payroll scenario — and with tests that assert its output and cover its edge cases. All code is in the repository **[Payroll-Engine/PayrollEngine.Patterns](https://github.com/Payroll-Engine/PayrollEngine.Patterns)**: plain C# (.NET 10) without dependencies, under the MIT license. [Usage](usage.md) shows how to run it and how to apply the language with AI agents.

## Why a Pattern Language

- **A shared vocabulary.** Payroll consultants, developers and auditors describe the same problems in different words. A pattern gives a recurring problem and its solution a name — [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md), [Evaluation Point](patterns/EvaluationPoint.md), [Single Proration](patterns/SingleProration.md) — so that a design discussion, a review or a specification can refer to it in one term instead of a paragraph.
- **The Payroll Engine concepts, described and placed.** Case values and case changes, the evaluation date, layered regulations, collectors, retro runs: each concept of the Payroll Engine appears as a pattern with its problem, its forces and its consequences, and the *Known Uses* section of each page links the concept in the Payroll Engine documentation. The map shows how the concepts depend on each other.
- **Applicable to your own solution.** The patterns describe the domain, not a product. The examples are plain C# without dependencies, and each pattern can be applied to any system that calculates periodic, regulated results. The anti-patterns serve as a checklist for reviewing an existing system.

## Where to Start

The [map](#pattern-map) shows the whole language. To start from a problem, choose a path — [Where to Start](start.md) lists the patterns of each path in reading order, with the anti-patterns it prevents and the patterns to read next:

| If you … | The path shows |
|:---|:---|
| [correct results of closed periods](start.md#correction) | how a correction is recalculated with the rules of the period it originates from and paid once, as a difference |
| [model values that change over time](start.md#time) | how to keep apart when a value applies and when it became known, and calculate under any knowledge state |
| [combine statutory, company and customer rules](start.md#composition) | how rule layers extend and override each other without copying the statutory rules |
| [structure the calculation of a period](start.md#calculation) | how the steps of a period run in a fixed order, with caps on totals and a single proration |
| [design the data entry](start.md#data-entry) | how the entry form follows the regulations and rejects invalid input before it is stored |
| [simulate forecasts or audit past payslips](start.md#simulation-audit) | how forecasts and audits use the regular calculation under another knowledge state |
| [test and release rule changes](start.md#testing) | how tests stay stable over time and take their expected values from outside the system |
| [keep statutory values current](start.md#statutory-values) | how every statutory value stays backed by its source, through changes of the source and the turn of the year |
| [use AI without losing auditable results](start.md#ai) | how AI works from outside the calculation and leaves rules, data and tests that can be verified |
| [review an existing system](start.md#review) | which anti-patterns to look for, by their symptoms and how to detect them |

## Use Cases

A use case is a goal an actor reaches with a payroll system, step by step: each step names the patterns it applies and the anti-patterns it prevents, and an agent skill applies the use case to a system. The structure of a use case and its relation to patterns and skills are described in [Methodology](methodology.md#use-cases).

### Design

How a payroll is built: its rules, its values over time, its calculation and its data entry.

| Use case | Primary actor | Skill |
|:---|:---|:---|
| [Combine Statutory, Company and Customer Rules](usecases/CombineRules.md) | Payroll designer | `payroll-patterns-composition` |
| [Model Values That Change Over Time](usecases/ModelChangingValues.md) | Payroll designer | `payroll-patterns-time` |
| [Structure the Calculation of a Period](usecases/StructurePeriodCalculation.md) | Payroll designer | `payroll-patterns-calculation` |
| [Design the Data Entry](usecases/DesignDataEntry.md) | Payroll designer | `payroll-patterns-data-entry` |

### Operation

How a payroll is run: corrections of paid periods, forecasts and audits.

| Use case | Primary actor | Skill |
|:---|:---|:---|
| [Correct a Closed Period](usecases/CorrectClosedPeriod.md) | Payroll administrator | `payroll-patterns-correction` |
| [Simulate a Forecast](usecases/SimulateForecast.md) | Planner | `payroll-patterns-forecast` |
| [Audit a Past Payslip](usecases/AuditPastPayslip.md) | Auditor | `payroll-patterns-audit` |

### Assurance

How a payroll stays correct and verifiable: tests, statutory values, AI and reviews.

| Use case | Primary actor | Skill |
|:---|:---|:---|
| [Test a Rule Change](usecases/TestRuleChange.md) | Test author | `payroll-patterns-test` |
| [Keep Statutory Values Current](usecases/KeepStatutoryValuesCurrent.md) | Data maintainer | `payroll-patterns-statutory-values` |
| [Use AI Without Losing Auditable Results](usecases/UseAi.md) | AI agent | `payroll-patterns-ai` |
| [Review an Existing System](usecases/ReviewExistingSystem.md) | Reviewer | `payroll-patterns-review` |

### Contribution

How the pattern language grows: known uses of its patterns.

| Use case | Primary actor | Skill |
|:---|:---|:---|
| [Report a Known Use](usecases/ReportKnownUse.md) | Contributor | `payroll-patterns-known-use` |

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
  SCV --> TVS["Temporal Value Semantics"]
  SCV --> PAS["Period Assignment"]
  SCV --> SEV["Self-Expiring Value"]
  EP --> AVK["Applicability vs. Knowledge"]
  EP --> OPR["Origin-Period Recalculation"]
  EP --> NS["Named Scenario"]
  EP --> AR["Audit Replay"]
  EP --> ECE["Evaluation Context Echo"]
  EP --> TPT["Time-Pinned Test"]
  TPT --> EO["External Oracle"]
  EP --> DTP["Direct Target-Period Computation"]
  NS --> DTP
  OPR --> DS["Difference Settlement"]
  OPR --> BP["Baseline Preservation"]
  OPR --> LPA["Latest-per-Period Aggregation"]
  OPR --> RBG["Retro Boundary Guard"]
  LPA --> DRR["Double-Run Regression"]
  TVS --> SPA["Segment-Preserving Arithmetic"]
  TVS --> SP["Single Proration"]
  SCV --> RDS["Rules/Data Separation"]
  RDS --> EBP["Evidence-Backed Parameter"]
  EBP --> SDD["Source Drift Detection"]
  EBP --> RVR["Re-Verify on Rollover"]
  LR["Layered Regulation"] --> STUB["Stub Wage Type"]
  LR --> RDF["Regulation-Driven Form"]
  LR --> RDS
  LR --> RS["Regulation Share"]
  RDF --> PA["Progressive Availability"]
  RDF --> VG["Validate at the Gate"]
  RDF --> DD["Derived Default"]
  OP["Ordinal Pipeline"] --> CA["Constrained Accumulator"]
  OP --> PG["Period Guard"]
  OP --> SP
  OP --> PB["Payrun Blackboard"]
  DCIE["Deterministic Core, Intelligent Edge"] --> EBP
  DCIE --> ECE

  classDef novel fill:#2f855a,stroke:#9ae6b4,stroke-width:3px,color:#ffffff
  classDef payroll fill:#b7791f,stroke:#fbd38d,stroke-width:1px,color:#ffffff
  classDef classic fill:#2b6cb0,stroke:#90cdf4,stroke-width:1px,stroke-dasharray:4 3,color:#ffffff

  class AV,TES,EP,SCV,TVS,AVK,ECE,DTP,SPA,DCIE novel
  class LR,OP,CA,OPR,DS,CS,SLOT,LPA,SP,RDS,SL,GVS,RBG,TPT,DRR,PAS,SDD,RVR payroll
  class CC,SNE,NS,AR,BP,STUB,RDF,PG,EBP,SEV,RS,PB,PA,VG,DD,EO classic
  click AV href "patterns/AddressableValue/" "Make the single typed value — not the record — the unit of storage and change, addressed by scope, field and slot, so that every attribute keeps its own timeline."
  click CC href "patterns/CaseChange/" "Let every value enter the store through a change set that records who entered which values together and why, and undo a change by a compensating change instead of a deletion."
  click TES href "patterns/TritemporalEventSourcing/" "Store every value as an event with transaction time and valid time, and make the evaluation time an input of the calculation, so that current results, retroactive corrections, audit reconstructions and forecasts are one calculation path at different coordinates."
  click SNE href "patterns/SupplementNeverEdit/" "Record every change — including a correction — as a new entry with its own effective date, and never modify or remove an existing entry, so that every earlier state of the data stays answerable."
  click CS href "patterns/CancellationStrategy/" "Let each field define how a cancellation compensates its value — restore the previous value, reset to the default, invert, or keep — so that one cancellation of a change set does the right thing for every value in it."
  click SLOT href "patterns/CaseSlot/" "Give each concurrent instance of the same data — each child, each address, each absence — a named slot that becomes part of the value's address, so that instances never replace each other."
  click SL href "patterns/ScopeLadder/" "Declare for every field the one level on which its value lives — global, national, company or employee — as high as the value is uniform, and resolve it from that level for every employee."
  click GVS href "patterns/GlobalValueScope/" "Store a value of an employee that is the same for all divisions — the salary of a split contract — once, and let every division payroll read it, while values that differ per division stay per division."
  click EP href "patterns/EvaluationPoint/" "Bind a complete calculation — not only a data query — to an arbitrary knowledge state, past or future, by making the observation time an input of the calculation engine."
  click SCV href "patterns/SteppedVsContinuousValidity/" "Model rule sets and reference tables as versions that replace each other whole, and lifecycle data as field values that start, end and overlap — and resolve both under the same knowledge filter."
  click TVS href "patterns/TemporalValueSemantics/" "Declare per field how its values fill a period — prorated by days, held from their start, aggregated as events, or without any period reference — so that no formula has to decide it."
  click PAS href "patterns/PeriodAssignment/" "Declare once per calendar which date of a pay period — its pay date or its period end — assigns the period to its cycle and to its rule version, so that the tax year and the rules of a period cannot disagree."
  click SEV href "patterns/SelfExpiringValue/" "Give a temporary value its end date when it is recorded, so that it expires by itself instead of waiting for someone to record its stop."
  click AVK href "patterns/ApplicabilityVsKnowledge/" "Separate the two questions every recalculation asks — which rules apply, and what is known — into two independent filters, so that a past period is recalculated with its own rules and with today's facts."
  click OPR href "patterns/OriginPeriodRecalculation/" "Enter a correction with the date it originates from, recalculate the affected past periods with their own rules, and settle the difference in the current period."
  click NS href "patterns/NamedScenario/" "Run what-if calculations on production data by tagging assumed values with a scenario name: inside the scenario they override production values, outside it they do not exist, and the results of every scenario are stored apart from production results."
  click AR href "patterns/AuditReplay/" "Reproduce an issued payslip exactly by running the full calculation again with the evaluation time of the original run, so that data and rules are resolved as they were known then — and explain a later difference by the inputs that changed since."
  click ECE href "patterns/EvaluationContextEcho/" "Make the queried period and the resolved evaluation time part of a result's identity, and return them with every result, so that no consumer loses the knowledge state under which the result was computed."
  click TPT href "patterns/TimePinnedTest/" "Make transaction time, valid time and evaluation time explicit in the test data, so that a test gives the same result on every run date."
  click EO href "patterns/ExternalOracle/" "Take the expected values of payroll tests from outside the system — the statute, an official calculator or a hand derivation — never from the system under test."
  click DTP href "patterns/DirectTargetPeriodComputation/" "Calculate a future period directly by deriving every input — including cumulative values — from the event log, instead of running every period in between."
  click DS href "patterns/DifferenceSettlement/" "Settle the result of a retroactive recalculation in the current period with a dedicated delta rule — the newest value minus the value as paid — that runs exactly once, in the current run."
  click BP href "patterns/BaselinePreservation/" "Store every period result — including zero results — so that a later correction always finds the value as paid to compare with."
  click LPA href "patterns/LatestPerPeriodAggregation/" "Aggregate results over periods — year-to-date values, totals, cumulations — from the newest result of each period, so that corrected periods are counted once."
  click RBG href "patterns/RetroBoundaryGuard/" "Check every period that a retroactive recalculation would touch against declared boundaries — closed tax years, separately taxed payments — and abort the recalculation with a reason before any period is recalculated."
  click DRR href "patterns/DoubleRunRegression/" "Run the same period twice in a regression test, then assert the following period, to expose results that are counted twice."
  click SPA href "patterns/SegmentPreservingArithmetic/" "Combine two values that change within a period by splitting the period at every change of either operand and applying the operator per segment, so that a formula such as Salary × Rate is correct as written."
  click SP href "patterns/SingleProration/" "Compute the proration factor of a period once, early in the pipeline, multiply every period amount with it, and never prorate an amount derived from a prorated amount."
  click RDS href "patterns/RulesDataSeparation/" "Keep the calculation logic and the statutory parameters it uses in separate, separately versioned regulations: the rule regulation changes when the law changes its method, the data regulation every time the law changes a value."
  click EBP href "patterns/EvidenceBackedParameter/" "Take a statutory value into the rules only from a frozen snapshot entry that carries its source, its legal reference and a record of its verification."
  click SDD href "patterns/SourceDriftDetection/" "Store a fingerprint of its source with every verified statutory value, compare it with the source on a schedule, and flag the value for a new verification when the source has changed — never change the value automatically."
  click RVR href "patterns/ReVerifyOnRollover/" "Carry the statutory values into the next cycle as open entries without verification, so that a value enters the rules of the new cycle only after it has been verified against a source of that cycle — whether it changed or not."
  click LR href "patterns/LayeredRegulation/" "Compose a payroll from stacked regulation layers — law, industry, provider, employer — where a higher layer adds objects or replaces an object of a lower layer by its override key, and a rule that has nothing to say delegates to the layer below."
  click STUB href "patterns/StubWageType/" "Reserve an extension point in a base regulation: a wage type whose number, collectors and tags are fixed by the base and whose value is zero, so that a higher layer supplies the employer-specific calculation at exactly the right position."
  click RDF href "patterns/RegulationDrivenForm/" "Derive the data entry form of a payroll from the fields its regulation layers declare, instead of building a screen per country and employer."
  click RS href "patterns/RegulationShare/" "Let many tenants use one regulation by authorizing its use instead of copying it: the provider owns and updates the regulation once, consumers reference it as a layer of their payroll."
  click PA href "patterns/ProgressiveAvailability/" "Attach an availability condition to every case or field, evaluated over the values entered so far, and offer and accept only what is available."
  click VG href "patterns/ValidateAtTheGate/" "Validate every case change before it is stored, including the rules across fields, so that the calculation reads valid data only."
  click DD href "patterns/DerivedDefault/" "Derive the default of a dependent field from other values with a build rule, rebuild it on every change, and keep a value the user has entered."
  click OP href "patterns/OrdinalPipeline/" "Give every calculation step a number that is its execution order, and let a step read the results of lower numbers only."
  click CA href "patterns/ConstrainedAccumulator/" "Let wage types feed raw amounts into an accumulator, and apply caps, floors and sign inversion to the accumulated total only."
  click PG href "patterns/PeriodGuard/" "Check the run context — the tables and parameters of the period — before the first calculation, and abort the run when it is incomplete."
  click PB href "patterns/PayrunBlackboard/" "Let calculation steps exchange intermediate state through blackboards scoped to the run and to the employee, and keep that state out of the stored results."
  click DCIE href "patterns/DeterministicCoreIntelligentEdge/" "Keep the calculation core free of model calls and let AI act only from outside, through the public API, leaving behind deterministic artifacts — rules, data and tests — instead of decisions."
```

<div class="pe-legend">
  <div class="pe-legend__item pe-legend__item--novel"><strong><span class="pe-marking pe-marking--novel"></span>Novel</strong>not covered by existing catalogs</div>
  <div class="pe-legend__item pe-legend__item--payroll"><strong><span class="pe-marking pe-marking--payroll"></span>Payroll</strong>a solution from payroll practice, in its payroll form</div>
  <div class="pe-legend__item pe-legend__item--classic"><strong><span class="pe-marking pe-marking--classic"></span>Classic</strong>payroll application of a classic pattern</div>
</div>

Point to a pattern on the map to see its intent, select it to open its page. The navigation marks each pattern with the same color.

The language rests on a data foundation — the single value, not the record, is the unit of storage (Addressable Value), and every value enters the system through a change set that carries its history (Case Change) — and has three roots: **time** (Tritemporal Event Sourcing), **composition** (Layered Regulation) and **pipeline** (Ordinal Pipeline). A fourth entry point lies outside the calculation: **governance** (Deterministic Core, Intelligent Edge) states how AI works with the core without becoming part of it.

The time root in detail: [Tritemporal Event Sourcing: The Missing Time Axis in Your Event Store](https://giannoudis.hashnode.dev/tritemporal-event-sourcing-the-missing-time-axis-in-your-event-store).

## Pattern Maturity

| Level | Meaning |
|:---|:---|
| **Pattern** | At least three independent known uses |
| **Proto-pattern** | Fewer than three known uses — contributions of further known uses are welcome |

Do you know a system that applies a pattern or shows an anti-pattern — in payroll or in another domain? [Report a known use](https://github.com/Payroll-Engine/PayrollEngine.Patterns/issues/new?template=known-use.yml); a known use with a public source is added to the pattern page. The agent skill [`payroll-patterns-known-use`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-known-use) checks a system against the pattern page from public sources and drafts the report.

## Patterns

Every pattern page follows the same structure, described in [Methodology](methodology.md#patterns).

### Data Foundation

How values are stored and changed: the single value is the unit of storage, and every change is a new entry with its own history.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Addressable Value](patterns/AddressableValue.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Case Change](patterns/CaseChange.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Supplement, Never Edit](patterns/SupplementNeverEdit.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |

### Temporal

How values and rules behave over time: valid time, knowledge time and evaluation time, the date that assigns a period to its cycle and its rules, and values that change within a period.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Tritemporal Event Sourcing](patterns/TritemporalEventSourcing.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Evaluation Point](patterns/EvaluationPoint.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Applicability vs. Knowledge](patterns/ApplicabilityVsKnowledge.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Stepped vs. Continuous Validity](patterns/SteppedVsContinuousValidity.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Period Assignment](patterns/PeriodAssignment.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [Temporal Value Semantics](patterns/TemporalValueSemantics.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Segment-Preserving Arithmetic](patterns/SegmentPreservingArithmetic.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Self-Expiring Value](patterns/SelfExpiringValue.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Direct Target-Period Computation](patterns/DirectTargetPeriodComputation.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |
| [Evaluation Context Echo](patterns/EvaluationContextEcho.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |

### Structural

How a regulation is composed: layers, rules separated from data, extension points, sharing, and the level at which a value lives.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Layered Regulation](patterns/LayeredRegulation.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [Rules/Data Separation](patterns/RulesDataSeparation.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Pattern |
| [Stub Wage Type](patterns/StubWageType.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Regulation Share](patterns/RegulationShare.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Scope Ladder](patterns/ScopeLadder.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |

### Calculation

How a payrun calculates a period: ordered steps, accumulators, preconditions, proration and shared intermediate state.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Ordinal Pipeline](patterns/OrdinalPipeline.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [Constrained Accumulator](patterns/ConstrainedAccumulator.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [Period Guard](patterns/PeriodGuard.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Single Proration](patterns/SingleProration.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [Payrun Blackboard](patterns/PayrunBlackboard.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |

### Correction

How earlier periods are corrected: recalculation in the origin period, settlement of the difference, and protection against double counting.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Pattern |
| [Difference Settlement](patterns/DifferenceSettlement.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Pattern |
| [Cancellation Strategy](patterns/CancellationStrategy.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [Baseline Preservation](patterns/BaselinePreservation.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Latest-per-Period Aggregation](patterns/LatestPerPeriodAggregation.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [Retro Boundary Guard](patterns/RetroBoundaryGuard.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |

### Data Entry

How data enters the system: forms derived from the regulation, conditional fields, validation at entry, multiple instances and derived values.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Regulation-Driven Form](patterns/RegulationDrivenForm.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Progressive Availability](patterns/ProgressiveAvailability.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Validate at the Gate](patterns/ValidateAtTheGate.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Case Slot](patterns/CaseSlot.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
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
| [Time-Pinned Test](patterns/TimePinnedTest.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [External Oracle](patterns/ExternalOracle.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Double-Run Regression](patterns/DoubleRunRegression.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |

### Governance

How values and results stay trustworthy: evidence for every statutory parameter, kept current when its source changes and when a new cycle begins, and models kept out of the calculation.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md) | <span class="pe-marking pe-marking--classic"></span> Classic | Proto-pattern |
| [Source Drift Detection](patterns/SourceDriftDetection.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [Re-Verify on Rollover](patterns/ReVerifyOnRollover.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |
| [Deterministic Core, Intelligent Edge](patterns/DeterministicCoreIntelligentEdge.md) | <span class="pe-marking pe-marking--novel"></span> Novel | Proto-pattern |

### Integration

How payrolls work together: values shared across the payrolls of one employee.

| Pattern | Marking | Maturity |
|:---|:---|:---|
| [Global Value Scope](patterns/GlobalValueScope.md) | <span class="pe-marking pe-marking--payroll"></span> Payroll | Proto-pattern |

## Anti-Patterns

An anti-pattern is a recurring solution that looks reasonable and produces wrong results. Each anti-pattern page shows the mistake and its refactored solution side by side, in the same runnable code — the sections are described in [Methodology](methodology.md#anti-patterns).

| Anti-pattern | Symptom | Refactored solution |
|:---|:---|:---|
| [Untyped EAV](antipatterns/UntypedEav.md) | Silent conversion errors, values without valid time | [Addressable Value](patterns/AddressableValue.md) |
| [Wide Effective-Dated Row](antipatterns/WideEffectiveDatedRow.md) | Independent changes overwrite each other's timelines | [Addressable Value](patterns/AddressableValue.md) |
| [Delete as Undo](antipatterns/DeleteAsUndo.md) | Earlier payslips no longer reproducible | [Case Change](patterns/CaseChange.md) with a compensating cancellation |
| [Double Proration](antipatterns/DoubleProration.md) | The day ratio enters a partial period twice | [Temporal Value Semantics](patterns/TemporalValueSemantics.md), [Segment-Preserving Arithmetic](patterns/SegmentPreservingArithmetic.md) |
| [Context Stripping](antipatterns/ContextStripping.md) | A result silently reflects "now" instead of the requested knowledge state | [Evaluation Context Echo](patterns/EvaluationContextEcho.md) |
| [Double Negation](antipatterns/DoubleNegation.md) | Net pay wrong by twice the deductions | [Constrained Accumulator](patterns/ConstrainedAccumulator.md) |
| [Whitelist Selection](antipatterns/WhitelistSelection.md) | Wage types silently missing in a run | Exception Blacklist (idiom) |
| [Backpay Field](antipatterns/BackpayField.md) | Contributions and tax attributed to the wrong period | [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md) |
| [Naive Period Sum](antipatterns/NaivePeriodSum.md) | Year-to-date values double count corrections | [Latest-per-Period Aggregation](patterns/LatestPerPeriodAggregation.md) |
| [Retro Switch-off as Workaround](antipatterns/RetroSwitchOff.md) | Pending retroactive changes are swallowed | Fix the cause, keep retro detection on |
| [Late Validation](antipatterns/LateValidation.md) | Missing results in the run, caused by input entered long before | [Validate at the Gate](patterns/ValidateAtTheGate.md) |
| [Coincidental Match](antipatterns/CoincidentalMatch.md) | Wrong statutory values pass an automatic verification | [Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md) with an anchored verification |
| [Silent Carry-Forward](antipatterns/SilentCarryForward.md) | Values of the previous year in the new year, unnoticed | [Re-Verify on Rollover](patterns/ReVerifyOnRollover.md) |
| [Model in the Calculation Path](antipatterns/ModelInCalculationPath.md) | Results not reproducible, cost per payslip | [Deterministic Core, Intelligent Edge](patterns/DeterministicCoreIntelligentEdge.md) |

## Beyond Payroll

The forces of the language are not specific to payroll. Published designs from other domains apply the same solutions:

| Domain | Published design | Patterns |
|:---|:---|:---|
| Insurance | Keller, [*Some Patterns for Insurance Systems*](https://hillside.net/plop/plop98/final_submissions/P26.pdf) (PLoP 1998): the product server separates a *Rule System* for the rating logic from a *Table System*, whose tables are maintained by domain experts and versioned, tested and released like code | [Rules/Data Separation](patterns/RulesDataSeparation.md) |
| Utility billing | Fowler, [*Difference Adjustment*](https://martinfowler.com/eaaDev/DifferenceAdjustment.html): a corrected electricity usage is reprocessed in a parallel model, and one entry posts the difference between the corrected and the original balance | [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md), [Difference Settlement](patterns/DifferenceSettlement.md) |
| Subscription billing | Stripe, [*Prorations*](https://docs.stripe.com/billing/subscriptions/prorations): a price change in the middle of a billing period splits the period at the change, and the difference for the time already billed is credited or charged on the next invoice | [Temporal Value Semantics](patterns/TemporalValueSemantics.md), [Difference Settlement](patterns/DifferenceSettlement.md) |

## Payroll Engine

The language is derived from the architecture of the [Payroll Engine](https://payrollengine.org), an open-source framework for payroll applications (.NET, MIT). The patterns name the design decisions behind its concepts; the engine is one implementation of them, not a prerequisite — the examples on these pages run without it. The resources of the engine are listed on [About](about.md#payroll-engine).

The central concepts of the engine and the patterns that describe them:

| Payroll Engine concept | Pattern |
|:---|:---|
| Case value, addressed by scope, case field and case slot | [Addressable Value](patterns/AddressableValue.md) |
| Case change: values are recorded, never modified | [Case Change](patterns/CaseChange.md) |
| Evaluation date of payrun jobs and case value queries | [Evaluation Point](patterns/EvaluationPoint.md) |
| Pay date, cycle assignment and regulation date of a payrun job | [Period Assignment](patterns/PeriodAssignment.md) |
| Payroll layers and override keys | [Layered Regulation](patterns/LayeredRegulation.md) |
| Regulations for rules, lookups for rates and tables | [Rules/Data Separation](patterns/RulesDataSeparation.md) |
| Wage type number as execution order | [Ordinal Pipeline](patterns/OrdinalPipeline.md) |
| Collector with minimum and maximum result | [Constrained Accumulator](patterns/ConstrainedAccumulator.md) |
| Retroactive calculation | [Origin-Period Recalculation](patterns/OriginPeriodRecalculation.md) |
| Forecast | [Named Scenario](patterns/NamedScenario.md) |
| Lex: statutory values with source and evidence, changed-source check, rollover to the next cycle | [Evidence-Backed Parameter](patterns/EvidenceBackedParameter.md), [Source Drift Detection](patterns/SourceDriftDetection.md), [Re-Verify on Rollover](patterns/ReVerifyOnRollover.md) |
