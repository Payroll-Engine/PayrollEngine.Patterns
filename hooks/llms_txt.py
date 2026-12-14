"""Writes llms.txt, the site index for language models (https://llmstxt.org).

The pages are listed in navigation order with their page description — the intent of a pattern,
the first sentence of the causes of an anti-pattern (see description.py) — and the marking of
the pattern map. The counts in the summary are taken from the navigation.
"""

import os

INTRO = """# Payroll Patterns

> A pattern language for regulated periodic calculation, with payroll as its primary domain: applying effective-dated rules to effective-dated facts, period by period, with results that must be reproducible to the cent. {patterns} patterns in {categories} categories and {antipatterns} anti-patterns, each with runnable C# examples and tests.

Key facts for agents:

- Foundation and roots: the single value, not the record, is the unit of storage (Addressable Value), and every value enters through a change set (Case Change). The language has three roots: time (Tritemporal Event Sourcing), composition (Layered Regulation) and pipeline (Ordinal Pipeline).
- Time model: every value carries a transaction time and a valid time; the evaluation time is an input of the calculation, so that current results, retroactive corrections, audit replays and forecasts use one calculation path.
- Pattern page sections: Intent; Context, Problem, Forces; Solution; Structure; Participants; Structural code (abstract roles); Real-world code (payroll scenario); Consequences; Known Uses; Related Patterns. Anti-pattern pages: Symptoms, Causes, Consequences, Refactored Solution, code of the anti-pattern and its solution, Detection, Related Patterns.
- Markings in brackets below: novel = not covered by existing catalogs; payroll = a solution from payroll practice, in its payroll form; classic = payroll application of a classic pattern.
- Maturity: Pattern = at least three independent known uses; most patterns are Proto-patterns (fewer than three).
- Code: plain C# (.NET 10) without dependencies, MIT license, at https://github.com/Payroll-Engine/PayrollEngine.Patterns — a test asserts that each example writes exactly the output shown on its page. Text: CC BY 4.0. Citation metadata: CITATION.cff in the repository.
- The patterns come from the architecture of the open-source Payroll Engine; the Known Uses sections link its documentation.
"""

OPTIONAL = """## Optional

- [Payroll Engine](https://payrollengine.org/): The open-source payroll framework whose architecture the patterns describe
- [Payroll Engine llms.txt](https://payrollengine.org/llms.txt): Site index of the Payroll Engine documentation
- [Report a known use](https://github.com/Payroll-Engine/PayrollEngine.Patterns/issues/new?template=known-use.yml): Issue form for systems that apply a pattern or show an anti-pattern
- [Time Travel: A Pattern Language for Values That Change](http://manfred-lange.com/publications/TimeTravel.pdf): Earlier pattern language (EuroPLoP 1999) on values that change over time, with payroll as its running example
- [Tritemporal Event Sourcing: The Missing Time Axis in Your Event Store](https://giannoudis.hashnode.dev/tritemporal-event-sourcing-the-missing-time-axis-in-your-event-store): The time root in detail
"""

_nav = None
_pages = {}


def on_nav(nav, config, files):
    global _nav
    _nav = nav
    return nav


def on_page_markdown(markdown, page, config, files):
    _pages[page.file.src_uri] = (page.meta.get("description", ""), page.meta.get("status"))
    return markdown


def _line(page, config):
    description, status = _pages.get(page.file.src_uri, ("", None))
    if not description and page.is_homepage:
        description = config.site_description.strip()
    text = f"[{status}] {description}" if status else description
    link = f"- [{page.title}]({config.site_url or '/'}{page.url})"
    return f"{link}: {text}" if text else link


def on_post_build(config):
    start, sections = [], []
    counts = {"patterns": 0, "categories": 0, "antipatterns": 0}
    for item in _nav.items:
        if item.is_page:
            start.append(_line(item, config))
        elif item.is_section:
            pages = [child for child in item.children if child.is_page]
            if pages[0].file.src_uri.startswith("antipatterns/"):
                counts["antipatterns"] += len(pages)
            else:
                counts["patterns"] += len(pages)
                counts["categories"] += 1
            sections.append(f"## {item.title}\n\n" + "\n".join(_line(page, config) for page in pages) + "\n")
    text = INTRO.format(**counts) + "\n## Start\n\n" + "\n".join(start) + "\n\n" + "\n".join(sections) + "\n" + OPTIONAL
    with open(os.path.join(config.site_dir, "llms.txt"), "w", encoding="utf-8", newline="\n") as file:
        file.write(text)
