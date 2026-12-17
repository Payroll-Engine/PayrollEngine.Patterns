---
status: payroll
---

# Rules/Data Separation

*Also known as:* Data Regulation, Policy/Parameter Separation · *Category:* Structural · *Maturity:* Pattern

## Intent

Keep the calculation logic and the statutory parameters it uses in separate, separately versioned regulations: the rule regulation changes when the law changes its method, the data regulation every time the law changes a value.

## Context

Statutory payroll has two rhythms. Rates, ceilings and tax tables change every year, often mid-year as well. The calculation method — a contribution on the salary up to a ceiling — stays the same for years. Retroactive recalculation needs the values of the original period.

## Problem

How can yearly and mid-year value changes be released without releasing the calculation logic each time?

## Forces

- A value written into the logic turns every value change into a logic release, with its review and test effort.
- Replacing a value in place loses the previous value; a retroactive recalculation of an earlier period then uses the new value.
- Values and logic have different owners: the values come from official publications, the logic from the regulation developer.
- A value change must not introduce a logic error.

## Solution

Put the logic in a rule regulation that reads every parameter by key. Put the values in a data regulation whose releases carry a valid-from date and supplement each other. For a period, the rule resolves the release valid for that period and reads its values. A value change is a new data release; the rule regulation stays unchanged, and a retroactive recalculation finds the values of the original period in the earlier release.

## Structure

```mermaid
classDiagram
  class Rule {
    +Version
    +Calculate(input, data, period) decimal
  }
  class DataRegulation {
    +Publish(version)
    +Version(period) DataVersion
    +Value(key, period) decimal
  }
  class DataVersion {
    +Name
    +ValidFrom
    +Values
  }
  Rule --> DataRegulation
  DataRegulation o-- "*" DataVersion
```

## Participants

- **Rule** (`ContributionRule`)
    - the logic; reads every parameter from the data regulation of the period
- **DataRegulation** (`DataRegulation`)
    - the releases of the parameter values, resolved by period
- **DataVersion** (`LookupRelease`)
    - the values of one release with its valid-from date

## Structural code

The structural code publishes three data versions of a rate — 2026.1, 2026.2 from July and 2027.1. One rule version calculates all three periods with the release of each period. The counterpart, a rule with its rate in the code, recalculates January 2026 with the current rate.

```csharp
--8<-- "Patterns.Examples/RulesDataSeparation/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RulesDataSeparation/Structural.output.txt"
```

## Real-world code

The real-world code calculates a contribution on a salary of 5,400 up to a monthly ceiling. The data regulation `XX.Data.SocialInsurance` has three releases: 2026.1 (ceiling 5,000, rate 10%), 2026.2 from July (rate 10.5%) and 2027.1 (ceiling 5,200) — all values illustrative, not statutory. The rule regulation `XX.Payroll 2026.1` is released once and calculates every period; a retroactive recalculation of March 2026 in 2027 uses the release 2026.1.

```csharp
--8<-- "Patterns.Examples/RulesDataSeparation/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RulesDataSeparation/RealWorld.output.txt"
```

## Consequences

**Benefits**

- A value change is a data release: no logic change, no logic review.
- Retroactive calculations use the values of the original period.
- The values can be maintained, verified and traced to their source separately from the logic.

**Liabilities**

- The rule depends on keys of the data regulation; a renamed or missing key fails at run time, not at release time.
- Two release streams must be kept compatible: a rule release may require a new key in every data release it runs with.
- A period without a data release must fail visibly rather than calculate with zero.

## Known Uses

- **Payroll Engine** — regulations carry rules, not data: rates and tables belong in lookups and cases ([Regulations carry rules, not data](https://payrollengine.org/Concepts/BestPracticesDesign/#regulations-carry-rules-not-data)). Lookup data that changes often is split into a data regulation with its own versioning and a valid-from date per release ([Regulation Splitting](https://payrollengine.org/Roles/Regulator/RegulationDesign/#regulation-splitting), [Regulation Versioning](https://payrollengine.org/Roles/Regulator/RegulationDesign/#regulation-versioning)); annual data regulations are updated without touching the calculation logic ([Versioning](https://payrollengine.org/Concepts/RegulationDeployment/#versioning)).
- **Oracle Fusion Cloud HCM** — fast formulas read rates by key from calculation value definitions and user-defined tables on the effective date of the process; the predefined statutory value definitions can't be edited, and new rates are entered as new date-effective rows that end the old ones ([Overview of Calculation Value Definitions](https://docs.oracle.com/en/cloud/saas/human-resources/faigp/calculation-value-definitions.html), [Miscellaneous Formula Functions](https://docs.oracle.com/en/cloud/saas/human-resources/oapff/miscellaneous-formula-functions.html), [Employer and Employee Contribution Rates](https://docs.oracle.com/en/cloud/saas/human-resources/faatp/employer-and-employee-contribution-rates.html)).
- **Workday** — calculation parameters that change regularly are kept in effective-dated advanced lookup tables, separate from the pay components that use them; a lookup calculation selects the table version by a period date ([Create Lookup Calculations Using Advanced Lookup Tables](https://doc.workday.com/admin-guide/en-us/manage-workday/tenant-configuration/calculations/ann1404859850346.html)).
- **Dayforce** (partial) — earning and deduction expressions read their parameters from expression rate tables, looked up as of the end of the pay period, and statutory tax changes are published as tax and garnishment table notices with their effective date; a separately versioned data release with a valid-from date is not documented ([Expression Rate Tables](https://help.dayforce.com/r/ImplementationGuide/Dayforce-Implementation-Guide/Expression-Rate-Tables), [US Taxes: Federal](https://help.dayforce.com/r/documents/Tax-and-Garnishment-Tables-Notice-2025-18/US-Taxes-Federal)).
- **SAP ERP HCM** (partial) — personnel calculation rules read statutory parameters by key from payroll constant tables, for example the UIF threshold in table T511P for South Africa, so a value change does not touch the rule; a separately versioned data release is not documented ([PY Payroll – SAP ERP 6.0 Release Notes](https://help.sap.com/doc/ab09f186e0494761baf43833e89c6474/6.00.29/en-US/Chapter_25__PY_PayrollE_%282%29.PDF)).

## Related Patterns

- **[Stepped vs. Continuous Validity](SteppedVsContinuousValidity.md)** — data releases are stepped by valid-from date.
- **[Layered Regulation](LayeredRegulation.md)** — the data regulation is a layer beneath the rules.
- **[Evidence-Backed Parameter](EvidenceBackedParameter.md)** — every value of a data release is traced to its source.
- **[Applicability vs. Knowledge](ApplicabilityVsKnowledge.md)** — the period selects the data release.
