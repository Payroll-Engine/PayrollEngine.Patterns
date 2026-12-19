---
name: payroll-patterns-time
description: Check or design how a payroll system — or any system that applies effective-dated rules to effective-dated data period by period — models values that change over time, with the use case Model Values That Change Over Time of the Payroll Patterns pattern language (the single value as unit, recording time and valid time, stepped and continuous validity, time types, period assignment, evaluation point). Use when the user models history, effective dating, corrections or future-dated values, designs a schema for time-dependent data, or when values overwrite each other's timelines or a result depends on the run date.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Time

This skill applies the use case [Model Values That Change Over Time](https://patterns.payrollengine.org/usecases/ModelChangingValues/) of the [Payroll Patterns](https://patterns.payrollengine.org/) to the system at hand: it walks the steps of the use case, finds the mechanism of each step in the system, and reports the steps that are missing.

The pages are the source. Read the use case page first, and the page of a pattern or anti-pattern before reporting on it. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Read the use case** — goal, preconditions, postconditions, steps and extensions.
2. **Map the steps** — for each step of the table below, find the mechanism in code, schema and data; in a new design, decide it.
3. **Confirm** — read the *Solution* of the pattern page and compare it with the mechanism; a name alone is not a mechanism.
4. **Check the extensions** — concurrent instances of the same data (1a), an undecided field (3a), two values that change within a period combined in a formula (4a).
5. **Report** — one entry per step (format below), missing steps first.
6. **Test on request** — write the tests of the section *Verification* of the use case with the skill `payroll-patterns-test`.

## Steps

| Step | Look for | Pattern | Prevents |
|:---|:---|:---|:---|
| 1. Make the single value the unit | typed values addressed by scope, field and slot, each with its own coordinates; no generic attribute table parsed by the calculation, no record copied for one changed field | [Addressable Value](https://patterns.payrollengine.org/patterns/AddressableValue/) | [Untyped EAV](https://patterns.payrollengine.org/antipatterns/UntypedEav/), [Wide Effective-Dated Row](https://patterns.payrollengine.org/antipatterns/WideEffectiveDatedRow/) |
| 2. Record every value as an event | an append-only log with recording time and valid time; corrections as new entries | [Tritemporal Event Sourcing](https://patterns.payrollengine.org/patterns/TritemporalEventSourcing/), [Supplement, Never Edit](https://patterns.payrollengine.org/patterns/SupplementNeverEdit/) | [Delete as Undo](https://patterns.payrollengine.org/antipatterns/DeleteAsUndo/) |
| 3. Choose the kind of validity | rule sets and tables as versions with a valid-from date; lifecycle data with start and optional end | [Stepped vs. Continuous Validity](https://patterns.payrollengine.org/patterns/SteppedVsContinuousValidity/) | — |
| 4. Declare the time type | per field: timeless, moment, period or calendar period | [Temporal Value Semantics](https://patterns.payrollengine.org/patterns/TemporalValueSemantics/) | [Double Proration](https://patterns.payrollengine.org/antipatterns/DoubleProration/) |
| 5. Give temporary values their end | temporary values recorded with their end date | [Self-Expiring Value](https://patterns.payrollengine.org/patterns/SelfExpiringValue/) | — |
| 6. Declare the period assignment | one declaration per calendar: pay date or period end selects cycle and rule version | [Period Assignment](https://patterns.payrollengine.org/patterns/PeriodAssignment/) | — |
| 7. Resolve under an evaluation point | the evaluation time as input of every query and run; no call to the current time inside the resolution | [Evaluation Point](https://patterns.payrollengine.org/patterns/EvaluationPoint/), [Applicability vs. Knowledge](https://patterns.payrollengine.org/patterns/ApplicabilityVsKnowledge/) | — |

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
