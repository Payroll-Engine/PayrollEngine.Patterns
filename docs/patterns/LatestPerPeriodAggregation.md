---
status: payroll
---

# Latest-per-Period Aggregation

*Also known as:* Consolidated Results · *Category:* Correction · *Maturity:* Proto-pattern

## Intent

Aggregate results over periods — year-to-date values, totals, cumulations — from the newest result of each period, so that corrected periods are counted once.

## Context

After a retroactive recalculation, a period has two results: the original and the corrected one. Year-to-date values feed ceilings, progressive taxes and reports.

## Problem

How can results be summed over periods when corrected periods have several results?

## Forces

- Summing all stored results counts every corrected period twice.
- The original result must be kept for audits and differences (Baseline Preservation).
- A year-to-date value must also be reproducible as it was known at an earlier payslip.
- Overstated year-to-date values exhaust ceilings early and lead to under-collected contributions.

## Solution

Group the results by period and take the newest result of each group before aggregating. Filter by creation time first, if the aggregation is requested as known at an evaluation time. Keep all results in the store; only the aggregation consolidates them.

## Structure

```mermaid
classDiagram
  class Result {
    +Period
    +Value
    +Created
  }
  class ResultStore {
    +Add(result)
    +LatestPerPeriod(evaluation?) decimal
  }
  ResultStore o-- "*" Result
```

## Participants

- **Result** (`WageTypeResult`)
    - a period result with its creation time; a correction adds a newer result for the same period
- **ResultStore** (`WageTypeResultStore`)
    - aggregates the newest result per period, optionally as known at an evaluation time

## Structural code

The structural code stores 10 for P1 and P2, and a correction of P1 to 12. The naive sum is 32; the newest result per period gives 22; as known before the correction, 20.

```csharp
--8<-- "Patterns.Examples/LatestPerPeriodAggregation/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/LatestPerPeriodAggregation/Structural.output.txt"
```

## Real-world code

The real-world code stores a gross of 5,000 for January to March; the April payrun recalculates February and March with 5,400 and pays April with 5,400. The naive year-to-date sum is 31,200; the newest result per period gives 21,200; as of the March payslip, 15,000. Against an annual ceiling of 30,000 — illustrative, not statutory — the naive sum leaves nothing for May, the correct sum leaves 8,800.

```csharp
--8<-- "Patterns.Examples/LatestPerPeriodAggregation/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/LatestPerPeriodAggregation/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Corrected periods count once; ceilings and progressive rates see the correct cumulative value.
- The original results stay available for audits and differences.
- Year-to-date values are reproducible for any evaluation time.

**Liabilities**

- Every aggregation groups and filters; large histories need indexed or cached consolidated results.
- Scripts that read stored results directly must apply the same rule, or they double count.

## Known Uses

- **Payroll Engine** — repeated payruns store incremental results, and dedicated endpoints return the currently valid, consolidated results per period; year-to-date values sum the consolidated value of each month ([Incremental Payrun](https://payrollengine.org/Concepts/Payrun/Execution/#incremental-payrun), [Retro and period totals](https://payrollengine.org/Concepts/Payrun/RetroCorrections/#retro-and-period-totals-together)).
- **Oracle PeopleSoft Global Payroll** (partial) — each recalculation of a calendar is tagged with a version and revision number, and with the corrective retro method the accumulators reflect the new values in the retroactive period; an aggregation as known at an evaluation time is not documented ([Tracking Recalculated Calendars](https://docs.oracle.com/en/applications/peoplesoft/human-capital-management/9.2.056/peoplesoft-global-payroll/tracking-recalculated-calendars.html), [Retroactive Processing and Accumulators](https://docs.oracle.com/en/applications/peoplesoft/human-capital-management/9.2.056/peoplesoft-global-payroll/retroactive-processing-accumulators.html)).
- **SAP ERP HCM** (partial) — of several results for one for-period only one is current (status A), and the payroll infotypes read only the current results; the cumulation inside payroll is not documented as an aggregation of the newest result per period ([Status Indicator](https://help.sap.com/docs/ERP_HCM_SPV/7adb1bdc7daf4f89ab93d2b61208a494/f24ddd538636424de10000000a174cb4.html), [Evaluation of the Payroll Results Using Infotypes or the Logical Database](https://help.sap.com/docs/ERP_HCM/49f4c40bfb2b4d9e9f2dd5e6d8647ee2/d43ac2531bb9b44ce10000000a174cb4.html)).

## Related Patterns

- **[Origin-Period Recalculation](OriginPeriodRecalculation.md)** — creates the newer results.
- **[Baseline Preservation](BaselinePreservation.md)** — the newest stored result is also the baseline of the next correction.
- **[Evaluation Point](EvaluationPoint.md)** — the aggregation as known at an evaluation time.
- **[Direct Target-Period Computation](DirectTargetPeriodComputation.md)** — derives cumulative values from the log instead of results.
- **[Double-Run Regression](DoubleRunRegression.md)** — the test that exposes an aggregation counting a period twice.
- **[Period Assignment](PeriodAssignment.md)** — decides which periods belong to the cycle that is aggregated.
- **[Naive Period Sum](../antipatterns/NaivePeriodSum.md)** (anti-pattern) — all results of a period summed after a correction.
