# Cancellation Strategy

Let each field define how a cancellation compensates its value — restore the previous value, reset to the default, invert, or keep — so that one cancellation of a change set does the right thing for every value in it.

- Page: [Cancellation Strategy](../../docs/patterns/CancellationStrategy.md)
- Examples: [Structural.cs](Structural.cs) ([output](Structural.output.txt)), [RealWorld.cs](RealWorld.cs) ([output](RealWorld.output.txt))
- Tests: [CancellationStrategyTests.cs](../../Patterns.Tests/CancellationStrategyTests.cs)
