---
status: payroll
---

# Source Drift Detection

*Also known as:* Watched Source · *Category:* Governance · *Maturity:* Proto-pattern

## Intent

Store a fingerprint of its source with every verified statutory value, compare it with the source on a schedule, and flag the value for a new verification when the source has changed — never change the value automatically.

## Context

The statutory values of a regulation are verified against official sources and frozen with their evidence before the year starts. The sources do not stand still: an authority corrects a table, a gazette publishes an amendment, a page is replaced by a new edition. Most of these changes come after the values were verified, and nobody announces them to the users of the values.

## Problem

How does a verified value learn that its source has changed since it was verified?

## Forces

- A verification is true for the source as it was read; the source keeps changing.
- Verifying every value again by hand, at regular intervals, costs more than the busy turn of the year allows.
- Most changes of a page are layout, navigation, news and dates — not the numbers that back a value.
- A changed source does not say which value changed, or whether any did; a program that takes the new number reads it out of its context.
- Some sources cannot be read by a program at all: scans, blocked hosts, pages built by scripts.

## Solution

When the evidence is frozen, read each source and store a fingerprint of it next to the values it backs: a hash of the text reduced to the lines that carry numbers, without dates, whitespace and line order. A drift check reads every source again and compares the fingerprint. An equal fingerprint confirms nothing new and reports nothing; a different fingerprint flags every value backed by that source for a new verification; a source that cannot be read, or can no longer be reached, is reported for a manual check. The check never changes a value: a flagged value is verified again by the regular path, and the evidence is frozen anew.

## Structure

```mermaid
classDiagram
  class Entry {
    +Key
    +Value
    +Source
  }
  class Fingerprint {
    +Hash(text) string
  }
  class Snapshot {
    +Entries
    +SourceHash(source) string
    +Freeze(sources, entries)$ Snapshot
  }
  class DriftCheck {
    +Check() string[]
  }
  class Source {
    +Read(source) string
  }
  Snapshot o-- "*" Entry
  Snapshot --> Fingerprint : hashes with
  DriftCheck --> Snapshot : compares with
  DriftCheck --> Source : reads again
```

## Participants

- **Source** (`PublishedSources`)
    - the official pages and documents; their text changes after a value was verified, and some cannot be read
- **Entry** (`LexEntry`)
    - a verified value and the source that states it
- **Fingerprint** (`SourceTextHash`)
    - reduces a source text to the lines that carry numbers — without dates, whitespace and line order — and hashes them
- **Snapshot** (`LexSnapshot`)
    - the frozen entries with the fingerprint of every readable source as it was read
- **DriftCheck** (`LexUrlCheck`)
    - reads every source again, compares the fingerprints and reports the values to verify again; never writes a value

## Structural code

The structural code freezes three values: R from source A, S from source B and T from source C, which cannot be read. Afterwards source A changes its layout and date only, and source B changes its number. A hash of the raw text flags both R and S; the number fingerprint flags only S. T is reported as not comparable in both. No value is changed by the check.

```csharp
--8<-- "Patterns.Examples/SourceDriftDetection/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SourceDriftDetection/Structural.output.txt"
```

## Real-world code

The real-world code freezes three values of a social insurance data regulation of XX in November 2025 — the act, the pages and the values are fictional. In March 2026 the gazette page of the contribution rate is redesigned and gets a news link, and the authority corrects the contribution ceiling from 5,500 to 5,600. The drift check flags the ceiling only, and reports the accident insurance rate, whose decree is a scan without text layer, for a manual check. The ceiling stays 5,500 until it is verified against the corrected page; frozen anew, only the scanned decree remains.

```csharp
--8<-- "Patterns.Examples/SourceDriftDetection/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SourceDriftDetection/RealWorld.output.txt"
```

## Consequences

**Benefits**

- A correction of a source reaches the values it backs within one check interval, not at the next turn of the year.
- The cost of watching the sources is a scheduled check; people verify only the flagged values.
- Layout changes, news and dates do not raise alarms, so a flag is worth reading.
- Values are never changed by a program; every change still goes through verification.

**Liabilities**

- A fingerprint over all numbers of a page flags a value when any number of the page changes — a page with many unrelated numbers flags often.
- Sources that cannot be read — scans, pages built by scripts, blocking hosts — have no fingerprint and still need a manual check.
- The check finds a changed source, not a new one: an amendment published on another page goes unnoticed.

## Known Uses

- **Payroll Engine** — Lex hashes the normalized text of every readable source when the evidence is frozen, not for unreadable sources such as scanned documents or blocking hosts ([Freeze the Evidence](https://payrollengine.org/Roles/Regulator/Lex/#4-freeze-the-evidence-lexsnapshot)); `LexCheck /checkurls` loads every source and reports a source that is unreachable or whose text changed since the snapshot, so that its value is checked ([Check Consistency](https://payrollengine.org/Roles/Regulator/Lex/#6-check-consistency-lexverify-and-lexcheck)).

## Related Patterns

- **[Evidence-Backed Parameter](EvidenceBackedParameter.md)** — the frozen snapshot whose sources the check watches.
- **[Re-Verify on Rollover](ReVerifyOnRollover.md)** — the same new verification, at the turn of the cycle instead of on a change of the source.
- **[Deterministic Core, Intelligent Edge](DeterministicCoreIntelligentEdge.md)** — a flag is a task for the edge; the value still enters the rules only after verification.
