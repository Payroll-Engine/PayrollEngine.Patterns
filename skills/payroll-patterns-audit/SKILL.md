---
name: payroll-patterns-audit
description: Check or design how a payroll system — or any system that applies effective-dated rules to effective-dated data period by period — reproduces an issued payslip and explains a later difference, with the use case Audit a Past Payslip of the Payroll Patterns pattern language (archived evaluation time, replay with the unchanged engine, comparison of the inputs of two runs). Use when an issued payslip must be reproduced or explained, an auditor asks for the basis of an amount, or a recalculation of a past period differs from the issued result.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Audit

This skill applies the use case [Audit a Past Payslip](https://patterns.payrollengine.org/usecases/AuditPastPayslip/) of the [Payroll Patterns](https://patterns.payrollengine.org/) to the system at hand: it walks the steps of the use case, finds the mechanism of each step in the system, and reports the steps that are missing.

The pages are the source. Read the use case page first, and the page of a pattern or anti-pattern before reporting on it. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Read the use case** — goal, preconditions, postconditions, steps and extensions.
2. **Map the steps** — for each step of the table below, find the mechanism in code, schema and data; in a new design, decide it.
3. **Confirm** — read the *Solution* of the pattern page and compare it with the mechanism; a name alone is not a mechanism.
4. **Check the extensions** — a replay that differs from the issued payslip (3a), a question about the issued payslip only (4a).
5. **Report** — one entry per step (format below), missing steps first.
6. **Test on request** — write the tests of the section *Verification* of the use case with the skill `payroll-patterns-test`.

## Steps

| Step | Look for | Pattern | Prevents |
|:---|:---|:---|:---|
| 1. Select the payslip | every archived payslip carries its period and the evaluation time of its run | [Evaluation Context Echo](https://patterns.payrollengine.org/patterns/EvaluationContextEcho/) | [Context Stripping](https://patterns.payrollengine.org/antipatterns/ContextStripping/) |
| 2. Replay the original run | a run with a given evaluation time that resolves data and rule versions by the same cut-off and stores nothing | [Audit Replay](https://patterns.payrollengine.org/patterns/AuditReplay/), [Evaluation Point](https://patterns.payrollengine.org/patterns/EvaluationPoint/) | — |
| 3. Compare with the issued payslip | no update or delete of values, results or rule versions a run has used | [Supplement, Never Edit](https://patterns.payrollengine.org/patterns/SupplementNeverEdit/) | [Delete as Undo](https://patterns.payrollengine.org/antipatterns/DeleteAsUndo/) |
| 4. Run with today's knowledge | the same period with a later evaluation time: the rules of the period, the facts known today | [Applicability vs. Knowledge](https://patterns.payrollengine.org/patterns/ApplicabilityVsKnowledge/) | — |
| 5. Explain the difference | a comparison of the inputs of two runs, value by value, with the recording time of each value | [Audit Replay](https://patterns.payrollengine.org/patterns/AuditReplay/), [Tritemporal Event Sourcing](https://patterns.payrollengine.org/patterns/TritemporalEventSourcing/) | — |
| 6. Answer the question | the answer names both results with the evaluation time each was computed for | [Evaluation Context Echo](https://patterns.payrollengine.org/patterns/EvaluationContextEcho/) | — |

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
