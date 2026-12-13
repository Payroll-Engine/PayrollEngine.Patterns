---
status: novel
---

# Direct Target-Period Computation

*Also known as:* Forecast without Replay · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Calculate a future period directly by deriving every input — including cumulative values — from the event log, instead of running every period in between.

## Context

Employers need forecasts: the cost of a raise in December, the effect of a rule change next year, a budget for all employees. The results of the target period depend on cumulative values such as year-to-date bases.

## Problem

How can a future period be calculated without running every period in between?

## Forces

- In period-sequential engines, state such as carry-forwards and cumulative balances exists only as the output of the previous run; a forecast n periods ahead costs n full runs.
- Payroll depends on cumulative values: progressive tax, contribution ceilings, threshold exhaustion.
- Forecasts must not touch production results.
- Live payroll and forecast should share one engine and one rule set.

## Solution

Treat no period's state as primary. Every input of the target period is derived from the event log under the target period and the evaluation time. A cumulative value is a filter-and-aggregate over the contributing periods — not a chain of full calculation runs. Set both coordinates, target period and evaluation time, as required — also into the future — and calculate the target period once. Isolate assumptions in a named scenario that overrides production values only inside the forecast.

## Structure

```mermaid
classDiagram
  class Fact {
    +Value
    +ValidFrom
    +Recorded
  }
  class TargetContext {
    +Period
    +EvaluationTime
  }
  class EventLog {
    +Append(fact)
    +Value(period, evaluationTime) decimal
  }
  class Rule {
    +Calculate(value, cumulativeBefore) decimal
  }
  class SequentialEngine {
    +Calculate(context) decimal
  }
  class DirectEngine {
    +Calculate(context) decimal
  }
  EventLog o-- "*" Fact
  SequentialEngine --> EventLog
  SequentialEngine --> Rule
  DirectEngine --> EventLog
  DirectEngine --> Rule
  DirectEngine ..> TargetContext
```

## Participants

- **Fact** (`CaseValue`)
    - a value from its valid-from period, with its recording time and an optional scenario
- **TargetContext** (`ForecastContext`)
    - the target period and the evaluation time, both of which may lie in the future; optionally a scenario
- **EventLog** (`CaseValueLog`)
    - the append-only log; the value of any period is derived from it, scenario values override production values inside their scenario
- **Rule** (`ContributionRule`)
    - the period calculation; its result depends on a cumulative value
- **SequentialEngine** (`SequentialReplay`)
    - the counterpart: carries the cumulative value from run to run, one calculation per period
- **DirectEngine** (`DirectForecast`)
    - derives the cumulative value from the log and calculates the target period only

## Structural code

The structural code logs a value of 10 per period from January and 15 from July; the rule caps the cumulative value at 130. For November, the sequential engine runs eleven periods to learn that 120 is already used; the direct engine aggregates the log for January to October and calculates November once. Both return 10.

```csharp
--8<-- "Patterns.Examples/DirectTargetPeriodComputation/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DirectTargetPeriodComputation/Structural.output.txt"
```

## Real-world code

The real-world code forecasts December 2027 on 13 December 2026. The salary of 5,000 holds from January; the scenario `Raise2027` adds a raise to 6,000 from July. A contribution of 10% applies up to an annual ceiling of 63,000 — both values are illustrative, not statutory. In production, the year-to-date salary before December is 55,000 and December contributes in full; in the scenario it is 60,000, so only 3,000 of the December salary is contributory. Each forecast takes one period calculation; the sequential replay of the scenario needs twelve for the same result.

```csharp
--8<-- "Patterns.Examples/DirectTargetPeriodComputation/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DirectTargetPeriodComputation/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Forecast cost scales with the data the target period references, not with the distance to it.
- The same engine and rules serve live payroll and forecast.
- Scenarios are independent of each other and of production.

**Liabilities**

- Cumulative values must be derivable from the log; values that exist only as run output must be modelled as resolvable quantities, or the earlier periods must be calculated first.
- Aggregating the log for every query costs more than reading a stored balance; large horizons may need indexed or cached aggregates — keyed by the evaluation time.

## Known Uses

- **Payroll Engine** — with the evaluation date set to a future period, the engine calculates directly in the target month without computing the periods in between ([Time Data](https://payrollengine.org/Concepts/TimeData/), [Forecast Scenarios](https://payrollengine.org/Concepts/TimeData/#forecast-scenarios)). Case changes tagged with a forecast name override production values only inside that forecast. Values that a rule reads from earlier payrun results are the exception: they require the earlier runs, and a forecast job reads the results of its own forecast ([Forecasts](https://payrollengine.org/GetStarted/Forecasts/)).

## Related Patterns

- **[Evaluation Point](EvaluationPoint.md)** — the target period and the evaluation time are inputs of the whole calculation.
- **[Stepped vs. Continuous Validity](SteppedVsContinuousValidity.md)** — the period values are derived from time data.
- **[Named Scenario](NamedScenario.md)** — isolates the assumptions of a forecast.
- **[Evaluation Context Echo](EvaluationContextEcho.md)** — a cached aggregate is identified by its evaluation time.
- Fowler: Parallel Model.
