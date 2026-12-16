---
description: How the pages of the payroll pattern language are structured — the sections of a pattern page and of an anti-pattern page, each with runnable code.
---

# Methodology

Every page of the language follows a fixed structure, so that patterns and anti-patterns can be read, compared and reviewed in the same way. Each page comes with runnable code: once with abstract role names, once in a payroll scenario.

## Patterns

Every pattern page follows the same structure:

| Section | Content |
|:---|:---|
| **Intent** | The pattern in one sentence |
| **Context, Problem, Forces** | When the pattern applies and which concerns it balances |
| **Solution** | The resolution, independent of a specific implementation |
| **Structure** | Class diagram of the participants |
| **Participants** | The roles, with the class names of the real-world code in parentheses |
| **Structural code** | The pattern with abstract role names, runnable, with output |
| **Real-world code** | The pattern in a payroll scenario, runnable, with output |
| **Consequences** | Benefits and liabilities |
| **Known Uses** | Systems that apply the pattern |
| **Related Patterns** | Patterns in this language and in established catalogs |

## Anti-Patterns

An anti-pattern is a recurring solution that looks reasonable and produces wrong results. Each anti-pattern page shows the mistake and its refactored solution side by side, in the same runnable code:

| Section | Content |
|:---|:---|
| **Symptoms** | What shows in payslips, reports and runs |
| **Causes** | The design decision that produces the symptoms |
| **Consequences** | What the anti-pattern costs over time |
| **Refactored Solution** | The pattern that removes the cause |
| **Structural code** | Anti-pattern and refactored solution with abstract role names, runnable, with output |
| **Real-world code** | Both in a payroll scenario, runnable, with output |
| **Detection** | Tests, checks and reviews that find the anti-pattern |
| **Related Patterns** | Patterns in this language and in established catalogs |
