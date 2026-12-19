---
name: payroll-patterns-review
description: Review payroll code, data models and test suites — or any system that applies effective-dated rules to effective-dated data period by period — for the anti-patterns of the Payroll Patterns pattern language, and point each finding to the pattern that replaces it. Use when the user asks to review or audit a payroll or time-dependent calculation, when year-to-date values, retroactive corrections, prorated amounts or net pay come out wrong, or when a design for history, corrections, validation, statutory parameters or AI in the calculation is discussed.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Review

The [Payroll Patterns](https://patterns.payrollengine.org/) are a pattern language for regulated periodic calculation. Its anti-patterns describe recurring design errors with symptoms, causes, a *Detection* section (tests, checks, reviews) and a refactored solution. This skill uses them as a review checklist; it applies the use case [Review an Existing System](https://patterns.payrollengine.org/usecases/ReviewExistingSystem/).

The pages are the source. Read the page of an anti-pattern before reporting it; do not report from the table below alone. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Scope** — list the parts of the system under review: storage of input values and their history, data entry and validation, the calculation of a period, corrections of closed periods, aggregations over periods (year-to-date, cumulative), interfaces that pass an evaluation date, model calls, statutory values and their verification, tests.
2. **Scan** — search code, schema and data for the signals in the table below. A signal is a suspicion, not a finding.
3. **Confirm** — read *Symptoms*, *Causes* and *Detection* of the page and check them against the code. Where possible, run or write the test that the *Detection* section names; a failing test confirms the finding.
4. **Report** — one entry per confirmed finding (format below); list unconfirmed suspicions separately with what is missing to confirm them.
5. **Refactor on request only** — the refactored solution is a pattern page; read it before proposing code. To write the test of a finding, use the skill `payroll-patterns-test`.

## Signals

| Anti-pattern | Signal in code, schema or data | Refactored solution |
|:---|:---|:---|
| [Untyped EAV](https://patterns.payrollengine.org/antipatterns/UntypedEav/) | calculation code parses stored attribute values; a generic attribute table without a schema for value types and history | [Addressable Value](https://patterns.payrollengine.org/patterns/AddressableValue/) |
| [Wide Effective-Dated Row](https://patterns.payrollengine.org/antipatterns/WideEffectiveDatedRow/) | copy-on-change logic that duplicates every attribute of a record for one changed field | [Addressable Value](https://patterns.payrollengine.org/patterns/AddressableValue/) |
| [Delete as Undo](https://patterns.payrollengine.org/antipatterns/DeleteAsUndo/) | delete operations on values, case changes or results that a payrun has already used | [Case Change](https://patterns.payrollengine.org/patterns/CaseChange/) with a compensating cancellation |
| [Double Proration](https://patterns.payrollengine.org/antipatterns/DoubleProration/) | a product of two prorated values, or a day ratio applied to an amount derived from a prorated amount | [Temporal Value Semantics](https://patterns.payrollengine.org/patterns/TemporalValueSemantics/), [Segment-Preserving Arithmetic](https://patterns.payrollengine.org/patterns/SegmentPreservingArithmetic/) |
| [Context Stripping](https://patterns.payrollengine.org/antipatterns/ContextStripping/) | a call to the current time inside an interface, adapter, cache or tool that receives an evaluation date | [Evaluation Context Echo](https://patterns.payrollengine.org/patterns/EvaluationContextEcho/) |
| [Double Negation](https://patterns.payrollengine.org/antipatterns/DoubleNegation/) | wage types with negative results that feed an accumulator which negates its total again | [Constrained Accumulator](https://patterns.payrollengine.org/patterns/ConstrainedAccumulator/) |
| [Whitelist Selection](https://patterns.payrollengine.org/antipatterns/WhitelistSelection/) | runs that select wage types by an inclusion list; wage types without any cluster | Exception Blacklist (idiom) |
| [Backpay Field](https://patterns.payrollengine.org/antipatterns/BackpayField/) | wage types or input fields for back pay, arrears or corrections of earlier months, entered as an amount in the current period | [Origin-Period Recalculation](https://patterns.payrollengine.org/patterns/OriginPeriodRecalculation/) |
| [Naive Period Sum](https://patterns.payrollengine.org/antipatterns/NaivePeriodSum/) | sums over stored results that do not keep only the newest result per period | [Latest-per-Period Aggregation](https://patterns.payrollengine.org/patterns/LatestPerPeriodAggregation/) |
| [Retro Switch-off as Workaround](https://patterns.payrollengine.org/antipatterns/RetroSwitchOff/) | payrun jobs or settings that disable retroactive detection, with pending changes they consume | fix the cause, keep retro detection on |
| [Late Validation](https://patterns.payrollengine.org/antipatterns/LateValidation/) | format or range checks in calculation code that could run when the value is entered | [Validate at the Gate](https://patterns.payrollengine.org/patterns/ValidateAtTheGate/) |
| [Coincidental Match](https://patterns.payrollengine.org/antipatterns/CoincidentalMatch/) | automatic confirmations of short numbers, or of numbers found only next to another year, without a quote of the passage that states them | [Evidence-Backed Parameter](https://patterns.payrollengine.org/patterns/EvidenceBackedParameter/) with an anchored verification |
| [Silent Carry-Forward](https://patterns.payrollengine.org/antipatterns/SilentCarryForward/) | statutory values of a new year whose verification is dated before the year was prepared, or that equal the previous year without evidence of the new year | [Re-Verify on Rollover](https://patterns.payrollengine.org/patterns/ReVerifyOnRollover/) |
| [Model in the Calculation Path](https://patterns.payrollengine.org/antipatterns/ModelInCalculationPath/) | calls to model endpoints from scripts or services that compute a result | [Deterministic Core, Intelligent Edge](https://patterns.payrollengine.org/patterns/DeterministicCoreIntelligentEdge/) |

## Finding format

```markdown
### <Anti-pattern name> — <file or component>

- **Evidence:** <file:line, query or data sample that shows the cause>
- **Symptom:** <what goes wrong for the user, with a concrete case if one is known>
- **Refactored solution:** <pattern name and page URL> — <one sentence on the change for this system>
- **Test:** <the test from the Detection section, applied to this system>
```

Order the findings by consequence: wrong amounts paid first, then lost auditability, then maintenance cost.

## Rules

- **Evidence or no finding.** Name the file, line, query or data that shows the cause. A naming convention alone (a field called `Backpay`) is a suspicion until the code shows how it is used.
- **State what the pages state.** Use the names of patterns and anti-patterns exactly. Most patterns are *Proto-patterns* (fewer than three known uses) — do not call them established or an industry standard. The values in the examples are illustrative, not statutory.
- **Link, do not copy.** Quote at most a sentence of a page and link it; the pages carry the full argument and the runnable examples.
- **Product-neutral.** The patterns describe designs, not a product. Recommend the pattern, not a specific engine or library; the *Known Uses* section of a page names systems that apply it.

## Design questions

When the user designs a system instead of reviewing one, start from the problem with the reading paths of [Where to Start](https://patterns.payrollengine.org/start/): corrections of closed periods, values that change over time, combining statutory and company rules, the calculation of a period, data entry, simulation and audit, testing, keeping statutory values current, and AI. Each path names three patterns in reading order and the anti-patterns it prevents, and links its use case — the steps of the goal, each with its patterns, applied by a skill of its own (`payroll-patterns-correction`, `payroll-patterns-time`, `payroll-patterns-composition`, `payroll-patterns-calculation`, `payroll-patterns-data-entry`, `payroll-patterns-forecast`, `payroll-patterns-audit`, `payroll-patterns-statutory-values`, `payroll-patterns-ai`).
