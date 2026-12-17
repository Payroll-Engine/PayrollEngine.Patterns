---
status: classic
---

# Case Change

*Also known as:* Change Set, Business Transaction Record · *Category:* Data Foundation · *Maturity:* Proto-pattern

## Intent

Let every value enter the store through a change set that records who entered which values together and why, and undo a change by a compensating change instead of a deletion.

## Context

Values are entered in business transactions: a hire enters a dozen fields at once, a raise one, a correction two. Auditors ask who changed what, when and why; users make mistakes and need to undo them.

## Problem

How is the history of addressable values kept meaningful and correctable without ever modifying a value?

## Forces

- A single value knows when it was recorded, but not why, by whom, or together with which other values.
- Values entered together must be validated together and stand or fall together.
- Mistakes must be undoable — but deleting destroys the audit trail and breaks the reproducibility of earlier results.
- Undo means different things per value: restore the previous salary, reset a flag, offset a paid bonus.

## Solution

Record every entry as a **case change**: a change set that groups the values entered together and carries the transaction context — user, reason and recording time. Values enter the store only through a case change, and the values of one change are validated together: if one is invalid, none is stored.

A **cancellation** is itself a new case change. It references the cancelled change and adds one compensating value per cancelled value; a **cancellation strategy** per field decides the compensating value. A cancellation cannot be cancelled itself. The cancelled change is marked as cancelled — the only update in the log — and its values stay in the store.

A compensating value becomes visible when the cancellation is recorded, but it takes the **position** of the value it compensates in the history. Changes recorded between the cancelled change and the cancellation therefore keep their effect: cancelling a wrong raise from April must not undo a correct raise from June.

The change history is the sequence of case changes; the current state is derived from it.

## Structure

```mermaid
classDiagram
  class Value {
    +Key
    +Amount
    +ValidFrom
  }
  class ChangeSet {
    +Id
    +Recorded
    +Values
    +Cancels
    +CancelledBy
    +Position
    +MarkCancelled(cancellation)
  }
  class ChangeLog {
    +Changes
    +Submit(author, reason, recorded, values)
    +Cancel(change, author, reason, recorded)
    +Resolve(key, date)
  }
  class CancellationStrategy {
    <<interface>>
    +Compensate(cancelled, previous) Value
  }
  class RestorePrevious
  class Reset
  ChangeLog o-- "*" ChangeSet
  ChangeSet o-- "*" Value
  ChangeSet --> ChangeSet : cancels
  ChangeLog --> CancellationStrategy
  CancellationStrategy <|.. RestorePrevious
  CancellationStrategy <|.. Reset
```

## Participants

- **Value** (`CaseValue`)
    - a value with its valid-from date; never modified
- **ChangeSet** (`CaseChange`)
    - the values entered together, with author, reason and recording time; a cancellation references the change it cancels
- **ChangeLog** (`CaseChangeLog`)
    - the only entry point for values; validates a change set as a whole, creates cancellations and derives the state from the history
- **CancellationStrategy** (`ICancellationStrategy`)
    - decides the compensating value for a cancelled value
- **ConcreteStrategy** (`RestorePrevious`, `Invert`)
    - restores the value valid before the cancelled change, resets it, or offsets it

## Structural code

The structural code submits two change sets and cancels the second one. Key `A` uses the strategy *restore previous*, key `B` the strategy *reset*, so the cancellation compensates `A` with `10` and `B` with `0`. The attempt to cancel the cancellation is rejected. The state at day 3 still shows the cancelled values; all six values remain stored.

```csharp
--8<-- "Patterns.Examples/CaseChange/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/CaseChange/Structural.output.txt"
```

## Real-world code

The real-world code follows an annual review: the hire on 10 January, a raise to 5,500 with a one-time bonus of 800 on 3 April, and the cancellation of the review on 8 April because it was not approved. The salary restores its previous value; the bonus is a moment value whose values within a period add up, so its cancellation offsets it with −800. A contract extension with a working time above 1.0 is rejected as a whole — its valid salary is not stored either.

The April payroll as known on 5 April still shows the raise and the bonus; as known at the end of April it shows neither. The history explains both results.

```csharp
--8<-- "Patterns.Examples/CaseChange/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/CaseChange/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Complete, self-explaining history: every value has an author, a reason and a context.
- Undo without loss; earlier results stay reproducible.
- Values entered together are validated atomically.

**Liabilities**

- Cancellations accumulate data.
- Marking the cancelled change is the only update in an otherwise append-only store; it must never touch values.
- History queries join changes and values.

## Known Uses

- **Payroll Engine** — case values are recorded through case changes and never modified; a cancellation adds compensating values according to the cancellation mode of each case field: `Previous`, `Reset`, `Invert` or `Keep`, by default `Invert` for moment values and `Previous` otherwise; the compensating value takes effect a fraction of a second after the cancelled value ([Case Model](https://payrollengine.org/Concepts/CaseModel/#canceling-case-data), [Time Data](https://payrollengine.org/Concepts/TimeData/#cancel-time-values)).
- **ADP iHCM NL** (partial) — pay data is submitted in batches labelled by a batch ID, and submitted values are corrected by compensating values, for example −20 units to correct 100 units to 80; a batch can also be replaced as long as it has not been processed, and a reason per change is not part of the input ([Pay Data Input API Guide for iHCM NL](https://marketplace-cdn.adp.com/dev-portal/pdf/Pay_Data_Input_API_Guide_for_iHCM_NL)).
- **Oracle Fusion Cloud HCM** (partial) — creating or editing an assignment selects an action that categorizes the change, and the events of a worker show the type of change, its effective date, who changed it and when; a correction overwrites the object without change history instead of adding a compensating value ([Action Framework](https://docs.oracle.com/en/cloud/saas/human-resources/faigh/action-framework.html), [Events for a Person](https://docs.oracle.com/en/cloud/saas/human-resources/faapq/events-for-a-person.html), [Examples of Correcting Date-Effective Objects](https://docs.oracle.com/en/cloud/saas/human-resources/faiam/examples-of-correcting-date-effective-objects.html)).
- **Established general patterns:** Unit of Work, Audit Log and compensating transactions apply the same ideas outside payroll.

## Related Patterns

- **[Addressable Value](AddressableValue.md)** — the partner pattern: case changes carry addressable values.
- **[Tritemporal Event Sourcing](TritemporalEventSourcing.md)** — builds on the change history.
- **[Supplement, Never Edit](SupplementNeverEdit.md)** — enforced by case changes.
- **[Cancellation Strategy](CancellationStrategy.md)** — decides the compensating value per field; GoF *Strategy*.
- **[Named Scenario](NamedScenario.md)** — a scenario name on the change keeps what-if data out of the production history.
- **[Audit Replay](AuditReplay.md)** — replays the history up to an evaluation point.
- Fowler: *Unit of Work*, *Audit Log*, *Reversal Adjustment*.
- **[Delete as Undo](../antipatterns/DeleteAsUndo.md)** (anti-pattern) — a mistake removed from the store instead of cancelled.
