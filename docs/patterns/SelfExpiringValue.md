---
status: classic
---

# Self-Expiring Value

*Also known as:* End-Dated Value · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Give a temporary value its end date when it is recorded, so that it expires by itself instead of waiting for someone to record its stop.

## Context

Many payroll values are temporary by nature: an acting allowance, a temporary reduction of working time, an allowance for the duration of a project.

## Problem

How can a temporary value stop on time when nobody remembers to stop it?

## Forces

- A stop entry that must be recorded later is forgotten, and the value is paid on.
- The end is usually known when the value is recorded.
- An end can move: a temporary assignment is extended.
- An end in the middle of a period affects the amount of that period.

## Solution

Record the value with a start and an end. Resolution treats a value as covering the dates from its start up to and including its end; after the end the value resolves to nothing — or to an older value that still covers the date. Extend a value by recording a new value with a later end; the newer value takes precedence where both cover a date. Distribute the value of a partially covered period by the covered days.

## Structure

```mermaid
classDiagram
  class TimeValue {
    +Value
    +Start
    +End
    +Covers(date) bool
  }
  class ValueStore {
    +Add(value)
    +Value(date) decimal
  }
  ValueStore o-- "*" TimeValue
```

## Participants

- **TimeValue** (`CaseValue`)
    - a value from its start, optionally until its end; knows which dates it covers
- **ValueStore** (`CaseValueHistory`)
    - resolves the newest value that covers a date; distributes the value of a partially covered month by calendar days

## Structural code

The structural code records an allowance of 200 from February three times. Without an end and without a stop entry it runs on forever. With a stop entry recorded for May it ends — if someone remembers. With an end date it ends on its own, with a single value.

```csharp
--8<-- "Patterns.Examples/SelfExpiringValue/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SelfExpiringValue/Structural.output.txt"
```

## Real-world code

The real-world code records an acting allowance of 300 per month from February to the end of April. In April the assignment is extended to 15 May: a new value with the later end is recorded. May now receives 15 of 31 days, 145.16; June is empty without any stop entry.

```csharp
--8<-- "Patterns.Examples/SelfExpiringValue/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SelfExpiringValue/RealWorld.output.txt"
```

## Consequences

**Benefits**

- No stop entry to forget; temporary payments end on time.
- Extensions are new values; the history of the original end is kept.
- Partial periods are handled by the same day distribution as any change.

**Liabilities**

- Shortening a value is not symmetric to extending it: a newer value with an earlier end leaves the older value in effect after it; shortening needs a cancellation or an explicit zero value.
- Open-ended and end-dated values must be distinguishable in entry forms; an end date may have to be mandatory for some fields.

## Known Uses

- **Payroll Engine** — the validity period of a case value can be limited by an end date; a closed period can be made mandatory for a case field ([Case Time Data](https://payrollengine.org/Concepts/TimeData/#case-time-data), [Time Types](https://payrollengine.org/Concepts/TimeData/#time-types)).

## Related Patterns

- **[Stepped vs. Continuous Validity](SteppedVsContinuousValidity.md)** — end-dated values are continuous time data.
- **[Temporal Value Semantics](TemporalValueSemantics.md)** — the time type decides how a partially covered period is valued.
- **[Cancellation Strategy](CancellationStrategy.md)** — shortens a value that has been recorded too long.
- Fowler: Temporal Property, Effectivity.
