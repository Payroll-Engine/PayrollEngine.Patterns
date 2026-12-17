---
status: payroll
---

# Layered Regulation

*Also known as:* Regulation Inheritance, Payroll Layers · *Category:* Structural · *Maturity:* Proto-pattern

## Intent

Compose a payroll from stacked regulation layers — law, industry, provider, employer — where a higher layer adds objects or replaces an object of a lower layer by its override key, and a rule that has nothing to say delegates to the layer below.

## Context

A payslip combines rules with different owners and different release cycles: the legislator changes the tax law, an industry agreement defines allowances, a provider adds its products, an employer has its own policies. The same country rules serve hundreds of employers, each with a few deviations.

## Problem

How can rules of several owners be combined into one payroll so that each owner changes its part without touching the others?

## Forces

- The statutory part must be maintained once, not once per employer.
- An employer deviates in a few rules only, and sometimes only for some employees.
- A copy of the country rules per employer diverges with the first legal change.
- Conditional branches for every employer inside the country rules make the country rules unmaintainable.

## Solution

Give every owner a layer with a level. Each object carries an override key — for a wage type, its number. The payroll composes the layers top-down: an object whose key exists in no lower layer extends the payroll; an object whose key exists below replaces the lower one. A rule that returns no value delegates to the next lower layer with the same key, so a higher layer can deviate for some cases and leave the rest to the layer below. No layer is modified by the layers above it.

## Structure

```mermaid
classDiagram
  class Payroll {
    +Keys
    +Evaluate(key, context) value, source
  }
  class Layer {
    +Name
    +Level
    +Rules
  }
  class Rule {
    <<function>>
    +Evaluate(context) value or null
  }
  Payroll o-- "*" Layer
  Layer o-- "*" Rule : by override key
```

## Participants

- **Layer** (`Regulation`)
    - the rules of one owner, on one level
- **Rule** (`WageType`)
    - identified by its override key; returns a value, or null to delegate to the layer below
- **Payroll** (`Payroll`)
    - composes the layers top-down by level and resolves each key to the highest layer with a value

## Structural code

The structural code stacks three layers. Base defines A and B, Middle adds C, Top replaces B for variant x only and returns null otherwise. For variant x, B comes from Top; for variant y, the Top rule delegates and B comes from Base.

```csharp
--8<-- "Patterns.Examples/LayeredRegulation/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/LayeredRegulation/Structural.output.txt"
```

## Real-world code

The real-world code composes a country regulation (base salary, income tax, net salary), an industry regulation for retail (a Sunday allowance of 50% of the hourly rate) and the regulation of the employer Acme, which pays 75% to full-time employees and returns null for everybody else. The rates are illustrative, not statutory. The full-time employee receives the employer's allowance, the part-time employee the industry allowance; the country wage types read the result without knowing which layer produced it.

```csharp
--8<-- "Patterns.Examples/LayeredRegulation/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/LayeredRegulation/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Each owner maintains and releases its own layer; a legal change reaches every employer through one layer.
- Deviations are explicit objects in the employer layer, not branches in the country rules.
- Delegation by null keeps a partial deviation small: the employer rule handles its cases only.

**Liabilities**

- The effective rule is visible only in the composed payroll; tooling must show which layer an object comes from.
- An override replaces the whole lower rule; a change in the lower rule does not reach the override automatically.
- Override keys are a contract: renumbering a wage type in a lower layer breaks every override above it.

## Known Uses

- **Payroll Engine** — a payroll combines regulations on payroll layers, ordered by level and priority; objects of lower layers are overridden by their override key, the wage type number for wage types ([Payroll Layers](https://payrollengine.org/Concepts/PayrollModel/#payroll-layers), [Regulation Inheritance](https://payrollengine.org/Concepts/Regulations/#regulation-inheritance)). When a scripting function returns `null`, processing is delegated to the underlying regulation ([Payroll Scripting](https://payrollengine.org/Concepts/PayrollModel/#payroll-scripting)).
- **SAP ERP HCM** (partial) — a changed standard schema is stored as a customer schema of the same name, which replaces the standard schema in the customer client while SAP keeps updating the standard with releases; only two fixed layers exist, and the override is a full copy ([Copying Schemas](https://learning.sap.com/courses/payroll-configuration-in-sap-hcm-for-s-4hana/copying-schemas_e6579f29-f4f6-4274-bb93-c265abbbbe43)).

## Related Patterns

- **[Stub Wage Type](StubWageType.md)** — a lower layer reserves an override point on purpose.
- **[Rules/Data Separation](RulesDataSeparation.md)** — the data regulation is a layer of its own.
- **[Regulation Share](RegulationShare.md)** — a shared regulation is used as a layer by other tenants.
- **[Regulation-Driven Form](RegulationDrivenForm.md)** — the entry form is derived from the same composition.
- GoF: Decorator, Chain of Responsibility.
