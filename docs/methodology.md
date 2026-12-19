---
description: How the payroll pattern language is structured — use cases, patterns, anti-patterns and agent skills, how they relate, and the sections of each kind of page.
---

# Methodology

The language has three kinds of pages — use cases, patterns and anti-patterns — and each kind follows a fixed structure, so that pages of the same kind can be read, compared and reviewed in the same way. Patterns and anti-patterns come with runnable code: once with abstract role names, once in a payroll scenario. Use cases combine them into the steps of a goal.

## Terminology

```mermaid
flowchart BT
  subgraph Human["For people"]
    UC["Use Case"]
    P["Pattern"]
    AP["Anti-Pattern"]
  end
  subgraph Agent["For AI agents"]
    SK["Skill"]
    LT["llms.txt"]
    LF["llms-full.txt"]
  end
  SK -- "1" --> UC
  UC -- "0..n" --> P
  UC -- "0..n" --> AP
  LT -.-> UC
  LT -.-> P
  LT -.-> AP
  LF -- "0..n" --> UC
  LF -- "0..n" --> P
  LF -- "0..n" --> AP

  classDef human fill:#2f855a,stroke:#9ae6b4,color:#ffffff
  classDef agent fill:#2b6cb0,stroke:#90cdf4,color:#ffffff
  class UC,P,AP human
  class SK,LT,LF agent
  click UC href "#use-cases" "A goal an actor reaches with a payroll system, step by step."
  click P href "#patterns" "A recurring problem and its solution, with runnable code."
  click AP href "#anti-patterns" "A recurring solution that looks reasonable and produces wrong results."
  click SK href "../usage/#skills" "Applies exactly one use case to the system at hand."
  click LT href "https://patterns.payrollengine.org/llms.txt" "Index of all pages."
  click LF href "https://patterns.payrollengine.org/llms-full.txt" "Full text of all pages in one file."
```

| Term | Meaning | Read by |
|:---|:---|:---|
| **Use case** | A goal an actor reaches with a payroll system, step by step; each step names the patterns it applies and the anti-patterns it prevents | People |
| **Pattern** | A recurring problem of regulated periodic calculation and its solution, with runnable code | People |
| **Anti-pattern** | A recurring solution that looks reasonable and produces wrong results, with its refactored solution | People |
| **Skill** | Applies exactly one use case to the system at hand; links the pages instead of copying them | AI agents |
| **llms.txt** | Index of all pages, with the goal of each use case and the intent of each pattern | AI agents |
| **llms-full.txt** | Full text of all pages in one file | AI agents |

A use case states *what* a payroll does for its actor; the patterns state *how* a system does it right, and the anti-patterns how it goes wrong. People enter through a use case or a pattern page, AI agents through a skill or the llms files — both reach the same pages, which are the only source. A dashed line in the diagram is a link, a solid line contains the page or applies it.

## Use Cases

A use case describes, in the manner of a use case of the [UML](https://www.omg.org/spec/UML), how an actor reaches a goal with a payroll system; its written form — goal, steps, and extensions numbered by their step — follows Alistair Cockburn's [*Writing Effective Use Cases*](https://www.informit.com/store/writing-effective-use-cases-9780201702255). It has no code of its own: its steps refer to the patterns, whose pages carry the code. Every use case page follows the same structure:

| Section | Content |
|:---|:---|
| **Header line** | Group, primary actor and the agent skill of the use case; the header adds the patterns the steps apply and the anti-patterns they prevent |
| **Goal** | The use case in one sentence |
| **Actors** | The primary actor, the system and the supporting actors, each with its role |
| **Trigger** | The event that starts the use case |
| **Preconditions** | What holds before the first step |
| **Postconditions** | What holds after success, and what holds after a failure |
| **Flow** | Flowchart of the steps, top-down |
| **Steps** | Each step with its actor, what happens, the patterns it applies and the anti-patterns it prevents |
| **Extensions** | Alternative flows: the step, the condition, and where the flow continues or ends |
| **Verification** | How the use case is tested, with the verification patterns |
| **Skill** | What the agent skill of the use case does |
| **Related Use Cases** | Use cases that precede it, follow it or share its steps |

### Steps

Every step has a number, a title in the imperative and its actor. One to three sentences state what happens. *Applies* names the patterns whose page describes the behaviour of the step, *Prevents* the anti-patterns the step rules out; a step without either is a step of the actor that no pattern describes. An extension is numbered by its step and a letter (`5a`) and listed in the section *Extensions*.

### Flow

The flowchart runs top-down, from the trigger to the end of the use case:

| Shape | Meaning |
|:---|:---|
| Rounded, plain | The trigger |
| Rectangle, outlined | A step of an actor |
| Rectangle, filled | A step of the system |
| Diamond | The condition of an extension; its edges carry the answer and the extension number |
| Rounded, green | The use case ends in success |
| Rounded, red | The use case ends in failure |

Every step node links its section and shows what happens when pointed to.

### Groups

The use cases are grouped by what the actor does:

| Group | The actor … |
|:---|:---|
| **Design** | builds a payroll: its rules, its values over time, its calculation and its data entry |
| **Operation** | runs a payroll: corrections, forecasts and audits |
| **Assurance** | keeps a payroll correct and verifiable: tests, statutory values, AI and reviews |
| **Contribution** | extends the pattern language itself |

### Skill

Every use case has exactly one [agent skill](usage.md#skills), and every skill belongs to exactly one use case. The workflow of a skill follows the steps of its use case: for each step it looks for the mechanism in the code, schema and data of the system at hand — or, in a new design, decides it — confirms it with the pattern page, and reports a missing step with the anti-pattern it lets through and the test that shows it. A skill links the pages instead of copying them, so the agent needs web access.

## Patterns

Every pattern page follows the same structure:

| Section | Content |
|:---|:---|
| **Intent** | The pattern in one sentence |
| **Context, Problem, Forces** | When the pattern applies and which concerns it balances |
| **Solution** | The resolution, independent of a specific implementation |
| **Structure** | Class diagram of the participants |
| **Participants** | The roles, with the class names of the real-world code in parentheses |
| **Structural code** | The pattern with abstract role names, runnable, with output |
| **Real-world code** | The pattern in a payroll scenario, runnable, with output |
| **Consequences** | Benefits and liabilities |
| **Known Uses** | Systems that apply the pattern |
| **Related Patterns** | Patterns in this language and in established catalogs |

## Anti-Patterns

An anti-pattern is a recurring solution that looks reasonable and produces wrong results. Each anti-pattern page shows the mistake and its refactored solution side by side, in the same runnable code:

| Section | Content |
|:---|:---|
| **Symptoms** | What shows in payslips, reports and runs |
| **Causes** | The design decision that produces the symptoms |
| **Consequences** | What the anti-pattern costs over time |
| **Refactored Solution** | The pattern that removes the cause |
| **Structural code** | Anti-pattern and refactored solution with abstract role names, runnable, with output |
| **Real-world code** | Both in a payroll scenario, runnable, with output |
| **Detection** | Tests, checks and reviews that find the anti-pattern |
| **Related Patterns** | Patterns in this language and in established catalogs |
