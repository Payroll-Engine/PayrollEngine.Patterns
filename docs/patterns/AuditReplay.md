---
status: classic
---

# Audit Replay

*Also known as:* Payslip Reproduction, As-Of Rerun · *Category:* Simulation and Audit · *Maturity:* Proto-pattern

## Intent

Reproduce an issued payslip exactly by running the full calculation again with the evaluation time of the original run, so that data and rules are resolved as they were known then — and explain a later difference by the inputs that changed since.

## Context

Payslips are issued, reported and archived. Months or years later, an auditor, a court or the employee asks how a figure came about. Since then, the employee data has been corrected retroactively and the regulation has received new versions — some of them valid for the very period in question.

## Problem

How can an issued payslip be reproduced exactly after its data and its rules have changed?

## Forces

- An archived payslip shows the result, not the derivation; an auditor needs the derivation.
- A rerun today uses today's knowledge: retroactive corrections and corrected rule versions change the result of the old period.
- Pinning only the data is not enough: a rule version deployed later but valid for the old period still changes the result.
- A replay must not disturb the archive or the current payroll.

## Solution

Treat rules like data: every rule version carries its valid-from date and the time it was deployed. Archive every payslip with the evaluation time it was calculated at. To replay, run the unchanged engine for the period with that evaluation time: data and rule versions are resolved by the same cut-off, so the replay sees exactly what the original run saw. The replay stores nothing. Running the same period with a later evaluation time and comparing the inputs of both runs explains a difference value by value, each with the time it was recorded.

## Structure

```mermaid
classDiagram
  class Fact {
    +Value
    +ValidFrom
    +Recorded
  }
  class RuleVersion {
    +Factor
    +ValidFrom
    +Recorded
  }
  class Payslip {
    +Period
    +EvaluationTime
    +Result
  }
  class Engine {
    +Calculate(period, evaluationTime) decimal
  }
  class Archive {
    +Store(payslip)
    +Get(period) Payslip
  }
  class Replayer {
    +Replay(period) decimal
  }
  Engine --> "*" Fact
  Engine --> "*" RuleVersion
  Archive o-- "*" Payslip
  Replayer --> Engine
  Replayer --> Archive
```

## Participants

- **Fact** (`CaseValue`)
    - an input value with its valid-from date and its recording time
- **RuleVersion** (`LookupValue`)
    - a version of a rule or a statutory value, valid from a date and deployed at its recording time
- **Engine** (`Payrun`)
    - resolves data and rules under the same evaluation time
- **Payslip** (`Payslip`)
    - the archived result together with the evaluation time of its calculation
- **Archive** (`PayslipArchive`)
    - the issued payslips; a replay never writes to it
- **Replayer** (`PayslipReplay`)
    - runs the engine at the archived evaluation time and explains differences by their inputs

## Structural code

The structural code archives a payslip for January 2026, evaluated on 31 January: value 10 × factor 2 = 20. In February, the value is corrected to 12 and a corrected rule version with factor 3 is deployed — both valid from January. The replay with the archived evaluation time returns 20. A rerun as of today returns 36, and a replay that pins only the data but uses the current rules returns 30 — neither reproduces the payslip.

```csharp
--8<-- "Patterns.Examples/AuditReplay/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/AuditReplay/Structural.output.txt"
```

## Real-world code

The real-world code archives the March 2026 payslip, evaluated on 31 March: a salary of 5,000 and a contribution rate of 8% from the data regulation — illustrative, not statutory. In April, the salary is corrected to 5,200 retroactively from March; in May, a corrected data regulation sets the rate to 8.5% from January. In December, the auditor's replay reproduces the archived payslip. A rerun as of today differs, and the comparison of the inputs names both causes with their recording dates.

```csharp
--8<-- "Patterns.Examples/AuditReplay/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/AuditReplay/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Any issued payslip can be reproduced from the event log and the rule history — the archive is a check, not the only evidence.
- A difference between issued and current figures is explained by its inputs and their recording times.
- The replay uses the production engine; no separate audit implementation can drift from it.

**Liabilities**

- Rules must be versioned by deployment time, not only by validity; a rule edited in place breaks every replay of earlier periods.
- Engine code outside the versioned rules — a bug fix in the platform itself — still changes a replay; reproducibility covers data and rules, not the binaries.
- Comparing inputs requires the engine to report which inputs it used.

## Known Uses

- **Payroll Engine** — with the evaluation date set to the past, the exact data view of that moment is restored from the immutable creation date of each case value ([Time Data](https://payrollengine.org/Concepts/TimeData/), [Retro Scenarios](https://payrollengine.org/Concepts/TimeData/#retro-scenarios)). Each payrun is linked to a specific version of the regulations, so the calculation remains reproducible even if the legal situation changes later ([Audit Trail](https://payrollengine.org/Concepts/Compliance/#audit-trail)).

## Related Patterns

- **[Evaluation Point](EvaluationPoint.md)** — the evaluation time binds the whole calculation; the replay reuses the archived one.
- **[Tritemporal Event Sourcing](TritemporalEventSourcing.md)** — the replay is a query on the transaction time axis.
- **[Applicability vs. Knowledge](ApplicabilityVsKnowledge.md)** — the period selects the rule version, the evaluation time limits which versions are known.
- **[Evaluation Context Echo](EvaluationContextEcho.md)** — the archived payslip carries its evaluation time.
- **[Supplement, Never Edit](SupplementNeverEdit.md)** — a replay is only possible if nothing was overwritten.
- Event Sourcing replay.
