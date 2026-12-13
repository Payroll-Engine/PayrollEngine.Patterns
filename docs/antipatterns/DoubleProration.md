# Double Proration

*Also known as:* Squared Day Ratio · *Category:* Anti-pattern · *Refactored solution:* [Temporal Value Semantics](../patterns/TemporalValueSemantics.md), [Segment-Preserving Arithmetic](../patterns/SegmentPreservingArithmetic.md)

## Symptoms

- In a partial period, a result is too small: the day ratio enters it twice.
- Full periods are correct, so the error appears only for joiners, leavers and changes in the middle of a period.
- Different wage types disagree about the same partial period.

## Causes

Every value of a partial period is distributed by days, whatever it means. Two such operands — an amount and a rate, or two amounts — are then multiplied, and the product carries the day ratio squared.

## Consequences

- Partial-period payslips are wrong, often by a large amount.
- Fixes in single wage types (dividing by the day ratio again) make the error depend on the formula.
- Tests with full periods pass and hide the problem.

## Refactored Solution

Declare the time semantics of each value — [Temporal Value Semantics](../patterns/TemporalValueSemantics.md): an amount for the period is distributed by days, a state such as an employment level or a rate holds at each moment and is not. Calculate per segment and distribute once — [Segment-Preserving Arithmetic](../patterns/SegmentPreservingArithmetic.md) and [Single Proration](../patterns/SingleProration.md).

## Structural code

The structural code covers 15 of 30 days. Prorating both an amount of 3000 and a level of 0.5 gives 1500 × 0.25 = 375. Prorating only the period amount gives 3000 × 0.5 × 15/30 = 750.

```csharp
--8<-- "Patterns.Examples/DoubleProration/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DoubleProration/Structural.output.txt"
```

## Real-world code

The real-world code pays an employee who joins on 2026-01-16 with a monthly salary of 6,200.00 at an employment level of 80%. When every case value is prorated, the base salary is 3,200.00 × 0.4129 = 1,321.29. When the salary is a period value and the employment level a moment value, it is 6,200.00 × 0.80 × 16/31 = 2,560.00.

```csharp
--8<-- "Patterns.Examples/DoubleProration/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DoubleProration/RealWorld.output.txt"
```

## Detection

- **Tests** — always include a joiner and a leaver in the middle of a period; assert the result against a hand calculation with one day ratio.
- **Checks** — look for products of two prorated values.
- **Reviews** — ask for each value whether it is an amount for the period or a state at a moment.

## Related Patterns

- **[Temporal Value Semantics](../patterns/TemporalValueSemantics.md)** and **[Segment-Preserving Arithmetic](../patterns/SegmentPreservingArithmetic.md)** — the refactored solution.
- **[Single Proration](../patterns/SingleProration.md)** — distributes a result once, at the end.
- **[Stepped vs. Continuous Validity](../patterns/SteppedVsContinuousValidity.md)** — decides how a value changes within a period.
