# Coincidental Match

*Also known as:* Number Somewhere · *Category:* Anti-pattern · *Refactored solution:* [Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md) with an anchored verification

## Symptoms

- An automatic verification reports a statutory value as confirmed by its source, but the source states a different value for it.
- Short values — a flat rate, a factor, a round amount — are always confirmed, and a typing error in one of them passes.
- The value of the previous year passes against a source that lists the values of several years.

## Causes

The verification searches the number of a value anywhere in its source and accepts the first hit. Short numbers occur on almost every page — in examples, footnotes and other rates — and a table of several years holds the old and the new value side by side. The hit proves that the number is in the document, not that the document states it for this value and this year.

## Consequences

- Wrong values carry a verification record and pass the release check; the error shows in the payslips.
- The verification state overstates the evidence, and the more values a regulation has, the more coincidental hits it collects.
- The trust in automatic verification fails at the first audit, and every value has to be checked again by hand.

## Refactored Solution

Keep the snapshot and its verification records — [Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md) — and anchor every automatic confirmation in the passage that states the value. A quote of that passage restricts the search to it; a short number without a quote, or a number found only next to another year, is a weak match: it is confirmed by a quote of the passage or by a person against the source, never automatically. A distinctive number in a passage of the right year is confirmed.

## Structural code

The structural code verifies three values of 2026 against one source: R = 0.15 is a typing error for 12%, L = 4,350 is the limit of 2025, M = 3,400 is correct. The search anywhere in the source confirms all three — 15% occurs in an example, 4,350 in the row of 2025. The anchored match rates R as a short number and L as found only next to 2025, and confirms M. With a quote of the rule, R = 0.15 is not found in the quoted passage, and the corrected R = 0.12 is found.

```csharp
--8<-- "Patterns.Examples/CoincidentalMatch/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/CoincidentalMatch/Structural.output.txt"
```

## Real-world code

The real-world code verifies three proposed contribution parameters of XX for 2026 against a gazette page — the act, the page and the values are fictional. The employer rate of 8% was copied from the employee rate, and the ceiling of 5,500 is the value of 2025. The search anywhere on the page confirms all three. The anchored match confirms the employee rate by its quote, rates the employer rate as a short number without quote and the ceiling as found only next to 2025 and 2024. Quoted, the employer rate is not found in its article, which states 9%; the ceiling corrected to 5,700 is found.

```csharp
--8<-- "Patterns.Examples/CoincidentalMatch/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/CoincidentalMatch/RealWorld.output.txt"
```

## Detection

- **Tests** — verify deliberately wrong values against a source that holds them elsewhere — a rate off by one point that occurs in an example, the value of the previous year in a table of several years; the verification must not confirm them.
- **Checks** — list every automatic confirmation of a number with at most two digits, and of a number found only next to another year, that has no quote of its passage.
- **Reviews** — for a sample of confirmed values, open the source at the reported location and check that the passage states the value for this parameter and this year.

## Related Patterns

- **[Evidence-Backed Parameter](../patterns/EvidenceBackedParameter.md)** — the refactored solution: its verification record is only as good as the match behind it.
- **[Deterministic Core, Intelligent Edge](../patterns/DeterministicCoreIntelligentEdge.md)** — a value proposed by a model needs evidence that a coincidental hit cannot give.
- **[Source Drift Detection](../patterns/SourceDriftDetection.md)** — a source that changes after an anchored verification flags its values again.
