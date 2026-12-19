# Structure the Calculation of a Period

*Group:* Design · *Primary actor:* Payroll designer · *Skill:* [`payroll-patterns-calculation`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-calculation)

## Goal

Structure the calculation of a period so that every step reads final values only, caps apply to totals, and a partial period is prorated once.

## Actors

| Actor | Role |
|:---|:---|
| Payroll designer | Primary — numbers the steps, declares the accumulators and the exclusions |
| Payroll system | System — runs the steps of a period in their order |

## Trigger

Calculation steps are added to a payroll, removed or moved.

## Preconditions

- The layers of the payroll are composed, and the time type of every field is declared.

## Postconditions

- **Success:** the steps run in their declared order, each reading lower numbers only; every step is calculated unless it is explicitly excluded; caps, floors and sign inversion apply to totals; a partial period carries one proration factor.
- **Failure:** the run is aborted without results and names the missing table or parameter, or the step that reads a value not calculated yet.

## Flow

```mermaid
flowchart TD
  T(["Steps added or changed"]) --> S1["1 · Number the steps"]
  S1 --> S2["2 · Declare the exclusions"]
  S2 --> S3["3 · Declare the accumulators"]
  S3 --> S4["4 · Check the run context"]
  S4 --> D4{"Context complete?"}
  D4 -- "no (4a)" --> E4a(["Run aborted, nothing stored"])
  D4 -- "yes" --> S5["5 · Compute the proration factor"]
  S5 --> S6["6 · Run the steps in order"]
  S6 --> D6{"Reads a higher number?"}
  D6 -- "yes (6a)" --> E6a(["Step reported as error"])
  D6 -- "no" --> S7["7 · Constrain the totals"]
  S7 --> OK(["Period calculated"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S2,S3 actor
  class S4,S5,S6,S7 system
  class OK success
  class E4a,E6a failure
  click S1 href "#step-1" "Give every step a number that is its execution order, with reserved ranges per stage."
  click S2 href "#step-2" "Calculate every step unless it is explicitly excluded."
  click S3 href "#step-3" "Declare caps, floors and sign inversion as properties of the accumulators."
  click S4 href "#step-4" "Check before the first employee that every table and parameter of the period exists."
  click S5 href "#step-5" "Compute the proration factor once, early, from the period and the employment dates."
  click S6 href "#step-6" "Run the steps in ascending number; intermediate state goes through scoped blackboards."
  click S7 href "#step-7" "Apply caps, floors and sign inversion to the accumulated totals only."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Number the Steps { #step-1 }

**Payroll designer.** Gives every calculation step a number that is both its identity and its execution order, and reserves number ranges for the stages — income, gross, deductions, net — so that an inserted step finds its place by its role.

*Applies:* [Ordinal Pipeline](../patterns/OrdinalPipeline.md)

### 2. Declare the Exclusions { #step-2 }

**Payroll designer.** Lets a run calculate every step and names the steps it excludes, instead of listing the steps it includes.

*Prevents:* [Whitelist Selection](../antipatterns/WhitelistSelection.md)

### 3. Declare the Accumulators { #step-3 }

**Payroll designer.** Declares caps, floors and sign inversion as properties of the accumulators; the steps feed raw amounts and never pre-apply a constraint of an accumulator.

*Applies:* [Constrained Accumulator](../patterns/ConstrainedAccumulator.md)

### 4. Check the Run Context { #step-4 }

**Payroll system.** Checks before the first employee that every table and parameter the rules need exists for the period. Employee data is not checked here; it was validated at entry.

*Applies:* [Period Guard](../patterns/PeriodGuard.md)

### 5. Compute the Proration Factor { #step-5 }

**Payroll system.** Computes the proration factor of the period once, in an early step, from the period and the employment dates, and keeps it as a fraction.

*Applies:* [Single Proration](../patterns/SingleProration.md) · *Prevents:* [Double Proration](../antipatterns/DoubleProration.md)

### 6. Run the Steps in Order { #step-6 }

**Payroll system.** Runs the steps in ascending number; a step reads the results of lower numbers only. Intermediate state is exchanged through blackboards scoped to the run and to the employee and is kept out of the stored results.

*Applies:* [Ordinal Pipeline](../patterns/OrdinalPipeline.md), [Payrun Blackboard](../patterns/PayrunBlackboard.md)

### 7. Constrain the Totals { #step-7 }

**Payroll system.** Each accumulator sums the raw amounts of its steps and derives its result from the sum: raised to the floor, limited to the cap, sign inverted.

*Applies:* [Constrained Accumulator](../patterns/ConstrainedAccumulator.md) · *Prevents:* [Double Negation](../antipatterns/DoubleNegation.md)

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **4a** | A table or parameter of the period is missing | The run is aborted without results and names what is missing. The use case ends in failure. |
| **6a** | A step reads a result of an equal or higher number | The read is an error, not a zero; the step is reported, and the designer moves it to its place. The use case ends in failure. |

## Verification

A test of this use case calculates a joiner and a leaver in the middle of a period and compares the result with a hand calculation with one day ratio ([External Oracle](../patterns/ExternalOracle.md)); it asserts that net pay is below gross pay in a period with deductions, and lists the calculated steps of a run to show that every step is calculated or explicitly excluded.

## Skill

The agent skill [`payroll-patterns-calculation`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-calculation) walks the steps of this use case against a system or a new design: for each step it looks for the mechanism in code, schema and data, confirms it with the pattern page, and reports a missing step with the anti-pattern it lets through and the test that shows it.

## Related Use Cases

- [Combine Statutory, Company and Customer Rules](CombineRules.md) — supplies the steps of the layers and their reserved positions.
- [Model Values That Change Over Time](ModelChangingValues.md) — declares the time types the proration depends on.
- [Test a Rule Change](TestRuleChange.md) — tests a change of the calculation.
