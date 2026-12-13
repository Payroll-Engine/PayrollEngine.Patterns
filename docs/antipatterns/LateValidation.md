# Late Validation

*Also known as:* Payrun-Time Validation · *Category:* Anti-pattern · *Refactored solution:* [Validate at the Gate](../patterns/ValidateAtTheGate.md)

## Symptoms

- Results are missing in the payrun, with an issue that refers to input entered weeks earlier.
- Payslips go out without a deduction, because the calculation skipped it.
- Payroll staff correct input under time pressure at the payroll deadline.

## Causes

The validity of a field is checked by the calculation that reads it, at run time, instead of at entry. Invalid input is stored without objection, and the first consumer that needs it finds the problem.

## Consequences

- The person who entered the value is no longer at hand when the problem shows.
- The payrun must decide between failing and continuing without the result; both are bad.
- The same check is repeated in every consumer, with different outcomes.

## Refactored Solution

Check the input when it is entered, before it is stored — [Validate at the Gate](../patterns/ValidateAtTheGate.md). The case change is rejected with a message the user can act on, and the payrun reads only valid data.

## Structural code

The structural code stores X = −5 on 2026-01-05 without validation. The run in March finds the issue 85 days after entry and has no result. The gate rejects the value on entry.

```csharp
--8<-- "Patterns.Examples/LateValidation/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/LateValidation/Structural.output.txt"
```

## Real-world code

The real-world code stores a tax identification number with 5 digits instead of 11 in January. The March payrun skips the income tax and pays a net salary of 5,000.00. Validated at the case change, the number is rejected on entry.

```csharp
--8<-- "Patterns.Examples/LateValidation/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/LateValidation/RealWorld.output.txt"
```

## Detection

- **Tests** — enter invalid input and assert a rejection at entry, not an issue in the payrun.
- **Checks** — look for format or range checks in calculation code that could run at entry.
- **Reviews** — ask for every payrun issue which input caused it and why that input was accepted.

## Related Patterns

- **[Validate at the Gate](../patterns/ValidateAtTheGate.md)** — the refactored solution.
- **[Untyped EAV](UntypedEav.md)** — the storage without a schema that invites late validation.
- **[Period Guard](../patterns/PeriodGuard.md)** — the run-time check that remains: preconditions of the whole run, not of single fields.
