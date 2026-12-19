---
name: payroll-patterns-data-entry
description: Check or design how a payroll system — or any system that applies effective-dated rules to effective-dated data period by period — derives its data entry from its rules, with the use case Design the Data Entry of the Payroll Patterns pattern language (fields declared by the regulations, availability conditions, validation before storage, derived defaults, slots, change sets). Use when the user designs entry forms for payroll data per country or employer, conditional fields, validation or defaults, or when invalid input reaches the payrun.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Data Entry

This skill applies the use case [Design the Data Entry](https://patterns.payrollengine.org/usecases/DesignDataEntry/) of the [Payroll Patterns](https://patterns.payrollengine.org/) to the system at hand: it walks the steps of the use case, finds the mechanism of each step in the system, and reports the steps that are missing.

The pages are the source. Read the use case page first, and the page of a pattern or anti-pattern before reporting on it. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Read the use case** — goal, preconditions, postconditions, steps and extensions.
2. **Map the steps** — for each step of the table below, find the mechanism in code, schema and data; in a new design, decide it.
3. **Confirm** — read the *Solution* of the pattern page and compare it with the mechanism; a name alone is not a mechanism.
4. **Check the extensions** — concurrent instances of the same data (6a), an overridden default (6b), an invalid change or an unavailable case (7a).
5. **Report** — one entry per step (format below), missing steps first.
6. **Test on request** — write the tests of the section *Verification* of the use case with the skill `payroll-patterns-test`.

## Steps

| Step | Look for | Pattern | Prevents |
|:---|:---|:---|:---|
| 1. Declare the fields | fields with value type, choices and conditions declared in the regulation layers, not in screens | [Regulation-Driven Form](https://patterns.payrollengine.org/patterns/RegulationDrivenForm/), [Addressable Value](https://patterns.payrollengine.org/patterns/AddressableValue/) | [Untyped EAV](https://patterns.payrollengine.org/antipatterns/UntypedEav/) |
| 2. Attach availability conditions | a condition per case or field over the values entered so far | [Progressive Availability](https://patterns.payrollengine.org/patterns/ProgressiveAvailability/) | — |
| 3. Declare the validation | ranges, formats and rules across fields declared per case | [Validate at the Gate](https://patterns.payrollengine.org/patterns/ValidateAtTheGate/) | — |
| 4. Declare the derived defaults | a build rule per dependent field that runs on every input change | [Derived Default](https://patterns.payrollengine.org/patterns/DerivedDefault/) | — |
| 5. Build the form | the form composed from the fields of the layers in level order | [Regulation-Driven Form](https://patterns.payrollengine.org/patterns/RegulationDrivenForm/) | — |
| 6. Enter the values | only available fields offered; derived defaults follow their inputs | [Progressive Availability](https://patterns.payrollengine.org/patterns/ProgressiveAvailability/), [Derived Default](https://patterns.payrollengine.org/patterns/DerivedDefault/) | — |
| 7. Validate and store the change | the whole change validated before any value is stored, stored as one change set; no format or range checks in calculation code | [Validate at the Gate](https://patterns.payrollengine.org/patterns/ValidateAtTheGate/), [Case Change](https://patterns.payrollengine.org/patterns/CaseChange/) | [Late Validation](https://patterns.payrollengine.org/antipatterns/LateValidation/) |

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
