---
status: payroll
---

# Ordinal Pipeline

*Also known as:* Wage Type Numbering, Calculation Order by Number · *Category:* Calculation · *Maturity:* Proto-pattern

## Intent

Give every calculation step a number that is its execution order, and let a step read the results of lower numbers only.

## Context

A payrun calculates dozens to hundreds of wage types per employee. Most of them depend on others: the gross salary on the income wage types, the tax on the gross salary, the net salary on gross and deductions. Regulations are layered and extended, so wage types are added by different authors at different times.

## Problem

How is the calculation order of interdependent wage types defined, so that every wage type reads complete results?

## Forces

- A dependency graph computed from the formulas is exact, but hidden: nobody sees the order without a tool, and a cycle is detected only at run time.
- An order defined by registration or by file position breaks as soon as a layer adds a wage type.
- Authors of different layers need a shared, stable convention for where a new wage type belongs.
- A wage type that reads a result not yet calculated gets zero — a silent error.

## Solution

Identify every step by a number and execute the steps in ascending number order. The number is both the identity and the position. A step sees the results of lower numbers only; reading an equal or higher number is an error, not a zero. Reserve number ranges for the stages of the calculation — income, gross, deductions, net — so that an inserted step finds its place by its role, and range sums such as the gross salary collect all lower steps of a range.

## Structure

```mermaid
classDiagram
  class Step {
    +Number
    +Calculate(view) decimal
  }
  class View {
    +Result(number) decimal
  }
  class Pipeline {
    +Order
    +Run() results
  }
  Pipeline o-- Step
  Pipeline ..> View : creates per step
  Step ..> View : reads lower numbers
```

## Participants

- **Step** (`WageType`)
    - a calculation identified by its number
- **View** (`WageTypeView`)
    - the results visible to a step — those of lower numbers only; rejects reads of later steps
- **Pipeline** (`Payrun`)
    - orders the steps by number and runs them

## Structural code

The structural code registers three steps out of order — 30, 10, 20 — and runs them as 10, 20, 30; step 30 adds the results of 10 and 20. A step 15 that reads step 20 is rejected instead of reading zero.

```csharp
--8<-- "Patterns.Examples/OrdinalPipeline/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/OrdinalPipeline/Structural.output.txt"
```

## Real-world code

The real-world code registers five wage types in arbitrary order: base salary 1000 and overtime 1100 in the income range, the gross salary 5000 as the sum of the range 1000–4999, the income tax 5100 at an illustrative, not statutory 20% and the net salary 6500. The payrun calculates them by number. A bonus 1200 that wants 10% of the gross salary is rejected: as an income wage type, it runs before the gross salary that would include it.

```csharp
--8<-- "Patterns.Examples/OrdinalPipeline/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/OrdinalPipeline/RealWorld.output.txt"
```

## Consequences

**Benefits**

- The calculation order is visible in the number of each wage type; no tool is needed to read it.
- Layers insert wage types by number range without knowing each other's wage types.
- Cycles are impossible: a step can only read backwards.

**Liabilities**

- Numbers must be planned with gaps; a full range forces renumbering.
- A dependency that runs against the ranges — a bonus based on the gross salary — needs a redesign, for example a second gross basis in a higher range.
- The order is total, even where the steps are independent; parallel execution within an employee is not expressed.

## Known Uses

- **Payroll Engine** — wage types are processed in ascending order of their wage type number ([Processing Order](https://payrollengine.org/Concepts/Payrun/WageTypes/#processing-order)) and grouped by number ranges ([Number Ranges](https://payrollengine.org/Concepts/Payrun/WageTypes/#number-ranges)); wage types are numbered in calculation order ([Number wage types in calculation order](https://payrollengine.org/Concepts/BestPracticesDesign/#number-wage-types-in-calculation-order)).
- **Oracle Fusion Cloud HCM** (partial) — each element has a processing priority, by default from its primary classification, and lower priority numbers process first; formula results can update the current element entry or another one with a lower processing priority; the order at equal priority and a rule that restricts reading to earlier results are not documented ([How Element Processing Sequence is Determined](https://docs.oracle.com/en/cloud/saas/human-resources/faapc/how-element-processing-sequence-is-determined.html), [Formula Result Rules for Elements](https://docs.oracle.com/en/cloud/saas/human-resources/faimx/formula-result-rules-for-elements.html)).

## Related Patterns

- **Pipes and Filters** (POSA) — the classic pattern; here the order is carried by the step identity.
- **[Constrained Accumulator](ConstrainedAccumulator.md)** — accumulators consolidate the results of the pipeline.
- **[Period Guard](PeriodGuard.md)** — guard steps run before the first step.
- **[Single Proration](SingleProration.md)** — the proration factor is computed by an early step.
- **[Payrun Blackboard](PayrunBlackboard.md)** — the exchange of intermediate state between steps, beyond results.
- **[Whitelist Selection](../antipatterns/WhitelistSelection.md)** (anti-pattern) — only tagged wage types run; a forgotten tag drops a step.
