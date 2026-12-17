---
status: payroll
---

# Global Value Scope

*Also known as:* Shared Employee Value · *Category:* Integration · *Maturity:* Proto-pattern

## Intent

Store a value of an employee that is the same for all divisions — the salary of a split contract — once, and let every division payroll read it, while values that differ per division stay per division.

## Context

An employee works for one employer in several countries or legal entities, each with its own payroll. Some values belong to the contract as a whole — the salary, the birth date, the start of employment. Others legitimately differ per division — the employment level, the tax data, the cost center.

## Problem

How do several division payrolls of one employee share the values that are the same for all of them?

## Forces

- A value stored per division is entered several times; a change entered in one division misses the others.
- A value shared by all divisions prevents variation where it is legitimate — the employment level per country.
- The payrolls run separately, often at different times and in different currencies or regulations.
- Whether a value is shared is a property of the field, not a decision of data entry.

## Solution

Give every field a value scope: global or division. A global value is stored once per employee, independent of the division in which it is entered, and every division payroll reads it. A division value is stored per division and read by its payroll only. The value scope is declared in the field definition of the regulation.

## Structure

```mermaid
classDiagram
  class ValueScope {
    <<enumeration>>
    Division
    Global
  }
  class ValueStore {
    +Set(field, division, value)
    +Get(field, division) decimal
  }
  class Division {
    <<payroll>>
  }
  ValueStore ..> ValueScope : key by scope
  Division ..> ValueStore : reads
```

## Participants

- **ValueScope** (`ValueScope`)
    - shared by all divisions or restricted to one
- **ValueStore** (`CaseValueStore`)
    - stores a global value once and a division value per division
- **Division** (`Payroll`)
    - a division payroll reading the values of its division and the global values

## Structural code

The structural code declares A as global and B as division. Two divisions read the same A and their own B. An update of A entered once in D2 reaches D1 as well. Stored per division, the update entered in D1 misses D2.

```csharp
--8<-- "Patterns.Examples/GlobalValueScope/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/GlobalValueScope/Structural.output.txt"
```

## Real-world code

The real-world code splits an employee between the payrolls of countries XX and YY: a global salary of 7,000 and an employment level of 60% and 40%. A raise to 7,500 entered once reaches both payrolls, and the shares still add up to the salary. Stored per division, the raise entered in XX only leaves YY at the old salary: 7,300 paid in total instead of 7,500.

```csharp
--8<-- "Patterns.Examples/GlobalValueScope/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/GlobalValueScope/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Contract values are entered once and are consistent across all division payrolls.
- Legitimate differences stay per division.
- The scope of each field is documented in the regulation.

**Liabilities**

- A change of a global value affects payrolls that may already be closed; retro corrections can arise in several divisions at once.
- Access rights must allow a division to change a value that other divisions read.
- A value that is global today may need to become division-specific later, which is a data migration.

## Known Uses

- **Payroll Engine** — a case value can be available for all divisions or restricted to a specific division, defined in the case field of the regulation ([Case Fields](https://payrollengine.org/Concepts/CaseModel/#case-fields)); for multi-country payrolls, `valueScope: Global` shares one canonical salary entry across all countries while the employment level stays per division ([Scope data at the right level](https://payrollengine.org/Concepts/BestPracticesDesign/#scope-data-at-the-right-level)). The MultiCountryPayroll example splits one employee across two country payrolls with one salary ([MultiCountryPayroll](https://payrollengine.org/Resources/Examples/#multicountrypayroll)).
- **Oracle Fusion Cloud HCM** (partial) — the element definition selects the employment level of its entries: below payroll relationship level each assignment can have separate entries, at payroll relationship level they serve all assignments of the relationship; a payroll relationship groups assignments of one payroll statutory unit only ([Employment Level Options for Payroll Elements](https://docs.oracle.com/en/cloud/saas/human-resources/faigp/employment-level-options-for-payroll-elements.html), [Overview of Implementing Payroll Relationship](https://docs.oracle.com/en/cloud/saas/human-resources/faipb/overview-of-implementing-payroll-relationship.html)).
- **SAP ERP HCM** (partial) — data sharing keeps infotypes consistent across the personnel assignments of a concurrently employed person by a grouping reason per infotype; the shared data is copied to each assignment instead of being stored once ([Data Sharing](http://help.sap.com/saphelp_470/helpdata/en/95/98e03c9c818f71e10000000a114084/content.htm)).
- **Workday** (partial) — personal information fields either have different values by country, one set per country of the person's positions, or the same values regardless of the country; the source shows the scope for personal information, not for compensation ([Personal Information Fields](https://doc.workday.com/admin-guide/en-us/human-capital-management/worker-information/contact-and-personal-information/personal-information/oyv1660778431617.html), [Setup Considerations: Personal Information by Country](https://doc.workday.com/admin-guide/en-us/human-capital-management/worker-information/contact-and-personal-information/personal-information/hon1620254226874.html)).

## Related Patterns

- **[Scope Ladder](ScopeLadder.md)** — the level of a value within one payroll; the value scope crosses payrolls.
- **[Addressable Value](AddressableValue.md)** — the division is part of the address of a division value.
- **[Layered Regulation](LayeredRegulation.md)** — country regulations on a shared base declare the global fields once.
