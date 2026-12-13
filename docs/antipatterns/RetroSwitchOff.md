# Retro Switch-off as Workaround

*Also known as:* Disabled Retro · *Category:* Anti-pattern · *Refactored solution:* fix the cause, keep retro detection on

## Symptoms

- Retroactive changes are never paid: no back pay in the current run, none in any later run.
- The pending changes disappear after a run with retro switched off.
- The workaround was introduced to get a failing payrun through the deadline.

## Causes

A retro sub-run fails — a missing lookup, a broken script, a closed period — and retro detection is switched off to let the payrun finish. Switching off retro does not only skip the recalculation: the run also marks the pending changes as processed.

## Consequences

- Back pay is lost for good; switching retro on again does not bring it back.
- Employees are underpaid or overpaid, and nobody notices until a complaint or an audit.
- The cause of the failure stays in the system and fails the next retro run.

## Refactored Solution

Fix the cause of the failing retro run — provide the missing data, repair the script, or limit the reach with a [Retro Boundary Guard](../patterns/RetroBoundaryGuard.md) — and keep retro detection on, so the pending changes are settled by [Origin-Period Recalculation](../patterns/OriginPeriodRecalculation.md). Payroll Engine documents this consumption explicitly: a payrun with retro mode none suppresses the retro sub-runs and consumes the pending mutations ([RetroPayMode None](https://payrollengine.org/Concepts/BestPracticesDesign/#retropaymodenone-suppresses-retro-sub-runs-and-consumes-pending-mutations)).

## Structural code

The structural code has a pending change of +10 for P1. A run with retro off settles 0 and leaves no pending change; the next run settles 0 as well. A run with retro on settles 10.

```csharp
--8<-- "Patterns.Examples/RetroSwitchOff/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RetroSwitchOff/Structural.output.txt"
```

## Real-world code

The real-world code enters a raise of 300.00 from February in April. The retro run of February fails, because its lookup is missing. With retro switched off, April pays no back pay, and May pays none either: the raise for February and March is lost. With the lookup provided and retro kept on, April pays 600.00.

```csharp
--8<-- "Patterns.Examples/RetroSwitchOff/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RetroSwitchOff/RealWorld.output.txt"
```

## Detection

- **Tests** — enter a retroactive change, run with the production retro setting, and assert the back pay.
- **Checks** — report every payrun job that ran with retro switched off, together with the pending changes it consumed.
- **Reviews** — treat a retro switch-off as an incident: ask for the cause and the plan to settle the consumed changes.

## Related Patterns

- **[Origin-Period Recalculation](../patterns/OriginPeriodRecalculation.md)** — what the switch-off suppresses.
- **[Retro Boundary Guard](../patterns/RetroBoundaryGuard.md)** — the deliberate way to limit retro, instead of switching it off.
- **[Period Guard](../patterns/PeriodGuard.md)** — finds missing data before the run, not in a retro sub-run.
