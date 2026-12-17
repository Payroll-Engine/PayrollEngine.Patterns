---
status: novel
---

# Temporal Value Semantics

*Also known as:* Time Type · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Declare per field how its values fill a period — prorated by days, held from their start, aggregated as events, or without any period reference — so that no formula has to decide it.

## Context

Time data values change within a payroll period: a raise on the 15th, a working time from the 20th, a bonus on the 5th.

## Problem

What is the value of a field for a period when it changes within that period?

## Forces

- A monthly salary must be distributed by days: half a month of 5,000 is 2,500.
- A rate or factor holds from its start: a factor of 0.4 from the 15th is 0.4 on every day after it, not 0.4 × 17/31.
- A one-time payment belongs to its date and is aggregated, not distributed.
- A date of birth has no period reference at all.
- A single generic rule — "prorate everything" or "take the last value" — is wrong for at least one of these.

## Solution

Give every time data field a **time type** that declares its temporal semantics:

| Time type | Semantics | Example |
|:---|:---|:---|
| **Timeless** | Constant until changed, no period reference | Date of birth, contract-fixed rate |
| **Moment** | Point-in-time event, aggregated per period | Bonus |
| **Period** | Holds from its start, raw value per segment | Rate, factor, working time |
| **Calendar Period** | Distributed over the calendar, prorated by days | Monthly salary |

Select the time type with a simple test: *"I enter 0.4 starting in the middle of the month — what is the correct value for one full day in the second half?"* If the answer is 0.4, the type is Period; if it is 0.4 × segment days / period days, the type is Calendar Period; if the start is irrelevant, the type is Timeless.

## Structure

```mermaid
classDiagram
  class TimeValue {
    +Value
    +Start
  }
  class PeriodValue {
    +Start
    +End
    +Value
  }
  class TimeField {
    +Name
    +Add(value)
    +Distribute(start, end)
  }
  class TimeType {
    <<interface>>
    +Distribute(values, start, end)
  }
  class Timeless
  class Moment
  class Period
  class CalendarPeriod
  TimeField o-- "*" TimeValue
  TimeField --> TimeType
  TimeType ..> PeriodValue
  TimeType <|.. Timeless
  TimeType <|.. Moment
  TimeType <|.. Period
  TimeType <|.. CalendarPeriod
```

## Participants

- **TimeValue** (`CaseValue`)
    - a value with its start, in recording order
- **PeriodValue** (`CasePeriodValue`)
    - the value of a field for a part of the period
- **TimeField** (`CaseField`)
    - a field with its time type; delegates the distribution to it
- **TimeType** (`ITimeType`)
    - distributes the values of a field over a period
- **ConcreteTimeType** (`Timeless`, `Moment`, `Period`, `CalendarPeriod`)
    - one temporal semantics each; Period and Calendar Period share the segmentation and differ only in scaling

## Structural code

The structural code enters the same two values — 100 from day 1 and 200 from day 6 — under all four time types and distributes them over the ten-day period. Timeless keeps the latest value for the whole period, Moment adds both up, Period keeps the raw value per segment, and Calendar Period prorates each value by its five days.

```csharp
--8<-- "Patterns.Examples/TemporalValueSemantics/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/TemporalValueSemantics/Structural.output.txt"
```

## Real-world code

The real-world code distributes four case fields of one employee over March. The monthly salary rises from 5,000 to 6,000 on the 15th and is prorated: 5,000 × 14/31 + 6,000 × 17/31 = 5,548.39. The working time drops to 0.8 on the 20th and keeps its raw value per segment. Two bonuses in March add up, while the February bonus stays in February. A renegotiated contract-fixed pension rate holds for the whole period without segmentation.

```csharp
--8<-- "Patterns.Examples/TemporalValueSemantics/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/TemporalValueSemantics/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Proration is a property of the data definition, not of every formula.
- Hire, exit and mid-period changes need no special code.
- The time type documents the meaning of a field for every reader.

**Liabilities**

- A wrong time type corrupts results silently; it must be chosen by test, not by reflex.
- A single total for a segmented field means different things per time type — the sum of prorated amounts for Calendar Period, a meaningless sum of raw values for Period.

## Known Uses

- **Payroll Engine** — every case field declares one of the time types `Timeless`, `Moment`, `Period` and `CalendarPeriod`; moment values are aggregated per period, and overlapping values are split on a daily basis ([Time Types](https://payrollengine.org/Concepts/TimeData/#time-types)).
- **Dayforce** (partial) — each earning and deduction code declares a mid-period proration method — not enabled, calendar days, 260 business days, 365 days and others — for elections that start or end within a pay period; there are no distinct time types for rates, one-time or timeless values ([Mid-Period Proration for Payroll and Benefits Elections](https://help.dayforce.com/r/ImplementationGuide/Dayforce-Implementation-Guide/Mid-Period-Proration-for-Payroll-and-Benefits-Elections)).
- **Oracle Fusion Cloud HCM** (partial) — each element declares whether its entries are recurring or nonrecurring, and its proration event group and calculation method; the declaration belongs to the element, not to the data field ([What's the difference between a recurring and nonrecurring element?](https://docs.oracle.com/en/cloud/saas/human-resources/faucf/what-s-the-difference-between-a-recurring-and-nonrecurring.html), [Overview of Element Proration](https://docs.oracle.com/en/cloud/saas/human-resources/facpe/overview-of-element-proration.html)).
- **SAP ERP HCM** (partial) — processing class 10 declares per wage type whether and with which partial period factor an amount is factored; there are no declared time types for input fields ([Setting Up Personnel Calculation Rules for Factoring](https://learning.sap.com/courses/payroll-configuration-in-sap-hcm-for-s-4hana/setting-up-personnel-calculation-rules-for-factoring_aa13c6c4-d57c-462f-8dbe-62c79cb36e3d)).
- **Workday** (partial) — every related calculation declares whether it is prorated by days worked, by calendar days or not at all; there is no timeless type, and the declaration belongs to the calculation, not to the stored field ([Create Related Calculations](https://doc.workday.com/admin-guide/en-us/payroll/earnings-deductions-and-other-calculations/create-earnings-and-deductions/dan1370797357226.html)).
- **Partial:** prorating monthly amounts on hire and exit is common payroll practice; declaring the semantics per data field is what this pattern adds.

## Related Patterns

- **[Stepped vs. Continuous Validity](SteppedVsContinuousValidity.md)** — the parent pattern: time types refine continuous validity.
- **[Segment-Preserving Arithmetic](SegmentPreservingArithmetic.md)** — combines segmented values; correct only with matching time types.
- **[Single Proration](SingleProration.md)** — one proration per amount, never two.
- **[Addressable Value](AddressableValue.md)** — the time type is part of the field definition in the schema.
- GoF: *Strategy* — each time type is a distribution strategy of the field.
- [*Time Travel*](http://manfred-lange.com/publications/TimeTravel.pdf) (Arnoldi, Beck, Bieri, Lange; EuroPLoP 1999): *Period Enumeration* — iterate over the versions valid in a period and calculate each part.
- **[Double Proration](../antipatterns/DoubleProration.md)** (anti-pattern) — every value of a partial period distributed by days.
