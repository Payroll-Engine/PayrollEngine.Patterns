---
status: payroll
---

# Difference Settlement

*Also known as:* Retro Delta · *Category:* Correction · *Maturity:* Pattern

## Intent

Settle the result of a retroactive recalculation in the current period with a dedicated delta rule — the newest value minus the value as paid — that runs exactly once, in the current run.

## Context

A payrun has recalculated past periods (Origin-Period Recalculation). The employee must receive or repay the difference with the current payslip.

## Problem

How is the difference of recalculated periods paid out — once, with sign, and visibly?

## Forces

- The recalculated periods are not paid again; only the difference is.
- A rule that runs in every recalculated period sees only the differences collected so far, and pays partial totals several times.
- Payslips must show the correction separately from the current amount.
- The difference can be negative: an overpayment is recovered.

## Solution

Split the rules into two groups. **Base rules** run in the current period and in every recalculated period. A **delta rule** per corrected base rule runs only in the current period; it reads the differences that the payrun collected while recalculating — recalculated minus stored value, summed over the periods — and pays them as its result. Number or name the delta rule next to its base rule, so that the relationship is visible on the payslip.

## Structure

```mermaid
classDiagram
  class BaseRule {
    +Calculate(period) decimal
  }
  class RetroBuffer {
    +Add(difference)
    +Sum() decimal
  }
  class DeltaRule {
    +Calculate(buffer) decimal
  }
  class Payrun {
    +Run(retroPeriods) DeltaResult[]
  }
  Payrun --> BaseRule : every period
  Payrun --> DeltaRule : current period
  Payrun --> RetroBuffer
  DeltaRule ..> RetroBuffer
```

## Participants

- **BaseRule** (`WageType` 100)
    - re-executed in the current period and in every recalculated period
- **RetroBuffer** (inside `Payrun`)
    - collects the differences of the recalculated periods within one payrun
- **DeltaRule** (wage type 102)
    - settles the collected differences; runs only in the current period
- **Payrun** (`Payrun`)
    - recalculates the retro periods first, then the current period

## Structural code

The structural code recalculates two periods from 10 to 12. The delta rule in the current run settles 4. Running it also in the retro runs produces 2 after the first period and 4 after the second — partial totals that are paid on top: 10 in total.

```csharp
--8<-- "Patterns.Examples/DifferenceSettlement/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DifferenceSettlement/Structural.output.txt"
```

## Real-world code

The real-world code recalculates September and October with a salary of 5,200 instead of 4,600. The November payslip shows the base salary of 5,200 and the delta wage type `BaseSalaryRetro` with 1,200. Assigned to the retro runs as well, the delta wage type would pay 600, 1,200 and 1,200 — 3,000 instead of 1,200.

```csharp
--8<-- "Patterns.Examples/DifferenceSettlement/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DifferenceSettlement/RealWorld.output.txt"
```

## Consequences

**Benefits**

- The difference is paid exactly once, with sign.
- The payslip shows current amount and correction side by side.
- The base rules stay free of correction logic.

**Liabilities**

- Every corrected base rule needs its delta rule, and both must be assigned to the right run types.
- A delta rule placed in the retro runs fails silently with plausible numbers; a test with a correction over several periods is needed.

## Known Uses

- **Payroll Engine** — delta wage types collect the retro correction and run only in the current period: base wage types belong to the legal and the retro cluster, delta wage types to the legal cluster only; the retro sum accessor reads the engine's retro result buffer ([Retro & Forecasts](https://payrollengine.org/Concepts/BestPracticesRetro/), [Retro Corrections](https://payrollengine.org/Concepts/Payrun/RetroCorrections/#what-the-retro-value-represents)).
- **Oracle Fusion Cloud HCM** — the retropay process compares the recalculated results with the original ones and creates retroactive entries for the differences, dated in the current period and paid by its payroll run; it runs as a separate process immediately before the payroll run ([Recalculate Payroll for Retroactive Changes](https://docs.oracle.com/en/cloud/saas/human-resources/faapb/recalculate-payroll-for-retroactive-changes.html)).
- **SAP ERP HCM** — the difference between the recalculated and the original payment amount is stored as recalculation difference (wage type /551) in the retroactive result and transferred with reversed sign to the current period as wage type /552; the difference is formed on the payment amount, not per wage type ([Generation of Recalculation Differences](https://help.sap.com/docs/ERP_HCM_SPV/7adb1bdc7daf4f89ab93d2b61208a494/f54ddd538636424de10000000a174cb4.html)).
- **Dayforce** (partial) — a change to time records of a transmitted pay period creates a retro with the delta between the new and the old pay summary, included in the current pay period once approved; payroll mappings come as a current and a retro mapping, and the retro mapping can pay the delta under an earning of its own; limited to time-based earnings ([Manage Retroactive Pay](https://help.dayforce.com/r/ImplementationGuide/Dayforce-Implementation-Guide/Manage-Retroactive-Pay), [WFM to Payroll Mapping](https://help.dayforce.com/r/documents/Dayforce-Activate-User-s-Guide/WFM-to-Payroll-Mapping)).
- **Workday** (partial) — the retro differences are paid in the current period, but included in the current value of the same pay component; there is no separate delta rule ([Setup Considerations: Retroactive Pay Processing](https://doc.workday.com/admin-guide/en-us/payroll/retroactive-payroll/process-retroactive-payroll/wjo1553036080961.html)).

## Related Patterns

- **[Origin-Period Recalculation](OriginPeriodRecalculation.md)** — produces the differences.
- **[Baseline Preservation](BaselinePreservation.md)** — provides the stored value of every period.
- **[Cancellation Strategy](CancellationStrategy.md)** — a cancellation in a past period is settled the same way.
- Fowler: Difference Adjustment.
