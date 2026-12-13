# Backpay Field

*Also known as:* Manual Back Pay Entry · *Category:* Anti-pattern · *Refactored solution:* [Origin-Period Recalculation](../patterns/OriginPeriodRecalculation.md)

## Symptoms

- Contributions and tax on a correction follow the rates and ceilings of the payment month, not of the month the correction belongs to.
- A raise paid as back pay attracts no contribution, because the payment month is already at its ceiling.
- Reports per period do not match the corrected history.

## Causes

A correction of earlier periods is entered as an amount in the payment month, in a dedicated back pay wage type. The payrun treats it like any other amount of that month: the rules, rates and ceilings of the payment month apply.

## Consequences

- Rate changes between the origin period and the payment period are ignored.
- Monthly ceilings are applied to the sum of several months, so contributions are too low.
- Statutory reports per period show the correction in the wrong period.

## Refactored Solution

Enter the correction in the period it belongs to, and let the payrun recalculate that period under its own rules — [Origin-Period Recalculation](../patterns/OriginPeriodRecalculation.md). Only the difference between the recalculated and the original result is paid in the current period ([Difference Settlement](../patterns/DifferenceSettlement.md)).

## Structural code

The structural code uses a rate of 10% in P1 and 12% in P3. A correction of 50 for P1, entered as an amount in P3, raises the P3 base to 150 and the contribution to 18 at 12%; P1 stays at 10. Recalculating P1 with a base of 150 gives 15 at 10%, a difference of 5 settled in P3, and P3 keeps its own contribution of 12.

```csharp
--8<-- "Patterns.Examples/BackpayField/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/BackpayField/Structural.output.txt"
```

## Real-world code

The real-world code pays 4,800.00 for January to March. In April, a raise of 300.00 from January is entered; the monthly contribution ceiling is 5,000.00 at 10% — illustrative, not statutory. As a back pay field in April, the base of 6,000.00 is capped at 5,000.00 and the back pay attracts no contribution. Recalculating January to March raises each month to its own ceiling: a back pay contribution of 60.00, 2,000.00 in total instead of 1,940.00.

```csharp
--8<-- "Patterns.Examples/BackpayField/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/BackpayField/RealWorld.output.txt"
```

## Detection

- **Tests** — correct a period before a rate change or under a ceiling; assert the contribution follows the origin period.
- **Checks** — look for wage types or input fields named for back pay, arrears or corrections of earlier months.
- **Reviews** — ask where a retroactive raise is entered: in its period, or as an amount in the current one.

## Related Patterns

- **[Origin-Period Recalculation](../patterns/OriginPeriodRecalculation.md)** — the refactored solution.
- **[Difference Settlement](../patterns/DifferenceSettlement.md)** — pays only the difference in the current period.
- **[Retro Boundary Guard](../patterns/RetroBoundaryGuard.md)** — limits how far back the recalculation reaches.
- Fowler's *Retroactive Event* and *Difference Adjustment* are the classic counterparts.
