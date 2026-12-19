# Keep Statutory Values Current

*Group:* Assurance · *Primary actor:* Data maintainer · *Skill:* [`payroll-patterns-statutory-values`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-statutory-values)

## Goal

Keep every statutory value of the rules backed by a verified source — when its source changes, and when a new cycle begins.

## Actors

| Actor | Role |
|:---|:---|
| Data maintainer | Primary — verifies the statutory values and releases the data |
| Payroll system | System — transfers verified values, runs the release check and the drift check |
| Authority | Supporting — publishes and corrects the sources: statutes, gazettes, official tables |

## Trigger

A new cycle — a tax year, a contribution year — is prepared, or the scheduled check of the sources runs.

## Preconditions

- The statutory values live in data regulations, separate from the rules.
- Every statutory value of the current cycle has a snapshot entry with its source, its legal reference and its verification.

## Postconditions

- **Success:** every statutory value of the rules comes from a complete entry verified against a source of its cycle; the release check reports nothing; the previous cycle is unchanged.
- **Failure:** the data is not released; the release check names every value without an entry, every value that differs from its entry and every open entry.

## Flow

```mermaid
flowchart TD
  T1(["New cycle"]) --> S1["1 · Roll the snapshot over"]
  S1 --> S2["2 · Verify each entry"]
  S2 --> S3["3 · Freeze the evidence"]
  S3 --> S4["4 · Transfer the verified values"]
  S4 --> S5["5 · Run the release check"]
  S5 --> D5{"Findings?"}
  D5 -- "yes (5a)" --> S2
  D5 -- "no" --> S6["6 · Release the data"]
  S6 --> OK(["Values current and verified"])
  T2(["Scheduled check"]) --> S7["7 · Check the sources for drift"]
  S7 --> D7{"Source changed?"}
  D7 -- "yes (7a)" --> S2
  D7 -- "no" --> E7(["Nothing to report"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  class S2,S3,S6 actor
  class S1,S4,S5,S7 system
  class OK,E7 success
  click S1 href "#step-1" "Copy the entries of the previous cycle without their verification; every entry is open."
  click S2 href "#step-2" "Verify each entry against a source of the new cycle, changed or not."
  click S3 href "#step-3" "Freeze the source documents and store a fingerprint of each source."
  click S4 href "#step-4" "Transfer only complete and verified entries into the rules; open entries are skipped."
  click S5 href "#step-5" "Report values without an entry, values that differ from their entry and open entries."
  click S6 href "#step-6" "Release the data regulation with the valid-from date of the cycle."
  click S7 href "#step-7" "Compare the fingerprint of every source with the source; never change a value automatically."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Roll the Snapshot Over { #step-1 }

**Payroll system.** Creates the snapshot of the new cycle as a copy of the previous one — the same keys, values and legal references, the valid-from date of the new cycle — and removes every verification record: each entry is open. The previous cycle is not touched.

*Applies:* [Re-Verify on Rollover](../patterns/ReVerifyOnRollover.md) · *Prevents:* [Silent Carry-Forward](../antipatterns/SilentCarryForward.md)

### 2. Verify Each Entry { #step-2 }

**Data maintainer.** Verifies each open or flagged entry against a source of its cycle: a changed value is corrected, an unchanged value is confirmed with the passage that states it for the new cycle.

*Applies:* [Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md), [Re-Verify on Rollover](../patterns/ReVerifyOnRollover.md) · *Prevents:* [Coincidental Match](../antipatterns/CoincidentalMatch.md)

### 3. Freeze the Evidence { #step-3 }

**Data maintainer.** Freezes the source documents next to the snapshot and stores a fingerprint of each source with the values it backs.

*Applies:* [Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md), [Source Drift Detection](../patterns/SourceDriftDetection.md)

### 4. Transfer the Verified Values { #step-4 }

**Payroll system.** Transfers values into the rules only from the snapshot, and only from complete and verified entries; open entries are skipped.

*Applies:* [Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md)

### 5. Run the Release Check { #step-5 }

**Payroll system.** Reports every value of the rules without a snapshot entry, every value that differs from its entry and every entry that is not verified.

*Applies:* [Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md), [Re-Verify on Rollover](../patterns/ReVerifyOnRollover.md)

### 6. Release the Data { #step-6 }

**Data maintainer.** Releases the data regulation with the valid-from date of the cycle; the rule regulation stays unchanged.

*Applies:* [Rules/Data Separation](../patterns/RulesDataSeparation.md)

### 7. Check the Sources for Drift { #step-7 }

**Payroll system.** On a schedule, reads every source again and compares it with its fingerprint. A changed source flags every value it backs for a new verification; the check never changes a value.

*Applies:* [Source Drift Detection](../patterns/SourceDriftDetection.md)

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **5a** | The release check reports findings | The data is not released. Continue with step 2 for every finding. |
| **7a** | A source has changed, or cannot be read any more | The values it backs are flagged; a source that cannot be read is reported for a manual check. Continue with step 2 for the flagged values. |

## Verification

A test of this use case verifies deliberately wrong values against a source that holds them elsewhere — in an example, in the row of the previous year — and expects them not to be confirmed; a second test calculates the first period of a new cycle with an income above a ceiling and expects the value derived from the statute of the new cycle ([External Oracle](../patterns/ExternalOracle.md), [Time-Pinned Test](../patterns/TimePinnedTest.md)).

## Skill

The agent skill [`payroll-patterns-statutory-values`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-statutory-values) walks the steps of this use case against a system: for each step it looks for the mechanism in code, schema and data, confirms it with the pattern page, and reports a missing step with the anti-pattern it lets through and the test that shows it.

## Related Use Cases

- [Combine Statutory, Company and Customer Rules](CombineRules.md) — separates the data regulations from the rules.
- [Test a Rule Change](TestRuleChange.md) — tests a new statutory value.
- [Use AI Without Losing Auditable Results](UseAi.md) — lets an agent find changed sources and draft verified values.
