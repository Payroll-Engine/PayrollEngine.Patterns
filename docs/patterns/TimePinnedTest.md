---
status: payroll
---

# Time-Pinned Test

*Also known as:* Clock-Free Test · *Category:* Verification · *Maturity:* Proto-pattern

## Intent

Make transaction time, valid time and evaluation time explicit in the test data, so that a test gives the same result on every run date.

## Context

Payroll results depend on three times: when a value became known (transaction time), from when it applies (valid time) and as of when the calculation looks at the data (evaluation time). A system that defaults a missing time to the current date makes every test depend on the day it runs.

## Problem

How does a payroll test stay valid when it runs months or years after it was written?

## Forces

- A value imported without a transaction time is created "now"; a test evaluated at a fixed past date no longer sees it on a later run.
- A calculation without an evaluation time looks at the data "now"; a test of a payslip as paid sees later corrections.
- A test that passes today and fails next year erodes trust in the whole suite.
- Setting every time on every row is tedious; a default for the whole test file keeps the data readable.

## Solution

Write every time the calculation depends on into the test data. Set a created date for the whole test file, earlier than every evaluation date, and an explicit created date for rows whose knowledge time matters — a retroactive change. Give every payrun job of the test an evaluation date. The test then pins its own clock: the result depends on the data only.

## Structure

```mermaid
classDiagram
  class Clock {
    +Now
  }
  class Row {
    +Value
    +Start
    +Created
  }
  class TestCase {
    +Rows
    +EvaluationDate
    +Execute(clock, period) decimal
  }
  class ValueStore {
    +Resolve(period, evaluation) decimal
  }
  TestCase o-- Row
  TestCase ..> ValueStore : imports into
  TestCase ..> Clock : only for missing times
```

## Participants

- **Clock** (the run date)
    - the wall clock of the test run; consulted only for times the test leaves open
- **Row** (`CaseValue`)
    - a test value with valid time and transaction time
- **TestCase** (`EmployeeTest`)
    - rows, evaluation time and expectation
- **ValueStore** (`Payrun`)
    - the system under test; resolves a value of a period as known at the evaluation time

## Structural code

The structural code tests the value of January as known on 1 February: 10, before a correction to 12 created on 10 March. With all times pinned, the test passes on both run dates. Taking the evaluation time from the clock lets the later run see the correction; taking the created time from the clock makes the value invisible to the later run.

```csharp
--8<-- "Patterns.Examples/TimePinnedTest/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/TimePinnedTest/Structural.output.txt"
```

## Real-world code

The real-world code is an employee payrun test with a salary of 5,000 and a retroactive raise to 5,400 entered on 20 February. One job tests January as paid on 31 January, the other January as recalculated on 28 February. With a created object date and evaluation dates, the test passes on every run date. Without the created object date, the salary is created on the run date and the payslip as paid is empty; without evaluation dates, the payslip as paid already contains the raise.

```csharp
--8<-- "Patterns.Examples/TimePinnedTest/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/TimePinnedTest/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Tests are reproducible on every run date and on every machine.
- Tests can express knowledge states — a payslip as paid and as recalculated — that are otherwise untestable.
- A failing test points to a change in the rules, not to the calendar.

**Liabilities**

- The test author must understand the three times; a wrong created date produces a test that passes for the wrong reason.
- Test data becomes longer; the file-level default keeps it manageable.
- Tests that are meant to follow the current date — a smoke test of the current period — must be marked as such.

## Known Uses

- **Payroll Engine** — test objects without a created timestamp get the current date, and an object created after the evaluation date is invisible to the payrun; `createdObjectDate` anchors all objects of a test in the past ([Use createdObjectDate](https://payrollengine.org/Concepts/BestPracticesTesting/#use-createdobjectdate-to-anchor-all-test-objects-in-the-past)). Created controls system visibility, start controls payroll effectivity ([created and start](https://payrollengine.org/Concepts/BestPracticesTesting/#created-must-be-evaluation-date-start-controls-effectivity)).

## Related Patterns

- **[Tritemporal Event Sourcing](TritemporalEventSourcing.md)** — the three times the test pins.
- **[Evaluation Point](EvaluationPoint.md)** — the evaluation time as an input of the calculation.
- **[Audit Replay](AuditReplay.md)** — the payslip as paid, reproduced by the same mechanism.
- **[External Oracle](ExternalOracle.md)** — where the expected values of the test come from.
