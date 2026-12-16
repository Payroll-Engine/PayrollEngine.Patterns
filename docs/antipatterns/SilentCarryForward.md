# Silent Carry-Forward

*Also known as:* Change-List Rollover · *Category:* Anti-pattern · *Refactored solution:* [Re-Verify on Rollover](../patterns/ReVerifyOnRollover.md)

## Symptoms

- In the first periods of a new year, a contribution or a tax is calculated with a rate or a ceiling of the previous year, and the error shows only when an authority, an auditor or an employee points to it.
- The data of the new year holds values whose verification date lies in the previous year — or no verification at all — and the release check passes.
- Retroactive corrections in spring for values that "did not change".

## Causes

The data of the new year is created as a copy of the previous year, and only the values known to have changed are updated — from a change list, a newsletter, an announcement or memory. A value whose change nobody noticed keeps its old value, and the copy presents it like a checked value: same key, same evidence, same verification record as last year.

## Consequences

- Every employee above a missed ceiling, or under a missed rate, is calculated wrongly from the first period of the year; the correction reaches back over several closed periods.
- The verification state is lost: a value checked last year looks checked this year.
- The change list becomes the real source of the new year, and it is not a statutory one.

## Refactored Solution

Carry every value into the new year as an open entry — [Re-Verify on Rollover](../patterns/ReVerifyOnRollover.md). Keys, values and legal references are copied, the verification records are not. An open entry is not transferred to the rules and blocks the release; each value is closed by a verification against a source of the new year, also when it did not change. A change list is then a hint where to look first, not the source of the new values.

## Structural code

The structural code moves the parameters A = 0.1 and B = 200 from cycle C1 into C2, whose sources state A = 0.11 and B = 220; the change list names A only. The rule takes an input of 300 up to the limit B and multiplies it by A. The carry-forward passes the release check and gives 22 instead of 24.2. The rollover opens both entries; verified against the sources of C2, B is corrected to 220 and the result is 24.2.

```csharp
--8<-- "Patterns.Examples/SilentCarryForward/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SilentCarryForward/Structural.output.txt"
```

## Real-world code

The real-world code prepares the social insurance parameters of XX for 2027 — the act, the newsletter and the values are fictional. The 2027 gazette raises the contribution rate from 8% to 8.2% and the ceiling from 5,500 to 5,700; the newsletter reports the rate only. The copy with the newsletter changes passes the release check, with a ceiling verified in November 2025. A salary of 6,000.00 in January 2027 gets a contribution of 8.2% of 5,500 = 451.00 instead of 8.2% of 5,700 = 467.40 — 16.40 too little each month. The rollover opens both entries, and the verification against the gazette finds the new ceiling.

```csharp
--8<-- "Patterns.Examples/SilentCarryForward/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/SilentCarryForward/RealWorld.output.txt"
```

## Detection

- **Tests** — for the first period of a new year, assert a contribution on a salary above the ceiling against a value derived from the statute of the new year — [External Oracle](../patterns/ExternalOracle.md); a salary below the ceiling hides a missed ceiling.
- **Checks** — list every value of the new year whose verification record is dated before the new year was prepared, or that equals the value of the previous year without evidence of the new year.
- **Reviews** — ask, for each value that did not change, which source of the new year states it.

## Related Patterns

- **[Re-Verify on Rollover](../patterns/ReVerifyOnRollover.md)** — the refactored solution.
- **[Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md)** — the verification record that a copy carries over without a new check.
- **[External Oracle](../patterns/ExternalOracle.md)** — the expected values of the new year come from its statute, not from the copied data.
