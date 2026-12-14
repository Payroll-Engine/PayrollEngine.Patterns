---
status: novel
---

# Addressable Value

*Also known as:* Field-Level Fact, Schema-Governed EAV · *Category:* Data Foundation · *Maturity:* Proto-pattern

## Intent

Make the single typed value — not the record — the unit of storage and change, addressed by scope, field and slot, so that every attribute keeps its own timeline.

## Context

Payroll data about an employee or an employer consists of dozens of attributes — salary, working time, tax class, address, children — each changing on its own schedule. The set of attributes differs by country, collective agreement and employer.

## Problem

What is the unit of storage and change: the record or the single value?

## Forces

- Attributes have independent lifecycles; a raise and an address change share no date.
- Record-level effective dating copies every unchanged attribute into each new row version and couples the timelines of unrelated attributes.
- The attribute set grows with every country, collective agreement and employer; a database migration per tenant is not acceptable.
- Untyped key-value storage loses types, validation and time — and with them correctness.
- Consumers — forms, reports, payslips — still think in records.

## Solution

Make the single value the unit of storage and change. Every value is **addressable** by scope (for example tenant, division or employee), field and an optional slot, and carries its own coordinates: recording time, valid-from date with an optional end, and value type.

The **schema** — which fields exist, their value type and validation — lives in the rule set, not in the database, and is extended by adding definitions, not by migrating tables. Every value is validated against the schema before it is stored.

A record is never stored. It is a **projection**: the values of one scope that are valid on a date, assembled when a consumer asks for them.

## Structure

```mermaid
classDiagram
  class Address {
    +Scope
    +Field
    +Slot
  }
  class Value {
    +Address
    +Content
    +Recorded
    +ValidFrom
  }
  class Schema {
    +Fields
    +Define(field, type)
    +Validate(value)
  }
  class ValueStore {
    +Values
    +TryAppend(value)
  }
  class Projection {
    +Record(scope, date)
  }
  Value --> Address
  ValueStore o-- "*" Value
  ValueStore --> Schema
  Projection --> ValueStore
  Projection --> Schema
```

## Participants

- **Address** (`CaseValueAddress`)
    - identifies a value: scope, field and optional slot
- **Value** (`CaseValue`)
    - one typed value with its recording time and valid-from date; never modified
- **Schema** (`CaseFieldSchema`)
    - defines the fields and their value types; extended without touching stored values
- **ValueStore** (`CaseValueStore`)
    - append-only store; accepts only values that pass the schema
- **Projection** (`EmployeeRecordProjection`)
    - assembles a record from the values of one scope valid on a date

## Structural code

The structural code stores five values of scope `S1`. Field `A` changes on day 3 without copying `B`; a second value of `B` lives in slot `2`. A value of the undefined field `C` is rejected, accepted after the schema defines `C`, and appears in the next record — the stored values are untouched. Three records are projected from five stored values.

```csharp
--8<-- "Patterns.Examples/AddressableValue/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/AddressableValue/Structural.output.txt"
```

## Real-world code

The real-world code builds the history of one employee from single case values: the hire with salary, working time, city and a first child; a reduction of the working time from mid-February; a move in March; a second child in slot `2`; and a company car price, a case field that an employer layer adds without any migration. A working time entered as text is rejected by the schema. Each employee record is a projection; no value is copied to represent another value's change.

For brevity a projection includes every value recorded so far; restricting it to an earlier knowledge state is the subject of Evaluation Point.

```csharp
--8<-- "Patterns.Examples/AddressableValue/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/AddressableValue/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Independent lifecycles: every value can be segmented, corrected and audited on its own.
- New fields per country or employer arrive with a rule set layer, without a database migration.
- The schema keeps types and validation, which untyped key-value storage loses.

**Liabilities**

- Reading a record requires a projection, which costs query effort and indexing.
- The store does not enforce cross-field consistency; it must be validated at entry (Validate at the Gate).
- Without schema discipline the model degrades into untyped entity-attribute-value storage.

## Known Uses

- **Payroll Engine** — a case value is addressed by scope, case field and case slot and carries its own start and end; case fields are defined by the regulations and extended by higher layers ([Case Model](https://payrollengine.org/Concepts/CaseModel/)).
- **Partial:** Datomic stores facts at attribute granularity with transaction time, but without valid time. Entity-attribute-value designs store attribute-level values without a governing schema and without time.

## Related Patterns

- **[Case Change](CaseChange.md)** — the partner pattern: every value enters the store through a change set.
- **[Tritemporal Event Sourcing](TritemporalEventSourcing.md)** — builds on addressable values as its unit of time.
- **[Case Slot](CaseSlot.md)**, **[Stepped vs. Continuous Validity](SteppedVsContinuousValidity.md)**, **[Temporal Value Semantics](TemporalValueSemantics.md)** — depend on the value-level address and timeline.
- **[Scope Ladder](ScopeLadder.md)** — declares the level on which the scope of the address lies.
- **[Validate at the Gate](ValidateAtTheGate.md)** — required, because the store cannot check consistency across fields.
- Fowler: *Temporal Property* (per property) as opposed to *Temporal Object* (per object).
- **[Untyped EAV](../antipatterns/UntypedEav.md)** (anti-pattern) — values stored as text without schema and valid time.
- **[Wide Effective-Dated Row](../antipatterns/WideEffectiveDatedRow.md)** (anti-pattern) — one valid time per record instead of per value.
