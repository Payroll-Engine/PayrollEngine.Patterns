---
status: payroll
---

# Period Assignment

*Also known as:* Cycle Assignment, Regulation Date · *Category:* Temporal · *Maturity:* Proto-pattern

## Intent

Declare once per calendar which date of a pay period — its pay date or its period end — assigns the period to its cycle and to its rule version, so that the tax year and the rules of a period cannot disagree.

## Context

A payroll calculates periods, accumulates results per cycle — usually the tax year — and applies rule versions that change at a cycle boundary. The periods do not follow the cycle: a bi-weekly period crosses the year change, and a monthly salary is often paid in the following month.

## Problem

Which date of a period decides the cycle it is counted in and the rule version it is calculated with?

## Forces

- A period has several dates — its start, its end and its pay date — and around a cycle boundary they fall into different cycles.
- Jurisdictions differ: some attribute pay to the year in which it is paid, others to the period in which it was earned.
- Cycle and rule version belong together: the rate of the old year applied against the ceiling of the new year is a result that no rule set describes.
- When every rule chooses its date itself, two rules of the same payroll choose differently.
- A recalculation must assign the period as the original run did, even when the pay date of that run was set by hand.

## Solution

Declare the **assignment** once, in the calendar of the payroll: by pay date or by period end. For every period the calendar derives one **assignment date** from it, and this date alone selects both the cycle of the period and the version of all versioned data — rule sets, tables and parameters. A rule never chooses a date; it reads the cycle and receives its version.

Store the pay date with the run and with its results. A recalculation of the period reuses the stored pay date, so that the period stays in its cycle. Time data is not affected: values that start and end within a period are still resolved by the days of the period.

## Structure

```mermaid
classDiagram
  class Period {
    +Name
    +Start
    +End
    +PayDate
  }
  class Assignment {
    <<enumeration>>
    PayDate
    PeriodEnd
  }
  class Calendar {
    +Assignment
    +AssignmentDate(period) DateTime
    +Cycle(period) int
  }
  class Version {
    +Name
    +ValidFrom
  }
  class VersionedData {
    +Append(version)
    +Active(date) Version
  }
  class Engine {
    +Assign(period) Assigned
  }
  Calendar --> Assignment
  Calendar ..> Period
  VersionedData o-- "*" Version
  Engine --> Calendar
  Engine --> VersionedData
```

## Participants

- **Period** (`PayrunJob`)
    - a period with its start, its end and its pay date; the pay date is stored with the run
- **Assignment** (`CycleAssignment`)
    - the declared date of a period: its pay date or its period end
- **Calendar** (`PayCalendar`)
    - declares the assignment once; derives the assignment date and the cycle of a period
- **Version** (`RateVersion`)
    - versioned data with a valid-from date
- **VersionedData** (`RateTable`)
    - returns the one version valid on a date
- **Engine** (`Payroll`)
    - takes the cycle and the version of a period from the assignment date of the calendar

## Structural code

The structural code uses cycles of ten days and a version `v2` that starts with the second cycle. Period `P1` lies and is paid in the first cycle; every engine assigns it to cycle 1 and `v1`. Period `P2` ends on the last day of the first cycle and is paid in the second: assigned by pay date it belongs to cycle 2 with `v2`, assigned by period end to cycle 1 with `v1`. The undeclared engine takes the cycle from the pay date and the version from the period start — cycle 2 with `v1`, a combination that neither assignment produces.

```csharp
--8<-- "Patterns.Examples/PeriodAssignment/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/PeriodAssignment/Structural.output.txt"
```

## Real-world code

The real-world code pays a monthly salary of 6,000 on the 5th of the following month. The contribution rate rises from 10% to 11% in 2027, and the salary is contributory up to an annual ceiling of 70,000 — all values are illustrative, not statutory. December 2026 is paid on 5 January 2027. Assigned by period end, it is the twelfth period of the tax year 2026: 66,000 are used, 4,000 are contributory at 10%. Assigned by pay date, it is the first period of the tax year 2027 and contributory in full at 11%. Rules that choose their dates themselves apply the rate of 2026 against the ceiling of 2027 and return 600.00, which matches neither assignment.

The last line pays the December salary early, on 30 December. Assigned by pay date, the period moves into the tax year 2026, which then holds thirteen periods; the ceiling is used up and the contribution is zero.

```csharp
--8<-- "Patterns.Examples/PeriodAssignment/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/PeriodAssignment/RealWorld.output.txt"
```

## Consequences

**Benefits**

- The cycle and the rule version of a period always agree; the decision is made once, not in every rule.
- The same rules serve jurisdictions of both kinds; only the calendar differs.
- A recalculation assigns the period as the original run did.

**Liabilities**

- With an assignment by pay date, a cycle has no fixed number of periods: an early or late payment moves a period into the neighbouring cycle. Rules that assume a fixed number of periods per cycle are wrong.
- The assignment cannot be changed once periods are calculated; earlier periods would change their cycle.
- Two dates are in play: the assignment date selects the versioned data, the days of the period select the time data. A value that starts on the first day of the new year is not part of a December period paid in January.

## Known Uses

- **Payroll Engine** — every payrun job has a pay date, stored on the job and on its results; the calendar assigns a period to its cycle and to the regulation date by the pay date or by the period end, and regulations and lookups are resolved at the regulation date ([Release 1.2.0](https://payrollengine.org/Resources/Releases/#v120-nov-2026)). The test [PayDate.Test](https://github.com/Payroll-Engine/PayrollEngine/tree/main/Tests/PayDate.Test) runs the same payroll under both assignments, including the retroactive recalculation with the pay date of the original job.
- **Dayforce** (partial) — each pay group declares once, then read-only, whether the pay date or the pay period end date qualifies employees for payroll policy and mapping rules, and a second setting dates the earnings generated in payroll in the same way; all pay groups of a country must use the same option, and the settings do not cover the tax year or the version of tax tables ([Configure Default Date for Payroll Policy Rule and Mapping Qualifiers](https://help.dayforce.com/r/ImplementationGuide/Dayforce-Implementation-Guide/Configure-Default-Date-for-Payroll-Policy-Rule-and-Mapping-Qualifiers), [Configure Default Date for Generated Earnings](https://help.dayforce.com/r/ImplementationGuide/Dayforce-Implementation-Guide/Configure-Default-Date-for-Generated-Earnings)).
- **Oracle Fusion Cloud HCM** (partial) — the payroll run date of a payroll definition, predefined per country and typically based on the date earned or the date paid, retrieves the effective values and identifies the statutory period; element entries are processed by the date earned, and the process date of a submission overrides the predefined date ([Overview of Payroll Definitions](https://docs.oracle.com/en/cloud/saas/human-resources/fapid/overview-of-payroll-definitions.html), [Statutory and Earning Periods](https://docs.oracle.com/en/cloud/saas/human-resources/faigp/statutory-and-earning-periods.html), [Payroll Definitions and Time Periods: Overview](https://docs.oracle.com/en/cloud/saas/human-resources/fahbo/payroll-definitions-and-time-periods-overview.html)).
- **SAP ERP HCM** (partial) — when the payroll periods are generated, an indicator declares whether the start date, the end date or the payday determines the period number in the fiscal year, so a weekly period paid in January can become period 01 of the new year; payroll reads the infotypes with the start and end dates of the period, not with the declared date ([Period Number](https://help.sap.com/docs/HR_RENEWAL_SPV/2e3260fb541e4489b509e98484870f35/463ec2531bb9b44ce10000000a174cb4.html), [Payroll Period](https://help.sap.com/docs/ERP_HCM_SPV/7adb1bdc7daf4f89ab93d2b61208a494/433ec2531bb9b44ce10000000a174cb4.html)).

## Related Patterns

- **[Stepped vs. Continuous Validity](SteppedVsContinuousValidity.md)** — the parent pattern: the assignment date selects the one version of a period.
- **[Applicability vs. Knowledge](ApplicabilityVsKnowledge.md)** — the assignment date is the applicability filter of the rule versions.
- **[Latest-per-Period Aggregation](LatestPerPeriodAggregation.md)** — aggregates the periods of the cycle that the assignment defines.
- **[Origin-Period Recalculation](OriginPeriodRecalculation.md)** — recalculates a period with its stored pay date.
- Accounting: *cash basis* and *accrual basis* — the two principles of attributing an amount to a period; the assignment declares which one a payroll follows.
