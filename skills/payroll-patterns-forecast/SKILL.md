---
name: payroll-patterns-forecast
description: Check or design how a payroll system — or any system that applies effective-dated rules to effective-dated data period by period — calculates future periods under assumed values, with the use case Simulate a Forecast of the Payroll Patterns pattern language (named scenarios, target period and evaluation time as inputs, the regular calculation, results kept apart from production). Use when the user plans what-if, budget or cost calculations of future periods on production data, when a forecast runs a second engine, or when forecast results mix with production results.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Forecast

This skill applies the use case [Simulate a Forecast](https://patterns.payrollengine.org/usecases/SimulateForecast/) of the [Payroll Patterns](https://patterns.payrollengine.org/) to the system at hand: it walks the steps of the use case, finds the mechanism of each step in the system, and reports the steps that are missing.

The pages are the source. Read the use case page first, and the page of a pattern or anti-pattern before reporting on it. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Read the use case** — goal, preconditions, postconditions, steps and extensions.
2. **Map the steps** — for each step of the table below, find the mechanism in code, schema and data; in a new design, decide it.
3. **Confirm** — read the *Solution* of the pattern page and compare it with the mechanism; a name alone is not a mechanism.
4. **Check the extensions** — a missing table or parameter of the target period (4a).
5. **Report** — one entry per step (format below), missing steps first.
6. **Test on request** — write the tests of the section *Verification* of the use case with the skill `payroll-patterns-test`.

## Steps

| Step | Look for | Pattern | Prevents |
|:---|:---|:---|:---|
| 1. Name the scenario | a scenario name as part of the run context | [Named Scenario](https://patterns.payrollengine.org/patterns/NamedScenario/) | — |
| 2. Record the assumed values | assumed values tagged with the scenario name; no change of production values | [Named Scenario](https://patterns.payrollengine.org/patterns/NamedScenario/), [Supplement, Never Edit](https://patterns.payrollengine.org/patterns/SupplementNeverEdit/) | — |
| 3. Set the target period and evaluation time | both as inputs of the run, also in the future | [Evaluation Point](https://patterns.payrollengine.org/patterns/EvaluationPoint/), [Direct Target-Period Computation](https://patterns.payrollengine.org/patterns/DirectTargetPeriodComputation/) | — |
| 4. Check the run context | a check of the tables and parameters of the target period before the first employee | [Period Guard](https://patterns.payrollengine.org/patterns/PeriodGuard/) | — |
| 5. Derive the inputs | cumulative values filtered and aggregated from the event log, not a chain of runs of every period in between | [Direct Target-Period Computation](https://patterns.payrollengine.org/patterns/DirectTargetPeriodComputation/) | — |
| 6. Run the unchanged calculation | the production calculation with the scenario in the run context; no second engine | [Named Scenario](https://patterns.payrollengine.org/patterns/NamedScenario/) | — |
| 7. Store the results apart | results tagged with the scenario; production queries filter them out | [Named Scenario](https://patterns.payrollengine.org/patterns/NamedScenario/) | — |
| 8. Compare the scenarios | every result carries its period and evaluation time | [Evaluation Context Echo](https://patterns.payrollengine.org/patterns/EvaluationContextEcho/) | [Context Stripping](https://patterns.payrollengine.org/antipatterns/ContextStripping/) |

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
