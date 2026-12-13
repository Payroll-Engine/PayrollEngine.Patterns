---
status: classic
---

# External Oracle

*Also known as:* Independent Expected Value · *Category:* Verification · *Maturity:* Proto-pattern

## Intent

Take the expected values of payroll tests from outside the system — the statute, an official calculator or a hand derivation — never from the system under test.

## Context

Payroll tests compare calculated results with expected values. The quickest way to get expected values is to run the engine and record its output. Statutory rules come with tables, worked examples and, in many countries, official calculators.

## Problem

Where do the expected values of a payroll test come from?

## Forces

- A value recorded from the engine confirms what the engine does, including its faults; the test is circular.
- A recorded test fails when a fault is fixed, which teaches people to re-record instead of to question.
- Deriving values by hand costs time and requires knowledge of the rule.
- Official calculators exist for some rules, not for all, and may lag behind changes.

## Solution

Derive every expected value outside the system. Use, in this order of preference, an official calculator or worked example of the authority, a hand derivation from the statutory rule written next to the expected value, or an independent implementation. Record the derivation with the value. A test fails when the engine disagrees with the oracle; the fix goes into the engine, never into the expected value.

## Structure

```mermaid
classDiagram
  class SystemUnderTest {
    +Calculate(input) decimal
  }
  class Oracle {
    <<statute, calculator, hand derivation>>
    +Expected(input) decimal
  }
  class Expectation {
    +Input
    +Value
    +Source
    +Verify(system) bool
  }
  Oracle ..> Expectation : provides
  Expectation ..> SystemUnderTest : verifies
```

## Participants

- **SystemUnderTest** (`IncomeTaxEngine`)
    - the calculation under test
- **Oracle** (`OfficialCalculator`, the hand derivation)
    - a source of expected values independent of the system
- **Expectation** (`TestCase`)
    - an expected value with the source it comes from

## Structural code

The rule is 10% up to and including 1,000, 20% above; the engine applies the lower rate below 1,000 only. The value recorded from the engine — 200 — passes; the value derived from the rule — 100 — fails and reveals the fault. After the fix, the oracle test passes and the recorded test fails.

```csharp
--8<-- "Patterns.Examples/ExternalOracle/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ExternalOracle/Structural.output.txt"
```

## Real-world code

The real-world code tests an income tax with brackets up to and including 3,000 and 6,000 — illustrative, not statutory. The engine treats the upper limits as exclusive and taxes 6,000 at the rate of the next bracket. The values recorded from the engine pass all three tests. The hand derivation from the tax table and a fictional official calculator both fail at 6,000. After the fix, both oracles pass, and the recorded values fail.

```csharp
--8<-- "Patterns.Examples/ExternalOracle/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ExternalOracle/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Tests find faults instead of confirming them.
- The derivation next to the value documents the rule and survives the author.
- Boundary cases — the income on the limit — are tested against the statute, where faults cluster.

**Liabilities**

- Deriving values costs time and expertise; recorded values are cheaper.
- An oracle can be wrong too; an official calculator may implement a different version of the rule.
- Large regression suites mix oracle values for the critical cases with recorded values for the rest; the source of each value must be visible.

## Known Uses

- **Payroll Engine** — the expected result of every calculation should be derivable from the inputs, and retro scenarios assert the recalculated historical values explicitly ([Design for verifiability](https://payrollengine.org/Concepts/BestPracticesTesting/#design-for-verifiability)). In LLM-assisted development, generated expected values are reviewed by a human, including boundary logic such as ≤ versus < ([Review and complete](https://payrollengine.org/Concepts/LLMAssistedDevelopment/#phase-4-review-complete-human)).

## Related Patterns

- **Test Oracle** — the general testing concept; here restricted to sources outside the system.
- **[Time-Pinned Test](TimePinnedTest.md)** — the test whose expected values the oracle provides.
- **[Evidence-Backed Parameter](EvidenceBackedParameter.md)** — the same independence for the parameter values of the rules.
- **[Deterministic Core, Intelligent Edge](DeterministicCoreIntelligentEdge.md)** — tests with external expected values specify the steady state.
