# Simulate a Forecast

*Group:* Operation · *Primary actor:* Planner · *Skill:* [`payroll-patterns-forecast`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-forecast)

## Goal

Calculate future periods under assumed values with the regular calculation, without changing production data or production results.

## Actors

| Actor | Role |
|:---|:---|
| Planner | Primary — asks what a change will cost: HR, finance or the employer |
| Payroll system | System — runs the forecast and keeps its results apart |

## Trigger

Planning asks what a change will cost: a raise next year, a new contribution rate, an additional employee.

## Preconditions

- Production data and rules are recorded, including values that take effect only in the target periods.
- The tables and parameters of the target periods exist, or the forecast assumes them in its scenario.

## Postconditions

- **Success:** the target periods are calculated once each, under the scenario; the results carry the scenario name, the period and the evaluation time and are stored apart from production results; production data is unchanged.
- **Failure:** the run is aborted without results and names the missing tables or parameters.

## Flow

```mermaid
flowchart TD
  T(["Planning question"]) --> S1["1 · Name the scenario"]
  S1 --> S2["2 · Record the assumed values"]
  S2 --> S3["3 · Set the target period and evaluation time"]
  S3 --> S4["4 · Check the run context"]
  S4 --> D4{"Context complete?"}
  D4 -- "no (4a)" --> E4a(["Run aborted, nothing stored"])
  D4 -- "yes" --> S5["5 · Derive the inputs of the target period"]
  S5 --> S6["6 · Run the unchanged calculation"]
  S6 --> S7["7 · Store the results apart"]
  S7 --> S8["8 · Compare the scenarios"]
  S8 --> OK(["Forecast answered"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S2,S3,S8 actor
  class S4,S5,S6,S7 system
  class OK success
  class E4a failure
  click S1 href "#step-1" "Give the scenario a name."
  click S2 href "#step-2" "Record every assumed value with the scenario name; production values stay untouched."
  click S3 href "#step-3" "Set the target period and the evaluation time, also into the future."
  click S4 href "#step-4" "Check that every table and parameter of the target period exists."
  click S5 href "#step-5" "Derive every input of the target period from the event log, including cumulative values."
  click S6 href "#step-6" "Run the regular calculation with the scenario name in the run context."
  click S7 href "#step-7" "Tag every result with the scenario name; production queries never return it."
  click S8 href "#step-8" "Compare the scenarios by their results, period and evaluation time."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Name the Scenario { #step-1 }

**Planner.** Gives the scenario a name — one name per alternative to compare.

*Applies:* [Named Scenario](../patterns/NamedScenario.md)

### 2. Record the Assumed Values { #step-2 }

**Planner.** Records every assumed value tagged with the scenario name. Inside the scenario it overrides the production value; outside the scenario it does not exist.

*Applies:* [Named Scenario](../patterns/NamedScenario.md), [Supplement, Never Edit](../patterns/SupplementNeverEdit.md)

### 3. Set the Target Period and Evaluation Time { #step-3 }

**Planner.** Sets both coordinates of the question — the target period and the evaluation time — also into the future.

*Applies:* [Evaluation Point](../patterns/EvaluationPoint.md), [Direct Target-Period Computation](../patterns/DirectTargetPeriodComputation.md)

### 4. Check the Run Context { #step-4 }

**Payroll system.** Checks before the first employee that every table and parameter the rules need exists for the target period.

*Applies:* [Period Guard](../patterns/PeriodGuard.md)

### 5. Derive the Inputs of the Target Period { #step-5 }

**Payroll system.** Derives every input of the target period from the event log under the target period and the evaluation time. A cumulative value is a filter and aggregate over the contributing periods, not a chain of runs of every period in between.

*Applies:* [Direct Target-Period Computation](../patterns/DirectTargetPeriodComputation.md), [Tritemporal Event Sourcing](../patterns/TritemporalEventSourcing.md)

### 6. Run the Unchanged Calculation { #step-6 }

**Payroll system.** Runs the regular calculation with the scenario name as part of the run context — no second engine for forecasts.

*Applies:* [Named Scenario](../patterns/NamedScenario.md)

### 7. Store the Results Apart { #step-7 }

**Payroll system.** Tags every result with the scenario name. Production queries never return scenario results; the scenario reads its own results, so a plan over several periods builds on itself.

*Applies:* [Named Scenario](../patterns/NamedScenario.md)

### 8. Compare the Scenarios { #step-8 }

**Planner.** Compares the results of the scenarios. Every result carries its period and its evaluation time, so a comparison never mixes knowledge states.

*Applies:* [Evaluation Context Echo](../patterns/EvaluationContextEcho.md) · *Prevents:* [Context Stripping](../antipatterns/ContextStripping.md)

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **4a** | A table or parameter of the target period is missing | The run is aborted without results and names what is missing. The planner records the missing value in the scenario or waits for its release. The use case ends in failure. |

## Verification

A test of this use case pins the evaluation time and records a value that takes effect in the target period ([Time-Pinned Test](../patterns/TimePinnedTest.md)), derives the expected forecast by hand ([External Oracle](../patterns/ExternalOracle.md)), runs the forecast twice and expects identical results, and asserts that a production query afterwards returns no scenario result.

## Skill

The agent skill [`payroll-patterns-forecast`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-forecast) walks the steps of this use case against a system: for each step it looks for the mechanism in code, schema and data, confirms it with the pattern page, and reports a missing step with the anti-pattern it lets through and the test that shows it.

## Related Use Cases

- [Audit a Past Payslip](AuditPastPayslip.md) — the same calculation under a past evaluation time.
- [Model Values That Change Over Time](ModelChangingValues.md) — the time model that lets a value take effect in the future.
- [Structure the Calculation of a Period](StructurePeriodCalculation.md) — the calculation a forecast runs unchanged.
