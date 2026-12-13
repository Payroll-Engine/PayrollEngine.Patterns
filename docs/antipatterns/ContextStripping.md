# Context Stripping

*Also known as:* Lost Evaluation Date · *Category:* Anti-pattern · *Refactored solution:* [Evaluation Context Echo](../patterns/EvaluationContextEcho.md)

## Symptoms

- A query for an earlier knowledge state returns today's value.
- Results differ between the direct API and an adapter, report or tool in front of it.
- Nothing in the response shows which knowledge state was used.

## Causes

The evaluation date is dropped at a boundary — an adapter, a report, a cache, a tool call. The callee falls back to "now", and the response carries the bare value without the context it was evaluated in.

## Consequences

- Audits and replays silently mix knowledge states.
- Retroactive changes leak into reports that should show what was known at the time.
- The error is invisible to the caller, who receives a plausible value.

## Refactored Solution

Return the evaluation context with every result — [Evaluation Context Echo](../patterns/EvaluationContextEcho.md). The caller compares the echoed evaluation date with the requested one, and a dropped date becomes a detected mismatch instead of a silent error. Then fix the boundary to forward the date.

## Structural code

The structural code stores X 10 for P1 and a later correction to 12. The direct query as of 2026-02-01 gives 10. A boundary that strips the date evaluates as of now and returns 12 without context. With an echo, the same boundary returns 12 with the evaluation date 2026-06-30, and the mismatch is detected.

```csharp
--8<-- "Patterns.Examples/ContextStripping/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ContextStripping/Structural.output.txt"
```

## Real-world code

The real-world code stores a January salary of 5,000.00 and enters a raise to 5,400.00 from January in March. The direct query as of 2026-01-31 gives 5,000.00. An integration adapter that strips the evaluation date returns 5,400.00 without context; with an echo, the mismatch is detected; an adapter that forwards the date echoes 2026-01-31 and returns 5,000.00.

```csharp
--8<-- "Patterns.Examples/ContextStripping/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/ContextStripping/RealWorld.output.txt"
```

## Detection

- **Tests** — query every boundary with an evaluation date in the past, after a retroactive change; assert the earlier value and the echoed date.
- **Checks** — look for calls that take the current time inside a boundary that receives an evaluation date.
- **Reviews** — ask for every adapter, cache and tool which evaluation context it forwards and returns.

## Related Patterns

- **[Evaluation Context Echo](../patterns/EvaluationContextEcho.md)** — the refactored solution.
- **[Evaluation Point](../patterns/EvaluationPoint.md)** — the knowledge state that must not be lost.
- **[Audit Replay](../patterns/AuditReplay.md)** — produces wrong replays when the context is stripped.
- **[Deterministic Core, Intelligent Edge](../patterns/DeterministicCoreIntelligentEdge.md)** — model-driven tools at the edge are a common stripping boundary.
