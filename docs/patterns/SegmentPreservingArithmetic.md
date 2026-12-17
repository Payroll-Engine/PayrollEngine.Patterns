---
status: novel
---

# Segment-Preserving Arithmetic

*Also known as:* Time-Split Operators · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Combine two values that change within a period by splitting the period at every change of either operand and applying the operator per segment, so that a formula such as `Salary × Rate` is correct as written.

## Context

A wage type combines two time data values, both of which may change within the period — salary times risk bonus rate, hours times tariff.

## Problem

How can two segmented values be combined without losing the segment boundaries?

## Forces

- Multiplying two period totals gives the wrong result when the change dates differ.
- Iterating sub-periods by hand in every formula is error-prone and buries the business rule in plumbing.
- Rule authors expect `Salary × Rate` to be correct as written.
- The operands follow different time types: an amount is prorated by days, a rate is not.

## Solution

Request the operands together. The value provider splits the period at every value boundary of all requested fields, so that every operand has a value per shared segment, distributed according to its time type. The operators then apply **per segment**, and the result is the sum over the segments.

Combine the operators with Temporal Value Semantics: of two multiplied operands, **at most one** is distributed by days (Calendar Period); the other holds from its start (Period or Timeless). Two Calendar Period operands are prorated twice; two Period operands are not weighted by days at all.

## Structure

```mermaid
classDiagram
  class TimeValue {
    +Value
    +Start
  }
  class Segment {
    +Start
    +End
    +Value
    +Days
  }
  class SegmentedValue {
    +Segments
    +PeriodDays
    +Sum() decimal
    +WeightedAverage() decimal
    +op_Multiply(left, right)
  }
  class ValueProvider {
    +Define(name, timeType, values)
    +Get(start, end, names)
  }
  ValueProvider o-- "*" TimeValue
  ValueProvider ..> SegmentedValue
  SegmentedValue o-- "*" Segment
```

## Participants

- **TimeValue** (`CaseValue`)
    - a value with its start, in recording order
- **Segment** (`PeriodSegment`)
    - a part of the period in which no operand changes, with the operand's value for it
- **SegmentedValue** (`PeriodValues`)
    - the values of one operand per segment; its operators apply per segment
- **ValueProvider** (`CaseValueProvider`)
    - splits the period at every value boundary of all requested fields and distributes each field by its time type

## Structural code

The structural code requests `X` (Calendar Period, 100 changing to 200 on day 6) and `Y` (Period, 0.5 changing to 1.0 on day 4) together. The provider splits the ten-day period into three segments, and `X * Y` multiplies per segment: 15 + 20 + 100 = 135. Multiplying the period total of `X` with the day-weighted average of `Y` gives 127.50, because the two change dates are lost.

```csharp
--8<-- "Patterns.Examples/SegmentPreservingArithmetic/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SegmentPreservingArithmetic/Structural.output.txt"
```

## Real-world code

The real-world code computes a risk bonus in March: the salary rises from 5,000 to 6,000 on the 15th, and a risk bonus rate of 0.10 applies from the 10th. The provider splits March into three segments. With the salary as Calendar Period and the rate as Period the bonus is 409.68 — the salary is prorated once. The same formula with both operands as Calendar Period prorates twice (193.44); with both as Period it ignores the days (1,100.00). The product of the period values loses the change dates (393.76).

```csharp
--8<-- "Patterns.Examples/SegmentPreservingArithmetic/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SegmentPreservingArithmetic/RealWorld.output.txt"
```

## Consequences

**Benefits**

- The formula states the business rule; segmentation is implicit.
- Any number of overlapping changes is handled uniformly.

**Liabilities**

- Correctness depends on the time types of the operands; two Calendar Period operands under-count silently.
- Operations that are not additive over segments — thresholds, minimums, maximums — need explicit segment iteration.

## Known Uses

- **Payroll Engine** — case values requested together are split into sub-periods at every value boundary; the operators `+`, `-`, `*`, `/` and `%` apply per sub-period, and the result is the sum over the sub-periods ([Time Calculations](https://payrollengine.org/Concepts/TimeData/#time-calculations)).
- **Oracle Fusion Cloud HCM** (partial) — proration creates two run results, one up to the day before the event and one from the event to the end of the period; the split points come from the element's proration event group, not from the operands of the calculation ([Overview of Element Proration](https://docs.oracle.com/en/cloud/saas/human-resources/facpe/overview-of-element-proration.html)).
- **Oracle PeopleSoft Global Payroll** (partial) — period segmentation divides the pay period into segments and calculates each element of the process list per segment with the components effective in that time slice; the segmentation is set up, not derived from the operands of a calculation ([Types of Segmentation](https://docs.oracle.com/en/applications/peoplesoft/human-capital-management/9.2.056/peoplesoft-global-payroll/types-segmentation.html)).
- **SAP ERP HCM** (partial) — valuation bases are formed for every partial period, and number and rate are multiplied per wage type entry, so the results stay split by partial period; the partial periods arise from master data changes, not from the operands of a calculation ([Technical Procedure for Wage Type Valuation using Valuation Bases](https://help.sap.com/docs/ERP_HCM/9d0ec94d86ce40b7b15225633263c0d5/713dc2531bb9b44ce10000000a174cb4.html)).
- **Workday** (partial) — pay component proration yields one gross-to-net result with separate pay component values for each subperiod, and each related calculation is prorated by its own method; subperiods arise only from certain midperiod events ([Setup Considerations: Payroll Proration](https://doc.workday.com/admin-guide/en-us/payroll/earnings-deductions-and-other-calculations/proration/lma1552992283376.html)).

## Related Patterns

- **[Temporal Value Semantics](TemporalValueSemantics.md)** — the parent pattern: the time types decide the value of each operand per segment.
- **[Stepped vs. Continuous Validity](SteppedVsContinuousValidity.md)** — produces the segments of a single field.
- **[Single Proration](SingleProration.md)** — the same rule at the level of a whole wage type: prorate once.
- **[Double Proration](../antipatterns/DoubleProration.md)** (anti-pattern) — two operands distributed by days are multiplied.
- [*Time Travel*](http://manfred-lange.com/publications/TimeTravel.pdf) (Arnoldi, Beck, Bieri, Lange; EuroPLoP 1999): *Period Enumeration* — iterate over the versions valid in a period and calculate each part.
