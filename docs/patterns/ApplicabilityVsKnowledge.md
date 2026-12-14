---
status: novel
---

# Applicability vs. Knowledge

*Also known as:* Chargeable Event Separation · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Separate the two questions every recalculation asks — which rules apply, and what is known — into two independent filters, so that a past period is recalculated with its own rules and with today's facts.

## Context

Statutory rules are published as versions with an effective date. Corrections reach back into earlier periods, sometimes across a rule change.

## Problem

When January is recalculated in September and the contribution rate changed in April, which rate applies — and which facts are visible?

## Forces

- Law ties the applicable rule to the period of work — the *chargeable event* — not to the date of calculation.
- The recalculation must still see every correction known in September.
- A single as-of date cannot express both: it either selects September's rules (wrong) or hides the August correction (wrong).
- Rule versions are often published before they take effect; a forecast must not use a version that was unknown at its evaluation point.

## Solution

Apply two independent filters, to rule versions and to facts alike:

- **Applicability:** the queried work period selects what is valid — the latest rule version valid on the date that assigns the period, its end or its pay date (Period Assignment), and the facts valid for the period.
- **Knowledge:** the evaluation point limits what is visible — only rule versions and facts recorded at or before it.

The two filters are coordinates of the question, not of the data. Neither replaces the other.

## Structure

```mermaid
classDiagram
  class RuleVersion {
    +Name
    +Rate
    +ValidFrom
    +Recorded
  }
  class Fact {
    +Key
    +Value
    +ValidFrom
    +Recorded
  }
  class EvaluationContext {
    +Period
    +EvaluationTime
  }
  class RuleStore {
    +Versions
    +Publish(version)
  }
  class FactStore {
    +Facts
    +Append(fact)
  }
  class Resolver {
    +Rule() RuleVersion
    +Fact(key) decimal
  }
  RuleStore o-- "*" RuleVersion
  FactStore o-- "*" Fact
  Resolver --> RuleStore
  Resolver --> FactStore
  Resolver --> EvaluationContext
```

## Participants

- **RuleVersion** (`RateVersion`)
    - a published rule version with valid-from date and recording time; never modified
- **Fact** (`CaseValue`)
    - a value with valid-from date and recording time
- **EvaluationContext** (`PayrollContext`)
    - the question: the work period and the evaluation point, two independent coordinates
- **RuleStore** (`RateTable`), **FactStore** (`CaseValueLog`)
    - append-only stores
- **Resolver** (`PayrollResolver`)
    - applies applicability and knowledge to rule versions and to facts

## Structural code

The structural code publishes rule version `v2` on day 3, effective from day 4, and corrects fact `X` on day 6 back to day 1. The four contexts combine an early and a late period with an early and a late evaluation point. Period day 2 evaluated on day 9 uses rule `v1` — `v2` is known but not applicable — together with the corrected `X`. Period day 5 evaluated on day 2 uses `v1` as well: `v2` is applicable but not yet known.

```csharp
--8<-- "Patterns.Examples/ApplicabilityVsKnowledge/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ApplicabilityVsKnowledge/Structural.output.txt"
```

## Real-world code

The real-world code recalculates January in September. The employee contribution rate rises from 5.0% to 5.5% in April — published in March — and a salary correction for January is recorded in August. The recalculation applies January's rate to the corrected salary; the retro difference is 10.00.

Two contrast lines show what a single as-of date does to the same question: as of September it applies the April rate to January, as of January it hides the correction. A forecast for April with the knowledge of February uses the old rate, because the new one was published later.

```csharp
--8<-- "Patterns.Examples/ApplicabilityVsKnowledge/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ApplicabilityVsKnowledge/RealWorld.output.txt"
```

The rates are illustrative and not taken from any statute.

## Consequences

**Benefits**

- Statutory correctness of retro calculations follows from the model, not from special retro rules.
- The same separation serves forecasts: a future period with a future or a present evaluation point.
- Rule versions published ahead of their effective date need no special handling.

**Liabilities**

- Rule versions must never be modified after publication; a correction of a published version is a new version.
- Users must learn to state two dates; tools must not collapse them into one.

## Known Uses

- **Payroll Engine** — every case value lookup takes a value date and an evaluation date; a payrun job selects the valid regulation objects by its regulation date and limits the visible data by its evaluation date ([Temporal Perspectives](https://payrollengine.org/Concepts/TimeData/#temporal-perspectives)).
- **Partial:** SAP Payroll's retroactive accounting distinguishes the for-period from the in-period — the same separation, restricted to the retro direction and to period-by-period recalculation.

## Related Patterns

- **[Evaluation Point](EvaluationPoint.md)** — refined by this pattern: the evaluation point is the knowledge filter.
- **[Stepped vs. Continuous Validity](SteppedVsContinuousValidity.md)** — the two kinds of data both filters apply to.
- **[Period Assignment](PeriodAssignment.md)** — declares which date of the period selects the rule version.
- **[Origin-Period Recalculation](OriginPeriodRecalculation.md)** — relies on recalculating a past period with its own rules.
- **[Direct Target-Period Computation](DirectTargetPeriodComputation.md)** — the same separation, applied to forecasts.
