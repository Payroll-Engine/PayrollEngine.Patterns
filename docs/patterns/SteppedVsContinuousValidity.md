---
status: novel
---

# Stepped vs. Continuous Validity

*Also known as:* Dual Valid Time · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Model rule sets and reference tables as versions that replace each other whole, and lifecycle data as field values that start, end and overlap — and resolve both under the same knowledge filter.

## Context

A payroll mixes two kinds of effective-dated data: rule sets and reference tables, such as tax tables and contribution rates, and the lifecycle of employees and employers, such as salary, working time and allowances.

## Problem

How should valid time be modelled when some data changes as complete versions and other data changes field by field, with overlaps?

## Forces

- A tax table is valid as a whole; mixing two versions within one period is legally meaningless.
- A salary can change on the 15th while the working time changes on the 20th; each field has its own lifecycle.
- Record-level effective dating — one valid-time interval per row — forces independent attributes onto one timeline.
- Both kinds must answer to the same knowledge filter, or retro and audit become inconsistent.

## Solution

Distinguish two kinds of valid time:

- **Versioned data — stepped validity.** A version has a valid-from date only. Exactly one version is active per period — the latest one valid on the date that assigns the period, its end or its pay date (Period Assignment); a new version replaces the previous one as a whole.
- **Time data — continuous validity.** Each field value has a start and an optional end. Values may overlap and split a period into **segments**; within a segment no value changes.

Resolve both with the same knowledge filter — recorded at or before the evaluation point — and select by the queried period.

## Structure

```mermaid
classDiagram
  class Version {
    +Name
    +ValidFrom
    +Recorded
  }
  class TimeValue {
    +Field
    +Value
    +Start
    +End
    +Recorded
  }
  class Segment {
    +Start
    +End
    +Values
  }
  class Knowledge {
    +EvaluationTime
    +Includes(recorded) bool
  }
  class VersionedData {
    +Append(version)
    +Active(periodEnd, knowledge) Version
  }
  class TimeData {
    +Append(value)
    +Segments(start, end, knowledge)
  }
  VersionedData o-- "*" Version
  TimeData o-- "*" TimeValue
  TimeData ..> Segment
  VersionedData ..> Knowledge
  TimeData ..> Knowledge
```

## Participants

- **Version** (`TaxTableVersion`)
    - versioned data with a valid-from date; valid as a whole
- **TimeValue** (`CaseValue`)
    - time data with start and optional end
- **Segment** (`PeriodSegment`)
    - a part of the period in which no time value changes
- **Knowledge** (`Knowledge`)
    - the shared knowledge filter of both kinds of data
- **VersionedData** (`TaxTables`)
    - stepped validity: returns the one version active for the period, the latest one valid at its end
- **TimeData** (`CaseTimeData`)
    - continuous validity: splits the period into segments

## Structural code

The structural code holds two versions and three time values. In the first period `A` changes on day 4 and `B` ends on day 6, which yields three segments, while version `v1` stays active for the whole period. In the second period `v2` takes over. Evaluated on day 2, the second period falls back to `v1` and to the first value of `A`: both kinds of data answer to the same knowledge filter.

```csharp
--8<-- "Patterns.Examples/SteppedVsContinuousValidity/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SteppedVsContinuousValidity/Structural.output.txt"
```

## Real-world code

The real-world code places one tax table per period next to an employee's time data. In March a temporary allowance ends on the 10th, the salary rises on the 15th and the working time drops on the 20th — four segments, one tax table. As known on 16 March the working time change is not yet recorded, so March has three segments. In July a mid-year tax table version takes over; as known in May the original version is still the active one, because the mid-year version was published in June.

```csharp
--8<-- "Patterns.Examples/SteppedVsContinuousValidity/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SteppedVsContinuousValidity/RealWorld.output.txt"
```

How the values of a segment are combined into an amount — a monthly salary is prorated, a working time factor is not — is the subject of Temporal Value Semantics and Segment-Preserving Arithmetic.

## Consequences

**Benefits**

- Rule changes and lifecycle changes are modelled in their natural shape.
- Field-level granularity avoids artificial coupling of attributes.
- A temporary value ends by itself; no cancellation entry is needed.

**Liabilities**

- Two resolution mechanisms must be implemented and tested.
- Designers must decide per data element which kind applies: rules and tables are versioned, operational facts are time data.

## Known Uses

- **Payroll Engine** — distinguishes version-controlled data, managed in regulations with a valid-from date, from time data, the case values with start and end; overlapping case values are split on a daily basis ([Time Data](https://payrollengine.org/Concepts/TimeData/)).
- **Workday** (partial) — advanced lookup tables are effective-dated, while other calculations aren't, and certain midperiod events split the pay period into subperiods; there is no common knowledge filter ([Setup Considerations: Calculations](https://doc.workday.com/admin-guide/en-us/manage-workday/tenant-configuration/calculations/uso1574201918193.html), [Setup Considerations: Payroll Proration](https://doc.workday.com/admin-guide/en-us/payroll/earnings-deductions-and-other-calculations/proration/lma1552992283376.html)).
- **Partial:** Fowler's *Effectivity* and *Temporal Property* describe continuous validity per property; record-level effective dating, by contrast, dates whole rows.

## Related Patterns

- **[Tritemporal Event Sourcing](TritemporalEventSourcing.md)** — the parent pattern.
- **[Applicability vs. Knowledge](ApplicabilityVsKnowledge.md)** — the two filters applied to both kinds of data.
- **[Addressable Value](AddressableValue.md)** — the field-level unit that makes continuous validity per field possible.
- **[Rules/Data Separation](RulesDataSeparation.md)** — keeps versioned values apart from the versioned rules.
- **[Temporal Value Semantics](TemporalValueSemantics.md)** — decides how a time value is distributed over its segments.
- **[Period Assignment](PeriodAssignment.md)** — declares the date of a period that selects its version: the period end or the pay date.
- **[Self-Expiring Value](SelfExpiringValue.md)** — a time value that carries its end from the moment it is recorded.
- Fowler: *Effectivity*, *Temporal Property*.
