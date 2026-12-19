# Use AI Without Losing Auditable Results

*Group:* Assurance · *Primary actor:* AI agent · *Skill:* [`payroll-patterns-ai`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-ai)

## Goal

Let an AI agent draft rules, find changed parameters and explain results, while every payslip stays deterministic and reproducible.

## Actors

| Actor | Role |
|:---|:---|
| AI agent | Primary — works with the payroll from outside, through its public API |
| Payroll system | System — the deterministic core: validation, payrun, correction, forecast, reports |
| Payroll designer | Supporting — reviews the artifacts the agent leaves behind |

## Trigger

An AI agent is to help with a payroll: draft a rule or a test, find a changed statutory value, explain a result.

## Preconditions

- The calculation core is reachable through a public API and makes no model calls.

## Postconditions

- **Success:** the work of the agent exists as artifacts only — rules, parameter values with their evidence, tests — accepted through the API; the same payrun gives the same result on every run; every explanation names the period and the evaluation time it refers to.
- **Failure:** an artifact without evidence or without a test is not accepted, and nothing changes in the rules.

## Flow

```mermaid
flowchart TD
  T(["Task for an AI agent"]) --> S1["1 · Connect through the public API"]
  S1 --> S2["2 · Draft the artifact"]
  S2 --> S3["3 · Attach the evidence"]
  S3 --> S4["4 · Accept the artifact"]
  S4 --> D4{"Evidence complete?"}
  D4 -- "no (4a)" --> E4a(["Artifact rejected"])
  D4 -- "yes" --> S5["5 · Run the deterministic core"]
  S5 --> S6["6 · Explain the results"]
  S6 --> OK(["Results reproducible"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S2,S3,S6 actor
  class S4,S5 system
  class OK success
  class E4a failure
  click S1 href "#step-1" "Work through the public API, as one more client next to the web application and the command line."
  click S2 href "#step-2" "Draft a rule, a parameter value or a test, not a decision."
  click S3 href "#step-3" "Attach the source and legal reference of a value, the derived expected values of a test."
  click S4 href "#step-4" "Accept only artifacts with their evidence."
  click S5 href "#step-5" "Calculate without model calls; the same inputs give the same results."
  click S6 href "#step-6" "Explain a result with the period and the evaluation time it was computed for."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Connect Through the Public API { #step-1 }

**AI agent.** Works with the payroll through its public API, as one more client next to the web application and the command line — never from inside the calculation.

*Applies:* [Deterministic Core, Intelligent Edge](../patterns/DeterministicCoreIntelligentEdge.md) · *Prevents:* [Model in the Calculation Path](../antipatterns/ModelInCalculationPath.md)

### 2. Draft the Artifact { #step-2 }

**AI agent.** Drafts what the task needs as an artifact — a rule, a parameter value or a test — instead of deciding a result.

*Applies:* [Deterministic Core, Intelligent Edge](../patterns/DeterministicCoreIntelligentEdge.md)

### 3. Attach the Evidence { #step-3 }

**AI agent.** Attaches the evidence: to a parameter value its source and legal reference, to a rule a test whose expected values are derived outside the system.

*Applies:* [Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md), [External Oracle](../patterns/ExternalOracle.md) · *Prevents:* [Coincidental Match](../antipatterns/CoincidentalMatch.md)

### 4. Accept the Artifact { #step-4 }

**Payroll system.** Accepts an artifact only with its evidence; a parameter value without source and legal reference is not accepted. The designer reviews what was accepted.

*Applies:* [Deterministic Core, Intelligent Edge](../patterns/DeterministicCoreIntelligentEdge.md), [Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md)

### 5. Run the Deterministic Core { #step-5 }

**Payroll system.** Calculates with the accepted rules and data, without any model call: the same inputs give the same results on every run.

*Applies:* [Deterministic Core, Intelligent Edge](../patterns/DeterministicCoreIntelligentEdge.md)

### 6. Explain the Results { #step-6 }

**AI agent.** Explains a result with the period and the evaluation time the result carries, so that the explanation refers to the knowledge state the core used and can be checked by a replay.

*Applies:* [Evaluation Context Echo](../patterns/EvaluationContextEcho.md), [Audit Replay](../patterns/AuditReplay.md) · *Prevents:* [Context Stripping](../antipatterns/ContextStripping.md)

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **4a** | The evidence of an artifact is missing or incomplete | The artifact is rejected, and nothing changes in the rules. The agent completes the evidence and continues with step 3, or the use case ends in failure. |

## Verification

A test of this use case runs every payrun twice and expects identical results, and queries every interface the agent uses with an evaluation date in the past and expects that date echoed with the result ([Time-Pinned Test](../patterns/TimePinnedTest.md)).

## Skill

The agent skill [`payroll-patterns-ai`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-ai) walks the steps of this use case against a system and the way an agent works with it: for each step it looks for the mechanism in code, configuration and API, confirms it with the pattern page, and reports a missing step with the anti-pattern it lets through and the test that shows it.

## Related Use Cases

- [Keep Statutory Values Current](KeepStatutoryValuesCurrent.md) — the path a value drafted by an agent takes into the rules.
- [Test a Rule Change](TestRuleChange.md) — the tests an agent leaves behind.
- [Audit a Past Payslip](AuditPastPayslip.md) — checks an explanation by a replay.
