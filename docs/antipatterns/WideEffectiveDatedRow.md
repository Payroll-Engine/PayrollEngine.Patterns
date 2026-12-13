# Wide Effective-Dated Row

*Also known as:* Effective-Dated Record, Row Copy History · *Category:* Anti-pattern · *Refactored solution:* [Addressable Value](../patterns/AddressableValue.md)

## Symptoms

- Every change copies all attributes of the record into a new row.
- Two independent changes overwrite each other's timelines: a change entered later for an earlier date is lost in rows that were copied before.
- The history grows with the number of attributes times the number of changes.

## Causes

The record, not the value, carries the valid time: each row holds all attributes for one interval. A change from a date copies the row valid at that date and modifies one attribute. Rows that start later were copied before the change was known and still hold the old value.

## Consequences

- Scheduled changes and retroactive changes conflict; the result depends on the order of entry.
- Corrections must be applied to every later row by hand or by a merge job.
- Audits cannot tell which attribute actually changed in a row.

## Refactored Solution

Give each attribute its own timeline: store one value per attribute with its own valid time, and assemble the record for a date by reading each attribute as of that date. This is [Addressable Value](../patterns/AddressableValue.md); independent changes stay independent.

## Structural code

The structural code starts with A 1 and B 1 in January, enters A 2 from March first and B 2 from February afterwards. The wide row for March still shows B 1, because the March row was copied before the change of B was known; the table holds 3 rows with 6 attribute values. One timeline per attribute shows A 2 and B 2 with 4 values.

```csharp
--8<-- "Patterns.Examples/WideEffectiveDatedRow/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/WideEffectiveDatedRow/Structural.output.txt"
```

## Real-world code

The real-world code schedules a raise to 5,400.00 from April in January, and enters a move from Finance to Sales from March in February. The April row of the wide employee history still says Finance. The case values per field give Sales for April.

```csharp
--8<-- "Patterns.Examples/WideEffectiveDatedRow/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/WideEffectiveDatedRow/RealWorld.output.txt"
```

## Detection

- **Tests** — enter a scheduled change first and an earlier, independent change afterwards; assert both are visible in the later period.
- **Checks** — look for copy-on-change logic that duplicates all attributes of a record.
- **Reviews** — ask whether two attributes of the same record can change on different dates without touching each other.

## Related Patterns

- **[Addressable Value](../patterns/AddressableValue.md)** — the refactored solution.
- **[Case Change](../patterns/CaseChange.md)** — groups the values entered together without merging their timelines.
- **[Untyped EAV](UntypedEav.md)** — the opposite mistake: a value per attribute, but without type and valid time.
- Fowler's *Temporal Object* versions the whole object; *Temporal Property* versions a single property, which is the refactored form.
