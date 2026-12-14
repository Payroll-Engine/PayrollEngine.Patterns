---
status: classic
---

# Derived Default

*Also known as:* Smart Default, Case Build · *Category:* Data Entry · *Maturity:* Proto-pattern

## Intent

Derive the default of a dependent field from other values with a build rule, rebuild it on every change, and keep a value the user has entered.

## Context

Many fields depend on others: the vacation days on the working days per week, the tax region on the address, the contribution group on the employment type. The user enters the leading values; the dependent values follow them in most cases, but not in all.

## Problem

How are dependent fields filled consistently without taking the decision away from the user?

## Forces

- Entering dependent values by hand duplicates work and produces inconsistencies.
- A default copied once, when the case is created, goes stale when the leading value changes.
- Some employees have an individual agreement; an entered value must not be overwritten by the rule.
- Dependencies cross cases: the tax residence follows the private address.

## Solution

Declare a build rule for every dependent field. The rule runs whenever an input changes and sets the field as derived. A value entered by the user marks the field as entered; the rule no longer touches it. Across cases, a relation transfers values from the source case to the target case under the same rule: derived values follow, entered values stay.

## Structure

```mermaid
classDiagram
  class BuildRule {
    +Target
    +Derive(form) value
  }
  class Form {
    +Enter(field, value)
    +Derive(field, value)
    +Source(field) string
  }
  class Relation {
    +Build(source, target)
  }
  Form o-- "*" BuildRule
  Relation ..> Form : transfers values
```

## Participants

- **BuildRule** (`CaseBuildRule`)
    - derives the default of a target field from other fields
- **Form** (`CaseForm`)
    - the case being entered; entered values win, derived values are rebuilt on every change
- **Relation** (`CaseRelation`)
    - transfers a value from a source case to a target case

## Structural code

The structural code derives B as twice A. B follows A from 5 to 7; once B is entered as 12, a change of A no longer touches it. A relation transfers A from form S to form T. A default copied once stays at 10 when A changes to 7.

```csharp
--8<-- "Patterns.Examples/DerivedDefault/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DerivedDefault/Structural.output.txt"
```

## Real-world code

The real-world code derives the vacation days as five weeks of the working days per week — illustrative, not statutory. Four working days yield 20 days; an individual agreement of 22 days is kept when the working days change again. A case relation transfers the region of the private address to the tax residence and follows the move to South. A default copied once at creation keeps 25 days for a four-day week.

```csharp
--8<-- "Patterns.Examples/DerivedDefault/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DerivedDefault/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Dependent values are consistent with their leading values without manual work.
- Individual agreements survive changes of the leading values.
- The derivation is a rule of the regulation and applies to every channel.

**Liabilities**

- The distinction between derived and entered values must be visible to the user; otherwise an entered value looks like a stale default.
- Returning an entered field to derivation needs an explicit action.
- Rules that derive from each other must not form a cycle.

## Known Uses

- **Payroll Engine** — case scripts build the case (`Case Build`, `Case Relation Build`); the case is built initially and re-evaluated whenever data changes ([Case Scripting](https://payrollengine.org/Roles/Regulator/Automation/#case-scripting)). Case relations define the availability and value transfer between two cases ([Case Fields](https://payrollengine.org/Concepts/CaseModel/#case-fields)); no-code build actions adjust the entered value, for example by clamping it to a range ([Case Actions](https://payrollengine.org/Roles/Regulator/Automation/#case-actions-no-code)).

## Related Patterns

- **Smart Defaults** — the interaction design principle; here the defaults are rules of the regulation.
- **[Regulation-Driven Form](RegulationDrivenForm.md)** — the form whose dependent fields the build rules fill.
- **[Progressive Availability](ProgressiveAvailability.md)** — case relations carry availability along the same dependencies.
- **[Validate at the Gate](ValidateAtTheGate.md)** — a derived value passes the same validation as an entered one.
