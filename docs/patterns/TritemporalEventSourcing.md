---
status: novel
---

# Tritemporal Event Sourcing

*Also known as:* Time Cube · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Store every value as an event with transaction time and valid time, and make the evaluation time an input of the calculation, so that current results, retroactive corrections, audit reconstructions and forecasts are one calculation path at different coordinates.

## Context

A payroll system answers questions on three time axes: when a fact was recorded, when it is effective, and from which point in time the calculation looks at the data. Live payroll, retro, audit and forecast all ask such questions.

## Problem

How can live calculation, retroactive correction, audit and forecast share one calculation path instead of three special code paths?

## Forces

- Bitemporal stores answer "which data existed then" — but a calculation also needs its formulas, lookups and rule versions under the same constraint.
- Special code paths for retro, audit and forecast drift apart and contradict each other.
- A knowledge state is only well defined if the recording order is total.
- Rule authors should write formulas for the target period without thinking about time.

## Solution

Use three axes:

- **Transaction time** — when an event was recorded; set by the system, immutable, unique per key.
- **Valid time** — when the event is effective; set by the user.
- **Evaluation time** — from which point in time the calculation observes; a parameter of the question, never stored.

The system of record is an append-only event log, for lifecycle data and for rule data alike. The engine takes the queried period and the evaluation time as coordinates and resolves every lookup under them: an event is visible when it was recorded no later than the evaluation time and is effective for the period. Among the visible events of a key the most recently recorded one wins, so that a correction replaces a value without touching it; of versioned rule data, the version with the latest valid-from date applies (Stepped vs. Continuous Validity). Every operation is a coordinate or a comparison of coordinates:

| Question | Period | Evaluation time |
|:---|:---|:---|
| Current result | now | now |
| Audit reconstruction | past | past |
| Retroactive correction | past | now, compared with past |
| Earlier prediction | now | past |
| Forecast | future | future |

A forecast reads values that are already recorded and take effect later. Its evaluation time may be the present or lie in the future: both give the same result as long as nothing is recorded in between.

## Structure

```mermaid
classDiagram
  class Event {
    +Key
    +Value
    +ValidFrom
    +Recorded
  }
  class Coordinates {
    +Period
    +Evaluation
  }
  class EventLog {
    +TryAppend(event) bool
    +Resolve(key, coordinates) decimal
  }
  class Engine {
    +Calculate(key, coordinates) decimal
  }
  EventLog o-- "*" Event
  Engine --> EventLog
  Engine ..> Coordinates
```

## Participants

- **Event** (`CaseValue`, `RateVersion`)
    - a value with valid time and transaction time; lifecycle data and rule data alike
- **Coordinates** (—)
    - the queried period and the evaluation time
- **EventLog** (`TimeCube`)
    - append-only; rejects a second event with the same transaction time for a key, so that every evaluation time has one answer
- **Engine** (`CalculationEngine`)
    - one calculation path; the coordinates constrain every lookup

## Structural code

The structural code logs three events of `A`: 100 from January, a retroactive 110 from March recorded in April, and 130 from September. The same `Calculate` answers the current value, the March value as known at the end of March, the March value as known today with the correction of 10, and the September forecast. A second event with the April recording time is rejected.

```csharp
--8<-- "Patterns.Examples/TritemporalEventSourcing/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/TritemporalEventSourcing/Structural.output.txt"
```

## Real-world code

The real-world code calculates a contribution from a salary (lifecycle data) and a contribution rate (rule data); the rates are illustrative, not statutory. The salary of 5,000 is corrected retroactively to 5,500 from April in May; the rate rises from 10% to 12% in July, recorded in June; a raise to 6,000 for December is planned in September. One method answers five questions: the current September contribution, the April payslip as calculated, April as known today with the retro correction of 50, September as predicted in February — with the rate known then — and the December forecast.

```csharp
--8<-- "Patterns.Examples/TritemporalEventSourcing/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/TritemporalEventSourcing/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Retro, audit and forecast are consequences of the data model, not individually engineered features.
- Formulas are written for the target period; the engine resolves time.
- Results are reproducible for any evaluation time.

**Liabilities**

- Every lookup is a resolution over the log, not a read of a current row; storage and indexing must support it.
- The evaluation time must travel with every result, or it is lost at the next boundary (see Evaluation Context Echo).
- Transaction times must be unique per key; concurrent writes need a total order.

## Known Uses

- **Payroll Engine** — separates validity period, system time (the immutable creation date of a case value) and evaluation date; forecasts, situation reconstructions and retroactive recalculations use the same calculation ([Time Data](https://payrollengine.org/Concepts/TimeData/)).

## Related Patterns

- **[Addressable Value](AddressableValue.md)** and **[Case Change](CaseChange.md)** — the data foundation: the events are single values recorded in change sets.
- **[Supplement, Never Edit](SupplementNeverEdit.md)** — the append-only rule for the log.
- **[Evaluation Point](EvaluationPoint.md)**, **[Stepped vs. Continuous Validity](SteppedVsContinuousValidity.md)**, **[Temporal Value Semantics](TemporalValueSemantics.md)** — the patterns that refine the three axes.
- Fowler: Event Sourcing, Temporal Property; Snodgrass: bitemporal data.
- [*Time Travel*](http://manfred-lange.com/publications/TimeTravel.pdf) (Arnoldi, Beck, Bieri, Lange; EuroPLoP 1999): *Effective Date*, *Trade Date/Settle Date* — the two time axes of a changing value, with payroll as the running example; this pattern adds the third.
- Further reading: [Tritemporal Event Sourcing: The Missing Time Axis in Your Event Store](https://giannoudis.hashnode.dev/tritemporal-event-sourcing-the-missing-time-axis-in-your-event-store) — the three time axes in an event store, in detail.
