---
status: payroll
---

# Retro Boundary Guard

*Also known as:* Retro Limit · *Category:* Correction · *Maturity:* Proto-pattern

## Intent

Check every period that a retroactive recalculation would touch against declared boundaries — closed tax years, separately taxed payments — and abort the recalculation with a reason before any period is recalculated.

## Context

Retroactive recalculation is automatic (Origin-Period Recalculation). Some periods must not be recalculated: the tax year is closed and reported, or a one-time payment was taxed with a special method.

## Problem

How can automatic retroactive recalculation stop at periods that must not be touched?

## Forces

- Automatic recalculation is the normal case and should stay automatic.
- A recalculation across a closed tax year changes reported values that can no longer be corrected this way.
- A correction can be legitimate and still require a different treatment, outside the payrun.
- A partial recalculation — some periods recalculated, others not — is worse than none.

## Solution

Declare the boundaries as objects that judge a period for a correction request. Before the payrun recalculates anything, a guard determines all affected periods and asks every boundary about every period. The first violation aborts the whole recalculation and reports its reason, so that the case is handled outside the automatic path; without a violation the plan lists the periods to recalculate.

## Structure

```mermaid
classDiagram
  class RetroGuard {
    +Plan(from, current) RetroPlan
  }
  class IBoundary {
    <<interface>>
    +Violation(period) string
  }
  class ClosedBoundary {
    +ClosedThrough
  }
  class LockedBoundary {
    +Locked
  }
  class RetroPlan {
    +Periods
    +Reason
  }
  RetroGuard --> "*" IBoundary
  RetroGuard ..> RetroPlan
  IBoundary <|.. ClosedBoundary
  IBoundary <|.. LockedBoundary
```

## Participants

- **RetroGuard** (`RetroGuard`)
    - checks every affected period before anything is recalculated
- **IBoundary** (`IRetroBoundary`)
    - judges whether a period may be recalculated for a correction
- **ClosedBoundary, LockedBoundary** (`ClosedTaxYear`, `OneTimePayment`)
    - the concrete boundaries
- **RetroPlan** (`RetroPlan`)
    - the periods to recalculate, or the reason for the abort

## Structural code

The structural code closes the periods up to P2 and locks P4. A correction from P5 is recalculated; a correction from P1 aborts because P1 is closed; a correction from P3 aborts at P4 — P3 is not recalculated on its own.

```csharp
--8<-- "Patterns.Examples/RetroBoundaryGuard/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RetroBoundaryGuard/Structural.output.txt"
```

## Real-world code

The real-world code guards a payrun in March 2026: the tax year 2025 is closed, and a bonus paid in January 2026 was taxed separately. A salary correction from February is recalculated; a salary correction from November 2025 aborts at the closed tax year; a bonus correction for January aborts at the one-time payment — while a salary correction across January would pass, because the boundary concerns the bonus only.

```csharp
--8<-- "Patterns.Examples/RetroBoundaryGuard/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RetroBoundaryGuard/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Automatic recalculation stays automatic, within declared limits.
- No partial recalculation: the plan is all or nothing.
- The reason for an abort tells the user which treatment the case needs.

**Liabilities**

- Aborted cases need a manual or separate process; the guard only routes them.
- Boundaries must be maintained: every year closing adds one.

## Known Uses

- **Payroll Engine** (partial) — the number of prior cycles eligible for retroactive recalculation can be limited per payrun, down to the current cycle only ([Retro Period Limit](https://payrollengine.org/Concepts/Payrun/Execution/#retro-period-limit)).
- **Oracle Fusion Cloud HCM** (partial) — a static earliest retroactive processing date and a rolling period in months limit retropay to the later of both dates; updates before it aren't recalculated. The boundary moves the start date instead of aborting with a reason ([Payroll Process Configuration Parameters](https://docs.oracle.com/en/cloud/saas/human-resources/fapid/payroll-process-configuration-parameters.html)).
- **SAP ERP HCM** (partial) — retroactive accounting stops at the retroactive accounting limit, the most recent of the limit of the payroll area, the personal limit in the payroll status (infotype 0003) and the hiring date ([Retroactive Accounting](https://help.sap.com/docs/ERP_HCM_SPV/7adb1bdc7daf4f89ab93d2b61208a494/493ec2531bb9b44ce10000000a174cb4.html)).
- **Workday** (partial) — the No Retro Processing Prior To date limits retro per worker, set from a tenant-wide maximum number of months, for example to exclude previous tax years. An unsupported retro event moves the date past itself, and supported events before it are ignored — a partial recalculation instead of an abort ([Setup Considerations: Retroactive Pay Processing](https://doc.workday.com/admin-guide/en-us/payroll/retroactive-payroll/process-retroactive-payroll/wjo1553036080961.html)).

## Related Patterns

- **[Origin-Period Recalculation](OriginPeriodRecalculation.md)** — the recalculation that the guard limits.
- **[Period Guard](PeriodGuard.md)** — the same fail-fast principle for the run context.
- **[Validate at the Gate](ValidateAtTheGate.md)** — rejects invalid data before it reaches the payrun.
- **[Retro Switch-off as Workaround](../antipatterns/RetroSwitchOff.md)** (anti-pattern) — retro switched off instead of limited.
