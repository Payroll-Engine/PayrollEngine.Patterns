---
status: classic
---

# Evidence-Backed Parameter

*Also known as:* Source-Traced Value · *Category:* Governance · *Maturity:* Proto-pattern

## Intent

Take a statutory value into the rules only from a frozen snapshot entry that carries its source, its legal reference and a record of its verification.

## Context

Payroll rules read statutory values — rates, ceilings, allowances — that change every year. They are typed in from gazettes, PDFs, web pages and spreadsheets, by different people, under time pressure at the turn of the year. An auditor, a customer or the next maintainer asks where a value comes from.

## Problem

How does every statutory value of a regulation remain traceable to its source?

## Forces

- A value typed directly into a lookup loses its origin the moment it is saved.
- A value from memory, an estimate or a model may be plausible and wrong.
- Source documents change and disappear; a link alone does not prove what the source said.
- A value can be documented and still not be checked against its source.

## Solution

Keep every statutory value as an entry in a snapshot: value, source URLs, legal reference and a verification record stating how and when the value was confirmed; freeze the source documents next to it. Transfer values into the rules only from the snapshot, and only from complete and verified entries; open entries are skipped. A release check reports every rule value without a snapshot entry, every value that differs from its entry and every unverified entry.

## Structure

```mermaid
classDiagram
  class Entry {
    +Key
    +Value
    +Source
    +LegalReference
    +Verification
  }
  class Snapshot {
    +Find(key) Entry
  }
  class Gate {
    +Apply(key) string
    +Check() string[]
  }
  class Parameter {
    <<lookup>>
    +Set(key, value)
  }
  Snapshot o-- "*" Entry
  Gate --> Snapshot : reads only from
  Gate --> Parameter : writes
```

## Participants

- **Entry** (`LexEntry`)
    - a statutory value with source, legal reference and verification record
- **Snapshot** (`LexSnapshot`)
    - the frozen entries; the only origin of parameter values
- **Gate** (`LexApply`, `LexCheck`)
    - writes a value only from a complete, verified entry; reports values without or against their entry
- **Parameter** (`DataRegulation`)
    - the lookup values the rules read

## Structural code

The structural code applies four values. R has source, reference and attestation and is applied; S has no source and is rejected; T is not attested and is skipped; U has no snapshot entry and is rejected, whatever value was proposed. When R is then edited in the lookup by hand, the check reports the difference.

```csharp
--8<-- "Patterns.Examples/EvidenceBackedParameter/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/EvidenceBackedParameter/Structural.output.txt"
```

## Real-world code

The real-world code applies values to the data regulation XX.Data.SocialInsurance from a snapshot with a fictional gazette and act. The contribution rate is verified and applied with its legal reference, source and verification. The contribution ceiling is still open and is skipped. A minimum wage proposed from a model estimate has no entry and is rejected. The release check reports an employer rate typed directly into the regulation and the unverified ceiling.

```csharp
--8<-- "Patterns.Examples/EvidenceBackedParameter/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/EvidenceBackedParameter/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Every statutory value answers the questions where from, which norm and checked by whom.
- Estimates and typing errors cannot enter the rules unnoticed.
- The release check makes the compliance state of a regulation measurable.

**Liabilities**

- Recording, freezing and verifying every value is work, at the busiest time of the year.
- The snapshot is as good as its verification; a wrong value verified carelessly is still wrong.
- Rule values that are not statutory — technical constants, employer policy — need a documented exclusion.

## Known Uses

- **Payroll Engine** — Lex keeps the statutory values of data regulations with a traceable, frozen source: a value enters the regulation only from the lex manifest, a lookup value without lex entry is a finding, and source documents are frozen next to the values ([Problem and Principle](https://payrollengine.org/Roles/Regulator/Lex/#problem-and-principle)); a verification record states how a value was confirmed ([Verification Records](https://payrollengine.org/Roles/Regulator/Lex/#verification-records)).
- **Dayforce** (partial) — every change of the vendor-maintained tax tables is published in a tax and garnishment tables notice with the new values, the effective date, a change ticket and a link to the official source; frozen source documents, a verification record and a gate that applies only verified entries are not documented ([US Taxes: Federal](https://help.dayforce.com/r/documents/Tax-and-Garnishment-Tables-Notice-2025-18/US-Taxes-Federal)).

## Related Patterns

- **Data Provenance** — the general concept; here enforced at the boundary of the rules.
- **[Rules/Data Separation](RulesDataSeparation.md)** — the data regulation whose values the snapshot backs.
- **[External Oracle](ExternalOracle.md)** — the same independence for the expected values of tests.
- **[Deterministic Core, Intelligent Edge](DeterministicCoreIntelligentEdge.md)** — a parameter proposed by a model needs its evidence before it is accepted.
- **[Source Drift Detection](SourceDriftDetection.md)** — flags a verified value again when its source changes.
- **[Re-Verify on Rollover](ReVerifyOnRollover.md)** — opens every entry again for the next cycle.
- **[Coincidental Match](../antipatterns/CoincidentalMatch.md)** (anti-pattern) — an automatic verification that accepts the number wherever it occurs in the source.
