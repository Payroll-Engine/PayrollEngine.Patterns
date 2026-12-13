# Whitelist Selection

*Also known as:* Inclusion Filter · *Category:* Anti-pattern · *Refactored solution:* Exception Blacklist (idiom)

## Symptoms

- A wage type is silently missing from a payrun; no error, no warning.
- The missing wage type was added recently, or by another layer.
- Net pay is too high or too low by exactly the missing amount.

## Causes

A run selects its steps by inclusion: only wage types tagged with an included cluster are calculated. A new wage type without the tag is left out — the selection fails open toward omission.

## Consequences

- Every new wage type must be tagged in every run that should contain it; one forgotten tag breaks the payslip.
- Layers that add wage types must know the clusters of all runs.
- The omission is invisible until someone compares the net pay by hand.

## Refactored Solution

Select by exclusion: every wage type runs unless it carries a cluster that the run excludes. New wage types are calculated by default, and only the exceptions — statistics, simulations, special runs — need a tag. This is a framework idiom rather than a pattern: Payroll Engine payrolls define cluster sets with included and excluded clusters ([Payroll Clusters](https://payrollengine.org/Concepts/PayrollModel/#payroll-clusters)).

## Structural code

The structural code has steps 10 and 20 tagged Main, step 30 added later without a tag, and step 40 tagged Statistic. Including Main runs 10 and 20; excluding Statistic runs 10, 20 and 30.

```csharp
--8<-- "Patterns.Examples/WhitelistSelection/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/WhitelistSelection/Structural.output.txt"
```

## Real-world code

The real-world code calculates a base salary of 5,000.00, an income tax of 10% and a pension of 5% — illustrative, not statutory — and the net salary. The pension wage type was added without a cluster. The included cluster set Payslip skips it, and the net salary is 4,500.00; the excluded cluster set Statistic calculates it, and the net salary is 4,250.00.

```csharp
--8<-- "Patterns.Examples/WhitelistSelection/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/WhitelistSelection/RealWorld.output.txt"
```

## Detection

- **Tests** — compare the calculated wage types of a run with the full list; a wage type missing without an exclusion is an error.
- **Checks** — list wage types without any cluster and the runs that select by inclusion.
- **Reviews** — ask, when a wage type is added, which runs will calculate it without further changes.

## Related Patterns

- **[Ordinal Pipeline](../patterns/OrdinalPipeline.md)** — the run whose steps are selected.
- **[Layered Regulation](../patterns/LayeredRegulation.md)** — upper layers add wage types that lower-layer selections do not know.
- **[Stub Wage Type](../patterns/StubWageType.md)** — a placeholder that must not be skipped by a selection.
