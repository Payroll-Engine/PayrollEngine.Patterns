---
status: classic
---

# Stub Wage Type

*Also known as:* Provider Stub, Wage Type Hook · *Category:* Structural · *Maturity:* Proto-pattern

## Intent

Reserve an extension point in a base regulation: a wage type whose number, collectors and tags are fixed by the base and whose value is zero, so that a higher layer supplies the employer-specific calculation at exactly the right position.

## Context

A country regulation knows that an obligation exists — a pre-tax pension contribution, a collective agreement allowance — and where it belongs in the calculation: before income tax, reducing the taxable income. How much it is depends on the employer's pension scheme or agreement, which the country regulation cannot know.

## Problem

How can a base regulation fix where and how an employer-specific amount enters the payslip without defining the amount itself?

## Forces

- The position of an amount in the calculation is statutory: a pre-tax deduction must exist before the tax is calculated.
- The amount itself is employer-specific and unknown to the base regulation.
- An employer adding its own wage type chooses number and collectors itself — and can choose them wrong.
- Without an employer implementation, the payslip must still be correct.

## Solution

Define the wage type in the base regulation with its number, its collectors and its tags, and let it return zero. Document it as a stub: what it is for, when it must be implemented, which collectors it feeds. A higher layer overrides the wage type by its number and supplies the value only; position and accumulation stay as the base defined them. Without an override, the stub contributes nothing and the payslip stays correct.

## Structure

```mermaid
classDiagram
  class BaseRegulation {
    +Compose(overrides) WageType[]
  }
  class WageType {
    +Number
    +Name
    +Collector
    +Value(results) decimal
  }
  class Override {
    +Number
    +Value(results) decimal
  }
  class Payrun {
    +Run() Results
  }
  BaseRegulation o-- "*" WageType
  BaseRegulation ..> Override
  Payrun --> "*" WageType
```

## Participants

- **WageType** (`WageType`)
    - the stub: number, collectors and a zero value, defined by the base regulation
- **Override** (`WageTypeOverride`)
    - the employer's value for the stub's number — nothing else
- **BaseRegulation** (`CountryRegulation`)
    - composes its wage types with the overrides of the higher layer
- **Payrun** (`Payrun`)
    - calculates the wage types in number order and feeds the collectors

## Structural code

The structural code defines Income (10), the stub Hook (20) and Tax (30) on the collector Base. Without override the stub is 0 and the tax 10. The override supplies −20 for Hook: the collector drops to 80 before the tax runs, the tax is 8. The same value in an own wage type 40 also reaches the collector — after the tax was calculated, which stays at 10.

```csharp
--8<-- "Patterns.Examples/StubWageType/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/StubWageType/Structural.output.txt"
```

## Real-world code

The real-world code defines the stub `PensionContribution` (2100) in a country regulation, on the collectors for pre-tax deductions and deductions, ahead of taxable income (4900) and income tax (5000) at an illustrative rate of 20%. The employer Acme overrides the stub with 5% of the base salary: taxable income drops to 4,750 and the tax to 950. An own wage type 6100 with the same formula and collectors deducts the contribution as well, but after the tax — 50 too much income tax.

```csharp
--8<-- "Patterns.Examples/StubWageType/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/StubWageType/RealWorld.output.txt"
```

## Consequences

**Benefits**

- The base regulation fixes the statutory position; the employer cannot place the amount wrong.
- Collectors, reports and downstream wage types already account for the stub — an override changes one value, nothing else.
- Without an override the payslip is correct, so the base regulation runs out of the box.

**Liabilities**

- A stub that must be implemented for some employers silently yields zero when it is forgotten; required stubs need a check or a test per employer.
- Every stub is a contract of the base regulation: its number and collectors cannot change without breaking overrides.
- Stubs must be documented, or nobody knows they exist.

## Known Uses

- **Payroll Engine** — a wage type in a higher regulation replaces the wage type with the same number in a lower regulation ([Regulation Inheritance](https://payrollengine.org/Concepts/Regulations/#regulation-inheritance)); the [Country Regulation Template](https://github.com/Payroll-Engine/PayrollEngine.Template.Regulation.Country) prescribes a document of provider stubs per regulation: wage types that return zero by design, with override instructions for provider and employer layers.

## Related Patterns

- **[Layered Regulation](LayeredRegulation.md)** — provides the override mechanism.
- **[Ordinal Pipeline](OrdinalPipeline.md)** — the number of the stub is its position in the calculation.
- **[Constrained Accumulator](ConstrainedAccumulator.md)** — the collectors of the stub are fixed by the base.
- GoF: Template Method (hook operation).
