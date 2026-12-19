# Payroll Patterns

A pattern language for regulated periodic calculation, with payroll as its primary domain, published at [patterns.payrollengine.org](https://patterns.payrollengine.org). Each pattern page shows the pattern with runnable C# examples: **structural code** with abstract role names and **real-world code** in a payroll scenario, each with its output.

Start with the [overview](docs/index.md): why a pattern language, the pattern map and all patterns and anti-patterns by category.

## Repository Structure

| Folder | Content |
|:---|:---|
| `docs` | Use case, pattern and anti-pattern pages (MkDocs Material) |
| `hooks` | MkDocs hooks: page description from the intent, the causes or the goal, header line of a page, build date on the home page, `llms.txt` site index and `llms-full.txt` full text for language models |
| `skills` | Agent skills ([Agent Skills](https://agentskills.io) format), one per use case: `payroll-patterns-review` reviews a system for the anti-patterns and links the refactored solutions, `payroll-patterns-test` writes its regression tests, `payroll-patterns-known-use` drafts a known-use report, and one skill per further use case walks its steps against a system — copy the folder of a skill into the skills folder of your agent |
| `overrides` | Theme override with the link preview tags (Open Graph, `docs/assets/images/social-card.png`) |
| `assets-src` | Source of the social card (`social-card.html`), outside `docs` so that it is not published |
| `Patterns.Examples` | Example code, one folder per pattern or anti-pattern; `*.output.txt` holds the expected output, `README.md` links the page |
| `Patterns.Runner` | Console that runs a single example |
| `Patterns.Tests` | Asserts that every example writes exactly its expected output; unit tests per pattern cover the edge cases the examples do not show; `SkillTests` keep the skills in line with the anti-pattern and use case pages; `UseCaseTests` keep the flow of each use case in line with its steps and extensions |

The pages include the example code and the expected output from `Patterns.Examples` — there is one source for code, test and documentation.

## Build and Test

```
dotnet build PayrollEngine.Patterns.sln
Patterns.Tests\bin\Debug\net10.0\PayrollEngine.Patterns.Tests.exe
Patterns.Runner\bin\Debug\net10.0\PayrollEngine.Patterns.Runner.exe EvaluationPoint.RealWorld
```

## Documentation

```
pip install -r requirements.txt
mkdocs-serve.cmd
```

The development server runs on http://localhost:8001.

The workflow `Deploy to GitHub Pages` builds and tests the examples, builds the site and publishes it. It runs on every push to `main` that changes the pages, the examples or the site configuration, and on manual trigger; it requires the Pages source *GitHub Actions* and the custom domain `patterns.payrollengine.org` in the repository settings. The workflow `CI` runs the same checks on pull requests, without publishing.

The social card is rendered from `assets-src/social-card.html` with headless Edge (1200×630). It shows the pattern and anti-pattern counts — render it again when they change, from the repository root:

```powershell
Start-Process "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe" -Wait -ArgumentList '--headless=new','--disable-gpu','--hide-scrollbars','--window-size=1200,630','--virtual-time-budget=5000',"--screenshot=$PWD\docs\assets\images\social-card.png","file:///$($PWD -replace '\\','/')/assets-src/social-card.html"
```

## Adding a Pattern

1. Add the folder `Patterns.Examples/<Pattern>` with `Structural.cs` and `RealWorld.cs` (one public static class each, with `Run(TextWriter)`; the participants are internal nested types), and the expected outputs `Structural.output.txt` and `RealWorld.output.txt`, derived by hand.
2. Register both examples in `ExampleCatalog`.
3. Add `Patterns.Tests/<Pattern>Tests.cs` with unit tests for the edge cases the examples do not show.
4. Add the page `docs/patterns/<Pattern>.md` and its navigation entry in `mkdocs.yml`. The header line below the title follows the existing pages (*Also known as*, *Category*, *Maturity*, or *Refactored solution* for an anti-pattern); `hooks/header.py` renders it and the strict build fails on a different line. Add `README.md` to the example folder with the intent and the links to the page, the examples and the tests. Anti-patterns follow the same steps; their pages go to `docs/antipatterns`, and their examples show the anti-pattern and its refactored solution side by side.

## Adding a Use Case

1. Add the page `docs/usecases/<UseCase>.md` with the sections described in `docs/methodology.md` (*Use Cases*) and its navigation entry in its group of `mkdocs.yml`. The header line below the title is ``*Group:* … · *Primary actor:* … · *Skill:* [`<skill>`](<skill folder URL>)``; `hooks/header.py` renders it together with the patterns and anti-patterns of the *Applies* and *Prevents* lines of the steps, and the strict build fails on a different line.
2. Every step heading carries its anchor (`{ #step-1 }`), every step node of the flow links it (`click S1 href "#step-1" "…"`), and every extension of the table appears in the flow as an edge `(1a)`; `UseCaseTests` fails otherwise.
3. Add the skill `skills/<skill>/SKILL.md`: its workflow follows the steps of the use case and it links the use case page. `SkillTests` fails when a use case has no skill, or a skill no use case.
4. Add the use case to the home page (*Use Cases*), to *Skills* in `docs/usage.md` and, when it applies a path, to `docs/start.md`.

## Agent Skill Versions

All skills in `skills` carry the same version in `metadata.version`: the version of the last release of this repository. Before a release, set it in every `SKILL.md` to the new version; `SkillTests` fails when the skills disagree.

## Citation

Cite the pattern language with the metadata in [`CITATION.cff`](CITATION.cff); GitHub shows it as *Cite this repository*. The citation file states the license of the text, CC BY 4.0 — the code remains under MIT.

## Known Uses

Known uses are reported with the issue form *Known use* (`.github/ISSUE_TEMPLATE/known-use.yml`). A known use with a public source is added to the *Known Uses* section of the pattern page; three independent known uses raise the maturity from *Proto-pattern* to *Pattern*. The agent skill `payroll-patterns-known-use` checks a system against the pattern page from public sources and drafts the report for the form.

## License

| Content | License |
|:---|:---|
| Code — `Patterns.Examples`, `Patterns.Runner`, `Patterns.Tests`, including the example code shown on the pages | [MIT](LICENSE) |
| Text — the pages in `docs`, including diagrams, except the logo | [CC BY 4.0](LICENSE-docs) |
