---
name: payroll-patterns-ai
description: Check or design how an AI agent works with a payroll system — or any system that applies effective-dated rules to effective-dated data period by period — without losing reproducible results, with the use case Use AI Without Losing Auditable Results of the Payroll Patterns pattern language (a deterministic core without model calls, AI at the edge through the public API, artifacts with evidence instead of decisions, results with their evaluation context). Use when the user lets an AI agent or a language model draft rules, parameter values or tests, explain payroll results, or considers model calls inside the calculation.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns AI

This skill applies the use case [Use AI Without Losing Auditable Results](https://patterns.payrollengine.org/usecases/UseAi/) of the [Payroll Patterns](https://patterns.payrollengine.org/) to the system at hand: it walks the steps of the use case, finds the mechanism of each step in the system and in the way agents work with it, and reports the steps that are missing.

The pages are the source. Read the use case page first, and the page of a pattern or anti-pattern before reporting on it. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Read the use case** — goal, preconditions, postconditions, steps and extensions.
2. **Map the steps** — for each step of the table below, find the mechanism in code, configuration and API; in a new design, decide it.
3. **Confirm** — read the *Solution* of the pattern page and compare it with the mechanism; a name alone is not a mechanism.
4. **Check the extensions** — an artifact without complete evidence (4a).
5. **Report** — one entry per step (format below), missing steps first.
6. **Test on request** — write the tests of the section *Verification* of the use case with the skill `payroll-patterns-test`.

## Steps

| Step | Look for | Pattern | Prevents |
|:---|:---|:---|:---|
| 1. Connect through the public API | agents use the public API like any other client; no calls to model endpoints from scripts or services that compute a result | [Deterministic Core, Intelligent Edge](https://patterns.payrollengine.org/patterns/DeterministicCoreIntelligentEdge/) | [Model in the Calculation Path](https://patterns.payrollengine.org/antipatterns/ModelInCalculationPath/) |
| 2. Draft the artifact | the agent's output is a rule, a parameter value or a test, not a decision stored as a result | [Deterministic Core, Intelligent Edge](https://patterns.payrollengine.org/patterns/DeterministicCoreIntelligentEdge/) | — |
| 3. Attach the evidence | parameter values with source and legal reference; rules with tests whose expected values come from outside the system | [Evidence-Backed Parameter](https://patterns.payrollengine.org/patterns/EvidenceBackedParameter/), [External Oracle](https://patterns.payrollengine.org/patterns/ExternalOracle/) | [Coincidental Match](https://patterns.payrollengine.org/antipatterns/CoincidentalMatch/) |
| 4. Accept the artifact | the API rejects an artifact without its evidence; accepted artifacts are reviewed | [Deterministic Core, Intelligent Edge](https://patterns.payrollengine.org/patterns/DeterministicCoreIntelligentEdge/), [Evidence-Backed Parameter](https://patterns.payrollengine.org/patterns/EvidenceBackedParameter/) | — |
| 5. Run the deterministic core | the same inputs give the same results on every run | [Deterministic Core, Intelligent Edge](https://patterns.payrollengine.org/patterns/DeterministicCoreIntelligentEdge/) | — |
| 6. Explain the results | every result the agent reads carries its period and evaluation time; no call to the current time in a tool or adapter that receives an evaluation date | [Evaluation Context Echo](https://patterns.payrollengine.org/patterns/EvaluationContextEcho/), [Audit Replay](https://patterns.payrollengine.org/patterns/AuditReplay/) | [Context Stripping](https://patterns.payrollengine.org/antipatterns/ContextStripping/) |

## Step report

```markdown
### Step <number> — <title>

- **Status:** supported | partial | missing
- **Evidence:** <file:line, configuration or API sample that shows the mechanism or its absence>
- **Pattern:** <pattern name and page URL> — <one sentence on the mechanism for this system>
- **Gap:** <what is missing, and the anti-pattern it lets through>
- **Test:** <the scenario of the use case that shows the gap>
```

## Rules

- **Evidence or no status.** Name the file, line, configuration or API call that shows the mechanism; without it the step stays open.
- **State what the pages state.** Use the names of the use case, patterns and anti-patterns exactly; most patterns are *Proto-patterns*. The values in the examples are illustrative, not statutory.
- **Link, do not copy.** Quote at most a sentence of a page and link it.
- **Product-neutral.** Recommend the pattern, not a specific engine, model or library.
