# Double Negation

*Also known as:* Sign Set Twice · *Category:* Anti-pattern · *Refactored solution:* [Constrained Accumulator](../patterns/ConstrainedAccumulator.md)

## Symptoms

- Net pay is wrong by twice the deductions: deductions are added instead of subtracted.
- The deduction wage types show negative values, the deduction total a positive one.
- A fix in one wage type breaks another that follows a different sign convention.

## Causes

The sign of a deduction is set twice: the wage type returns a negative value, and the accumulator that collects the deductions negates its total again. Two negations cancel out.

## Consequences

- Payslips are grossly wrong, but only for the wage types with the doubled sign.
- Mixed conventions spread: some wage types return positive deductions, some negative ones.
- Reports that read wage types and collectors disagree in sign.

## Refactored Solution

Set the sign in exactly one place: wage types return positive amounts, and the accumulator decides the sign of its total — [Constrained Accumulator](../patterns/ConstrainedAccumulator.md). In Payroll Engine, the negation of a collector inverts the collector result, not the wage type result ([Negated](https://payrollengine.org/Concepts/BestPracticesDesign/#negated-inverts-the-collector-result-not-the-wage-type-result)).

## Structural code

The structural code collects a deduction of 10 from a gross of 100 in a negated collector. With the sign set twice, the deduction is −10, the collector 10 and the net 110. With the sign set once, in the collector, the deduction is 10, the collector −10 and the net 90.

```csharp
--8<-- "Patterns.Examples/DoubleNegation/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DoubleNegation/Structural.output.txt"
```

## Real-world code

The real-world code deducts an income tax of 1,000.00 and a social contribution of 500.00 — illustrative, not statutory — from a gross of 5,000.00. With the sign set twice, the deductions are 1,500.00 and the net salary is 6,500.00. With the sign set once, the deductions are −1,500.00 and the net salary is 3,500.00; the difference of 3,000.00 is twice the deductions.

```csharp
--8<-- "Patterns.Examples/DoubleNegation/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DoubleNegation/RealWorld.output.txt"
```

## Detection

- **Tests** — assert that net pay is below gross pay whenever deductions are present.
- **Checks** — report wage types with negative results that feed a negated collector.
- **Reviews** — fix one sign convention for wage types and check every new deduction against it.

## Related Patterns

- **[Constrained Accumulator](../patterns/ConstrainedAccumulator.md)** — the refactored solution.
- **[Ordinal Pipeline](../patterns/OrdinalPipeline.md)** — the order in which the wage types feed the accumulator.
