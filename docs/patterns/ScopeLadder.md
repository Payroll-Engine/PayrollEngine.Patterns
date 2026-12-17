---
status: payroll
---

# Scope Ladder

*Also known as:* Case Type Levels · *Category:* Structural · *Maturity:* Proto-pattern

## Intent

Declare for every field the one level on which its value lives — global, national, company or employee — as high as the value is uniform, and resolve it from that level for every employee.

## Context

Payroll reads values with very different reach: a statutory rate holds for a whole country, a pension rate for the employees of one employer, a salary for one employee. Values change over time, and changes must reach exactly the employees they concern.

## Problem

On which level should a value be stored?

## Forces

- A value stored below its natural level is duplicated: a statutory rate on every employee must be updated on every employee, and one missed copy calculates wrong.
- A value stored above its natural level prevents legitimate variation: a pension rate on the national level forces one rate on all employers.
- The level of a value is a design decision; leaving it to data entry produces both errors.

## Solution

Order the levels as a ladder from the widest to the narrowest. Declare the level of every field in the schema, as high as the value is uniform. Accept a value only on the level of its field. To calculate for an employee, resolve every field from the owner on its level — the employee's country, company or the employee. A change is entered once, on its level, and reaches exactly the employees below it.

## Structure

```mermaid
classDiagram
  class Scope {
    <<enumeration>>
    Global
    National
    Company
    Employee
  }
  class Schema {
    +Define(field, scope)
    +ScopeOf(field) Scope
  }
  class Owner {
    +Employee
    +Company
    +Country
    +For(scope) string
  }
  class ValueStore {
    +Set(field, scope, owner, value)
    +Resolve(field, owner) decimal
  }
  ValueStore --> Schema
  ValueStore ..> Owner
  Schema ..> Scope
```

## Participants

- **Scope** (`CaseType`)
    - the rungs of the ladder, from global to employee
- **Schema** (`CaseFieldSchema`)
    - declares the one level of every field
- **Owner** (`Employee`)
    - the employee with the company and the country it belongs to; names the owner on each level
- **ValueStore** (`CaseValueStore`)
    - accepts a value only on the level of its field and resolves it from there

## Structural code

The structural code declares Rate on the national level, Factor on the company level and Amount on the employee level, for three employees in two companies. One update of the rate reaches all three. The counterpart copies the rate to every employee; the update misses e3, which keeps calculating with the old rate. A factor entered for an employee is rejected.

```csharp
--8<-- "Patterns.Examples/ScopeLadder/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ScopeLadder/Structural.output.txt"
```

## Real-world code

The real-world code places the social contribution rate on the national level, the pension rate on the company level (Acme 5%, Globex 4%) and the salary on the employee level — the rates illustrative, not statutory. In July, the social rate rises from 8% to 8.5% with one national case value; all three employees calculate with it, each with the pension rate of its employer. Stored per employee, the July update misses one employee. A pension rate entered for an employee is rejected.

```csharp
--8<-- "Patterns.Examples/ScopeLadder/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ScopeLadder/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Every value exists once; a change is entered once and reaches exactly the employees it concerns.
- Legitimate variation stays possible on the level where it occurs.
- The schema documents the reach of every value.

**Liabilities**

- The level is fixed in the schema; a value that becomes variable later — an employer-specific rate — needs a schema change.
- An exception for a single employee on a company-level value needs its own field or rule, not a value on the wrong level.
- Resolving a value requires the employee's assignment to company and country, which itself changes over time.

## Known Uses

- **Payroll Engine** — cases are of one of four types — global, national, company and employee — and case data is stored separately by scope ([Case Data](https://payrollengine.org/Concepts/CaseModel/#case-data)). Statutory rates belong in national cases, employer policy in company cases, individual data in employee cases ([Scope data at the right level](https://payrollengine.org/Concepts/BestPracticesDesign/#scope-data-at-the-right-level)).
- **Dayforce** (partial) — a deduction definition declares the level of its calculation values — employee, pay group, or pay group with employee override — and a pay-group value applies to all employees of the pay group; there are no levels above the pay group, and the override option mixes two levels ([Subtabs of the Deductions Tab](https://help.dayforce.com/r/ImplementationGuide/Dayforce-Implementation-Guide/Subtabs-of-the-Deductions-Tab)).
- **SAP ERP HCM** (partial) — an indirectly valuated wage type reads its amount from the pay scale data in Basic Pay (infotype 0008), so a standard pay increase changes the Customizing once without new infotype records; this applies only to indirectly valuated wage types ([Dialog Wage Types Valuation](https://help.sap.com/docs/ERP_HCM_SPV/7000a641b2b14d8bb3237a090ece9dd1/6b3dc2531bb9b44ce10000000a174cb4.html), [Effecting a Standard Pay Increase](https://help.sap.com/docs/ERP_HCM_SPV/924db8b5e2e34bf1b367a883a9d32a19/1cb0c353b677b44ce10000000a174cb4.html)).

## Related Patterns

- **[Addressable Value](AddressableValue.md)** — the scope is part of the value's address.
- **[Global Value Scope](GlobalValueScope.md)** — one value shared across the divisions of an employee.
- **[Rules/Data Separation](RulesDataSeparation.md)** — statutory values that are the same for every tenant belong in a data regulation instead.
