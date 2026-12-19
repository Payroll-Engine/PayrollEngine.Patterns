# Test a Rule Change

*Group:* Assurance · *Primary actor:* Test author · *Skill:* [`payroll-patterns-test`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-test)

## Goal

Test a change of the rules with tests that give the same result on every run date and take their expected values from outside the system, and release the change only when they pass.

## Actors

| Actor | Role |
|:---|:---|
| Test author | Primary — a payroll designer, developer or consultant who writes the tests of the change |
| Payroll system | System under test |
| Authority | Supporting — publishes the statute, the official calculators and the worked examples |

## Trigger

A rule, a table or a statutory value changes, a fault is reported, or a review finding needs a test.

## Preconditions

- The change is described by its source: the statute, the fault report or the finding.

## Postconditions

- **Success:** the tests pin every time they depend on, their expected values come from outside the system with their derivation, they failed against the behaviour before the change and pass with it; the change is released.
- **Failure:** the system disagrees with the oracle after the derivation was checked; the change is not released, and the fix goes into the system, never into the expected value.

## Flow

```mermaid
flowchart TD
  T(["Rule change, fault or finding"]) --> S1["1 · Choose the scenario"]
  S1 --> S2["2 · Pin the clock"]
  S2 --> S3["3 · Derive the expected values"]
  S3 --> S4["4 · See the test fail"]
  S4 --> D4{"Failed before the change?"}
  D4 -- "no (4a)" --> S1
  D4 -- "yes" --> S5["5 · Run the test with the change"]
  S5 --> S6["6 · Repeat the run"]
  S6 --> D6{"Agrees with the oracle?"}
  D6 -- "no (6a)" --> E6a(["Change not released"])
  D6 -- "yes" --> S7["7 · Release the change"]
  S7 --> OK(["Change released with its tests"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S2,S3,S7 actor
  class S4,S5,S6 system
  class OK success
  class E6a failure
  click S1 href "#step-1" "Choose the scenario from the change, the fault or the test scenario of an anti-pattern."
  click S2 href "#step-2" "Write transaction time, valid time and evaluation time into the test data."
  click S3 href "#step-3" "Derive the expected values outside the system and record the derivation."
  click S4 href "#step-4" "Run the test against the behaviour before the change; it must fail."
  click S5 href "#step-5" "Run the test against the changed rules."
  click S6 href "#step-6" "Run a period twice, then the following period, where later periods aggregate earlier ones."
  click S7 href "#step-7" "Release the change together with its tests."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Choose the Scenario { #step-1 }

**Test author.** Chooses the scenario from the change, the reported fault or a review finding; the *Detection* section of each [anti-pattern](../index.md#anti-patterns) names a scenario that exposes it. One fault per test.

### 2. Pin the Clock { #step-2 }

**Test author.** Writes every time the calculation depends on into the test data: a created date for the test data, an explicit created date for a retroactive change, and an evaluation date for every run.

*Applies:* [Time-Pinned Test](../patterns/TimePinnedTest.md)

### 3. Derive the Expected Values { #step-3 }

**Test author.** Derives every expected value outside the system — from an official calculator or worked example, a hand derivation from the rule, or an independent implementation — and records the derivation next to the value.

*Applies:* [External Oracle](../patterns/ExternalOracle.md) · *Prevents:* [Coincidental Match](../antipatterns/CoincidentalMatch.md)

### 4. See the Test Fail { #step-4 }

**Payroll system.** Runs the test against the behaviour before the change — the code before the fix, or the scenario that triggers the fault. A test that never failed may pass for the wrong reason.

*Applies:* [External Oracle](../patterns/ExternalOracle.md)

### 5. Run the Test with the Change { #step-5 }

**Payroll system.** Runs the test against the changed rules and compares every result with its expected value.

*Applies:* [Time-Pinned Test](../patterns/TimePinnedTest.md)

### 6. Repeat the Run { #step-6 }

**Payroll system.** Where a later period aggregates earlier ones, runs a period twice and then the following period, and asserts both.

*Applies:* [Double-Run Regression](../patterns/DoubleRunRegression.md) · *Prevents:* [Naive Period Sum](../antipatterns/NaivePeriodSum.md)

### 7. Release the Change { #step-7 }

**Test author.** Releases the change together with its tests, so that the tests guard it in every later change.

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **4a** | The test passes against the behaviour before the change | The scenario does not reach the fault. Continue with step 1. |
| **6a** | The system disagrees with the oracle | The derivation is checked first — an oracle can be wrong too. When it holds, the fix goes into the system, never into the expected value, and the change is not released until the test passes. The use case ends in failure. |

## Verification

This use case is the verification of the others: their *Verification* sections name the scenarios, this use case turns them into tests.

## Skill

The agent skill [`payroll-patterns-test`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-test) writes the tests of this use case in the test framework and data format of the system at hand: it pins the times, derives the expected values from outside the system, repeats the runs, and holds the test scenario of every anti-pattern.

## Related Use Cases

- [Review an Existing System](ReviewExistingSystem.md) — supplies the findings that need a test.
- [Keep Statutory Values Current](KeepStatutoryValuesCurrent.md) — a new statutory value is a change to test.
- [Correct a Closed Period](CorrectClosedPeriod.md) — the use case whose tests need the repeated run most.
