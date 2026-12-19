---
name: payroll-patterns-test
description: Write regression tests for payroll systems — or any system that applies effective-dated rules to effective-dated data period by period — with the verification patterns of the Payroll Patterns pattern language (pinned times, expected values from outside the system, repeated runs) and the test scenarios of its anti-patterns. Use when the user writes or reviews payroll tests, a test passes on one date and fails on another, expected values were copied from the system, a review finding needs a test, or year-to-date values, retroactive corrections or prorated amounts need test coverage.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Test

The [Payroll Patterns](https://patterns.payrollengine.org/) describe three verification patterns and, for each anti-pattern, a test that detects it. This skill turns them into regression tests for the system at hand, in its own test framework and data format; it applies the use case [Test a Rule Change](https://patterns.payrollengine.org/usecases/TestRuleChange/). The section *Verification* of every other use case names the scenarios of its tests.

The pages are the source. Read the page of a pattern or anti-pattern before writing its test. All pages in one file: https://patterns.payrollengine.org/llms-full.txt — page index: https://patterns.payrollengine.org/llms.txt

## Workflow

1. **Choose the scenario** — from a review finding (see the skill `payroll-patterns-review`), a reported fault, or the scenario table below. Read the *Detection* section of the anti-pattern page.
2. **Pin the clock** — [Time-Pinned Test](https://patterns.payrollengine.org/patterns/TimePinnedTest/): write every time the calculation depends on into the test data (checklist below). The result must depend on the data only, never on the run date.
3. **Derive the expected values** — [External Oracle](https://patterns.payrollengine.org/patterns/ExternalOracle/): from outside the system, before the test runs; record the derivation next to each value.
4. **Repeat the run** — [Double-Run Regression](https://patterns.payrollengine.org/patterns/DoubleRunRegression/): where a later period aggregates earlier ones, run a period twice, then the following period, and assert both.
5. **See it fail** — run the test against the faulty behaviour first (the code before the fix, or the scenario that triggers the fault). A test that never failed may pass for the wrong reason.
6. **On a failure, fix the system** — when the system disagrees with the oracle, the fix goes into the system, never into the expected value. Re-check the derivation first; an oracle can be wrong too.

## Pinned times

| Time | In the test data |
|:---|:---|
| Transaction time — when a value became known | a created date for the whole test file, earlier than every evaluation date; an explicit created date for rows whose knowledge time matters, such as a retroactive change |
| Valid time — from when a value applies | the start (and end) of every value |
| Evaluation time — as of when the calculation looks at the data | an evaluation date for every run; for a payslip as paid, the evaluation date of the original run |

Mark tests that are meant to follow the current date, such as a smoke test of the current period, as such.

## Expected values

Use the sources in this order of preference:

1. an official calculator or a worked example of the authority
2. a hand derivation from the rule, written next to the value
3. an independent implementation

Never run the system under test to get an expected value: the test would confirm whatever the system computes, including its faults. Where a suite also holds recorded values, mark the source of every value, so that the oracle values of the critical cases stay visible. Test the boundaries — an income on a limit, a change on the first and the last day of a period.

## Scenarios

| Anti-pattern | Scenario | Assertion |
|:---|:---|:---|
| [Untyped EAV](https://patterns.payrollengine.org/antipatterns/UntypedEav/) | enter malformed input: decimal comma, unit suffix, text | rejected at entry, not stored |
| [Wide Effective-Dated Row](https://patterns.payrollengine.org/antipatterns/WideEffectiveDatedRow/) | enter a scheduled change first, then an earlier, independent change of another attribute | both changes are visible in the later period |
| [Delete as Undo](https://patterns.payrollengine.org/antipatterns/DeleteAsUndo/) | correct a value, then replay the earlier payslip as of its payment date | the replay equals the paid result |
| [Double Proration](https://patterns.payrollengine.org/antipatterns/DoubleProration/) | a joiner and a leaver in the middle of a period | the result equals a hand calculation with one day ratio |
| [Context Stripping](https://patterns.payrollengine.org/antipatterns/ContextStripping/) | after a retroactive change, query every interface with an evaluation date in the past | the earlier value is returned together with the evaluation date it was computed for |
| [Double Negation](https://patterns.payrollengine.org/antipatterns/DoubleNegation/) | a period with deductions | net pay is below gross pay |
| [Whitelist Selection](https://patterns.payrollengine.org/antipatterns/WhitelistSelection/) | run a payrun and list its calculated wage types | every wage type is calculated or explicitly excluded |
| [Backpay Field](https://patterns.payrollengine.org/antipatterns/BackpayField/) | correct a period before a rate change or under a contribution ceiling | the contribution follows the rules of the origin period |
| [Naive Period Sum](https://patterns.payrollengine.org/antipatterns/NaivePeriodSum/) | correct an earlier period, then run the following period (double run) | the year-to-date value equals the sum of the current results |
| [Retro Switch-off as Workaround](https://patterns.payrollengine.org/antipatterns/RetroSwitchOff/) | enter a retroactive change and run with the production retro setting | the back pay is calculated |
| [Late Validation](https://patterns.payrollengine.org/antipatterns/LateValidation/) | enter invalid input | rejected at entry, not reported as an issue of the payrun |
| [Coincidental Match](https://patterns.payrollengine.org/antipatterns/CoincidentalMatch/) | verify deliberately wrong values against a source that holds them elsewhere — in an example, in the row of the previous year | the wrong values are not confirmed |
| [Silent Carry-Forward](https://patterns.payrollengine.org/antipatterns/SilentCarryForward/) | the first period of a new year, with a salary above the contribution ceiling | the contribution equals a value derived from the statute of the new year |
| [Model in the Calculation Path](https://patterns.payrollengine.org/antipatterns/ModelInCalculationPath/) | run every payrun twice | the results are identical |

## Rules

- **One fault per test.** Name the test after the scenario and the expected behaviour, not after the anti-pattern alone.
- **Illustrative values stay illustrative.** The values of the pattern examples are not statutory; take statutory values from the authority.
- **Link, do not copy.** Reference the page of the pattern or anti-pattern in the test description instead of copying its text.
- **Product-neutral.** Write the test in the framework and data format of the system at hand; the patterns prescribe the scenario, not a tool.
