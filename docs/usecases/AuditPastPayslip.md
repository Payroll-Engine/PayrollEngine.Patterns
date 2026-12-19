# Audit a Past Payslip

*Group:* Operation · *Primary actor:* Auditor · *Skill:* [`payroll-patterns-audit`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-audit)

## Goal

Reproduce an issued payslip exactly, and explain every difference to a later calculation by the inputs that changed since.

## Actors

| Actor | Role |
|:---|:---|
| Auditor | Primary — asks why an issued payslip shows an amount: an internal or external auditor, an authority, the employee |
| Payroll system | System — replays the original run and compares it with a later one |
| Payroll administrator | Supporting — selects the payslip and hands the answer over |

## Trigger

Someone asks why an issued payslip shows this amount — in an audit, in a dispute, or after a later calculation of the same period gave another result.

## Preconditions

- Every payslip is archived with the evaluation time it was calculated at.
- No value and no result was overwritten or deleted; every rule version carries its valid-from date and the time it was deployed.

## Postconditions

- **Success:** the replay equals the issued payslip; a difference to a later calculation is explained value by value, each with the time it was recorded; the replay stored nothing.
- **Failure:** the replay differs from the issued payslip; the difference is reported as a defect of the system, not explained away.

## Flow

```mermaid
flowchart TD
  T(["Question about an issued payslip"]) --> S1["1 · Select the payslip"]
  S1 --> S2["2 · Replay the original run"]
  S2 --> S3["3 · Compare with the issued payslip"]
  S3 --> D3{"Equal?"}
  D3 -- "no (3a)" --> E3a(["Defect reported"])
  D3 -- "yes" --> D4{"Asked for today's result?"}
  D4 -- "no (4a)" --> E4a(["Payslip confirmed"])
  D4 -- "yes" --> S4["4 · Run with today's knowledge"]
  S4 --> S5["5 · Explain the difference"]
  S5 --> S6["6 · Answer the question"]
  S6 --> OK(["Difference explained"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S3,S6 actor
  class S2,S4,S5 system
  class OK,E4a success
  class E3a failure
  click S1 href "#step-1" "Select the payslip with the period and the evaluation time of its original run."
  click S2 href "#step-2" "Run the unchanged calculation with the original evaluation time; the replay stores nothing."
  click S3 href "#step-3" "Compare the replay with the issued payslip; both must be equal."
  click S4 href "#step-4" "Run the same period with a later evaluation time."
  click S5 href "#step-5" "Compare the inputs of both runs value by value, each with the time it was recorded."
  click S6 href "#step-6" "Answer with both results and the evaluation time each was computed for."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Select the Payslip { #step-1 }

**Auditor.** Selects the issued payslip, with the period and the evaluation time of the run that produced it.

*Applies:* [Evaluation Context Echo](../patterns/EvaluationContextEcho.md) · *Prevents:* [Context Stripping](../antipatterns/ContextStripping.md)

### 2. Replay the Original Run { #step-2 }

**Payroll system.** Runs the unchanged calculation for the period with the original evaluation time. Data and rule versions are resolved by the same cut-off, so the replay sees exactly what the original run saw; it stores nothing.

*Applies:* [Audit Replay](../patterns/AuditReplay.md), [Evaluation Point](../patterns/EvaluationPoint.md)

### 3. Compare with the Issued Payslip { #step-3 }

**Auditor.** Compares the replay with the issued payslip. They are equal when nothing the original run saw was overwritten or deleted since.

*Applies:* [Supplement, Never Edit](../patterns/SupplementNeverEdit.md) · *Prevents:* [Delete as Undo](../antipatterns/DeleteAsUndo.md)

### 4. Run with Today's Knowledge { #step-4 }

**Payroll system.** Runs the same period with a later evaluation time — the rules of the period, the facts as known today.

*Applies:* [Applicability vs. Knowledge](../patterns/ApplicabilityVsKnowledge.md), [Evaluation Point](../patterns/EvaluationPoint.md)

### 5. Explain the Difference { #step-5 }

**Payroll system.** Compares the inputs of both runs and lists every value that differs, each with the time it was recorded.

*Applies:* [Audit Replay](../patterns/AuditReplay.md), [Tritemporal Event Sourcing](../patterns/TritemporalEventSourcing.md)

### 6. Answer the Question { #step-6 }

**Auditor.** Answers with both results, the evaluation time each was computed for, and the inputs that explain the difference.

*Applies:* [Evaluation Context Echo](../patterns/EvaluationContextEcho.md)

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **3a** | The replay differs from the issued payslip | An input the original run saw was changed in place or removed. The difference is reported as a defect of the system. The use case ends in failure. |
| **4a** | Only the issued payslip is in question | The replay confirms the payslip. The use case ends. |

## Verification

A test of this use case corrects a value after a period was paid, then replays the period with the evaluation time of the original run and asserts the result as paid ([Time-Pinned Test](../patterns/TimePinnedTest.md)); the expected values of both runs are derived by hand ([External Oracle](../patterns/ExternalOracle.md)). A second assertion queries every interface with the past evaluation time and expects it echoed with the result.

## Skill

The agent skill [`payroll-patterns-audit`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-audit) walks the steps of this use case against a system: for each step it looks for the mechanism in code, schema and data, confirms it with the pattern page, and reports a missing step with the anti-pattern it lets through and the test that shows it.

## Related Use Cases

- [Correct a Closed Period](CorrectClosedPeriod.md) — the correction whose effect an audit explains.
- [Simulate a Forecast](SimulateForecast.md) — the same calculation under a future evaluation time.
- [Model Values That Change Over Time](ModelChangingValues.md) — the time model a replay depends on.
