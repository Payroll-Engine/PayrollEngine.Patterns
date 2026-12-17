---
status: novel
---

# Evaluation Point

*Also known as:* Observation as Input · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Bind a complete calculation — not only a data query — to an arbitrary knowledge state, past or future, by making the observation time an input of the calculation engine.

## Context

A payroll system stores facts with a recording time and an effective date. It must answer questions such as *"What did the payslip of April show?"*, *"What would we have calculated for September with the knowledge of February?"* and *"What will January look like after the approved raise?"*

## Problem

How can retro corrections, audit reconstructions and forecasts be served by one calculation path instead of three special features?

## Forces

- Retro, audit and forecast are needed by every payroll; building each as a separate feature multiplies code paths and lets them diverge.
- A bitemporal store can reconstruct which data existed at a date, but the formulas, lookups and rule versions consumed by the calculation are outside its reach.
- Rule authors must not write time logic — they are payroll experts, not temporal-database experts.
- Results must be reproducible years later.

## Solution

Make the observation time — the **evaluation point** — a runtime input of the calculation. Before any rule runs, the engine resolves every value it hands to the rule under two filters:

- **Knowledge:** the value was recorded at or before the evaluation point.
- **Applicability:** the value is valid for the queried period.

Among the remaining values the most recently recorded one wins. The evaluation point is never stored; it is a property of the question. When omitted it defaults to now.

## Structure

```mermaid
classDiagram
  class Fact {
    +Key
    +Value
    +Recorded
    +ValidFrom
  }
  class FactStore {
    +Facts
    +Append(fact)
  }
  class EvaluationContext {
    +Period
    +EvaluationTime
  }
  class Resolver {
    +Resolve(key) decimal
  }
  class Calculation {
    +Evaluate(resolver) decimal
  }
  FactStore o-- "*" Fact
  Resolver --> FactStore
  Resolver --> EvaluationContext
  Calculation ..> Resolver
```

## Participants

- **Fact** (`TimeValue`)
    - a value with its recording time and valid-from date; never modified
- **FactStore** (`ValueLog`)
    - append-only log of facts
- **EvaluationContext** (`EvaluationContext`)
    - the question: the queried period and the evaluation point; never stored
- **Resolver** (`ValueResolver`)
    - resolves a value under the context: recorded at or before the evaluation point, valid for the period, most recently recorded wins
- **Calculation** (`GrossWage`)
    - a time-agnostic rule; it sees only resolved values

## Structural code

The structural code records three facts and evaluates the same calculation `A × B` under three contexts. The correction of `A` recorded on day 5 is invisible for an evaluation point before day 5 and not applicable to a period before day 4.

```csharp
--8<-- "Patterns.Examples/EvaluationPoint/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/EvaluationPoint/Structural.output.txt"
```

## Real-world code

The real-world code follows one salary history: 5,000 recorded in January and effective February, a correction to 5,500 recorded in May and effective April, and an approved raise to 6,000 recorded in September and effective next January. The gross wage rule `Salary × (1 + RiskBonusRate)` answers four questions without any time logic: the April payslip as issued, April with today's knowledge (the difference is the retro correction), September with the knowledge of February, and a forecast for January. For brevity a value is resolved at the period start; values changing within a period are the subject of Segment-Preserving Arithmetic.

```csharp
--8<-- "Patterns.Examples/EvaluationPoint/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/EvaluationPoint/RealWorld.output.txt"
```

Every output line names the period and the evaluation point it was computed under. A result without them cannot be interpreted — see Evaluation Context Echo.

## Consequences

**Benefits**

- Retro, audit and forecast become coordinates of one calculation path instead of three features.
- Rule authors write time-agnostic rules.
- Tests become deterministic: the evaluation point replaces the wall clock.

**Liabilities**

- Every derived artifact — response, cache entry, audit record — must carry the evaluation point.
- The store must be append-only, and the recording time must be unique per value, so that the evaluation point yields a total order.

## Known Uses

- **Payroll Engine** — the evaluation date is a parameter of payrun jobs and case value queries; case values carry creation, start and end dates ([Time Data](https://payrollengine.org/Concepts/TimeData/)).
- **Workday** (partial) — reports and WQL queries take an effective date and an entry moment as runtime coordinates, defaulting to now; the payroll calculation itself takes no evaluation point ([FROM](https://doc.workday.com/admin-guide/en-us/reporting-and-analytics/custom-reports-and-analytics/workday-query-language-wql-/wql-reference/kba1611189724822.html)).
- **Partial:** XTDB and Datomic accept an as-of coordinate at runtime — for data retrieval, not for a calculation.

## Related Patterns

- **[Tritemporal Event Sourcing](TritemporalEventSourcing.md)** — the root pattern; the evaluation point is its third time axis.
- **[Addressable Value](AddressableValue.md)**, **[Case Change](CaseChange.md)** — the data foundation whose values the evaluation point filters.
- **[Applicability vs. Knowledge](ApplicabilityVsKnowledge.md)** — refines the two filters for versioned rule sets.
- **[Origin-Period Recalculation](OriginPeriodRecalculation.md)**, **[Named Scenario](NamedScenario.md)**, **[Audit Replay](AuditReplay.md)**, **[Direct Target-Period Computation](DirectTargetPeriodComputation.md)** — build on the evaluation point.
- **[Time-Pinned Test](TimePinnedTest.md)** — makes the evaluation point explicit in the test data.
- **[Evaluation Context Echo](EvaluationContextEcho.md)** — carries the evaluation point through every derived artifact.
- Fowler: *Event Sourcing*, *Temporal Object*.
- [*Time Travel*](http://manfred-lange.com/publications/TimeTravel.pdf) (Arnoldi, Beck, Bieri, Lange; EuroPLoP 1999): *Perspective* — a point of view into the history of a versioned object; the evaluation point makes it an input of the calculation.
