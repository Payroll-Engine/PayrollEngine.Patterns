# Retro Boundary Guard

Check every period that a retroactive recalculation would touch against declared boundaries — closed tax years, separately taxed payments — and abort the recalculation with a reason before any period is recalculated.

- Page: [Retro Boundary Guard](../../docs/patterns/RetroBoundaryGuard.md)
- Examples: [Structural.cs](Structural.cs) ([output](Structural.output.txt)), [RealWorld.cs](RealWorld.cs) ([output](RealWorld.output.txt))
- Tests: [RetroBoundaryGuardTests.cs](../../Patterns.Tests/RetroBoundaryGuardTests.cs)
