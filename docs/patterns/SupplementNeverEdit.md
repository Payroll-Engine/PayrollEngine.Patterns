---
status: classic
---

# Supplement, Never Edit

*Also known as:* Immutable Record, Append-Only Correction · *Category:* Data Foundation · *Maturity:* Proto-pattern

## Intent

Record every change — including a correction — as a new entry with its own effective date, and never modify or remove an existing entry, so that every earlier state of the data stays answerable.

## Context

Payroll data changes all the time: raises, corrections of typos, retroactive adjustments. Payslips have already been paid on the basis of the earlier data, and they must be explainable later.

## Problem

How can data be corrected without destroying the history that earlier results were computed from?

## Forces

- Users expect to fix a wrong value where they see it.
- A paid payslip must be reproducible with the data it was calculated from.
- A retroactive correction needs both values — the paid one and the corrected one — to settle the difference.
- An append-only store grows with every change.

## Solution

Treat the store as append-only. A change, a correction and a cancellation are all new entries with their own effective date and recording time; the current state is derived by resolving the entries, never stored as the primary artifact. A correction carries the same effective date as the value it corrects and a later recording time, so the resolution prefers it — but only for evaluations after it was recorded.

## Structure

```mermaid
classDiagram
  class Entry {
    +Value
    +ValidFrom
    +Recorded
  }
  class SupplementingStore {
    +Append(key, entry)
    +Value(key, date, evaluationTime) decimal
  }
  class EditingStore {
    +Write(key, entry)
    +Value(key, date) decimal
  }
  SupplementingStore o-- "*" Entry
  EditingStore o-- "1" Entry : per key
```

## Participants

- **Entry** (`SalaryValue`)
    - a value from its effective date, with its recording time
- **SupplementingStore** (`SalaryHistory`)
    - adds entries only; resolves a value for a date under an evaluation time
- **EditingStore** (`SalaryTable`)
    - the counterpart: one entry per key, overwritten by every change

## Structural code

The structural code records `A` = 100 from day 1 and a change to 120 from day 10. The editing store keeps only the last entry: day 5 now resolves to nothing. The supplementing store keeps both entries, answers day 5 and day 15, and also answers what was known about day 15 on day 11.

```csharp
--8<-- "Patterns.Examples/SupplementNeverEdit/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SupplementNeverEdit/Structural.output.txt"
```

## Real-world code

The real-world code raises a salary from 5,000 to 5,500 in April; in May it turns out the raise should have been 5,400. The editing table updates the April row: the current salary is right, but the April payslip as paid and the correction to settle are lost. The supplementing history adds the correction as a third value with the same start: it answers the current salary, the salary as paid in April and the correction of −100.

```csharp
--8<-- "Patterns.Examples/SupplementNeverEdit/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SupplementNeverEdit/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Every earlier state is reproducible; the audit trail is the data itself.
- Retroactive corrections can be settled, because the paid and the corrected value coexist.
- Concurrent writers never lose each other's changes.

**Liabilities**

- The store grows with every change; resolution must be efficient.
- Data that must be erased by law needs a separate, explicit mechanism.
- Users need an interface that presents corrections as changes, not as edits.

## Known Uses

- **Payroll Engine** — case data is immutable and supplemented by case changes; the data for any payroll period is determined from the change history ([Case Data](https://payrollengine.org/Concepts/CaseModel/#case-data)).
- **ADP iHCM NL** (partial) — once pay data has been processed, it is corrected only by new compensating entries; before processing, a whole batch can still be replaced, and the mechanism covers variable pay input only ([Pay Data Input API Guide for iHCM NL](https://marketplace-cdn.adp.com/dev-portal/pdf/Pay_Data_Input_API_Guide_for_iHCM_NL)).
- **Oracle Fusion Cloud HCM** (partial) — updating a date-effective object inserts a physical record in its history, and the retropay process never overwrites historical payroll data; a correction overwrites the previous value without a separate record, and a query as of an earlier entry time is not documented ([Examples of Updating Date-Effective Objects](https://docs.oracle.com/en/cloud/saas/human-resources/faucf/examples-of-updating-date-effective-objects.html), [How You Make Multiple Updates to Date-Effective Objects in One Day](https://docs.oracle.com/en/cloud/saas/human-resources/faucf/how-you-make-multiple-updates-to-date-effective-objects-in-one.html), [Recalculate Payroll for Retroactive Changes](https://docs.oracle.com/en/cloud/saas/human-resources/faapb/recalculate-payroll-for-retroactive-changes.html)).
- **Workday** (partial) — a lookup as of an effective date and an entry date only explores transactions entered on or before that entry date, so values can be read as known at an earlier moment; a correction edits the details of a business process event, and a rescind restores the earlier state ([Reporting with HCM Data](https://doc.workday.com/workday-education/en-us/course-manuals/advanced-workday-reporting-for-hcm/reporting-with-hcm-data.html), [Reference: Actions Available on Business Processes](https://doc.workday.com/admin-guide/en-us/manage-workday/business-processes/business-process-framework-concepts/mee1553714361673.html)).

## Related Patterns

- **[Case Change](CaseChange.md)** — groups the supplementing entries into change sets with context.
- **[Tritemporal Event Sourcing](TritemporalEventSourcing.md)** — builds the time model on the append-only log.
- **[Evaluation Point](EvaluationPoint.md)** — reads the supplemented history under a chosen knowledge state.
- Fowler: Temporal Property, Audit Log; immutable record.
- [*Time Travel*](http://manfred-lange.com/publications/TimeTravel.pdf) (Arnoldi, Beck, Bieri, Lange; EuroPLoP 1999): *Version History* — a change creates a new version, the earlier versions stay.
