---
description: About the payroll pattern language — author, how to cite it, license, how to contribute, and its relation to the Payroll Engine.
---

# About

## Author

The pattern language is written by Jani Giannoudis, Software Consulting Giannoudis. Articles on its background are published on [giannoudis.hashnode.dev](https://giannoudis.hashnode.dev).

## How to Cite

Giannoudis, J. (2026). *Payroll Patterns: A Pattern Language for Regulated Periodic Calculation*. [https://patterns.payrollengine.org](https://patterns.payrollengine.org)

```bibtex
@misc{giannoudis2026payrollpatterns,
  author = {Giannoudis, Jani},
  title  = {Payroll Patterns: A Pattern Language for Regulated Periodic Calculation},
  year   = {2026},
  url    = {https://patterns.payrollengine.org}
}
```

The citation metadata are in [`CITATION.cff`](https://github.com/Payroll-Engine/PayrollEngine.Patterns/blob/main/CITATION.cff); GitHub shows them as *Cite this repository*.

## License

| Content | License |
|:---|:---|
| Text — the pattern and anti-pattern pages, including their diagrams, except the logo and the favicon | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| Code — the examples, the runner and the tests, including the example code shown on the pages | [MIT](https://opensource.org/license/mit) |

## Contribute

- **Known uses:** a system that applies a pattern or shows an anti-pattern is reported with the form [Report a known use](https://github.com/Payroll-Engine/PayrollEngine.Patterns/issues/new?template=known-use.yml); a known use with a public source is added to the pattern page (see [Pattern Maturity](index.md#pattern-maturity))
- **Corrections and suggestions:** an [issue](https://github.com/Payroll-Engine/PayrollEngine.Patterns/issues) or a pull request; a new pattern follows the steps in [*Adding a Pattern*](https://github.com/Payroll-Engine/PayrollEngine.Patterns#adding-a-pattern)

## Payroll Engine

The language is derived from the architecture of the [Payroll Engine](https://payrollengine.org), an open-source framework for payroll applications (.NET, MIT). The home page maps the [concepts of the engine](index.md#payroll-engine) to the patterns that describe them.

| Resource | Content | Relation to the patterns |
|:---|:---|:---|
| [payrollengine.org](https://payrollengine.org) | Concepts, guides and API reference of the engine | The *Known Uses* section of each pattern links the concept that implements it |
| [PayrollEngine on GitHub](https://github.com/Payroll-Engine/PayrollEngine) | Main repository: Docker stack, payroll examples, automated tests, JSON schemas and the map of all repositories | The tests show patterns in complete payrolls, for instance [retroactive payruns](https://github.com/Payroll-Engine/PayrollEngine/tree/main/Tests/RetroPayroll.Test), [forecasts](https://github.com/Payroll-Engine/PayrollEngine/tree/main/Tests/ForecastPayroll.Test) and [regulation layers](https://github.com/Payroll-Engine/PayrollEngine/tree/main/Tests/DerivedPayroll.Test) |
