---
status: novel
---

# Deterministic Core, Intelligent Edge

*Also known as:* Zero Token Architecture · *Category:* Governance · *Maturity:* Proto-pattern

## Intent

Keep the calculation core free of model calls and let AI act only from outside, through the public API, leaving behind deterministic artifacts — rules, data and tests — instead of decisions.

## Context

AI agents can enter data, start runs, explain results and help build rules. It is tempting to let a model decide inside the calculation as well.

## Problem

Where may AI act in a system whose results must be reproducible to the cent?

## Forces

- A payroll result must be reproducible, auditable and testable years later.
- A model is not deterministic, its knowledge ends at a cutoff date, and it may be withdrawn.
- A model call per payslip creates cost, latency, a provider dependency and a data-protection exposure.
- AI is genuinely useful for data entry, analysis and development.

## Solution

Draw the boundary at the public API. The **core** — case validation, payrun, retro correction, forecast and reports — is a deterministic function of data and holds no reference to a model. AI acts only at the **edge**, as one more API client next to the web application and the command line, in three roles: entering data, running calculations and tests, and evaluating results.

When AI helps to build rules, the API accepts only **artifacts**: rules, parameter values and tests. A parameter needs its evidence — source and legal reference — before it is accepted. A test with an expected value derived outside the system, not a prompt, is the specification of the steady state.

## Structure

```mermaid
classDiagram
  class Agent {
    +Propose() Parameter[]
    +Explain(api, input) string
  }
  class Api {
    +Submit(parameter) bool
    +Run(input) decimal
  }
  class Core {
    +Calculate(input, parameter) decimal
  }
  class Parameter {
    +Value
    +Evidence
  }
  class Test {
    +Input
    +Expected
    +Verify(api) bool
  }
  Agent ..> Api : calls
  Agent ..> Parameter : proposes
  Api --> Core
  Api o-- Parameter
  Test ..> Api : verifies
```

## Participants

- **Agent** (`PayrollAgent`)
    - works at the edge through the API only: drafts artifacts and explains results, never calculates
- **Api** (`PayrollApi`)
    - the only boundary: validates artifacts and starts calculations, regardless of the caller
- **Core** (`PayrollCore`)
    - the deterministic calculation; it references no model
- **Parameter** (`RateParameter`)
    - an artifact with its evidence
- **Test** (`RegressionTest`)
    - the specification of the steady state, with an expected value derived outside the system

## Structural code

The structural code lets the agent propose two parameter values. The proposal without evidence is rejected; the proposal with a source is accepted. Two runs with the same input return the same result, a test with an externally derived expected value passes, and the agent explains the result from the API output — the core has no reference to the agent.

```csharp
--8<-- "Patterns.Examples/DeterministicCoreIntelligentEdge/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DeterministicCoreIntelligentEdge/Structural.output.txt"
```

## Real-world code

The real-world code has an agent draft a new employee contribution rate. A model estimate without source is rejected; the rate with source and legal reference — a fictional gazette, an illustrative rate — is accepted as a parameter. The payrun started by the agent and the payrun started by the console return the same results for three employees. A regression test pins the contribution of one employee to a value derived by hand, and the agent explains the result from the payrun output.

```csharp
--8<-- "Patterns.Examples/DeterministicCoreIntelligentEdge/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/DeterministicCoreIntelligentEdge/RealWorld.output.txt"
```

## Consequences

**Benefits**

- Results are reproducible and independent of model versions and providers.
- No model cost per payslip; the engine sends no payroll data to a model.
- The same run started by an agent, a console or a web application gives the same result.
- Model capability goes into artifacts that are reviewed, versioned and tested.

**Liabilities**

- Cases that seem to need judgement must be modelled as explicit fields or rules.
- The quality of the edge depends on the API: an agent can only review what the API returns (see Evaluation Context Echo).

## Known Uses

- **Payroll Engine** — the backend and the regulations contain no model client; AI clients reach payroll data through an MCP server and the REST API, and data changes go through the validating interfaces ([MCP Server](https://payrollengine.org/Applications/McpServer/)). Statutory values are recorded with their official source, legal reference and evidence ([Lex](https://payrollengine.org/Roles/Regulator/Lex/)).

## Related Patterns

- **[Evidence-Backed Parameter](EvidenceBackedParameter.md)** — the gate for parameter artifacts.
- **[External Oracle](ExternalOracle.md)** — the expected values of the tests come from outside the system.
- **[Evaluation Context Echo](EvaluationContextEcho.md)** — makes the assumptions of the core visible to the edge.
- **[Evaluation Point](EvaluationPoint.md)** — a deterministic core can repeat any calculation under a given knowledge state.
- **[Model in the Calculation Path](../antipatterns/ModelInCalculationPath.md)** (anti-pattern) — a model call inside validation, calculation or reporting.
