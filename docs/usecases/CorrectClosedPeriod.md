# Correct a Closed Period

*Group:* Operation · *Primary actor:* Payroll administrator · *Skill:* [`payroll-patterns-correction`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-correction)

## Goal

Correct a value of a period that is already paid, so that the period is recalculated with its own rules and the difference is paid once, in the current period.

## Actors

| Actor | Role |
|:---|:---|
| Payroll administrator | Primary — records the correction and runs the payroll |
| Payroll system | System — detects the affected periods, recalculates them and settles the difference |
| HR system | Supporting — reports the change that causes the correction |

## Trigger

A change that reaches back into a paid period becomes known: a raise agreed too late, a late sick note, a wrong entry.

## Preconditions

- The results of every paid period are stored, including zero results.
- The rules and statutory values of every period are kept in their versions.

## Postconditions

- **Success:** the difference is paid once, in the current period; every affected period is calculated with its own rules; the results as paid stay unchanged and can be replayed; year-to-date values count each period once.
- **Failure:** no period is recalculated, and the run states the reason.

## Flow

```mermaid
flowchart TD
  T(["Change for a paid period"]) --> D1{"Undo an entry?"}
  D1 -- "no" --> S1["1 · Record the correction"]
  D1 -- "yes (1a)" --> S1a["1a · Cancel the change set"]
  S1 --> S2["2 · Validate the change"]
  S1a --> S2
  S2 --> D2{"Valid?"}
  D2 -- "no (2a)" --> E2a(["Change rejected"])
  D2 -- "yes" --> S3["3 · Start the payrun"]
  S3 --> S4["4 · Detect the affected periods"]
  S4 --> D4{"Earlier periods affected?"}
  D4 -- "no (4a)" --> E4a(["Regular run"])
  D4 -- "yes" --> S5["5 · Check the boundaries"]
  S5 --> D5{"Boundary crossed?"}
  D5 -- "yes (5a)" --> E5a(["Run aborted with its reason"])
  D5 -- "no" --> S6["6 · Recalculate the affected periods"]
  S6 --> S7["7 · Settle the difference"]
  S7 --> S8["8 · Aggregate the year-to-date values"]
  S8 --> S9["9 · Review the payslip"]
  S9 --> OK(["Difference paid once"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S1a,S3,S9 actor
  class S2,S4,S5,S6,S7,S8 system
  class OK,E4a success
  class E2a,E5a failure
  click S1 href "#step-1" "Record the corrected value as a new change with the date it originates from."
  click S1a href "#extensions" "Cancel the change set; each field compensates its value by its cancellation strategy."
  click S2 href "#step-2" "Validate the change before it is stored, including the rules across fields."
  click S3 href "#step-3" "Start the payrun of the current period with the production retro setting."
  click S4 href "#step-4" "Find the values recorded since the last run whose origin lies in an earlier period."
  click S5 href "#step-5" "Check every affected period against the declared boundaries before any period is recalculated."
  click S6 href "#step-6" "Recalculate each affected period with its own rules and the facts known today."
  click S7 href "#step-7" "Settle the newest value minus the value as paid, exactly once, in the current period."
  click S8 href "#step-8" "Aggregate year-to-date values from the newest result of each period."
  click S9 href "#step-9" "Review the settled difference; the payslips as paid can still be replayed."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Record the Correction { #step-1 }

**Payroll administrator.** Records the corrected value as a new change with the date it originates from — never by editing or deleting the value as paid.

*Applies:* [Case Change](../patterns/CaseChange.md), [Supplement, Never Edit](../patterns/SupplementNeverEdit.md) · *Prevents:* [Delete as Undo](../antipatterns/DeleteAsUndo.md), [Backpay Field](../antipatterns/BackpayField.md)

### 2. Validate the Change { #step-2 }

**Payroll system.** Validates the change before it is stored, including the rules across fields.

*Applies:* [Validate at the Gate](../patterns/ValidateAtTheGate.md) · *Prevents:* [Late Validation](../antipatterns/LateValidation.md)

### 3. Start the Payrun { #step-3 }

**Payroll administrator.** Starts the payrun of the current period with the production retro setting.

*Prevents:* [Retro Switch-off as Workaround](../antipatterns/RetroSwitchOff.md)

### 4. Detect the Affected Periods { #step-4 }

**Payroll system.** Finds the values recorded since the last run whose origin lies in an earlier period. The affected periods run from the earliest origin to the period before the current one.

*Applies:* [Origin-Period Recalculation](../patterns/OriginPeriodRecalculation.md)

### 5. Check the Boundaries { #step-5 }

**Payroll system.** Checks every affected period against the declared boundaries — a closed tax year, a separately taxed payment — before any period is recalculated.

*Applies:* [Retro Boundary Guard](../patterns/RetroBoundaryGuard.md)

### 6. Recalculate the Affected Periods { #step-6 }

**Payroll system.** Recalculates each affected period with the rules of that period and with the facts known today.

*Applies:* [Applicability vs. Knowledge](../patterns/ApplicabilityVsKnowledge.md), [Origin-Period Recalculation](../patterns/OriginPeriodRecalculation.md)

### 7. Settle the Difference { #step-7 }

**Payroll system.** A delta rule settles the newest value minus the value as paid, exactly once, in the current period. The results as paid stay unchanged.

*Applies:* [Difference Settlement](../patterns/DifferenceSettlement.md), [Baseline Preservation](../patterns/BaselinePreservation.md)

### 8. Aggregate the Year-to-Date Values { #step-8 }

**Payroll system.** Aggregates year-to-date values from the newest result of each period, so that a corrected period counts once.

*Applies:* [Latest-per-Period Aggregation](../patterns/LatestPerPeriodAggregation.md) · *Prevents:* [Naive Period Sum](../antipatterns/NaivePeriodSum.md)

### 9. Review the Payslip { #step-9 }

**Payroll administrator.** Reviews the payslip of the current period: it shows the settled difference next to its base rule, and the payslips as paid can still be replayed.

*Applies:* [Audit Replay](../patterns/AuditReplay.md)

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **1a** | The correction undoes an earlier entry | The administrator cancels the change set; each field compensates its value as its cancellation strategy defines ([Cancellation Strategy](../patterns/CancellationStrategy.md)). Continue with step 2. |
| **2a** | The change is invalid | The change is rejected with its reason and not stored. The use case ends in failure. |
| **4a** | No value reaches back into an earlier period | The payrun runs as a regular run. The use case ends. |
| **5a** | An affected period crosses a boundary | The run aborts with its reason before any period is recalculated, and the correction is handled outside the automatic path. The use case ends in failure. |

## Verification

A test of this use case records the correction later than the run of the origin period ([Time-Pinned Test](../patterns/TimePinnedTest.md)), takes the expected difference from a hand derivation with the rules of the origin period ([External Oracle](../patterns/ExternalOracle.md)), and runs the period twice before it asserts the following period ([Double-Run Regression](../patterns/DoubleRunRegression.md)).

## Skill

The agent skill [`payroll-patterns-correction`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-correction) walks the steps of this use case against a system: for each step it looks for the mechanism in code, schema and data, confirms it with the pattern page, and reports a missing step with the anti-pattern it lets through and the test that shows it.

## Related Use Cases

- [Audit a Past Payslip](AuditPastPayslip.md) — replays a payslip as paid, before and after the correction.
- [Model Values That Change Over Time](ModelChangingValues.md) — the time model that lets a correction carry its origin date.
- [Test a Rule Change](TestRuleChange.md) — writes the tests of the verification section.
