# Naive Period Sum

*Also known as:* Double-Counted Year-to-Date · *Category:* Anti-pattern · *Refactored solution:* [Latest-per-Period Aggregation](../patterns/LatestPerPeriodAggregation.md)

## Symptoms

- Year-to-date values are too high after a retroactive correction.
- Cumulative taxes are over-withheld, ceilings are exhausted early, and later contributions are under-collected.
- The error grows with each correction and disappears when the history is rebuilt.

## Causes

After a correction, two results exist for the same period: the original and the corrected one. The aggregation sums every stored result, including the replaced ones.

## Consequences

- Progressive and cumulative calculations use an overstated base.
- Reports differ from the sum of the current payslips.
- The error depends on the number of corrections, so it is hard to reproduce.

## Refactored Solution

Group the results by period and aggregate only the newest result of each period — [Latest-per-Period Aggregation](../patterns/LatestPerPeriodAggregation.md). All results stay stored for audits and differences; only the aggregation consolidates them.

## Structural code

The structural code stores 100 for P1, a correction of P1 to 120, and 100 for P2. The naive sum is 320; the newest result per period gives 220.

```csharp
--8<-- "Patterns.Examples/NaivePeriodSum/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/NaivePeriodSum/Structural.output.txt"
```

## Real-world code

The real-world code withholds a cumulative income tax of 20% of the year-to-date gross above 12,000.00 — illustrative, not statutory. January is paid with 5,000.00 and corrected to 5,200.00; February and March are paid with 5,000.00. The naive sum reaches a year-to-date gross of 20,200.00 and withholds 1,640.00; the newest result per period gives 15,200.00 and 640.00.

```csharp
--8<-- "Patterns.Examples/NaivePeriodSum/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/NaivePeriodSum/RealWorld.output.txt"
```

## Detection

- **Tests** — correct an earlier period, then assert the year-to-date value equals the sum of the current results; [Double-Run Regression](../patterns/DoubleRunRegression.md) catches it systematically.
- **Checks** — search for sums over stored results that do not group by period.
- **Reviews** — ask for every cumulative value how a corrected period is counted.

## Related Patterns

- **[Latest-per-Period Aggregation](../patterns/LatestPerPeriodAggregation.md)** — the refactored solution.
- **[Origin-Period Recalculation](../patterns/OriginPeriodRecalculation.md)** — creates the second result of a period.
- **[Baseline Preservation](../patterns/BaselinePreservation.md)** — keeps the original result, which the naive sum then counts.
- **[Double-Run Regression](../patterns/DoubleRunRegression.md)** — detects the double counting.
