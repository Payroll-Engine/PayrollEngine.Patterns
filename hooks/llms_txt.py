"""Writes llms.txt, the site index for language models (https://llmstxt.org), and llms-full.txt.

The pages are listed in navigation order with their page description — the intent of a pattern,
the first sentence of the causes of an anti-pattern, the goal of a use case (see description.py) —
and the marking of the pattern map. The counts in the summary are taken from the navigation, the
agent skills of the optional section from the header lines of the use case pages.

llms-full.txt holds the Markdown of all pages in navigation order, with absolute links. The
example outputs are inlined; the example code is linked to the repository, since it would
more than double the size of the file.
"""

import os
import posixpath
import re

INTRO = """# Payroll Patterns

> A pattern language for regulated periodic calculation, with payroll as its primary domain: applying effective-dated rules to effective-dated facts, period by period, with results that must be reproducible to the cent. {patterns} patterns in {categories} categories and {antipatterns} anti-patterns, each with runnable C# examples and tests, and {usecases} use cases in {groups} groups that apply them step by step, each with an agent skill.

Key facts for agents:

- Kinds of pages: a use case is a goal an actor reaches with a payroll system, step by step; it states what a payroll does, its steps name the patterns that state how a system does it right and the anti-patterns they prevent. Every use case has exactly one agent skill, which applies it to the system at hand.
- Foundation and roots: the single value, not the record, is the unit of storage (Addressable Value), and every value enters through a change set (Case Change). The language has three roots: time (Tritemporal Event Sourcing), composition (Layered Regulation) and pipeline (Ordinal Pipeline).
- Time model: every value carries a transaction time and a valid time; the evaluation time is an input of the calculation, so that current results, retroactive corrections, audit replays and forecasts use one calculation path.
- Use case page sections: Goal; Actors; Trigger; Preconditions; Postconditions; Flow (top-down flowchart); Steps, each with the patterns it applies and the anti-patterns it prevents; Extensions; Verification; Skill; Related Use Cases.
- Pattern page sections: Intent; Context, Problem, Forces; Solution; Structure; Participants; Structural code (abstract roles); Real-world code (payroll scenario); Consequences; Known Uses; Related Patterns. Anti-pattern pages: Symptoms, Causes, Consequences, Refactored Solution, code of the anti-pattern and its solution, Detection, Related Patterns.
- Markings in brackets below: novel = not covered by existing catalogs; payroll = a solution from payroll practice, in its payroll form; classic = payroll application of a classic pattern.
- Maturity: Pattern = at least three independent known uses; most patterns are Proto-patterns (fewer than three).
- Code: plain C# (.NET 10) without dependencies, MIT license, at https://github.com/Payroll-Engine/PayrollEngine.Patterns — a test asserts that each example writes exactly the output shown on its page. Text: CC BY 4.0. Citation metadata: CITATION.cff in the repository.
- The patterns come from the architecture of the open-source Payroll Engine; the Known Uses sections link its documentation.
"""

FULL_NOTE = """
This file contains the full text of all pages in navigation order; each page starts after a line `Source: <url>`. The example outputs are included; the example code is linked to the repository.
"""

OPTIONAL_HEAD = """## Optional

- [Full text](https://patterns.payrollengine.org/llms-full.txt): All pages in one file — example outputs included, example code linked to the repository
"""

OPTIONAL_TAIL = """- [Payroll Engine](https://payrollengine.org/): The open-source payroll framework whose architecture the patterns describe
- [Payroll Engine llms.txt](https://payrollengine.org/llms.txt): Site index of the Payroll Engine documentation
- [Report a known use](https://github.com/Payroll-Engine/PayrollEngine.Patterns/issues/new?template=known-use.yml): Issue form for systems that apply a pattern or show an anti-pattern
- [Time Travel: A Pattern Language for Values That Change](http://manfred-lange.com/publications/TimeTravel.pdf): Earlier pattern language (EuroPLoP 1999) on values that change over time, with payroll as its running example
- [Tritemporal Event Sourcing: The Missing Time Axis in Your Event Store](https://giannoudis.hashnode.dev/tritemporal-event-sourcing-the-missing-time-axis-in-your-event-store): The time root in detail
"""

SNIPPET = re.compile(r'^```(\w*)\n--8<-- "([^"]+)"\n```$', re.MULTILINE)
FENCE = re.compile(r"^\s*(```|~~~)")
LINK = re.compile(r"(!?\[[^\]]*\]\()([^)\s]+)")
SKILL = re.compile(r"^\*Group:\* .+ · \*Skill:\* \[`?([\w-]+)`?\]\(([^)\s]+)\)", re.MULTILINE)

_nav = None
_files = None
_pages = {}
_markdown = {}
_skills = {}


def on_nav(nav, config, files):
    global _nav, _files
    _nav, _files = nav, files
    return nav


def on_page_markdown(markdown, page, config, files):
    _pages[page.file.src_uri] = (page.meta.get("description", ""), page.meta.get("status"))
    _markdown[page.file.src_uri] = markdown
    if page.file.src_uri.startswith("usecases/"):
        match = SKILL.search(markdown)
        if match:
            _skills[page.file.src_uri] = match.groups()
    return markdown


def _line(page, config):
    description, status = _pages.get(page.file.src_uri, ("", None))
    if not description and page.is_homepage:
        description = config.site_description.strip()
    text = f"[{status}] {description}" if status else description
    link = f"- [{page.title}]({config.site_url or '/'}{page.url})"
    return f"{link}: {text}" if text else link


def _skill_lines():
    lines = []
    for page in _nav.pages:
        if page.file.src_uri in _skills:
            name, url = _skills[page.file.src_uri]
            lines.append(f"- [Agent skill {name}]({url}): Applies the use case {page.title}")
    return "\n".join(lines) + "\n" if lines else ""


def _snippet(match, config):
    language, path = match.groups()
    if path.endswith(".cs"):
        return f"Code: [{posixpath.basename(path)}]({config.repo_url}/blob/main/{path})"
    root = os.path.dirname(config.config_file_path)
    with open(os.path.join(root, path), encoding="utf-8") as file:
        return f"```{language}\n{file.read().rstrip()}\n```"


def _absolute(target, page, config):
    if re.match(r"^[a-z][a-z0-9+.-]*:", target, re.IGNORECASE):
        return target
    site = config.site_url or "/"
    path, _, anchor = target.partition("#")
    if path:
        path = posixpath.normpath(posixpath.join(posixpath.dirname(page.file.src_uri), path))
        file = _files.get_file_from_path(path) if path.endswith(".md") else None
        url = site + (file.url if file else path)
    else:
        url = site + page.url
    return f"{url}#{anchor}" if anchor else url


def _full_text(page, config):
    markdown = SNIPPET.sub(lambda match: _snippet(match, config), _markdown[page.file.src_uri])
    lines, fenced = [], False
    for line in markdown.split("\n"):
        if FENCE.match(line):
            fenced = not fenced
        elif not fenced:
            line = LINK.sub(lambda m: m.group(1) + _absolute(m.group(2), page, config), line)
        lines.append(line)
    return f"---\n\nSource: {config.site_url or '/'}{page.url}\n\n" + "\n".join(lines).strip() + "\n"


def on_post_build(config):
    start, sections = [], []
    counts = {"patterns": 0, "categories": 0, "antipatterns": 0, "usecases": 0, "groups": 0}
    for item in _nav.items:
        if item.is_page:
            start.append(_line(item, config))
        elif item.is_section:
            pages = [child for child in item.children if child.is_page]
            if not pages:
                continue
            uri = pages[0].file.src_uri
            if uri.startswith("antipatterns/"):
                counts["antipatterns"] += len(pages)
            elif uri.startswith("usecases/"):
                counts["usecases"] += len(pages)
                counts["groups"] += 1
            else:
                counts["patterns"] += len(pages)
                counts["categories"] += 1
            sections.append(f"## {item.title}\n\n" + "\n".join(_line(page, config) for page in pages) + "\n")
    intro = INTRO.format(**counts)
    optional = OPTIONAL_HEAD + _skill_lines() + OPTIONAL_TAIL
    text = intro + "\n## Start\n\n" + "\n".join(start) + "\n\n" + "\n".join(sections) + "\n" + optional
    with open(os.path.join(config.site_dir, "llms.txt"), "w", encoding="utf-8", newline="\n") as file:
        file.write(text)
    full = intro + FULL_NOTE + "\n" + "\n".join(_full_text(page, config) for page in _nav.pages)
    with open(os.path.join(config.site_dir, "llms-full.txt"), "w", encoding="utf-8", newline="\n") as file:
        file.write(full)
