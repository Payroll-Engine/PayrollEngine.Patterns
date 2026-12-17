---
status: classic
---

# Regulation-Driven Form

*Also known as:* Composed Entry Form · *Category:* Data Entry · *Maturity:* Proto-pattern

## Intent

Derive the data entry form of a payroll from the fields its regulation layers declare, instead of building a screen per country and employer.

## Context

A payroll provider serves employers in several countries and industries. Each country regulation declares its fields, an industry regulation adds its own, an employer adds a few more. The fields change with every regulation release.

## Problem

How does the entry form of each payroll show exactly the fields its rules need?

## Forces

- A screen per country and employer multiplies with the customers; every regulation change is a screen change.
- A field the rules need but the screen does not show is never entered; the calculation reads a default.
- A field the screen shows but the rules do not need is entered for nothing.
- Higher layers must be able to adjust a field of a lower layer — its choices, its type, its label.

## Solution

Let the regulations declare the fields, with value type, choices and conditions. To build the form of a payroll, compose the fields of its layers in level order; a field of a higher level overrides the field of the same name. The form is a projection of the composed regulation: a field added to a layer appears in every payroll that contains the layer, without a screen change.

## Structure

```mermaid
classDiagram
  class FieldDefinition {
    +Name
    +Type
  }
  class Layer {
    +Name
    +Level
    +Fields
  }
  class FormBuilder {
    +Build(layers) FieldDefinition[]
  }
  Layer o-- "*" FieldDefinition
  FormBuilder ..> Layer : composes by level
```

## Participants

- **FieldDefinition** (`CaseField`)
    - a field declared by a layer, with its value type or choices
- **Layer** (`Regulation`)
    - a rule set contributing field definitions on its level
- **FormBuilder** (`CaseFormBuilder`)
    - composes the form from the layers; a higher level overrides a field of the same name

## Structural code

The structural code composes two forms from three layers. P1 combines L1 and L2; P2 combines L1 and L3, where L3 overrides field B as a choice and adds D. When L2 adds field E, the composed form of P1 shows it; a screen built by hand for P1 does not.

```csharp
--8<-- "Patterns.Examples/RegulationDrivenForm/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RegulationDrivenForm/Structural.output.txt"
```

## Real-world code

The real-world code builds the employee entry form of three payrolls. Acme combines the country regulation XX, the industry regulation XX.Retail and its own XX.Retail.Acme; Globex uses XX alone; Initech uses the regulation of country YY. Each form shows exactly the fields of its layers. When XX.Retail adds NightHours, the Acme form shows the field at the level of its regulation; the entry screen built by hand for Acme misses it.

```csharp
--8<-- "Patterns.Examples/RegulationDrivenForm/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RegulationDrivenForm/RealWorld.output.txt"
```

## Consequences

**Benefits**

- One form engine serves every country, industry and employer.
- The form and the rules cannot diverge; a regulation release updates both.
- Layers adjust fields of lower layers without copying them.

**Liabilities**

- The form layout follows the field declarations; a hand-tuned screen design is not possible without layout hints in the regulation.
- Regulations must carry presentation metadata — labels, localizations, choices — in addition to the rules.
- A form engine is a substantial component; for a single country with one employer, a hand-built screen is cheaper.

## Known Uses

- **Payroll Engine** — the values of all payroll layers are merged into a single composed object, including localizations, attributes, case slots, lookups and actions ([Payroll Layers](https://payrollengine.org/Concepts/PayrollModel/#payroll-layers)); case fields are local, derived from a base case or included from reference cases ([Case Fields](https://payrollengine.org/Concepts/CaseModel/#case-fields)); case scripts build the case and re-evaluate it whenever data changes ([Case Scripting](https://payrollengine.org/Roles/Regulator/Automation/#case-scripting)).
- **Oracle Fusion Cloud HCM** (partial) — an element entry offers the input values declared on the element, some created automatically by the country extension, and the calculation cards vary by country; a form composed from regulation layers is not documented, and some countries use a page layout specific to the country ([Payroll Element Input Values](https://docs.oracle.com/en/cloud/saas/human-resources/faucf/payroll-element-input-values.html), [How Entries of Personal Calculation Cards Fit Together](https://docs.oracle.com/en/cloud/saas/human-resources/faagp/how-entries-of-personal-calculation-cards-fit-together.html)).

## Related Patterns

- **Model-Driven UI** — the classic approach; here the model is the composed regulation.
- **[Layered Regulation](LayeredRegulation.md)** — the layers the form is composed from.
- **[Progressive Availability](ProgressiveAvailability.md)** — decides which fields of the form are offered.
- **[Validate at the Gate](ValidateAtTheGate.md)** — checks what the form submits before it is stored.
- **[Derived Default](DerivedDefault.md)** — fills the dependent fields of the form from the values entered.
- **[Case Slot](CaseSlot.md)** — offers several instances of a case in the form.
