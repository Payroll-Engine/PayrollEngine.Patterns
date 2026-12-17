---
status: payroll
---

# Origin-Period Recalculation

*Also known as:* Retroactive Recalculation · *Category:* Correction · *Maturity:* Pattern

## Intent

Enter a correction with the date it originates from, recalculate the affected past periods with their own rules, and settle the difference in the current period.

## Context

A correction for October is entered in November: a raise was agreed too late, a working time change was reported late. October has already been paid.

## Problem

How can a correction for a paid period be calculated correctly when it is entered later?

## Forces

- Payroll rules apply per period: ceilings, thresholds and progressive rates make the result of a period non-linear in its input.
- Adding the missed amount to the current period is quick, but attributes it to the wrong period.
- Contributions and taxes must be attributed to the period the income belongs to.
- Paid periods must stay reproducible; the correction must not overwrite them.

## Solution

Record the correction with its origin date and a later recording time. When a payrun finds values recorded since the last run whose origin lies in earlier periods, it determines the affected periods — from the earliest origin to the period before the current one — and recalculates each with the rules of that period, under the current evaluation time. The difference to the results as paid is settled in the current period (Difference Settlement); the paid results stay unchanged.

## Structure

```mermaid
classDiagram
  class Fact {
    +Value
    +ValidFrom
    +Recorded
  }
  class FactLog {
    +Value(period, evaluation) decimal
    +AffectedPeriods(lastEvaluation, current) DateTime[]
  }
  class Rule {
    +Calculate(value) decimal
  }
  class Payroll {
    +Calculate(period, evaluation) decimal
  }
  FactLog o-- "*" Fact
  Payroll --> FactLog
  Payroll --> Rule
```

## Participants

- **Fact** (`CaseValue`)
    - a value with its origin date and its recording time
- **FactLog** (`CaseValueLog`)
    - resolves values; finds the periods affected by facts recorded since the last run
- **Rule** (`ContributionRule`)
    - the period calculation; not linear, because limits apply per period
- **Payroll** (`Payrun`)
    - calculates any period — the origin period of a correction included

## Structural code

The structural code pays October with a value of 100 and a rule that caps the value at 150 per period. In November a correction to 140 for October is entered. The origin-period recalculation finds October as affected period, recalculates it (14 instead of 10) and settles the correction of 4 with November: 18 in total. Adding the back pay of 40 to November instead raises the November base to 180, which the cap cuts: 15.

```csharp
--8<-- "Patterns.Examples/OriginPeriodRecalculation/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/OriginPeriodRecalculation/Structural.output.txt"
```

## Real-world code

The real-world code applies a contribution of 10% up to a monthly ceiling of 5,000 — both illustrative, not statutory. September and October are paid with a salary of 4,600. In November a raise to 5,200 from September is recorded. The recalculation of September and October yields 500 each instead of 460: a retro contribution of 80. As back pay in November, the 1,200 would be capped together with the November salary, and the 80 would never be collected.

```csharp
--8<-- "Patterns.Examples/OriginPeriodRecalculation/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/OriginPeriodRecalculation/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Every amount is calculated with the rules and limits of the period it belongs to.
- Corrections need no manual calculation; entering the value with its origin date is enough.
- Paid periods remain reproducible; the correction is visible as a difference.

**Liabilities**

- A correction far in the past recalculates many periods; the number of retro periods may need a limit.
- Some periods must not be recalculated at all (see Retro Boundary Guard).
- Recalculated periods depend on rules that may have changed since; the rule versions must be selected by the period (see Applicability vs. Knowledge).

## Known Uses

- **Payroll Engine** — retroactive calculations are triggered automatically when case values changed after the last payrun affect prior periods; the affected periods are recalculated from the earliest mutation period, and the accumulated difference is settled in the current period ([Retroactive Calculation](https://payrollengine.org/Concepts/Payrun/Execution/#retroactive-calculation), [Retro Corrections](https://payrollengine.org/Concepts/Payrun/RetroCorrections/)).
- **Oracle Fusion Cloud HCM** — a change effective in a paid period creates a retroactive event notification; the retropay process recalculates the periods from the earliest event date and compares the new results with the original ones, which it never overwrites ([Overview of Retroactive Pay](https://docs.oracle.com/en/cloud/saas/human-resources/faagp/overview-of-retroactive-pay.html)).
- **SAP ERP HCM** — a change to a retro-relevant infotype records the earliest master data change in the payroll status (infotype 0003); the next payroll run recalculates all periods from the period of that date up to the last period paid ([Retroactive Accounting](https://help.sap.com/docs/ERP_HCM_SPV/7adb1bdc7daf4f89ab93d2b61208a494/493ec2531bb9b44ce10000000a174cb4.html)).
- **Workday** — the retro pay calculation recalculates the pay results of the impacted prior periods back to a specific date and pays the differences in the current period; for taxes in Canada, France, Ireland, the UK and the USA, the forwarded differences are taxed with the rates of the current period ([Setup Considerations: Retroactive Pay Processing](https://doc.workday.com/admin-guide/en-us/payroll/retroactive-payroll/process-retroactive-payroll/wjo1553036080961.html)).
- **Dayforce** (partial) — a change to the locked time and attendance records of a transmitted pay period creates a retro: Dayforce recalculates the relevant payroll information and adds the difference to the employee's next pay; the recalculation starts from time and attendance records, and the background recalculation examines a configured range of weeks or a pay period rather than the earliest origin date ([Retroactive Adjustment Setup](https://help.dayforce.com/r/ImplementationGuide/Dayforce-Implementation-Guide/Retroactive-Adjustment-Setup), [Pay Summary Recalc](https://help.dayforce.com/r/ImplementationGuide/Dayforce-Implementation-Guide/Pay-Summary-Recalc)).

## Related Patterns

- **[Evaluation Point](EvaluationPoint.md)** — the paid result and the recalculated result differ only in the evaluation time.
- **[Difference Settlement](DifferenceSettlement.md)** — settles the difference in the current period.
- **[Baseline Preservation](BaselinePreservation.md)** — keeps the result as paid for the comparison.
- **[Latest-per-Period Aggregation](LatestPerPeriodAggregation.md)** — keeps year-to-date values free of double counting after the recalculation.
- **[Retro Boundary Guard](RetroBoundaryGuard.md)** — limits how far back a recalculation may reach.
- **[Period Assignment](PeriodAssignment.md)** — a recalculated period keeps the cycle and the rule version of its original run.
- Fowler: Retroactive Event.
- **[Backpay Field](../antipatterns/BackpayField.md)** (anti-pattern) — the correction entered as an amount in the payment month.
- **[Retro Switch-off as Workaround](../antipatterns/RetroSwitchOff.md)** (anti-pattern) — retro detection switched off, pending changes consumed.
