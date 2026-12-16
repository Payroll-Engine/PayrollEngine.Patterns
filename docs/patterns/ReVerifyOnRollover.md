---
status: payroll
---

# Re-Verify on Rollover

*Also known as:* Open on Rollover · *Category:* Governance · *Maturity:* Proto-pattern

## Intent

Carry the statutory values into the next cycle as open entries without verification, so that a value enters the rules of the new cycle only after it has been verified against a source of that cycle — whether it changed or not.

## Context

Statutory values are kept per cycle — a calendar year, a tax year — as a versioned data set with evidence for every value. Before a new cycle starts, its data set is prepared from the previous one: most values change, some do not, and the sources of the new cycle are published over several weeks, some only after the cycle has begun.

## Problem

How does a new cycle keep the work of the previous one without taking over a value that changed unnoticed?

## Forces

- Entering every value from scratch each year is error-prone work; the keys, units and legal references rarely change.
- A copied value looks exactly like a verified one; nothing shows that nobody looked at it for the new cycle.
- An unchanged value is also a statement of the law, and it needs evidence of the new cycle ("unchanged from the previous year").
- The sources of the new cycle arrive late and one by one; the work has to start before all of them exist.
- The previous cycle must stay as it was: periods of that cycle are still corrected and replayed.

## Solution

Create the data set of the new cycle as a copy of the previous one — the same keys, values and legal references, the valid-from date of the new cycle — and remove every verification record: each entry is open. An open entry is not transferred to the rules, and it is a finding of the release check, so a cycle with open entries cannot be released. Each entry is closed by its own verification against a source of the new cycle: a changed value is corrected, an unchanged value is confirmed with the evidence that states it for the new cycle. The previous cycle is not touched.

## Structure

```mermaid
classDiagram
  class Entry {
    +Key
    +Value
    +Verified
  }
  class Cycle {
    +Verify(key, value)
    +Release() string[]
  }
  class Rollover {
    +Next(previous)$ Cycle
  }
  class Gate {
    +Applied() string[]
    +Skipped() string[]
  }
  Cycle o-- "*" Entry
  Rollover --> Cycle : copies, opens every entry
  Gate --> Cycle : applies verified entries only
```

## Participants

- **Entry** (`LexEntry`)
    - a statutory value with its legal reference; open as long as it has no verification record of its cycle
- **Cycle** (`LexManifest`)
    - the entries of one cycle; verifies an entry against a source of the cycle
- **Rollover** (`LexRollover`)
    - creates the next cycle from the previous one: keeps keys, values and legal references, removes every verification record, leaves the previous cycle unchanged
- **Gate** (`LexApply`, `LexCheck`)
    - transfers only verified entries into the rules; reports every open entry, which blocks the release

## Structural code

The structural code rolls cycle C1 with the verified values A = 0.1, B = 200 and C = 5 into C2, whose sources state A = 0.11 and B unchanged, and have not published C yet. A plain copy passes the release check with the old A. The rollover opens all three entries; after A and B are verified, C is still open, is skipped by the gate and blocks the release. C1 keeps its values and its verification.

```csharp
--8<-- "Patterns.Examples/ReVerifyOnRollover/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ReVerifyOnRollover/Structural.output.txt"
```

## Real-world code

The real-world code rolls the social insurance data regulation of XX from 2026 into 2027 — the act and the values are fictional. All three entries are open after the rollover. The 2027 gazette of December 2026 states the contribution rate of 8% unchanged and raises the ceiling from 5,500 to 5,700; both are verified, one as unchanged and one as changed. The minimum contribution is not published yet: it stays open, is not written into the 2027 regulation and blocks its release. The 2026 data keeps the ceiling of 5,500 and its verification of November 2025.

```csharp
--8<-- "Patterns.Examples/ReVerifyOnRollover/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ReVerifyOnRollover/RealWorld.output.txt"
```

## Consequences

**Benefits**

- No value of the previous cycle enters the new rules unchecked, including the values that did not change.
- The release check shows at any time how many values of the new cycle are still open.
- Keys, units and legal references are carried over; only the values and their evidence are new work.
- The previous cycle stays intact for corrections and replays of its periods.

**Liabilities**

- Every value is verified every cycle, also the many that never change — the work the copy was meant to save comes back as verification work.
- A value whose source is published late keeps the release of the whole cycle waiting, or the cycle starts with an explicitly documented gap.
- Text that names the previous cycle — descriptions, comments — is copied too and needs a review of its own.

## Known Uses

- **Payroll Engine** — `LexRollover` prepares the data regulation of the next cycle in a new folder and leaves the previous cycle unchanged; values are not changed, and every entry becomes open until it is verified against the new source ([Next Cycle](https://payrollengine.org/Roles/Regulator/Lex/#7-next-cycle-lexrollover)). `LexApply` skips open entries until they are verified ([Write the Regulation](https://payrollengine.org/Roles/Regulator/Lex/#5-write-the-regulation-lexapply)), and `LexCheck` reports each of them as a finding ([Check Consistency](https://payrollengine.org/Roles/Regulator/Lex/#6-check-consistency-lexverify-and-lexcheck)).

## Related Patterns

- **[Evidence-Backed Parameter](EvidenceBackedParameter.md)** — the snapshot and gate whose entries the rollover opens.
- **[Source Drift Detection](SourceDriftDetection.md)** — the same new verification, when a source changes within the cycle.
- **[Self-Expiring Value](SelfExpiringValue.md)** — the verification of a value expires with its cycle, as a temporary value expires with its end date.
- **[Rules/Data Separation](RulesDataSeparation.md)** — the data regulation that gets a new version each cycle while the rules stay.
- **[Silent Carry-Forward](../antipatterns/SilentCarryForward.md)** (anti-pattern) — the copy that updates only the values known to have changed.
