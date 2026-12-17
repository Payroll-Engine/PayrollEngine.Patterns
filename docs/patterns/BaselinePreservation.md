---
status: classic
---

# Baseline Preservation

*Also known as:* Store Empty Results · *Category:* Correction · *Maturity:* Proto-pattern

## Intent

Store every period result — including zero results — so that a later correction always finds the value as paid to compare with.

## Context

Retroactive corrections compare the recalculated result of a period with the stored result (Difference Settlement). Storage is often optimized: zero results are not stored, or only changes are stored.

## Problem

What is the reference value of a correction when the result of a period was not stored?

## Forces

- Not storing zero results saves space.
- A missing result is read as zero — correct only if the period never had another result.
- A period can be run more than once; a later zero result must replace an earlier non-zero result.
- Comparisons across scenarios and employees need complete result sets.

## Solution

Store every result of every run, including zero results. The newest stored result of a period is its baseline; a correction is the recalculated result minus the baseline. Apply this to all runs of a rule set that uses retroactive recalculation — a correction can arrive for any past period.

## Structure

```mermaid
classDiagram
  class ResultStore {
    +Store(period, value)
    +Baseline(period) decimal
  }
  class Result {
    +Period
    +Value
  }
  ResultStore o-- "*" Result
```

## Participants

- **ResultStore** (`WageTypeResultStore`)
    - stores the results of every run; the newest result of a period is the baseline
- **Result** (—)
    - a period result, zero included

## Structural code

The structural code stores 100 for a period and then a second run's result of 0. A later recalculation yields 30. Without empty results the zero was dropped, the baseline is still 100 and the correction −70; with empty results the baseline is 0 and the correction 30.

```csharp
--8<-- "Patterns.Examples/BaselinePreservation/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/BaselinePreservation/Structural.output.txt"
```

## Real-world code

The real-world code pays 10 overtime hours in January (400), then reruns January after the overtime was cancelled (0). In March, 3 hours are confirmed for January: 120. Without empty results the baseline is the 400 of the first run, and the employee is charged 280 for overtime that was never paid. With empty results the retro correction is the correct 120.

```csharp
--8<-- "Patterns.Examples/BaselinePreservation/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/BaselinePreservation/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Every correction has the right reference value.
- Result sets are complete for reports and scenario comparisons.

**Liabilities**

- More stored results; zero results of rarely used rules multiply with employees and periods.
- The setting must be consistent across all runs of a rule set; one run without it breaks the baseline of its period.

## Known Uses

- **Payroll Engine** — the retro correction is the recalculated result minus the stored original; a missing result counts as zero, so all payrun jobs of a regulation with retroactive recalculation store empty results ([Storing baseline results](https://payrollengine.org/Concepts/Payrun/RetroCorrections/#storing-baseline-results)).
- **Dayforce** (partial) — a retro on a transmitted pay period keeps the transmitted pay details and shows the delta between the new and the old total pay summary; the mechanism covers the time-based pay summaries, and storing zero results is not documented ([Manage Retroactive Pay](https://help.dayforce.com/r/ImplementationGuide/Dayforce-Implementation-Guide/Manage-Retroactive-Pay), [View Retroactive Adjustments](https://help.dayforce.com/r/manager-guide/View-Retroactive-Adjustments)).
- **SAP ERP HCM** (partial) — a payroll result that is no longer up to date is not deleted but gets a different status indicator, and retroactive accounting compares the new payment amount with the original one; storing zero results is not documented ([Status Indicator](https://help.sap.com/docs/ERP_HCM_SPV/7adb1bdc7daf4f89ab93d2b61208a494/f24ddd538636424de10000000a174cb4.html), [Generation of Recalculation Differences](https://help.sap.com/docs/ERP_HCM_SPV/7adb1bdc7daf4f89ab93d2b61208a494/f54ddd538636424de10000000a174cb4.html)).
- **Workday** (partial) — retro compares the original with the recalculated pay results and creates zero payroll results for prior periods only for hire, leave and termination events; a retro event in a period without pay results cannot be processed as is ([Setup Considerations: Retroactive Pay Processing](https://doc.workday.com/admin-guide/en-us/payroll/retroactive-payroll/process-retroactive-payroll/wjo1553036080961.html), [Setup Considerations: Retroactive Payroll Results](https://doc.workday.com/admin-guide/en-us/payroll/retroactive-payroll/review-retroactive-payroll-results/wqh1587576456967.html)).

## Related Patterns

- **[Origin-Period Recalculation](OriginPeriodRecalculation.md)** — the recalculation whose result is compared with the baseline.
- **[Difference Settlement](DifferenceSettlement.md)** — consumes the baseline.
- **[Latest-per-Period Aggregation](LatestPerPeriodAggregation.md)** — reads the newest result per period, the same rule as the baseline.
- **[Supplement, Never Edit](SupplementNeverEdit.md)** — results, like case values, are added, not replaced.
- Fowler: Snapshot.
