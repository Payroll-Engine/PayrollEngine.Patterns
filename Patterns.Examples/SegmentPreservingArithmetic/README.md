# Segment-Preserving Arithmetic

Combine two values that change within a period by splitting the period at every change of either operand and applying the operator per segment, so that a formula such as `Salary × Rate` is correct as written.

- Page: [Segment-Preserving Arithmetic](../../docs/patterns/SegmentPreservingArithmetic.md)
- Examples: [Structural.cs](Structural.cs) ([output](Structural.output.txt)), [RealWorld.cs](RealWorld.cs) ([output](RealWorld.output.txt))
- Tests: [SegmentPreservingArithmeticTests.cs](../../Patterns.Tests/SegmentPreservingArithmeticTests.cs)
