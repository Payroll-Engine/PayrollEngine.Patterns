# Audit Replay

Reproduce an issued payslip exactly by running the full calculation again with the evaluation time of the original run, so that data and rules are resolved as they were known then — and explain a later difference by the inputs that changed since.

- Page: [Audit Replay](../../docs/patterns/AuditReplay.md)
- Examples: [Structural.cs](Structural.cs) ([output](Structural.output.txt)), [RealWorld.cs](RealWorld.cs) ([output](RealWorld.output.txt))
- Tests: [AuditReplayTests.cs](../../Patterns.Tests/AuditReplayTests.cs)
