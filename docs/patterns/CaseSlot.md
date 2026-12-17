---
status: payroll
---

# Case Slot

*Also known as:* Named Instance · *Category:* Data Entry · *Maturity:* Proto-pattern

## Intent

Give each concurrent instance of the same data — each child, each address, each absence — a named slot that becomes part of the value's address, so that instances never replace each other.

## Context

Some data occurs several times at once: several children, several addresses, several concurrent absences. The fields of each instance are the same.

## Problem

How can the same field hold several values at the same time?

## Forces

- A field holds one value per point in time; a second value replaces the first.
- Defining a field per instance (`Child1BirthDate`, `Child2BirthDate`) fixes the number of instances and duplicates rules.
- Rules must iterate the instances: count the eligible children, sum the absences.
- Each instance has its own history.

## Solution

Extend the address of a value by a slot name. Values of the same field in different slots belong to different value lines with independent histories; values in the same slot follow the usual resolution. The fields are defined once; a rule lists the slots of a field and evaluates each.

## Structure

```mermaid
classDiagram
  class Address {
    +Field
    +Slot
  }
  class ValueStore {
    +Set(address, value)
    +Get(address) string
    +Slots(field) Address[]
  }
  ValueStore o-- "*" Address
```

## Participants

- **Address** (`CaseValueAddress`)
    - field and optional slot name; the slot is part of the identity
- **ValueStore** (`CaseValueStore`)
    - one value line per address; lists the slots of a field

## Structural code

The structural code records two values of `X`. Without slots the second replaces the first; with the slots `s1` and `s2` both remain and are listed as two addresses.

```csharp
--8<-- "Patterns.Examples/CaseSlot/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/CaseSlot/Structural.output.txt"
```

## Real-world code

The real-world code pays a child allowance of 200 per child below the age of 18; amount and age limit are illustrative, not statutory. Without slots the three birth dates replace each other and one child is counted. With a slot per child, the rule iterates the slots: in April 2026 Anna has turned 18, Ben and Clara are eligible, and the allowance is 400.

```csharp
--8<-- "Patterns.Examples/CaseSlot/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/CaseSlot/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Any number of instances with one field definition.
- Each instance has its own history, cancellation and validity.
- Rules iterate instances instead of numbered fields.

**Liabilities**

- Slot names need a convention; a renamed slot starts a new value line.
- Entry forms must let users create, name and select slots.

## Known Uses

- **Payroll Engine** — multiple records of a case, such as children or addresses, are stored in case slots with unique names; the same case structure is reused for each record ([Case Slots](https://payrollengine.org/Concepts/CaseModel/#case-slots)).
- **SAP ERP HCM** — the object identification splits an infotype subtype into individual objects with a separate history each, for example one history per child in Family Member/Dependents (infotype 0021) ([Object Identification](https://help.sap.com/docs/help/a353317f4d7147f48c04361df8384d62/eb36e153a217424de10000000a174cb4.html)).
- **Oracle Fusion Cloud HCM** (partial) — an element can allow multiple entries in the same period, and a deduction reference keeps a separate balance per reference number; the reference addresses balances rather than the entered values, and rules that list the instances are not documented ([Enable Automatic, Multiple, or Additional Standard Element Entries Options](https://docs.oracle.com/en/cloud/saas/human-resources/faigp/enable-automatic-multiple-or-additional-element-entries-options.html), [Overview of Deduction Reference](https://docs.oracle.com/en/cloud/saas/human-resources/faigp/overview-of-deduction-reference.html)).
- **Workday** (partial) — a custom object can allow multiple instances per business object, and a custom field can serve as reference ID; the instances have no history of their own — all custom objects of a business object share one effective-dated snapshot ([Create and Edit Custom Object Definitions](https://doc.workday.com/admin-guide/en-us/manage-workday/tenant-configuration/custom-objects-and-labels/dan1370797402608.html), [Concept: Updating Effective-Dated Custom Object Data](https://doc.workday.com/admin-guide/en-us/manage-workday/tenant-configuration/custom-objects-and-labels/dan1370796495420.html)).

## Related Patterns

- **[Addressable Value](AddressableValue.md)** — the slot is part of the address.
- **[Regulation-Driven Form](RegulationDrivenForm.md)** — offers the slots in the entry form.
- Fowler: Temporal Property (one per slot).
