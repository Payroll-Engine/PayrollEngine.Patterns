---
status: novel
---

# Evaluation Context Echo

*Also known as:* Propagation Discipline · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Make the queried period and the resolved evaluation time part of a result's identity, and return them with every result, so that no consumer loses the knowledge state under which the result was computed.

## Context

Calculation results leave the engine: API responses, caches, reports, audit records, answers of an AI agent. The evaluation time is a parameter of the query, often defaulted to "now", and is not stored with the facts.

## Problem

How can a consumer know under which knowledge state a result was computed?

## Forces

- The engine resolves correctly for the parameters it receives; defects arise at the boundary, where a consumer re-uses a result stripped of its context.
- Defaults are convenient: an omitted evaluation time is usually meant as "now".
- A cache keyed by the business key and the period alone may serve a result computed under a different evaluation time.
- Automated callers — agents, natural-language interfaces — cannot review an assumption they cannot see.

## Solution

Treat the pair (queried period, evaluation time) as part of the **identity** of a result. Resolve defaults at the boundary, once, and echo the *resolved* values — marked as defaulted where applicable — in every response. Include them in cache keys, derived-result identifiers and audit records. A consumer that keeps the echoed evaluation time can replay the query and obtain the same result, however many facts have been recorded since.

## Structure

```mermaid
classDiagram
  class ResultIdentity {
    +Key
    +Period
    +EvaluationTime
  }
  class Result {
    +Identity
    +Value
    +Defaulted
  }
  class Clock {
    +Now
  }
  class QueryService {
    +Identify(key, period, evaluationTime?) ResultIdentity
    +Query(key, period, evaluationTime?) Result
  }
  class FactStore {
    +Append(fact)
  }
  QueryService --> FactStore
  QueryService --> Clock
  QueryService ..> Result
  Result *-- ResultIdentity
```

## Participants

- **ResultIdentity** (—)
    - business key, queried period and resolved evaluation time; the key of caches and audit records
- **Result** (`CaseValueResponse`)
    - the value together with its identity and whether the evaluation time was defaulted
- **Clock** (`SystemClock`)
    - the source of "now" for an omitted evaluation time
- **QueryService** (`CaseValueApi`)
    - resolves the evaluation time, including the default, and echoes it in the result
- **FactStore** (`CaseValueLog`)
    - the append-only facts with their recording times

## Structural code

The structural code queries `A` for day 3 without an evaluation time; the service resolves the default (day 4) and echoes it. After a correction recorded on day 5, a cache keyed by key and period still serves the old value without any sign of its age. A cache keyed by the full identity misses, because the clock has moved, and the new query returns the correction. The echoed evaluation time of the first result replays it exactly.

```csharp
--8<-- "Patterns.Examples/EvaluationContextEcho/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/EvaluationContextEcho/Structural.output.txt"
```

## Real-world code

The real-world code answers an agent asking for the March salary without an evaluation date. The response contains the value *and* `valueDate 2026-03-01, evaluationDate 2026-12-13 (default: today)`. A correction for March recorded in January 2027 is not included — and a reader of the cached answer can see why. The same question today returns the correction; the audit replay with the echoed date returns the original answer.

```csharp
--8<-- "Patterns.Examples/EvaluationContextEcho/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/EvaluationContextEcho/RealWorld.output.txt"
```

## Consequences

**Benefits**

- The silent collapse of a three-dimensional question into a two-dimensional one becomes visible.
- Audit records are self-describing and replayable.
- Caches cannot serve a result computed under a different knowledge state.

**Liabilities**

- Response and cache schemas grow by two fields.
- Caches keyed by a moving default evaluation time hit less often; a cache that should be shared must pin the evaluation time explicitly.

## Known Uses

- **Payroll Engine** (partial) — the evaluation date is a field of every payrun job, so a job records the knowledge state of its results; case value queries take the value date and the evaluation date as parameters ([Forecasts](https://payrollengine.org/GetStarted/Forecasts/), [Temporal Perspectives](https://payrollengine.org/Concepts/TimeData/#temporal-perspectives)). Echoing resolved defaults in query responses remains an obligation of each client-facing interface.
- **SAP ERP HCM** (partial) — each stored payroll result is identified by for-period and in-period, and reports process the most recent result calculated in the in-period or before it; the evaluation time is a period, and resolved defaults are not echoed ([In-Period / For-Period](https://help.sap.com/docs/HR_RENEWAL_SPV/498b9a48892a4a14a9cbfcc16e636a83/7e18dd5321e8424de10000000a174cb4.html), [Example: Reading of Payroll Results](https://help.sap.com/docs/ERP_HCM_SPV/822b028c8a78447b823c317829f4297e/474bf356996a5b38e10000000a44147b.html)).
- **Workday** (partial) — a scheduled integration event uses the entry moment and effective date of the last successful event, so each run records the knowledge state it read; query responses do not echo the resolved defaults ([Change Detection](https://doc.workday.com/workday-education/en-us/course-manuals/creating-and-securing-integrations/change-detection.html)).

## Related Patterns

- **[Evaluation Point](EvaluationPoint.md)** — the parent pattern: the evaluation time is an input of the whole calculation; this pattern keeps it attached to the output.
- **[Audit Replay](AuditReplay.md)** — uses the echoed evaluation time.
- **[Deterministic Core, Intelligent Edge](DeterministicCoreIntelligentEdge.md)** — agents at the edge rely on the echo to review what the core assumed.
- **[Time-Pinned Test](TimePinnedTest.md)** — the same discipline for test data.
- **[Context Stripping](../antipatterns/ContextStripping.md)** (anti-pattern) — the evaluation time dropped at a boundary.
