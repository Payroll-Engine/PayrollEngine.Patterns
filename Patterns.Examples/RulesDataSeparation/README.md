# Rules/Data Separation

Keep the calculation logic and the statutory parameters it uses in separate, separately versioned regulations: the rule regulation changes when the law changes its method, the data regulation every time the law changes a value.

- Page: [Rules/Data Separation](../../docs/patterns/RulesDataSeparation.md)
- Examples: [Structural.cs](Structural.cs) ([output](Structural.output.txt)), [RealWorld.cs](RealWorld.cs) ([output](RealWorld.output.txt))
- Tests: [RulesDataSeparationTests.cs](../../Patterns.Tests/RulesDataSeparationTests.cs)
