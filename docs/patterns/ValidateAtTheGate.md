---
status: classic
---

# Validate at the Gate

*Also known as:* Entry Validation · *Category:* Data Entry · *Maturity:* Proto-pattern

## Intent

Validate every case change before it is stored, including the rules across fields, so that the calculation reads valid data only.

## Context

Case data is entered through forms, imported from HR systems and sent through APIs. It is stored immutably and read by every later payrun, forecast and report. The calculation trusts the data it reads.

## Problem

Where is the validity of case data checked?

## Forces

- An invalid value that is stored surfaces in the payrun — as a division by zero, a negative salary or a silent zero — far from its cause and often weeks later.
- In the payrun, nobody can correct the value; the run fails or produces wrong payslips.
- Stored data is immutable; an invalid value must be cancelled by a further case change.
- Many rules span several fields — an exit date before the entry date is valid per field and invalid as a whole.

## Solution

Put a gate in front of the store. Every case change passes the validation of its case — field ranges, formats and rules across fields — before it is stored; a rejected change never reaches the store, and the user corrects it at the moment of entry. The calculation does not repeat the validation. Guards at the start of a run check only the run context, not the case data.

## Structure

```mermaid
classDiagram
  class Rule {
    +Field
    +IsValid(value) bool
    +Message
  }
  class Gate {
    +Submit(field, value) error
  }
  class Store {
    +Set(field, value)
    +Get(field) decimal
  }
  class Consumer {
    +Run(store)
  }
  Gate o-- "*" Rule
  Gate --> Store : stores valid values only
  Consumer ..> Store : trusts
```

## Participants

- **Rule** (`EmploymentValidator`)
    - a validity condition of a field or of several fields
- **Gate** (`CaseStore.Add`)
    - validates every change before it is stored
- **Store** (`CaseStore`)
    - holds the values that passed the gate
- **Consumer** (`Payrun`)
    - the calculation, which trusts the store

## Structural code

The structural code requires X to be greater than 0. The gate accepts 4 and rejects 0; the calculation divides by 4. Without the gate, 0 is stored and the calculation fails with a division by zero.

```csharp
--8<-- "Patterns.Examples/ValidateAtTheGate/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ValidateAtTheGate/Structural.output.txt"
```

## Real-world code

The real-world code validates employment case changes: the exit date must not precede the entry date, and the weekly hours must lie between 1 and an illustrative, not statutory 42. Ben's exit date precedes his entry date; Clara's weekly hours are 0. Both changes are rejected at entry, and the March payrun calculates Anna. Without the gate, the payrun pays Ben a negative salary of −910 and Clara a silent zero.

```csharp
--8<-- "Patterns.Examples/ValidateAtTheGate/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ValidateAtTheGate/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Invalid data is corrected by the person who entered it, at the moment of entry.
- The calculation stays free of defensive checks on case data.
- Every channel — form, import, API — passes the same validation.

**Liabilities**

- Rules that depend on data entered later — a value valid only together with a case not yet entered — cannot be checked at the gate.
- A rule added later does not reach values already stored; existing data needs a separate check.
- Strict validation blocks imports with partly invalid data; the import must report the rejected changes.

## Known Uses

- **Payroll Engine** — case scripts validate case data before it is stored in the backend (`Case Validate`, `Case Relation Validate`) ([Case Scripting](https://payrollengine.org/Roles/Regulator/Automation/#case-scripting)); no-code validate actions such as `ValueBetween` reject values outside the valid range and are more important than build actions, because they enforce data validity ([Case Actions](https://payrollengine.org/Roles/Regulator/Automation/#case-actions-no-code)).
- **Oracle Fusion Cloud HCM** — a validation formula checks one or more entry values of an element entry, also against other entry values, when the entry is saved, and returns success or error; autocomplete rules validate HR business objects when they are saved, also through HCM Data Loader ([Element Input Validation Formula Type](https://docs.oracle.com/en/cloud/saas/human-resources/oapff/element-input-validation-formula-type.html), [How You Determine the Rule Type](https://docs.oracle.com/en/cloud/saas/human-resources/faiau/how-you-determine-the-rule-type.html)).
- **Dayforce** (partial) — employee data is always validated before it is saved, also through the REST API; the web service and HR Import validations are largely format checks without business rules, and the pay run checks for errors again when it is saved, calculated or committed ([REST Services for Updating Employee Information](https://help.dayforce.com/r/documents/Dayforce-RESTful-Web-Services-Developer-Guide/REST-Services-for-Updating-Employee-Information), [POST Employee HR Detail](https://help.dayforce.com/r/documents/Dayforce-Web-Services-Introduction-Guide/POST-Employee-HR-Detail), [Payroll Error Library](https://help.dayforce.com/r/documents/Payroll-Administrator-Guide/Payroll-Error-Library)).
- **SAP ERP HCM** (partial) — infotype input is checked against the time constraints when it is entered, delimiting records or issuing error messages; the payroll run still rejects personnel numbers with incorrect data into a correction run ([Time Constraints in HR Master Data](https://help.sap.com/docs/help/a353317f4d7147f48c04361df8384d62/cd88dd53c88c424de10000000a174cb4.html), [Running Payroll](https://help.sap.com/docs/ERP_HCM_SPV/ae1313b90ef84fdeaa7b62812e6e0ffb/a63fc2531bb9b44ce10000000a174cb4.html)).
- **Workday** (partial) — validation conditions of severity Critical block a business process step until the condition rules are no longer true; they are not evaluated when a business process runs from a web service or EIB and completes automatically ([Concept: Step Conditions](https://doc.workday.com/admin-guide/en-us/manage-workday/business-processes/business-process-framework-concepts/dan1370796347609.html)).

## Related Patterns

- **Poka-yoke** — mistake-proofing at the point of entry.
- **[Period Guard](PeriodGuard.md)** — the counterpart for the run context, checked at the start of the run.
- **[Regulation-Driven Form](RegulationDrivenForm.md)** — the form whose input passes the gate.
- **[Progressive Availability](ProgressiveAvailability.md)** — decides what may be entered at all.
- **[Late Validation](../antipatterns/LateValidation.md)** (anti-pattern) — field validity checked at run time instead of at entry.
