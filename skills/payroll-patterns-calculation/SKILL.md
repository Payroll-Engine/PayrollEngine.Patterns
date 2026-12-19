---
name: payroll-patterns-calculation
description: Check or design how a payroll system — or any system that applies effective-dated rules to effective-dated data period by period — structures the calculation of a period, with the use case Structure the Calculation of a Period of the Payroll Patterns pattern language (numbered steps as execution order, exclusions instead of inclusion lists, constrained accumulators, run context guard, single proration, scoped blackboards). Use when calculation steps or wage types are added or reordered, caps apply to parts instead of totals, net pay is wrong by twice the deductions, partial periods are prorated twice, or wage types are missing in a run.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Calculation

This skill applies the use case [Structure the Calculation of a Period](https://patterns.payrollengine.org/usecases/StructurePeriodCalculation/) of the [Payroll Patterns](https://patterns.payrollengine.org/) to the system at hand: it walks the steps of the use case, finds the mechanism of each step in the system, and reports the steps that are missing.

The pages are the source. Read the use case page first, and the page of a pattern or anti-pattern before reporting on it. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Read the use case** — goal, preconditions, postconditions, steps and extensions.
2. **Map the steps** — for each step of the table below, find the mechanism in code, schema and data; in a new design, decide it.
3. **Confirm** — read the *Solution* of the pattern page and compare it with the mechanism; a name alone is not a mechanism.
4. **Check the extensions** — a missing table or parameter of the period (4a), a step that reads an equal or higher number (6a).
5. **Report** — one entry per step (format below), missing steps first.
6. **Test on request** — write the tests of the section *Verification* of the use case with the skill `payroll-patterns-test`.

## Steps

| Step | Look for | Pattern | Prevents |
|:---|:---|:---|:---|
| 1. Number the steps | a number per step that is its execution order, with reserved ranges per stage | [Ordinal Pipeline](https://patterns.payrollengine.org/patterns/OrdinalPipeline/) | — |
| 2. Declare the exclusions | runs that calculate every step except the excluded ones; no inclusion lists | — | [Whitelist Selection](https://patterns.payrollengine.org/antipatterns/WhitelistSelection/) |
| 3. Declare the accumulators | caps, floors and sign inversion as properties of the accumulator, not inside the steps | [Constrained Accumulator](https://patterns.payrollengine.org/patterns/ConstrainedAccumulator/) | — |
| 4. Check the run context | a guard before the first employee that checks the tables and parameters of the period | [Period Guard](https://patterns.payrollengine.org/patterns/PeriodGuard/) | — |
| 5. Compute the proration factor | one factor per period, computed early and kept as a fraction; no day ratio on derived amounts | [Single Proration](https://patterns.payrollengine.org/patterns/SingleProration/) | [Double Proration](https://patterns.payrollengine.org/antipatterns/DoubleProration/) |
| 6. Run the steps in order | steps read lower numbers only; intermediate state in blackboards scoped to run and employee | [Ordinal Pipeline](https://patterns.payrollengine.org/patterns/OrdinalPipeline/), [Payrun Blackboard](https://patterns.payrollengine.org/patterns/PayrunBlackboard/) | — |
| 7. Constrain the totals | constraints applied to the accumulated total; steps with negative results do not feed an accumulator that negates again | [Constrained Accumulator](https://patterns.payrollengine.org/patterns/ConstrainedAccumulator/) | [Double Negation](https://patterns.payrollengine.org/antipatterns/DoubleNegation/) |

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
