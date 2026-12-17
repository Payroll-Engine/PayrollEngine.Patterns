---
status: payroll
---

# Single Proration

*Also known as:* Pro-Rata Factor · *Category:* Calculation · *Maturity:* Proto-pattern

## Intent

Compute the proration factor of a period once, early in the pipeline, multiply every period amount with it, and never prorate an amount derived from a prorated amount.

## Context

An employee who joins or leaves within a period, or changes the working time, is paid a share of the monthly amounts: salary, allowances, fixed contributions. Contributions and taxes are then derived from the prorated amounts.

## Problem

How is a partial period applied consistently to all amounts?

## Forces

- Each wage type can prorate on its own — but then each uses its own rule: calendar days, working days, 30-day months.
- An amount derived from a prorated amount is already partial; prorating it again yields the square of the factor.
- The factor depends on the period and the employment dates, not on the wage type.
- A factor rounded to a decimal produces rounding differences between the amounts.

## Solution

Compute the factor in one technical step early in the pipeline, from the period and the employment dates, and keep it as a fraction. Every period amount multiplies with this one factor. Amounts derived from prorated amounts — percentages, contributions, tax bases — are calculated from the prorated values and are not prorated again.

## Structure

```mermaid
classDiagram
  class Factor {
    +Days
    +PeriodDays
    +Apply(amount) decimal
  }
  class Pipeline {
    +Calculate() results
  }
  class PeriodAmount {
    <<monthly amount>>
  }
  class DerivedAmount {
    <<from prorated amounts>>
  }
  Pipeline --> Factor : computes once
  PeriodAmount ..> Factor : multiplies with
  DerivedAmount ..> PeriodAmount : derives from
```

## Participants

- **Factor** (`ProrationFactor`)
    - days in service of the period days, kept as a fraction
- **Pipeline** (`Payrun`)
    - computes the factor once and applies it to the period amounts
- **PeriodAmount** (salary and meal allowance)
    - a monthly amount; multiplied with the factor
- **DerivedAmount** (pension contribution)
    - calculated from prorated amounts; not prorated again

## Structural code

The structural code prorates the period amounts A (100) and C (20) with the factor 15/30; B is 10% of the prorated A. Prorating B again halves it a second time. Prorating C with its own factor 11/20 yields 11 instead of 10 — the amounts no longer share one basis.

```csharp
--8<-- "Patterns.Examples/SingleProration/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SingleProration/Structural.output.txt"
```

## Real-world code

The real-world code calculates March for an employee who joins on 16 March: 16 of 31 calendar days. Salary 4,650 and meal allowance 310 are prorated to 2,400 and 160; the pension contribution is an illustrative, not statutory 5% of the prorated salary. Kept as a fraction, the factor yields exact amounts. Prorating the pension contribution again yields 61.94 instead of 120; prorating the allowance with its own working-day rule yields 169.09 instead of 160.

```csharp
--8<-- "Patterns.Examples/SingleProration/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SingleProration/RealWorld.output.txt"
```

## Consequences

**Benefits**

- All amounts of a period share one factor; the payslip is consistent.
- Derived amounts are correct by construction; double proration cannot occur.
- The factor is visible as a result and can be checked.

**Liabilities**

- Amounts with a statutory proration rule of their own — a working-day allowance — need a second, named factor.
- The distinction between period amounts and derived amounts must be known for every wage type.
- Mid-period changes of the amount itself, such as a raise on the 10th, need time-segmented values in addition to the factor.

## Known Uses

- **Payroll Engine** — calendar period values are distributed over the calendar period by day ([Time Types](https://payrollengine.org/Concepts/TimeData/#time-types)); intermediate wage types such as the pro-rata denominator are kept out of collectors ([Intermediate wage types](https://payrollengine.org/Concepts/BestPracticesDesign/#intermediate-wage-types-do-not-belong-to-a-collector)).
- **Workday** — divides a pay period into subperiods at midperiod events; to avoid double proration, a pay component is not prorated directly when its related calculation already has a proration method, and Workday recommends prorating only related calculations that return amounts for the entire pay period — not rates or hours that already refer to the subperiod ([Setup Considerations: Payroll Proration](https://doc.workday.com/admin-guide/en-us/payroll/earnings-deductions-and-other-calculations/proration/lma1552992283376.html)).
- **SAP ERP HCM** (partial) — function PARTT determines the partial period factors for the payroll period from the personal work schedule, and rule XVAL multiplies each wage type to be factored, as marked in processing class 10, by its factor; there are several factors, for example /801 and /802, and a rule against prorating derived amounts again is not documented ([Partial Period Remuneration (Factoring)](https://help.sap.com/docs/ERP_HCM/49f4c40bfb2b4d9e9f2dd5e6d8647ee2/353ac2531bb9b44ce10000000a174cb4.html), [Setting Up Payroll Factoring](https://learning.sap.com/courses/payroll-configuration-in-sap-hcm-for-s-4hana/setting-up-payroll-factoring_cf431a4a-f3f5-402b-b4a6-5078c6ea7bd4), [Setting Up Personnel Calculation Rules for Factoring](https://learning.sap.com/courses/payroll-configuration-in-sap-hcm-for-s-4hana/setting-up-personnel-calculation-rules-for-factoring_aa13c6c4-d57c-462f-8dbe-62c79cb36e3d)).

## Related Patterns

- **[Temporal Value Semantics](TemporalValueSemantics.md)** — the time type that distributes a value over the period.
- **[Segment-Preserving Arithmetic](SegmentPreservingArithmetic.md)** — arithmetic on values that change within the period.
- **[Ordinal Pipeline](OrdinalPipeline.md)** — the factor is computed by an early step.
- **[Double Proration](../antipatterns/DoubleProration.md)** (anti-pattern) — two amounts distributed by days are multiplied.
