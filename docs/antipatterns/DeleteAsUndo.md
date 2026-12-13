# Delete as Undo

*Also known as:* Hard Delete Correction · *Category:* Anti-pattern · *Refactored solution:* [Case Change](../patterns/CaseChange.md) with a compensating cancellation

## Symptoms

- A replay of an earlier payslip no longer reproduces what was paid.
- The audit trail has gaps: a value that was used in a payrun is no longer in the store.
- Differences between the paid and the recalculated result cannot be explained.

## Causes

A mistake is corrected by removing it from the store. The mistake was already used: a payrun calculated and paid with it. After the delete, the store pretends the mistake never existed.

## Consequences

- Audit Replay reproduces a state that never existed.
- Difference Settlement compares against the wrong baseline, or finds no difference at all.
- The store cannot answer who changed what, and when.

## Refactored Solution

Never delete a value that may have been used. Correct it with a compensating change: a new [Case Change](../patterns/CaseChange.md) that restores the previous value, created at the time of the correction. The store keeps the mistake, the cancellation and their creation times; a replay as of the payment date sees the mistake, a calculation as of today sees the corrected value, and the difference is the reversal. The [Cancellation Strategy](../patterns/CancellationStrategy.md) defines which value the cancellation restores.

## Structural code

The structural code stores X 100, then the mistake 110, and pays with 110 on 2026-01-31. Deleting the mistake leaves one entry, and the replay as of the payment date gives 100. The cancellation adds a third entry: the replay gives 110, the current value is 100.

```csharp
--8<-- "Patterns.Examples/DeleteAsUndo/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DeleteAsUndo/Structural.output.txt"
```

## Real-world code

The real-world code enters a salary of 50,000.00 instead of 5,000.00 before the January payrun. Deleting the case change reproduces January with 5,000.00 — not what was paid. Cancelling it reproduces January with 50,000.00, recalculates it with 5,000.00 and yields the difference of −45,000.00 to settle.

```csharp
--8<-- "Patterns.Examples/DeleteAsUndo/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DeleteAsUndo/RealWorld.output.txt"
```

## Detection

- **Tests** — after a correction, replay the earlier payslip as of its payment date and assert it equals the paid result.
- **Checks** — search for delete operations on values, case changes or results; allow them only for data never used by a payrun.
- **Reviews** — ask for every correction path how the corrected value remains visible to replays.

## Related Patterns

- **[Case Change](../patterns/CaseChange.md)** and **[Cancellation Strategy](../patterns/CancellationStrategy.md)** — the refactored solution.
- **[Supplement, Never Edit](../patterns/SupplementNeverEdit.md)** — the general rule behind it: append, never overwrite or remove.
- **[Audit Replay](../patterns/AuditReplay.md)** — fails first when values are deleted.
- **[Difference Settlement](../patterns/DifferenceSettlement.md)** — needs the original value as baseline.
- Fowler's *Reversal Adjustment* and the compensating transaction of the Saga pattern are the classic counterparts.
