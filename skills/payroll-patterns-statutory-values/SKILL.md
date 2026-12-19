---
name: payroll-patterns-statutory-values
description: Check or design how a payroll system — or any system that applies effective-dated rules to effective-dated data period by period — keeps its statutory values backed by verified sources, with the use case Keep Statutory Values Current of the Payroll Patterns pattern language (snapshot entries with source and verification, rollover with every entry open, release check, source fingerprints and drift check). Use when the user maintains rates, ceilings and allowances, prepares a new tax or contribution year, verifies statutory values against sources, or when values of the previous year reach the new year unnoticed.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Statutory Values

This skill applies the use case [Keep Statutory Values Current](https://patterns.payrollengine.org/usecases/KeepStatutoryValuesCurrent/) of the [Payroll Patterns](https://patterns.payrollengine.org/) to the system at hand: it walks the steps of the use case, finds the mechanism of each step in the system, and reports the steps that are missing.

The pages are the source. Read the use case page first, and the page of a pattern or anti-pattern before reporting on it. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Read the use case** — goal, preconditions, postconditions, steps and extensions.
2. **Map the steps** — for each step of the table below, find the mechanism in code, schema and data; in a new design, decide it.
3. **Confirm** — read the *Solution* of the pattern page and compare it with the mechanism; a name alone is not a mechanism.
4. **Check the extensions** — findings of the release check (5a), a changed or unreadable source (7a).
5. **Report** — one entry per step (format below), missing steps first.
6. **Test on request** — write the tests of the section *Verification* of the use case with the skill `payroll-patterns-test`.

## Steps

| Step | Look for | Pattern | Prevents |
|:---|:---|:---|:---|
| 1. Roll the snapshot over | the new cycle as a copy without verification records; every entry open; the previous cycle untouched | [Re-Verify on Rollover](https://patterns.payrollengine.org/patterns/ReVerifyOnRollover/) | [Silent Carry-Forward](https://patterns.payrollengine.org/antipatterns/SilentCarryForward/) |
| 2. Verify each entry | a verification per entry against a source of its cycle, with the passage that states the value | [Evidence-Backed Parameter](https://patterns.payrollengine.org/patterns/EvidenceBackedParameter/) | [Coincidental Match](https://patterns.payrollengine.org/antipatterns/CoincidentalMatch/) |
| 3. Freeze the evidence | the source documents stored next to the snapshot, with a fingerprint per source | [Evidence-Backed Parameter](https://patterns.payrollengine.org/patterns/EvidenceBackedParameter/), [Source Drift Detection](https://patterns.payrollengine.org/patterns/SourceDriftDetection/) | — |
| 4. Transfer the verified values | values enter the rules only from complete and verified entries | [Evidence-Backed Parameter](https://patterns.payrollengine.org/patterns/EvidenceBackedParameter/) | — |
| 5. Run the release check | a check that reports values without entry, values that differ from their entry and open entries, and blocks the release | [Evidence-Backed Parameter](https://patterns.payrollengine.org/patterns/EvidenceBackedParameter/), [Re-Verify on Rollover](https://patterns.payrollengine.org/patterns/ReVerifyOnRollover/) | — |
| 6. Release the data | a data release with the valid-from date of the cycle; the rules unchanged | [Rules/Data Separation](https://patterns.payrollengine.org/patterns/RulesDataSeparation/) | — |
| 7. Check the sources for drift | a scheduled comparison of every source with its fingerprint that flags values and never changes them | [Source Drift Detection](https://patterns.payrollengine.org/patterns/SourceDriftDetection/) | — |

## Step report

```markdown
### Step <number> — <title>

- **Status:** supported | partial | missing
- **Evidence:** <file:line, query or data sample that shows the mechanism or its absence>
- **Pattern:** <pattern name and page URL> — <one sentence on the mechanism for this system>
- **Gap:** <what is missing, and the anti-pattern it lets through>
- **Test:** <the scenario of the use case that shows the gap>
```

## Rules

- **Evidence or no status.** Name the file, line, query or data that shows the mechanism; without it the step stays open.
- **State what the pages state.** Use the names of the use case, patterns and anti-patterns exactly; most patterns are *Proto-patterns*. The values in the examples are illustrative, not statutory.
- **Never confirm a statutory value from memory.** A value is confirmed only by the passage of a source of its cycle; take statutory values from the authority.
- **Link, do not copy.** Quote at most a sentence of a page and link it.
- **Product-neutral.** Recommend the pattern, not a specific engine or library.
