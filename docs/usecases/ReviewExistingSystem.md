# Review an Existing System

*Group:* Assurance · *Primary actor:* Reviewer · *Skill:* [`payroll-patterns-review`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-review)

## Goal

Find the anti-patterns in an existing payroll system, and point every finding to the pattern that replaces it and the test that shows it.

## Actors

| Actor | Role |
|:---|:---|
| Reviewer | Primary — a consultant, developer or auditor who reviews the system |
| System under review | System — its code, schema, data and tests |
| System owner | Supporting — receives the findings and decides on the refactoring |

## Trigger

A system is to be reviewed, or amounts come out wrong — year-to-date values, retroactive corrections, prorated amounts, net pay.

## Preconditions

- The reviewer has access to the code, the schema, the data and the tests of the system.

## Postconditions

- **Success:** every confirmed finding is reported with its evidence, its symptom, the refactored solution and its test, ordered by consequence; unconfirmed suspicions are listed apart, with what is missing to confirm them.
- **Failure:** no suspicion is reported as a finding without evidence.

## Flow

```mermaid
flowchart TD
  T(["Review requested"]) --> S1["1 · Scope the review"]
  S1 --> S2["2 · Scan for signals"]
  S2 --> S3["3 · Confirm with the page"]
  S3 --> D3{"Confirmed?"}
  D3 -- "no (3a)" --> S3a["3a · List the suspicion"]
  D3 -- "yes" --> S4["4 · Run the detection test"]
  S3a --> S5["5 · Report the findings"]
  S4 --> S5
  S5 --> D5{"Refactoring requested?"}
  D5 -- "no (5a)" --> E5a(["Findings reported"])
  D5 -- "yes" --> S6["6 · Refactor"]
  S6 --> OK(["Anti-patterns replaced"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  class S1,S2,S3,S3a,S5,S6 actor
  class S4 system
  class OK,E5a success
  click S1 href "#step-1" "List the parts of the system under review."
  click S2 href "#step-2" "Search code, schema and data for the signals of each anti-pattern; a signal is a suspicion."
  click S3 href "#step-3" "Check Symptoms, Causes and Detection of the page against the code."
  click S3a href "#extensions" "List an unconfirmed suspicion with what is missing to confirm it."
  click S4 href "#step-4" "Run the test the Detection section names; a failing test confirms the finding."
  click S5 href "#step-5" "Report each finding with evidence, symptom, refactored solution and test, ordered by consequence."
  click S6 href "#step-6" "Replace the anti-pattern by its refactored solution, on request only."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Scope the Review { #step-1 }

**Reviewer.** Lists the parts of the system under review: storage of values and their history, data entry and validation, the calculation of a period, corrections, aggregations over periods, interfaces that pass an evaluation date, model calls, statutory values and tests.

### 2. Scan for Signals { #step-2 }

**Reviewer.** Searches code, schema and data for the signals of each [anti-pattern](../index.md#anti-patterns). A signal is a suspicion, not a finding.

### 3. Confirm with the Page { #step-3 }

**Reviewer.** Reads *Symptoms*, *Causes* and *Detection* of the anti-pattern page and checks them against the code. A naming convention alone is a suspicion until the code shows how it is used.

### 4. Run the Detection Test { #step-4 }

**System under review.** Runs the test that the *Detection* section names, applied to the system; a failing test confirms the finding.

*Applies:* [Time-Pinned Test](../patterns/TimePinnedTest.md), [External Oracle](../patterns/ExternalOracle.md)

### 5. Report the Findings { #step-5 }

**Reviewer.** Reports each confirmed finding with its evidence, its symptom, the refactored solution and its test — wrong amounts paid first, then lost auditability, then maintenance cost.

### 6. Refactor { #step-6 }

**Reviewer.** Replaces an anti-pattern by its refactored solution, on request of the system owner only; the refactored solution is a pattern page, read before any code is proposed.

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **3a** | The page does not confirm the suspicion | The suspicion is listed apart, with what is missing to confirm it. Continue with step 5. |
| **5a** | The owner does not request a refactoring | The use case ends with the report. |

## Verification

Every finding carries the test that detects it; [Test a Rule Change](TestRuleChange.md) turns it into a regression test that fails before the refactoring and passes after it.

## Skill

The agent skill [`payroll-patterns-review`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-review) runs this review: it searches code, schema and data for the signals of each anti-pattern, confirms a suspicion with the page, and reports each finding with its evidence, the refactored solution and the test that detects it.

## Related Use Cases

- [Test a Rule Change](TestRuleChange.md) — writes the test of a finding.
- [Correct a Closed Period](CorrectClosedPeriod.md), [Model Values That Change Over Time](ModelChangingValues.md), [Structure the Calculation of a Period](StructurePeriodCalculation.md) — the use cases whose steps a refactoring restores.
