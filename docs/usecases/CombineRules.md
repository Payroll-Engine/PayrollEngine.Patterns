# Combine Statutory, Company and Customer Rules

*Group:* Design · *Primary actor:* Payroll designer · *Skill:* [`payroll-patterns-composition`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-composition)

## Goal

Compose a payroll from the rules of law, industry, provider and employer, so that every owner changes its own rules on its own schedule and no statutory rule is copied.

## Actors

| Actor | Role |
|:---|:---|
| Payroll designer | Primary — builds the layers and decides where a rule belongs |
| Payroll system | System — composes the layers of every payroll |
| Rule owners | Supporting — law and industry through their provider, the provider, the employer; each owns its rules |

## Trigger

A payroll needs the rules of several owners, or a new owner — an employer, an industry agreement — joins an existing payroll.

## Preconditions

- The owners are known, and for every rule it is known who owns it.

## Postconditions

- **Success:** the payroll is composed of layers, one per owner; every owner changes only its own layer; a statutory change is made once and reaches every payroll that contains its layer.
- **Failure:** a rule without a fitting layer or extension point is not added by a copy of a lower layer; the missing extension point is named.

## Flow

```mermaid
flowchart TD
  T(["Rules of several owners"]) --> S1["1 · Assign the owners to layers"]
  S1 --> S2["2 · Separate rules from values"]
  S2 --> S3["3 · Reserve the extension points"]
  S3 --> S4["4 · Declare the level of every field"]
  S4 --> S5["5 · Extend or override in the higher layer"]
  S5 --> D5{"Extension point exists?"}
  D5 -- "no (5a)" --> E5a(["Extension point requested"])
  D5 -- "yes" --> D6{"Base owned by another tenant?"}
  D6 -- "yes" --> S6["6 · Share the base regulation"]
  D6 -- "no (6a)" --> S7["7 · Compose the payroll"]
  S6 --> S7
  S7 --> OK(["Payroll composed"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S2,S3,S4,S5,S6 actor
  class S7 system
  class OK success
  class E5a failure
  click S1 href "#step-1" "Give every owner a layer with a level, from the law at the bottom to the employer at the top."
  click S2 href "#step-2" "Put the logic into rule regulations and the statutory values into data regulations."
  click S3 href "#step-3" "Reserve extension points in the base with a fixed position, fixed collectors and the value zero."
  click S4 href "#step-4" "Declare for every field the one level on which its value lives."
  click S5 href "#step-5" "Add objects with a new key, or replace an object of a lower layer by its override key."
  click S6 href "#step-6" "Authorize the consumer to use the base regulation instead of copying it."
  click S7 href "#step-7" "Compose the layers of every payroll top-down by their override keys."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Assign the Owners to Layers { #step-1 }

**Payroll designer.** Gives every owner a layer with a level — the law at the bottom, then industry, provider and employer. No layer is modified by the layers above it.

*Applies:* [Layered Regulation](../patterns/LayeredRegulation.md)

### 2. Separate Rules from Values { #step-2 }

**Payroll designer.** Puts the calculation logic into a rule regulation that reads every parameter by key, and the statutory values into a data regulation whose releases carry a valid-from date.

*Applies:* [Rules/Data Separation](../patterns/RulesDataSeparation.md)

### 3. Reserve the Extension Points { #step-3 }

**Payroll designer.** Defines in the base regulation every place where an employer may add a calculation: a wage type with its number, its collectors and its tags, returning zero, documented as a stub.

*Applies:* [Stub Wage Type](../patterns/StubWageType.md)

### 4. Declare the Level of Every Field { #step-4 }

**Payroll designer.** Declares for every field the one level on which its value lives — global, national, company or employee — as high as the value is uniform.

*Applies:* [Scope Ladder](../patterns/ScopeLadder.md)

### 5. Extend or Override in the Higher Layer { #step-5 }

**Payroll designer.** Adds objects with a key that exists in no lower layer, or replaces an object of a lower layer by its override key — a stub by its number. A rule that returns no value delegates to the layer below.

*Applies:* [Layered Regulation](../patterns/LayeredRegulation.md), [Stub Wage Type](../patterns/StubWageType.md)

### 6. Share the Base Regulation { #step-6 }

**Payroll designer.** The provider marks the base regulation as shareable and authorizes the consumer tenant to use it. The consumer references it as a layer; it is read from the provider, never copied.

*Applies:* [Regulation Share](../patterns/RegulationShare.md)

### 7. Compose the Payroll { #step-7 }

**Payroll system.** Composes the layers of every payroll top-down by their override keys. The data entry form follows from the same composition.

*Applies:* [Layered Regulation](../patterns/LayeredRegulation.md), [Regulation-Driven Form](../patterns/RegulationDrivenForm.md)

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **5a** | The employer needs a calculation at a position the base did not reserve | The extension point is requested from the owner of the base, who adds a stub in a new version; the base rule is not copied into the employer layer. The use case ends in failure until the stub is released. |
| **6a** | The base regulation belongs to the same tenant | No share is needed. Continue with step 7. |

## Verification

A test of this use case calculates a payroll with and without the employer layer: without an override the stub contributes nothing and the payslip stays correct. A second test releases a new statutory value with a later valid-from date and asserts that the later period changes while an earlier period still reads the earlier release ([Time-Pinned Test](../patterns/TimePinnedTest.md), [External Oracle](../patterns/ExternalOracle.md)).

## Skill

The agent skill [`payroll-patterns-composition`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-composition) walks the steps of this use case against a system or a new design: for each step it looks for the mechanism in code, schema and data, confirms it with the pattern page, and reports a missing step with the consequence it has and the test that shows it.

## Related Use Cases

- [Design the Data Entry](DesignDataEntry.md) — derives the form from the composed layers.
- [Keep Statutory Values Current](KeepStatutoryValuesCurrent.md) — maintains the data regulations of step 2.
- [Structure the Calculation of a Period](StructurePeriodCalculation.md) — orders the wage types the layers contribute.
