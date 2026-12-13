# Tritemporal Event Sourcing

Store every value as an event with transaction time and valid time, and make the evaluation time an input of the calculation, so that current results, retroactive corrections, audit reconstructions and forecasts are one calculation path at different coordinates.

- Page: [Tritemporal Event Sourcing](../../docs/patterns/TritemporalEventSourcing.md)
- Examples: [Structural.cs](Structural.cs) ([output](Structural.output.txt)), [RealWorld.cs](RealWorld.cs) ([output](RealWorld.output.txt))
- Tests: [TritemporalEventSourcingTests.cs](../../Patterns.Tests/TritemporalEventSourcingTests.cs)
