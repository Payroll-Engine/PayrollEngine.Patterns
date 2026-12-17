---
status: classic
---

# Named Scenario

*Also known as:* Forecast Scenario, What-If Overlay · *Category:* Simulation and Audit · *Maturity:* Proto-pattern

## Intent

Run what-if calculations on production data by tagging assumed values with a scenario name: inside the scenario they override production values, outside it they do not exist, and the results of every scenario are stored apart from production results.

## Context

Employers plan: a salary increase, a bonus program, a new regulation version. The plan must be calculated with the real employees, the real regulation and the real payroll — but the payroll must not change until the plan is decided.

## Problem

How can a what-if calculation use production data without touching production data or production results?

## Forces

- A copy of the production data for every plan is outdated the moment it is taken, and costs a full environment per scenario.
- A what-if entered as a production change leaks into the next live payroll, even if it is reverted later.
- Several plans are compared side by side; they must not see each other.
- Live payroll and planning should share one engine and one rule set, or the plan calculates something else.

## Solution

Tag every assumed value with a scenario name. A value lookup inside a scenario returns the scenario value where one exists and the production value otherwise; a lookup outside the scenario ignores scenario values entirely. Run the unchanged calculation with the scenario name as part of the run context and tag every result with it. Production queries never return scenario results; a scenario reads its own results, so a plan over several periods builds on itself.

## Structure

```mermaid
classDiagram
  class Fact {
    +Key
    +Value
    +Scenario
  }
  class Result {
    +Value
    +Scenario
  }
  class FactStore {
    +Value(key, scenario) decimal
  }
  class ResultStore {
    +Store(result)
    +Results(scenario) Result[]
  }
  class Calculation {
    +Run(scenario) decimal
  }
  FactStore o-- "*" Fact
  ResultStore o-- "*" Result
  Calculation --> FactStore
  Calculation --> ResultStore
```

## Participants

- **Fact** (`CaseValue`)
    - a value; without scenario name it is production data, with a scenario name it is an assumption
- **FactStore** (`CaseValueStore`)
    - resolves a value for a scenario: the scenario value overrides, the production value is the fallback
- **Calculation** (`Payrun`)
    - one rule set for production and every scenario; the scenario name is part of the run context
- **Result** (`Payslip`)
    - a result tagged with the scenario that produced it
- **ResultStore** (`PayrunResultStore`)
    - keeps scenario results apart; production queries never see them

## Structural code

The structural code stores A = 10 and B = 2 as production values, A = 12 for scenario S1 and B = 3 for scenario S2. Production calculates 20; S1 overrides A only and calculates 24; S2 overrides B only and calculates 30. Neither scenario sees the other, and the production results still contain only the production result.

```csharp
--8<-- "Patterns.Examples/NamedScenario/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/NamedScenario/Structural.output.txt"
```

## Real-world code

The real-world code runs a salary planning beside production: a salary of 5,000; the forecast `SalaryIncrease2026` raises it to 6,000; the forecast `BonusScenario2026` adds a planned bonus of 500 from January to March. Income tax of 20% and a social contribution of 8% are illustrative, not statutory. Production and both forecasts run January to March with the same payrun. Each forecast sums its own gross income; production still sums 15,000 after both forecasts.

```csharp
--8<-- "Patterns.Examples/NamedScenario/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/NamedScenario/RealWorld.output.txt"
```

## Consequences

**Benefits**

- What-if calculations use current production data — no copy, no separate environment.
- Production data and production results stay untouched; a plan never needs to be reverted.
- Any number of scenarios run side by side over the same periods.
- One engine and one rule set: the plan calculates exactly what the payroll would.

**Liabilities**

- Every lookup and every result query must carry the scenario name; a query that drops it silently returns production values.
- Rules that read earlier results must know which results a scenario sees — its own, production, or the newest of both.
- Scenario data accumulates; scenarios need names that stay unambiguous, and a clean-up once the plan is decided.

## Known Uses

- **Payroll Engine** — case changes tagged with a forecast name are invisible to legally valid payruns; a forecast payrun job with the same name reads them as overrides of the production case data, stores its results separately in job status `Forecast`, and any number of forecast jobs can run for the same period ([Forecasts](https://payrollengine.org/GetStarted/Forecasts/), [Forecast Scenarios](https://payrollengine.org/Concepts/TimeData/#forecast-scenarios)). A forecast job reads the results of its own forecast ([Forecasts](https://payrollengine.org/GetStarted/Forecasts/#results-of-the-own-forecast)). The real-world code follows the ForecastPayroll example.
- **Workday** (partial) — pay modeling overlays hypothetical changes on a completed pay result and uses the original reference values where nothing is adjusted; the scenario is neither named nor stored, and the result is a gross-to-net approximation ([Concept: Pay Modeling](https://doc.workday.com/admin-guide/en-us/payroll/set-up-payroll-processing/atj1665094857250.html), [Set Up Pay Modeling](https://doc.workday.com/admin-guide/en-us/payroll/set-up-payroll-processing/cds1665170567663.html)).

## Related Patterns

- **[Evaluation Point](EvaluationPoint.md)** — the scenario name is an input of the whole calculation, like the evaluation time.
- **[Direct Target-Period Computation](DirectTargetPeriodComputation.md)** — calculates a future period of a scenario without the periods in between.
- **[Case Change](CaseChange.md)** — the scenario name travels on the change set.
- **[Supplement, Never Edit](SupplementNeverEdit.md)** — a scenario adds values; production values are never edited for a plan.
- Fowler: Parallel Model.
