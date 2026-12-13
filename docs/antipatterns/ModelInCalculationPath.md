# Model in the Calculation Path

*Also known as:* AI in the Payrun · *Category:* Anti-pattern · *Refactored solution:* [Deterministic Core, Intelligent Edge](../patterns/DeterministicCoreIntelligentEdge.md)

## Symptoms

- A replay of a payrun gives a different result than the payrun itself.
- Each payslip costs model calls, and payruns slow down with the number of employees.
- Nobody can explain a result: the decision was made by a model and not recorded.

## Causes

A model — a language model, a classifier — is called inside validation, calculation or reporting. Its answers vary between calls, versions and providers, and they are not stored as data.

## Consequences

- Results are not reproducible; audits and corrections compare against a moving target.
- The cost and latency of a payrun grow with every employee.
- A change of the model changes past results without a change of the rules.

## Refactored Solution

Keep the model at the edge — [Deterministic Core, Intelligent Edge](../patterns/DeterministicCoreIntelligentEdge.md). The model may suggest a decision before the payrun, for example a classification during data entry; a person reviews it, and the decision is stored as a case value. The payrun reads only stored data and calculates deterministically.

## Structural code

The structural code multiplies 100 by a factor. A model in the calculation path answers 1.01 in the run and 0.99 in the replay: 101 versus 99, with 2 model calls. The deterministic core reads a stored factor of 1: 100 in both, with no model call.

```csharp
--8<-- "Patterns.Examples/ModelInCalculationPath/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ModelInCalculationPath/Structural.output.txt"
```

## Real-world code

The real-world code taxes a salary of 5,000.00 and an allowance of 200.00 at 20% — illustrative, not statutory. A model classifies the allowance in the payrun as taxable and in the audit replay as tax-free: an income tax of 1,040.00 versus 1,000.00, with 2 model calls. Stored as a reviewed case value, the classification gives 1,040.00 in both, with no model call during calculation.

```csharp
--8<-- "Patterns.Examples/ModelInCalculationPath/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ModelInCalculationPath/RealWorld.output.txt"
```

## Detection

- **Tests** — run every payrun twice and assert identical results; [Double-Run Regression](../patterns/DoubleRunRegression.md) makes it routine.
- **Checks** — scan scripts and services in the calculation path for calls to model endpoints.
- **Reviews** — ask for every model call where its result is stored and who reviewed it.

## Related Patterns

- **[Deterministic Core, Intelligent Edge](../patterns/DeterministicCoreIntelligentEdge.md)** — the refactored solution.
- **[Audit Replay](../patterns/AuditReplay.md)** — fails first when a model decides inside the run.
- **[Context Stripping](ContextStripping.md)** — model-driven tools at the edge must still forward the evaluation context.
