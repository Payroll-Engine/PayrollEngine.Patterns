# Untyped EAV

*Also known as:* Generic Attribute Table · *Category:* Anti-pattern · *Refactored solution:* [Addressable Value](../patterns/AddressableValue.md)

## Symptoms

- Values are converted silently: a number entered with a decimal comma is read as a different number, unreadable text is read as zero.
- A new value replaces the old one; earlier periods are recalculated with the new value.
- Every reader parses and interprets the text on its own.

## Causes

Values are stored as entity, attribute and text in a generic key-value table, without a schema that defines the value type of each attribute and without a valid time per value. The table is flexible — any attribute can be added without a schema change — but nothing governs what a value means or when it applies.

## Consequences

- Conversion errors surface in the payrun, if at all, and not at entry.
- History is lost: the table answers only "what is the value now", not "what was the value in January".
- Each consumer applies its own parsing rules, so the same text is read differently in different places.

## Refactored Solution

Keep the single value as the unit of storage, but let a schema in the rule set govern it: each field declares its value type, input is parsed strictly against that type and rejected if it does not match, and each value carries its own valid time. This is [Addressable Value](../patterns/AddressableValue.md): the flexibility of a value per attribute, with typing and time added.

## Structural code

The structural code stores `"12,5"` and `"abc"` in an attribute table and reads them as decimals: the comma is taken as a group separator (125), the text as 0. The schema-governed store rejects `"12,5"`, accepts `12.5` from 2026-01-01 and reads it by date.

```csharp
--8<-- "Patterns.Examples/UntypedEav/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/UntypedEav/Structural.output.txt"
```

## Real-world code

The real-world code stores the weekly hours `"40h"` of an employee as text: they are read as 0, and the base salary becomes 0.00. A raise from July overwrites the salary, and January is recalculated with 5,400.00. Case fields typed by the regulation reject `"40h"` and keep the salary of January and of July apart.

```csharp
--8<-- "Patterns.Examples/UntypedEav/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/UntypedEav/RealWorld.output.txt"
```

## Detection

- **Tests** — enter malformed input (decimal comma, unit suffix, text) and assert a rejection, not a stored value.
- **Checks** — search for parsing of stored values in calculation code; with a governing schema, values arrive typed.
- **Reviews** — ask for every generic attribute table which schema defines its value types and how its history is kept.

## Related Patterns

- **[Addressable Value](../patterns/AddressableValue.md)** — the refactored solution.
- **[Validate at the Gate](../patterns/ValidateAtTheGate.md)** — rejects malformed input before it is stored.
- **[Wide Effective-Dated Row](WideEffectiveDatedRow.md)** — the opposite mistake: a valid time, but per record instead of per value.
- Karwin's *SQL Antipatterns* describes Entity-Attribute-Value as a database anti-pattern; this page adds the payroll consequence of missing valid time.
