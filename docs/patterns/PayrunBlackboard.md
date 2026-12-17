---
status: classic
---

# Payrun Blackboard

*Also known as:* Runtime Values · *Category:* Calculation · *Maturity:* Proto-pattern

## Intent

Let calculation steps exchange intermediate state through blackboards scoped to the run and to the employee, and keep that state out of the stored results.

## Context

Wage types exchange most information through results: a wage type reads the value of a lower wage type. Some information is not an amount — a contribution category, a flag, a list of applied rules — and some accumulates across employees, such as the employer cost of the whole run.

## Problem

How do steps share intermediate state that is not a result?

## Forces

- Storing every intermediate value as a wage type result clutters the payslip and the result store.
- Recomputing the information in every consumer duplicates the logic and can diverge.
- Information about one employee must not reach the next employee.
- Information across employees — totals of the run — needs a scope wider than the employee.

## Solution

Provide two blackboards: one for the run and a fresh one for every employee. A producer step posts an entry; later consumer steps read it, with a default when the producer posted nothing. The employee blackboard is discarded at the end of the employee, the run blackboard at the end of the run. What must survive is saved explicitly as a result at the end of the respective scope.

## Structure

```mermaid
classDiagram
  class Blackboard {
    +Set(key, value)
    +Get(key, default)
  }
  class Run {
    +Execute(subjects)
  }
  class Producer {
    <<step>>
  }
  class Consumer {
    <<step>>
  }
  Run --> Blackboard : run scope
  Run ..> Blackboard : new per subject
  Producer ..> Blackboard : posts
  Consumer ..> Blackboard : reads
```

## Participants

- **Blackboard** (`Runtime`)
    - intermediate state of a scope, never stored as a result
- **Run** (`Payrun`)
    - holds the run blackboard and creates a fresh blackboard for every subject
- **Producer** (wage type 20)
    - posts an entry only when it has something to say
- **Consumer** (wage types 6000 and 6600)
    - reads the entry, with a default

## Structural code

The structural code runs two subjects. The producer posts X for e1 only; the consumer reads 1 for e1 and 0 for e2. The run blackboard counts subjects and flags across the run. With one subject blackboard for all subjects, e2 reads the X posted for e1.

```csharp
--8<-- "Patterns.Examples/PayrunBlackboard/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/PayrunBlackboard/Structural.output.txt"
```

## Real-world code

The real-world code determines a contribution category in wage type 20: an employee with a salary up to an illustrative, not statutory threshold is posted as Exempt; without an entry, the category is Regular. The social contribution and the employer contribution read the category: lena.roth is exempt and pays nothing, the employer pays 30%; anna.meyer pays 10% like the employer. The payrun runtime accumulates the total employer cost across employees and saves it as a payrun result at the end; the runtime values themselves are not stored. With one runtime for all employees, anna.meyer inherits the category of lena.roth.

```csharp
--8<-- "Patterns.Examples/PayrunBlackboard/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/PayrunBlackboard/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Steps share non-monetary state without cluttering the results.
- The logic that determines the state exists once, in the producer.
- Run-wide totals need no second pass over the results.

**Liabilities**

- Blackboard entries are invisible in the results; a wrong entry is harder to trace than a wrong result.
- The producer must run before the consumers — the blackboard relies on the pipeline order.
- A run blackboard that accumulates across employees depends on the employees processed; a restarted or partial run sees a partial total.

## Known Uses

- **Payroll Engine** — processing data can be accumulated per payrun (`PayrunRuntime`) or per employee (`EmployeeRuntime`) and saved at the end of the sequence as results ([Payrun Scripting](https://payrollengine.org/Roles/Regulator/Automation/#payrun-scripting)); no-code actions get and set runtime values ([Runtime](https://payrollengine.org/Api/NoCode/Payrun/#runtime)).
- **Oracle Fusion Cloud HCM** (partial) — the working storage area lets fast formulas set and read named values across formulas, with a default when an item is missing; a per-employee scope is obtained only by keying the items with the payroll relationship action ID ([Overview of Working Storage Area](https://docs.oracle.com/en/cloud/saas/human-resources/oapff/overview-of-working-storage-area.html), [Dynamic Federal and Provincial Tax Exemption](https://docs.oracle.com/en/cloud/saas/readiness/hcm/26c/payr-26c/26C-payroll-wn-f50351.htm)).

## Related Patterns

- **Blackboard** (POSA) — the classic pattern; here scoped to run and employee and discarded at the end.
- **[Ordinal Pipeline](OrdinalPipeline.md)** — the order guarantees that producers run before consumers.
- **[Constrained Accumulator](ConstrainedAccumulator.md)** — the alternative for amounts that belong in a total.
