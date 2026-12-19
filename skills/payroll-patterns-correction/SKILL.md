---
name: payroll-patterns-correction
description: Check or design how a payroll system — or any system that applies effective-dated rules to effective-dated data period by period — corrects periods that are already paid, with the use case Correct a Closed Period of the Payroll Patterns pattern language (origin date, recalculation with the rules of the period, boundary check, settlement of the difference, year-to-date over corrected periods). Use when the user implements or reviews retroactive corrections, back pay or arrears, when a correction is booked as an amount in the current period, or when year-to-date values double count corrected periods.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Correction

This skill applies the use case [Correct a Closed Period](https://patterns.payrollengine.org/usecases/CorrectClosedPeriod/) of the [Payroll Patterns](https://patterns.payrollengine.org/) to the system at hand: it walks the steps of the use case, finds the mechanism of each step in the system, and reports the steps that are missing.

The pages are the source. Read the use case page first, and the page of a pattern or anti-pattern before reporting on it. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Read the use case** — goal, preconditions, postconditions, steps and extensions.
2. **Map the steps** — for each step of the table below, find the mechanism in code, schema and data; in a new design, decide it.
3. **Confirm** — read the *Solution* of the pattern page and compare it with the mechanism; a name alone is not a mechanism.
4. **Check the extensions** — cancellation of an entry (1a), an invalid change (2a), no retroactive value (4a), a crossed boundary (5a).
5. **Report** — one entry per step (format below), missing steps first.
6. **Test on request** — write the tests of the section *Verification* of the use case with the skill `payroll-patterns-test`.

## Steps

| Step | Look for | Pattern | Prevents |
|:---|:---|:---|:---|
| 1. Record the correction | the correction is a new entry with its origin date and a later recording time; no update or delete of the paid value, no amount field for back pay | [Case Change](https://patterns.payrollengine.org/patterns/CaseChange/), [Supplement, Never Edit](https://patterns.payrollengine.org/patterns/SupplementNeverEdit/) | [Delete as Undo](https://patterns.payrollengine.org/antipatterns/DeleteAsUndo/), [Backpay Field](https://patterns.payrollengine.org/antipatterns/BackpayField/) |
| 2. Validate the change | validation of the whole change before it is stored | [Validate at the Gate](https://patterns.payrollengine.org/patterns/ValidateAtTheGate/) | [Late Validation](https://patterns.payrollengine.org/antipatterns/LateValidation/) |
| 3. Start the payrun | retroactive detection is on in production runs | — | [Retro Switch-off as Workaround](https://patterns.payrollengine.org/antipatterns/RetroSwitchOff/) |
| 4. Detect the affected periods | values recorded since the last run with an origin in an earlier period; the range from the earliest origin to the previous period | [Origin-Period Recalculation](https://patterns.payrollengine.org/patterns/OriginPeriodRecalculation/) | — |
| 5. Check the boundaries | a check of every affected period against declared boundaries before any recalculation | [Retro Boundary Guard](https://patterns.payrollengine.org/patterns/RetroBoundaryGuard/) | — |
| 6. Recalculate | each affected period with the rule version of that period and the facts known today | [Applicability vs. Knowledge](https://patterns.payrollengine.org/patterns/ApplicabilityVsKnowledge/) | — |
| 7. Settle the difference | a delta rule next to its base rule, recalculated minus stored, paid once in the current period; every result stored, also zero | [Difference Settlement](https://patterns.payrollengine.org/patterns/DifferenceSettlement/), [Baseline Preservation](https://patterns.payrollengine.org/patterns/BaselinePreservation/) | — |
| 8. Aggregate year-to-date | aggregations take the newest result per period | [Latest-per-Period Aggregation](https://patterns.payrollengine.org/patterns/LatestPerPeriodAggregation/) | [Naive Period Sum](https://patterns.payrollengine.org/antipatterns/NaivePeriodSum/) |
| 9. Review the payslip | the paid payslips can be replayed with their original evaluation time | [Audit Replay](https://patterns.payrollengine.org/patterns/AuditReplay/) | — |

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
- **Link, do not copy.** Quote at most a sentence of a page and link it.
- **Product-neutral.** Recommend the pattern, not a specific engine or library.
