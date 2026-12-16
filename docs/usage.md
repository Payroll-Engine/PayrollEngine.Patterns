---
description: How to use the payroll pattern language — run the C# examples and their tests, and apply the language with AI agents through llms.txt and agent skills.
---

# Usage

The language can be used in two ways: by running its code examples and tests, and by letting an AI agent apply it to an existing system.

## Code Examples

All examples are plain C# (.NET 10) without dependencies. The code shown on a page is included from the compiled source, and a test asserts that each example writes exactly the output shown.

The examples are in [`Patterns.Examples`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/Patterns.Examples), one folder per pattern or anti-pattern; the tests are in [`Patterns.Tests`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/Patterns.Tests). Clone the repository and run the tests, or a single example:

```
dotnet run --project Patterns.Tests
dotnet run --project Patterns.Runner -- EvaluationPoint.RealWorld
```

## AI Agents

Language models find the site index in [`llms.txt`](https://patterns.payrollengine.org/llms.txt) and the text of all pages in one file in [`llms-full.txt`](https://patterns.payrollengine.org/llms-full.txt).

Agent skills apply the language to an existing system:

- [`payroll-patterns-review`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-review) — reviews the system for the anti-patterns ([Review an Existing System](start.md#review))
- [`payroll-patterns-test`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-test) — writes its regression tests ([Test and Release Rule Changes](start.md#testing))
- [`payroll-patterns-known-use`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-known-use) — drafts the report of a known use ([Maturity](index.md#maturity))

Copy the folder of a skill into the skill folder of your agent, for example `.cursor/skills/` or `.claude/skills/`.
