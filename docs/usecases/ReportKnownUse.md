# Report a Known Use

*Group:* Contribution · *Primary actor:* Contributor · *Skill:* [`payroll-patterns-known-use`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-known-use)

## Goal

Check from public sources whether a system applies a pattern, and report it as a known use, so that the maturity of the pattern can rise.

## Actors

| Actor | Role |
|:---|:---|
| Contributor | Primary — knows a system that seems to apply a pattern or to show an anti-pattern |
| Pattern repository | System — the issue form for known uses |
| Maintainers | Supporting — decide whether the report is added to the page |

## Trigger

A contributor knows a system — a payroll product, an open-source project, a system in another domain — that seems to apply a pattern or to show an anti-pattern.

## Preconditions

- A public source describes the mechanism of the system: documentation, source code, an article or a talk.

## Postconditions

- **Success:** a report with the participant mapping, the classification, the independence and the public sources is submitted through the issue form; the maintainers decide on it.
- **Failure:** no report is submitted, because the system solves the problem otherwise or the source does not show the mechanism; the contributor knows which source would be needed.

## Flow

```mermaid
flowchart TD
  T(["System that seems to apply a pattern"]) --> S1["1 · Read the pattern page"]
  S1 --> D1{"Already listed?"}
  D1 -- "yes (1a)" --> E1a(["No report needed"])
  D1 -- "no" --> S2["2 · Find the public source"]
  S2 --> S3["3 · Map the participants"]
  S3 --> S4["4 · Classify the system"]
  S4 --> D4{"Known use or partial?"}
  D4 -- "no (4a)" --> E4a(["No report"])
  D4 -- "yes" --> S5["5 · Check the independence"]
  S5 --> S6["6 · Draft the report"]
  S6 --> S7["7 · Submit the report"]
  S7 --> S8["8 · Decide on the report"]
  S8 --> OK(["Known use reported"])

  classDef actor fill:none,stroke:#90cdf4,stroke-width:2px
  classDef system fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  classDef success fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef failure fill:#9b2c2c,stroke:#feb2b2,color:#ffffff
  class S1,S2,S3,S4,S5,S6,S8 actor
  class S7 system
  class OK,E1a success
  class E4a failure
  click S1 href "#step-1" "Read Intent, Solution, Participants and the existing Known Uses of the page."
  click S2 href "#step-2" "Find a public source that describes the mechanism, not only the result."
  click S3 href "#step-3" "Find the counterpart of each participant in the source."
  click S4 href "#step-4" "Classify: known use, partial, same goal with another solution, or no evidence."
  click S5 href "#step-5" "Count systems, not products; a system built on a listed system is not independent."
  click S6 href "#step-6" "Draft the fields of the issue form."
  click S7 href "#step-7" "Submit the report through the issue form."
  click S8 href "#step-8" "The maintainers add a known use with a public source to the page."
```

Point to a step to see what happens, select it to open its section; the shapes are described in [Methodology](../methodology.md#flow).

## Steps

### 1. Read the Pattern Page { #step-1 }

**Contributor.** Reads *Intent*, *Solution*, *Participants* and the existing *Known Uses* of the pattern page.

### 2. Find the Public Source { #step-2 }

**Contributor.** Finds a public source that describes the mechanism of the system. A feature list or a claim that names the result without the mechanism is not enough.

### 3. Map the Participants { #step-3 }

**Contributor.** Finds the counterpart of each participant of the page in the source, and notes where the source shows it.

### 4. Classify the System { #step-4 }

**Contributor.** Classifies the system: a known use shows the solution with its essential participants, a partial known use shows a part of it and names what is missing.

### 5. Check the Independence { #step-5 }

**Contributor.** Counts systems, not products: several products on one code base are one known use, and a system built on a listed system is not independent of it.

### 6. Draft the Report { #step-6 }

**Contributor.** Drafts the fields of the issue form — pattern, system, how the system applies it, public source — and states the own relation to the system and the consent to the license of the text.

### 7. Submit the Report { #step-7 }

**Pattern repository.** Receives the report through the issue form [*Known use*](https://github.com/Payroll-Engine/PayrollEngine.Patterns/issues/new?template=known-use.yml).

### 8. Decide on the Report { #step-8 }

**Maintainers.** Add a known use with a public source to the *Known Uses* section of the page; at three independent known uses the pattern reaches the [maturity](../index.md#pattern-maturity) *Pattern*.

## Extensions

| Extension | Condition | Flow |
|:---|:---|:---|
| **1a** | The system is already listed on the page | No report is needed. The use case ends. |
| **4a** | The system solves the problem otherwise, or the source does not show the mechanism | No report is submitted; the contributor learns the difference or the source that would be needed. The use case ends in failure. |

## Verification

Every claim of the mapping points to a place in the public source; before the report is submitted, each URL is checked to resolve and to show the cited passage.

## Skill

The agent skill [`payroll-patterns-known-use`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/tree/main/skills/payroll-patterns-known-use) checks a candidate against the pattern page from public sources, classifies it, checks its independence, and drafts the report for the issue form; the relation to the system and the license consent stay with the contributor.

## Related Use Cases

- [Review an Existing System](ReviewExistingSystem.md) — finds the patterns and anti-patterns a system shows from the inside.
