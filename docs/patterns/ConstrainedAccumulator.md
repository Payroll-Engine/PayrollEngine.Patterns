---
status: payroll
---

# Constrained Accumulator

*Also known as:* Capped Collector · *Category:* Calculation · *Maturity:* Proto-pattern

## Intent

Let wage types feed raw amounts into an accumulator, and apply caps, floors and sign inversion to the accumulated total only.

## Context

Payroll consolidates wage type results into bases and totals: the gross income, the contribution base, the sum of deductions. Many of these totals are constrained by law or policy — a contribution ceiling, a minimum base, a deduction total that is subtracted from the gross.

## Problem

Where do caps, floors and signs of a total belong?

## Forces

- A ceiling defines the maximum of the total, not of each component; applied per wage type, it misses as soon as two wage types together exceed it.
- A floor raises the total to a minimum that no single component reaches.
- A deduction is a positive amount in its own right — the tax of an employee — but reduces the net; the sign has to be inverted exactly once.
- A wage type often contributes to several totals with different constraints.

## Solution

Make the constraints properties of the accumulator. Wage types add their raw values; the accumulator sums them and derives its result from the sum: raise it to the floor, limit it to the cap, invert the sign. A wage type contributes to as many accumulators as needed, each applying its own constraints. Wage types never pre-apply a constraint of the accumulator.

## Structure

```mermaid
classDiagram
  class Accumulator {
    -sum
    +Cap
    +Floor
    +Negated
    +Add(contribution)
    +Result decimal
  }
  class Contribution {
    <<wage type>>
    +Value
  }
  Contribution ..> Accumulator : adds raw value
```

## Participants

- **Accumulator** (`Collector`)
    - sums the raw contributions; cap, floor and sign apply to the total only
- **Contribution** (the wage types in `Payrun`)
    - adds its raw value to one or more accumulators

## Structural code

The structural code adds 60 and 50 to an accumulator capped at 100: the result is 100. Capping each contribution instead yields 110. A floor of 30 raises a total of 20. A negated accumulator turns 10 + 5 into −15; when the contributions are negated as well, the sign flips twice and the result is +15.

```csharp
--8<-- "Patterns.Examples/ConstrainedAccumulator/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ConstrainedAccumulator/Structural.output.txt"
```

## Real-world code

The real-world code feeds base salary and bonus into the GrossIncome and SocialBase collectors. SocialBase has an illustrative, not statutory monthly ceiling of 5,000 and floor of 1,000; the social contribution is 10% of it. Income tax and social contribution feed the negated Deductions collector, and the net salary adds it to the gross. The full-time employee with 5,700 is capped, the part-time employee with 800 floored. The counterparts apply the ceiling to each wage type — 570 instead of 500 — and negate the deduction wage types in addition to the collector, which adds the deductions to the net salary.

```csharp
--8<-- "Patterns.Examples/ConstrainedAccumulator/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ConstrainedAccumulator/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Constraints are defined once, where the law defines them — on the total.
- Wage types stay simple and positive; they do not know the constraints of the totals they feed.
- One wage type can feed several totals with different constraints.

**Liabilities**

- The raw sum and the constrained result differ; reports must state which one they show.
- Constraints that depend on other totals, such as a ceiling shared by two contribution bases, need an additional step.
- The sign convention must be known to every author; a negation in the wage type and in the accumulator cancels out.

## Known Uses

- **Payroll Engine** — collectors cap and floor the accumulated total with `MaxResult` and `MinResult` ([MaxResult and MinResult](https://payrollengine.org/Concepts/BestPracticesDesign/#maxresult-and-minresult-cap-and-floor-the-accumulated-collector-total)), `Negated` inverts the collector result, not the wage type result ([Negated](https://payrollengine.org/Concepts/BestPracticesDesign/#negated-inverts-the-collector-result-not-the-wage-type-result)), and a wage type can contribute to several collectors ([Multiple collectors](https://payrollengine.org/Concepts/BestPracticesDesign/#a-wage-type-can-contribute-to-multiple-collectors-simultaneously)).

## Related Patterns

- **Account** (Fowler, Analysis Patterns) — the classic pattern of accumulated entries.
- **[Ordinal Pipeline](OrdinalPipeline.md)** — the pipeline produces the contributions.
- **[Double Negation](../antipatterns/DoubleNegation.md)** (anti-pattern) — the deduction negated in the wage type and in the accumulator.
