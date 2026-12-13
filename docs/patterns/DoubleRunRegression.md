---
status: payroll
---

# Double-Run Regression

*Also known as:* Rerun Test · *Category:* Verification · *Maturity:* Proto-pattern

## Intent

Run the same period twice in a regression test, then assert the following period, to expose results that are counted twice.

## Context

In production, a period is often calculated more than once: a payrun is repeated after a late correction, an employee is recalculated, a retro correction recalculates past periods. Each run stores results. Later periods aggregate the stored results — year-to-date totals, cumulative tax.

## Problem

How does a test suite reveal double counting that only occurs when a period is run more than once?

## Forces

- Most tests run each period once; an aggregation that sums every stored result passes them all.
- The fault shows only in the following period, not in the repeated period itself.
- In production, the double count reaches tax and contributions — under-withholding or early taxation — and surfaces at year end.
- A second run in the test costs little; finding the fault in production costs much.

## Solution

Add regression tests that run a period twice — once with the original data, once after a change — and then run the following period. Assert the values of the following period that aggregate earlier periods: year-to-date totals and the amounts derived from them. Assert the repeated period itself as well. The expected values assume that each period counts once, with its latest result.

## Structure

```mermaid
classDiagram
  class SystemUnderTest {
    +Run(period)
    +Total(upToPeriod) decimal
  }
  class RegressionTest {
    +Runs
    +ExpectedTotal
    +Execute(system) decimal
  }
  RegressionTest ..> SystemUnderTest : runs a period twice, then asserts the next
```

## Participants

- **SystemUnderTest** (`Payroll`)
    - stores a result per run and aggregates the stored results
- **RegressionTest** (`PayrunTest`)
    - a sequence of runs with a repeated period, then an assertion on the following period

## Structural code

The structural code stores 100 per run. With one run per period, a naive engine that sums all stored results reports 200 after P2 and passes. Running P1 twice exposes it: 300. An engine that takes the latest result per period reports 200.

```csharp
--8<-- "Patterns.Examples/DoubleRunRegression/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DoubleRunRegression/Structural.output.txt"
```

## Real-world code

The real-world code withholds a cumulative income tax of 20% on the year-to-date gross above an annual allowance of 12,000 — illustrative, not statutory. With one January run, the February test passes. When January is run twice — the salary corrected from 5,000 to 5,200 — the naive payroll counts January twice: the year-to-date gross is 15,200 and February withholds 640 tax that is not due. With latest-per-period aggregation, the year-to-date gross is 10,200 and the test passes.

```csharp
--8<-- "Patterns.Examples/DoubleRunRegression/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DoubleRunRegression/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Double counting is found in the test suite instead of at year end.
- The test documents that repeated runs are a normal production case.
- The same test protects the aggregation against later changes.

**Liabilities**

- Each double-run test needs at least three runs and more test data.
- The expected values of the following period must be derived with the latest result per period in mind; recorded values would confirm the fault.
- Retro corrections, repeated runs and parallel jobs each need their own double-run variant.

## Known Uses

- **Payroll Engine** — when multiple payruns are executed within a single period, the engine stores only incremental results, and dedicated endpoints return the consolidated results of a period ([Incremental Payrun](https://payrollengine.org/Concepts/Payrun/Execution/#incremental-payrun)). Retro scenarios assert the recalculated historical values explicitly, not just the current period ([Design for verifiability](https://payrollengine.org/Concepts/BestPracticesTesting/#design-for-verifiability)).

## Related Patterns

- **[Latest-per-Period Aggregation](LatestPerPeriodAggregation.md)** — the aggregation the test protects.
- **[Origin-Period Recalculation](OriginPeriodRecalculation.md)** — a retro correction runs past periods again.
- **[External Oracle](ExternalOracle.md)** — the expected values of the following period are derived, not recorded.
- **[Naive Period Sum](../antipatterns/NaivePeriodSum.md)** (anti-pattern) — all results of a period summed after a correction.
