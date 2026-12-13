---
status: classic
---

# Period Guard

*Also known as:* Payrun Start Check · *Category:* Calculation · *Maturity:* Proto-pattern

## Intent

Check the run context — the tables and parameters of the period — before the first calculation, and abort the run when it is incomplete.

## Context

A payrun reads statutory tables and parameters for the period it calculates: tax rates, contribution rates, ceilings. They are valid per year and imported separately from the rules. At the turn of the year, the payrun for January may start before the new tables are imported.

## Problem

How does a run avoid calculating with missing tables?

## Forces

- A missing lookup value reads as zero or as a default; the calculation completes and produces plausible-looking payslips — without tax.
- Checking in every wage type duplicates the check and still produces a partial run.
- A missing table is a property of the run, not of an employee; it fails for all employees alike.
- An aborted run must be clearly distinguishable from a run with zero results.

## Solution

Run a guard at the start of the run, before the first employee. The guard checks the run context only — that every table and parameter the rules need exists for the period — and names what is missing. When the check fails, the run is aborted without results. Employee data is not the guard's concern; it belongs to validation at entry.

## Structure

```mermaid
classDiagram
  class RunContext {
    +Has(table, period) bool
    +Value(table, period) decimal
  }
  class Guard {
    +Check(context, period) reason
  }
  class Run {
    +Execute(period, subjects) result
  }
  Run --> Guard : first
  Run --> RunContext
  Guard ..> RunContext
```

## Participants

- **RunContext** (`LookupStore`)
    - the tables per period; a missing value reads as zero
- **Guard** (`PayrunStartGuard`)
    - checks that every required table exists for the period and names the missing ones
- **Run** (`PayrunJob`)
    - asks the guard first; a violation stops the run before the first subject

## Structural code

The structural code holds a table for 2026 only. The run for 2026 calculates; the run for 2027 without the guard yields zeros for both subjects. With the guard, the run for 2027 is aborted before any calculation.

```csharp
--8<-- "Patterns.Examples/PeriodGuard/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/PeriodGuard/Structural.output.txt"
```

## Real-world code

The real-world code holds the lookups IncomeTaxRate and ContributionRate for 2026 — illustrative, not statutory. The January 2027 payrun without a guard pays both employees their full salary as net, with zero tax and contribution. With the payrun start guard, the job is aborted before the first employee and names both missing lookups. After the 2027 data import, the same job passes the guard and calculates.

```csharp
--8<-- "Patterns.Examples/PeriodGuard/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/PeriodGuard/RealWorld.output.txt"
```

## Consequences

**Benefits**

- A missing table stops the run instead of producing payslips without tax.
- The abort reason names what is missing; the fix is an import, not a debugging session.
- The check runs once per run, not once per employee or wage type.

**Liabilities**

- The guard must list the tables the rules need; a table added to the rules but not to the guard is not protected.
- A guard that checks too much — employee data, optional tables — aborts legitimate runs.
- A table that exists but contains wrong values passes the guard.

## Known Uses

- **Payroll Engine** — the `Payrun Start` function runs before the first employee and returns whether the payrun continues ([Scripting functions](https://payrollengine.org/Roles/Regulator/Automation/#scripting-functions), [Payrun Scripting](https://payrollengine.org/Roles/Regulator/Automation/#payrun-scripting)).

## Related Patterns

- **Fail Fast** — the classic principle, applied to the run context.
- **[Ordinal Pipeline](OrdinalPipeline.md)** — the guard runs before the first step.
- **[Rules/Data Separation](RulesDataSeparation.md)** — the tables the guard checks are imported as a data regulation.
- **[Validate at the Gate](ValidateAtTheGate.md)** — the counterpart for employee data, checked at entry.
