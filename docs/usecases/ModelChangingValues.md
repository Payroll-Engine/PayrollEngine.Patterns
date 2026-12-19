# Model Values That Change Over Time

*Group:* Design · *Primary actor:* Payroll designer · *Skill:* [`payroll-patterns-time`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-time)

## Goal

Model the values of a payroll so that every value keeps when it applies and when it became known, and every calculation can run under any knowledge state.

## Actors

| Actor | Role |
|:---|:---|
| Payroll designer | Primary — declares the fields, their validity and their time types |
| Payroll system | System — stores the values and resolves them for a calculation |

## Trigger

A payroll gets a new field, a new table or a new kind of data.

## Preconditions

- The fields of the payroll are declared in its rules, not in the database schema.

## Postconditions

- **Success:** every value is stored with its own recording time and valid time and is never overwritten; every field declares how it fills a period; a calculation for a given period and evaluation time gives the same result on every run.
- **Failure:** a field whose kind of validity or time type is undecided is not added to the rules.

## Flow

```mermaid
flowchart TD
  T(["New field or table"]) --> S1["1 · Make the single value the unit"]
  S1 --> D1{"Several instances at a time?"}
  D1 -- "yes (1a)" --> S1a["1a · Give each instance a slot"]
  D1 -- "no" --> S2["2 · Record every value as an event"]
  S1a --> S2
  S2 --> S3["3 · Choose the kind of validity"]
  S3 --> D3{"Kind decided?"}
  D3 -- "no (3a)" --> E3a(["Field not added"])
  D3 -- "yes" --> S4["4 · Declare the time type"]
  S4 --> D4{"Combined with another changing value?"}
  D4 -- "yes (4a)" --> S4a["4a · Split the period at every change"]
  D4 -- "no" --> S5["5 · Give temporary values their end"]
  S4a --> S5
  S5 --> S6["6 · Declare the period assignment"]
  S6 --> S7["7 · Resolve under an evaluation point"]
  S7 --> OK(["Values answerable at any time"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S1a,S3,S4,S5,S6 actor
  class S2,S4a,S7 system
  class OK success
  class E3a failure
  click S1 href "#step-1" "Make the single typed value, not the record, the unit of storage, addressed by scope, field and slot."
  click S1a href "#extensions" "Give each concurrent instance of the same data a named slot."
  click S2 href "#step-2" "Store every value as an event with recording time and valid time, append-only."
  click S3 href "#step-3" "Rule sets and tables replace each other whole; lifecycle data start, end and overlap per field."
  click S4 href "#step-4" "Declare per field how its values fill a period."
  click S4a href "#extensions" "Split the period at every change of either operand and apply the operator per segment."
  click S5 href "#step-5" "Give a temporary value its end date when it is recorded."
  click S6 href "#step-6" "Declare which date of a period assigns it to its cycle and its rule version."
  click S7 href "#step-7" "Resolve every value under the knowledge and the applicability filter."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Make the Single Value the Unit { #step-1 }

**Payroll designer.** Makes the single typed value the unit of storage and change, addressed by scope, field and an optional slot. A record is a projection assembled when a consumer asks for it.

*Applies:* [Addressable Value](../patterns/AddressableValue.md) · *Prevents:* [Untyped EAV](../antipatterns/UntypedEav.md), [Wide Effective-Dated Row](../antipatterns/WideEffectiveDatedRow.md)

### 2. Record Every Value as an Event { #step-2 }

**Payroll system.** Stores every value as an event with its recording time and its valid time, in an append-only log. A correction is a new entry with the same valid time and a later recording time.

*Applies:* [Tritemporal Event Sourcing](../patterns/TritemporalEventSourcing.md), [Supplement, Never Edit](../patterns/SupplementNeverEdit.md) · *Prevents:* [Delete as Undo](../antipatterns/DeleteAsUndo.md)

### 3. Choose the Kind of Validity { #step-3 }

**Payroll designer.** Decides for every kind of data how it is valid: rule sets and tables are versions that replace each other whole, lifecycle data are field values that start, end and overlap.

*Applies:* [Stepped vs. Continuous Validity](../patterns/SteppedVsContinuousValidity.md)

### 4. Declare the Time Type { #step-4 }

**Payroll designer.** Declares per field how its values fill a period — timeless, a moment aggregated per period, held from its start, or distributed over the calendar and prorated by days.

*Applies:* [Temporal Value Semantics](../patterns/TemporalValueSemantics.md) · *Prevents:* [Double Proration](../antipatterns/DoubleProration.md)

### 5. Give Temporary Values Their End { #step-5 }

**Payroll designer.** Lets a temporary value — an allowance for some months, an absence — carry its end date when it is recorded, so that it expires by itself.

*Applies:* [Self-Expiring Value](../patterns/SelfExpiringValue.md)

### 6. Declare the Period Assignment { #step-6 }

**Payroll designer.** Declares once per calendar whether the pay date or the period end assigns a period to its cycle and to the version of its rules.

*Applies:* [Period Assignment](../patterns/PeriodAssignment.md)

### 7. Resolve Under an Evaluation Point { #step-7 }

**Payroll system.** Resolves every value a rule reads under two filters: recorded at or before the evaluation point, and valid for the queried period. Among the remaining values the most recently recorded one wins.

*Applies:* [Evaluation Point](../patterns/EvaluationPoint.md), [Applicability vs. Knowledge](../patterns/ApplicabilityVsKnowledge.md)

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **1a** | The same data occurs several times at once — children, addresses, absences | Each instance gets a named slot that becomes part of the address of its values ([Case Slot](../patterns/CaseSlot.md)). Continue with step 2. |
| **3a** | The kind of validity or the time type cannot be decided yet | The field is not added to the rules. The use case ends in failure. |
| **4a** | Two values that change within a period are combined in a formula | The period is split at every change of either operand, and the operator applies per segment ([Segment-Preserving Arithmetic](../patterns/SegmentPreservingArithmetic.md)). Continue with step 5. |

## Verification

A test of this use case records a scheduled change first and an earlier, independent change of another field afterwards, and asserts both in the later period; it calculates the same period under two evaluation times and asserts both results ([Time-Pinned Test](../patterns/TimePinnedTest.md)). The expected values of a partial period are derived by hand with one day ratio ([External Oracle](../patterns/ExternalOracle.md)).

## Skill

The agent skill [`payroll-patterns-time`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-time) walks the steps of this use case against a system or a new design: for each step it looks for the mechanism in code, schema and data, confirms it with the pattern page, and reports a missing step with the anti-pattern it lets through and the test that shows it.

## Related Use Cases

- [Correct a Closed Period](CorrectClosedPeriod.md) — uses the recording time and the valid time of a correction.
- [Audit a Past Payslip](AuditPastPayslip.md) — resolves the values under a past evaluation time.
- [Simulate a Forecast](SimulateForecast.md) — resolves the values under a future evaluation time.
