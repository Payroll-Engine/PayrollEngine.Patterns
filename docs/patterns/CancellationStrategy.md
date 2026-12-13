---
status: payroll
---

# Cancellation Strategy

*Also known as:* Cancellation Mode · *Category:* Correction · *Maturity:* Proto-pattern

## Intent

Let each field define how a cancellation compensates its value — restore the previous value, reset to the default, invert, or keep — so that one cancellation of a change set does the right thing for every value in it.

## Context

A change set is cancelled by a compensating change (Case Change). The change set contains values of different kinds: a salary that holds until the next change, a bonus that is summed per period, an advance that must not come back.

## Problem

What is the compensating value of a cancelled value?

## Forces

- For a value that holds until the next change, the natural compensation is the value before the error.
- For a value that is summed per period, restoring the previous value adds it a second time; only its negation removes it.
- Restoring the previous value can revive a value that was already settled.
- One cancellation should treat all values of a change set consistently, without per-case code.

## Solution

Make the compensation a strategy of the field (GoF Strategy). The strategy derives the compensating value from the values before the cancelled one:

| Strategy | Compensating value | Typical field |
|:---|:---|:---|
| **Previous** | the value before the cancelled one | values that hold until the next change |
| **Reset** | the default of the field | values that must not revive older values |
| **Invert** | the negated cancelled value | values summed per period |
| **Keep** | the cancelled value itself | values that stay in effect despite the cancellation |

Derive the default strategy from the time type — *Invert* for values summed per period, *Previous* otherwise — and let a field override it.

## Structure

```mermaid
classDiagram
  class Field {
    +Add(value) int
    +Cancel(index) decimal
    +Value() decimal
  }
  class ICancellationStrategy {
    <<interface>>
    +Compensate(before, cancelled) decimal
  }
  class Previous
  class Reset {
    +Default
  }
  class Invert
  class Keep
  Field --> ICancellationStrategy
  ICancellationStrategy <|.. Previous
  ICancellationStrategy <|.. Reset
  ICancellationStrategy <|.. Invert
  ICancellationStrategy <|.. Keep
```

## Participants

- **Field** (`CaseField`, `CaseChangeLog`)
    - holds the values and its strategy; a cancellation appends the compensating value
- **ICancellationStrategy** (`ICancellationMode`)
    - derives the compensating value
- **Previous, Reset, Invert, Keep** (`RestorePrevious`, `ResetToDefault`, `InvertValue`)
    - the concrete strategies

## Structural code

The structural code records 10, then the wrong value 15, and cancels it under each strategy. On a field that resolves its latest value, *Previous*, *Reset* and *Keep* give 10, 0 and 15; on a field that sums its values, *Invert* gives 10. The mismatches show why the strategy belongs to the field: *Invert* on a latest-value field yields −15, *Previous* on a summed field yields 35.

```csharp
--8<-- "Patterns.Examples/CancellationStrategy/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/CancellationStrategy/Structural.output.txt"
```

## Real-world code

The real-world code cancels a change set entered for the wrong employee: a salary of 5,800, a bonus of 1,000 and an advance payment of 800 for March. The salary follows its time type and restores 5,000; the bonus is inverted, leaving the earlier March bonus of 500; the advance payment overrides its default with *Reset*. With *Previous* the cancellation would restore the January advance of 300 — already settled — into March.

```csharp
--8<-- "Patterns.Examples/CancellationStrategy/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/CancellationStrategy/RealWorld.output.txt"
```

## Consequences

**Benefits**

- A whole change set is cancelled with one operation; each value is compensated correctly.
- The compensation rule is declared once per field, not repeated in procedures.
- The history keeps the cancelled and the compensating value.

**Liabilities**

- A wrong strategy produces plausible but wrong values; the default by time type covers the common cases, overrides need review.
- *Previous* restores a value, not its validity; values with an end need care.

## Known Uses

- **Payroll Engine** — the cancellation mode of a case field restores the previous value, initializes it to the default, inverts it or retains it ([Canceling Case Data](https://payrollengine.org/Concepts/CaseModel/#canceling-case-data), [Cancel Time Values](https://payrollengine.org/Concepts/TimeData/#cancel-time-values)).

## Related Patterns

- **[Case Change](CaseChange.md)** — the cancellation that the strategy compensates.
- **[Temporal Value Semantics](TemporalValueSemantics.md)** — the time type selects the default strategy.
- **[Difference Settlement](DifferenceSettlement.md)** — settles the effect of the compensation in the current period.
- GoF: Strategy. Fowler: Reversal Adjustment.
