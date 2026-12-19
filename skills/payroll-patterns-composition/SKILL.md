---
name: payroll-patterns-composition
description: Check or design how a payroll system — or any system that applies effective-dated rules to effective-dated data period by period — combines the rules of law, industry, provider and employer, with the use case Combine Statutory, Company and Customer Rules of the Payroll Patterns pattern language (layers with override keys, rules separated from statutory values, extension points, value levels, shared regulations). Use when the user designs a multi-layer or multi-tenant payroll, copies statutory rules per employer, needs an employer-specific calculation inside a base regulation, or asks where a rule or a value belongs.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Composition

This skill applies the use case [Combine Statutory, Company and Customer Rules](https://patterns.payrollengine.org/usecases/CombineRules/) of the [Payroll Patterns](https://patterns.payrollengine.org/) to the system at hand: it walks the steps of the use case, finds the mechanism of each step in the system, and reports the steps that are missing.

The pages are the source. Read the use case page first, and the page of a pattern before reporting on it. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Read the use case** — goal, preconditions, postconditions, steps and extensions.
2. **Map the steps** — for each step of the table below, find the mechanism in code, schema and data; in a new design, decide it.
3. **Confirm** — read the *Solution* of the pattern page and compare it with the mechanism; a name alone is not a mechanism.
4. **Check the extensions** — a calculation at a position the base did not reserve (5a), a base regulation of the same tenant (6a).
5. **Report** — one entry per step (format below), missing steps first.
6. **Test on request** — write the tests of the section *Verification* of the use case with the skill `payroll-patterns-test`.

## Steps

| Step | Look for | Pattern | Prevents |
|:---|:---|:---|:---|
| 1. Assign the owners to layers | one layer per owner with a level; no layer modified by a higher one | [Layered Regulation](https://patterns.payrollengine.org/patterns/LayeredRegulation/) | — |
| 2. Separate rules from values | rules read statutory values by key from a separately versioned data regulation; no literal statutory values in rule code | [Rules/Data Separation](https://patterns.payrollengine.org/patterns/RulesDataSeparation/) | — |
| 3. Reserve the extension points | base wage types with fixed number, collectors and tags that return zero, documented as stubs | [Stub Wage Type](https://patterns.payrollengine.org/patterns/StubWageType/) | — |
| 4. Declare the level of every field | every field has the one level on which its value lives | [Scope Ladder](https://patterns.payrollengine.org/patterns/ScopeLadder/) | — |
| 5. Extend or override | higher layers add new keys or replace by override key; a rule without a value delegates to the layer below; no copied base rules | [Layered Regulation](https://patterns.payrollengine.org/patterns/LayeredRegulation/), [Stub Wage Type](https://patterns.payrollengine.org/patterns/StubWageType/) | — |
| 6. Share the base regulation | consumers reference the provider's regulation by authorization instead of a copy | [Regulation Share](https://patterns.payrollengine.org/patterns/RegulationShare/) | — |
| 7. Compose the payroll | composition of the layers top-down by override key, and the form derived from the same composition | [Layered Regulation](https://patterns.payrollengine.org/patterns/LayeredRegulation/), [Regulation-Driven Form](https://patterns.payrollengine.org/patterns/RegulationDrivenForm/) | — |

## Step report

```markdown
### Step <number> — <title>

- **Status:** supported | partial | missing
- **Evidence:** <file:line, query or data sample that shows the mechanism or its absence>
- **Pattern:** <pattern name and page URL> — <one sentence on the mechanism for this system>
- **Gap:** <what is missing, and what it costs: copied rules, a change made several times>
- **Test:** <the scenario of the use case that shows the gap>
```

## Rules

- **Evidence or no status.** Name the file, line, query or data that shows the mechanism; without it the step stays open.
- **State what the pages state.** Use the names of the use case and patterns exactly; most patterns are *Proto-patterns*. The values in the examples are illustrative, not statutory.
- **Link, do not copy.** Quote at most a sentence of a page and link it.
- **Product-neutral.** Recommend the pattern, not a specific engine or library.
