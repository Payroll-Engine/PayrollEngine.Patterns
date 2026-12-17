---
status: classic
---

# Progressive Availability

*Also known as:* Conditional Case · *Category:* Data Entry · *Maturity:* Proto-pattern

## Intent

Attach an availability condition to every case or field, evaluated over the values entered so far, and offer and accept only what is available.

## Context

An employee entry covers many situations: full-time, part-time, apprenticeship, children, a company car, a second employment. Most of them do not apply to a given employee, and which ones apply depends on values entered earlier.

## Problem

How does the entry offer only the cases that apply to the employee?

## Forces

- A form with every field overwhelms the user and invites values that the rules do not expect — a salary for an apprentice who receives a training allowance.
- The dependencies between fields are business rules; they belong to the regulation, not to the screen.
- Some fields follow others (sequence), some exclude each other (exclusion), some require another value (inclusion).
- A value entered while a field was available must not be silently ignored when the condition changes later.

## Solution

Give every case or field an availability condition over the values entered so far. The form offers the available ones only and grows as values are entered. A change for an unavailable case is rejected. The conditions express the three relations: sequence — a field becomes available once its predecessor has a value; exclusion — fields depend on different values of the same field; inclusion — a field requires another value.

## Structure

```mermaid
classDiagram
  class Field {
    +Name
    +Available(values) bool
  }
  class Form {
    +Available(values) string[]
    +Enter(values, field, value)
  }
  Form o-- "*" Field
```

## Participants

- **Field** (`Case`)
    - an input with its availability condition over the values entered so far
- **Form** (`CaseCatalog`)
    - offers the available fields and accepts input for them only

## Structural code

The structural code declares four fields: A always, B after A (sequence), C for A = 1 and D for A = 2 (exclusion), and D only with B = yes (inclusion). The form grows with the input; the flat form shows all four fields at once. Entering C with A = 2 is rejected.

```csharp
--8<-- "Patterns.Examples/ProgressiveAvailability/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ProgressiveAvailability/Structural.output.txt"
```

## Real-world code

The real-world code offers the employment cases by employment type. A new employee sees the Employment case only. A full-time employee gets the Salary case, a part-time employee in addition the PartTime case with the weekly hours, an apprentice the Apprenticeship case instead of the Salary case. Without availability, every employee sees all four cases. A salary case change for an apprentice is rejected.

```csharp
--8<-- "Patterns.Examples/ProgressiveAvailability/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ProgressiveAvailability/RealWorld.output.txt"
```

## Consequences

**Benefits**

- The user sees the cases that apply, in the order in which they become relevant.
- Values the rules do not expect cannot be entered.
- The dependencies live in the regulation and apply to every client — form, API, import.

**Liabilities**

- A condition that changes later — part-time becomes full-time — leaves values of a case that is no longer available; the rules must decide whether they still apply.
- Conditions over many fields are hard to test; a missing condition hides a case for everyone.
- Hidden cases are invisible; users need a way to understand why a case is not offered.

## Known Uses

- **Payroll Engine** — case scripts determine the case availability (`Case Available`) before building and validating the case ([Case Scripting](https://payrollengine.org/Roles/Regulator/Automation/#case-scripting)); case relations define the availability and value transfer between two cases ([Case Fields](https://payrollengine.org/Concepts/CaseModel/#case-fields)).
- **Dayforce** (partial) — an XML form shows a control depending on the value selected in another control; the condition is form configuration, and rejecting values of unavailable fields through other channels is not documented ([VisibleIf](https://help.dayforce.com/r/ImplementationGuide/XML-Forms-Guide/VisibleIf)).
- **Oracle Fusion Cloud HCM** (partial) — element eligibility restricts by criteria who can receive entries of an element; conditions over the values entered so far are not documented ([Overview of Element Eligibility](https://docs.oracle.com/en/cloud/saas/human-resources/faipb/payroll-element-eligibility.html)).
- **SAP ERP HCM** (partial) — an infotype not permitted for the country of the employee's company code is neither offered nor maintainable, and dynamic actions present further infotypes depending on the values entered; the user can skip an infotype of a dynamic action ([Evaluating Infotype Attributes](https://learning.sap.com/courses/master-data-configuration-in-sap-hcm-for-s-4hana/evaluating-infotype-attributes_ce112f23-09ec-4cac-8538-45f5c0baec3d), [Executing Dynamic Actions](https://learning.sap.com/courses/business-processes-in-sap-hcm-on-s-4hana/executing-dynamic-actions_b4e7e8d9-189e-4ab0-b0ce-e150f59568d8), [Dynamic Actions and Dynamic Processing Rules](https://help.sap.com/docs/ERP_HCM/220fd126c5364a7eb6237f4722473e93/0221a3533039cd46e10000000a44538d.html)).
- **Workday** (partial) — localized fields are offered only to workers in the countries enabled for them, and entry conditions skip business process steps whose condition is false; conditions between the fields of one entry are not documented ([Maintain Localization Settings](https://doc.workday.com/admin-guide/en-us/human-capital-management/country-specific-information-and-reporting/locally-required-information/lao1501254650250.html), [Concept: Step Conditions](https://doc.workday.com/admin-guide/en-us/manage-workday/business-processes/business-process-framework-concepts/dan1370796347609.html)).

## Related Patterns

- **Progressive Disclosure** — the interaction design principle; here the conditions are business rules.
- **[Regulation-Driven Form](RegulationDrivenForm.md)** — the form whose fields are filtered.
- **[Validate at the Gate](ValidateAtTheGate.md)** — availability decides what may be entered, validation whether the value is valid.
- **[Derived Default](DerivedDefault.md)** — case relations transfer values along the same dependencies.
