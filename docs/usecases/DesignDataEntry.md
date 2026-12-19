# Design the Data Entry

*Group:* Design · *Primary actor:* Payroll designer · *Skill:* [`payroll-patterns-data-entry`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-data-entry)

## Goal

Derive the data entry of a payroll from its regulations, so that it offers only the fields that apply and stores only valid input.

## Actors

| Actor | Role |
|:---|:---|
| Payroll designer | Primary — declares the fields, their conditions, validation and defaults |
| Payroll system | System — builds the form, validates and stores the input |
| Payroll administrator | Supporting — enters the data |

## Trigger

A payroll gets a new field, a new case or a new layer — a country, an industry, an employer.

## Preconditions

- The regulation layers of the payroll are composed.

## Postconditions

- **Success:** the form of every payroll follows its layers without a screen change; only available fields are offered and accepted; every stored change is valid, including the rules across fields.
- **Failure:** an invalid change, or a change of an unavailable case, is rejected at entry with its reason, and nothing of it is stored.

## Flow

```mermaid
flowchart TD
  T(["New field, case or layer"]) --> S1["1 · Declare the fields"]
  S1 --> S2["2 · Attach availability conditions"]
  S2 --> S3["3 · Declare the validation"]
  S3 --> S4["4 · Declare the derived defaults"]
  S4 --> S5["5 · Build the form"]
  S5 --> S6["6 · Enter the values"]
  S6 --> D6{"Several instances?"}
  D6 -- "yes (6a)" --> S6a["6a · Enter each instance in its slot"]
  D6 -- "no" --> D6b{"Default overridden?"}
  S6a --> D6b
  D6b -- "yes (6b)" --> S6b["6b · Mark the field as entered"]
  D6b -- "no" --> S7["7 · Validate and store the change"]
  S6b --> S7
  S7 --> D7{"Valid and available?"}
  D7 -- "no (7a)" --> E7a(["Change rejected"])
  D7 -- "yes" --> OK(["Valid change stored"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S2,S3,S4,S6,S6a actor
  class S5,S6b,S7 system
  class OK success
  class E7a failure
  click S1 href "#step-1" "Declare the fields in the regulations, with value type, choices and conditions."
  click S2 href "#step-2" "Attach to every case or field a condition over the values entered so far."
  click S3 href "#step-3" "Declare the validation of every case, including the rules across fields."
  click S4 href "#step-4" "Derive the default of a dependent field with a build rule."
  click S5 href "#step-5" "Compose the fields of the layers in level order into the form."
  click S6 href "#step-6" "Enter the values; the form grows as values are entered."
  click S6a href "#extensions" "Enter each concurrent instance of the same data in its own slot."
  click S6b href "#extensions" "An entered value marks the field as entered; its build rule no longer changes it."
  click S7 href "#step-7" "Validate the whole change before it is stored; a rejected change never reaches the store."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Declare the Fields { #step-1 }

**Payroll designer.** Declares the fields in the regulation layers, each with its value type, its choices and its conditions — not on a screen.

*Applies:* [Regulation-Driven Form](../patterns/RegulationDrivenForm.md), [Addressable Value](../patterns/AddressableValue.md) · *Prevents:* [Untyped EAV](../antipatterns/UntypedEav.md)

### 2. Attach Availability Conditions { #step-2 }

**Payroll designer.** Attaches to every case or field a condition over the values entered so far: a sequence, an exclusion or an inclusion.

*Applies:* [Progressive Availability](../patterns/ProgressiveAvailability.md)

### 3. Declare the Validation { #step-3 }

**Payroll designer.** Declares the validation of every case — field ranges, formats and the rules across fields — so that it runs before a change is stored.

*Applies:* [Validate at the Gate](../patterns/ValidateAtTheGate.md)

### 4. Declare the Derived Defaults { #step-4 }

**Payroll designer.** Declares a build rule for every dependent field; the rule derives its default from other values and runs again whenever an input changes.

*Applies:* [Derived Default](../patterns/DerivedDefault.md)

### 5. Build the Form { #step-5 }

**Payroll system.** Composes the fields of the layers in level order; a field of a higher level overrides the field of the same name. The form offers the available fields only.

*Applies:* [Regulation-Driven Form](../patterns/RegulationDrivenForm.md), [Progressive Availability](../patterns/ProgressiveAvailability.md)

### 6. Enter the Values { #step-6 }

**Payroll administrator.** Enters the values; the form grows as values are entered, and derived defaults follow their inputs.

*Applies:* [Progressive Availability](../patterns/ProgressiveAvailability.md), [Derived Default](../patterns/DerivedDefault.md)

### 7. Validate and Store the Change { #step-7 }

**Payroll system.** Validates the values of the change together before any of them is stored, and stores them as one case change with user, reason and recording time. The calculation does not repeat the validation.

*Applies:* [Validate at the Gate](../patterns/ValidateAtTheGate.md), [Case Change](../patterns/CaseChange.md) · *Prevents:* [Late Validation](../antipatterns/LateValidation.md)

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **6a** | The same data is entered several times — children, addresses, absences | Each instance is entered in its own slot ([Case Slot](../patterns/CaseSlot.md)). Continue with step 6b. |
| **6b** | The administrator overrides a derived default | The field is marked as entered, and its build rule no longer changes it ([Derived Default](../patterns/DerivedDefault.md)). Continue with step 7. |
| **7a** | A value is invalid, or the case is not available | The whole change is rejected with its reason and not stored; the administrator corrects it at the moment of entry. The use case ends in failure. |

## Verification

A test of this use case enters malformed input — a decimal comma, a unit suffix, text in a number field — and a change of an unavailable case, and asserts that each is rejected at entry and not stored; a second test changes an input of a derived default before and after the default was overridden ([Time-Pinned Test](../patterns/TimePinnedTest.md)).

## Skill

The agent skill [`payroll-patterns-data-entry`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-data-entry) walks the steps of this use case against a system or a new design: for each step it looks for the mechanism in code, schema and data, confirms it with the pattern page, and reports a missing step with the anti-pattern it lets through and the test that shows it.

## Related Use Cases

- [Combine Statutory, Company and Customer Rules](CombineRules.md) — composes the layers whose fields the form shows.
- [Correct a Closed Period](CorrectClosedPeriod.md) — records a correction through the same gate.
- [Model Values That Change Over Time](ModelChangingValues.md) — the time model of the stored values.
