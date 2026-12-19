"""Renders the header line of a pattern, anti-pattern or use case page as boxes: the alternative names, and the facts.

Pattern facts: category, maturity and type. Anti-pattern facts: category and refactored solution.
Use case: the patterns its steps apply and the anti-patterns they prevent, and the facts group, primary actor and skill.
Registered after llms_txt.py, so llms-full.txt keeps the markdown header line.
"""

import logging
import re
from html import escape

log = logging.getLogger("mkdocs.hooks.header")

PATTERN = re.compile(
    r"^\*Also known as:\* (?P<aka>.+?) · \*Category:\* (?P<category>.+?) · \*Maturity:\* (?P<maturity>.+?)[ \t]*$",
    re.MULTILINE,
)
ANTI_PATTERN = re.compile(
    r"^\*Also known as:\* (?P<aka>.+?) · \*Category:\* (?P<category>Anti-pattern) · \*Refactored solution:\* (?P<solution>.+?)[ \t]*$",
    re.MULTILINE,
)
USE_CASE = re.compile(
    r"^\*Group:\* (?P<group>.+?) · \*Primary actor:\* (?P<actor>.+?) · \*Skill:\* (?P<skill>.+?)[ \t]*$",
    re.MULTILINE,
)
STEP_LINKS = re.compile(r"\*(Applies|Prevents):\* (.+?)(?= · \*|[ \t]*$)", re.MULTILINE)
LINK = re.compile(r"\[[^\]]+\]\([^)\s]+\)")


def _row(label, value):
    return f'<span class="pe-header__label">{label}</span><span class="pe-header__value">{value}</span>'


def _type(status):
    return f'<span class="pe-marking pe-marking--{status}"></span>{status.capitalize()}'


def _facts(rows):
    return f'<div class="pe-header__box pe-header__box--facts" markdown="span">{"".join(rows)}</div>\n'


def _header(aka, rows):
    names = "".join(f"<li>{escape(name)}</li>" for name in aka.split(", "))
    return (
        '<div class="pe-header" markdown="1">\n'
        '<div class="pe-header__box pe-header__box--aka">'
        f'<span class="pe-header__label">Also known as</span><ul>{names}</ul></div>\n'
        f"{_facts(rows)}"
        "</div>"
    )


def on_page_markdown(markdown, page, config, files):
    uri = page.file.src_uri
    if uri.startswith("patterns/"):
        markdown, count = _pattern(markdown, page.meta.get("status"), config)
    elif uri.startswith("antipatterns/"):
        markdown, count = _anti_pattern(markdown)
    elif uri.startswith("usecases/"):
        markdown, count = _use_case(markdown)
    else:
        return markdown
    if not count:
        log.warning(f"Header line missing or malformed in {uri}")
    return markdown


def _pattern(markdown, status, config):
    if status not in config["extra"]["status"]:
        return markdown, 0
    return PATTERN.subn(
        lambda match: _header(
            match["aka"],
            [
                _row("Category", escape(match["category"])),
                _row("Maturity", escape(match["maturity"])),
                _row("Type", _type(status)),
            ],
        ),
        markdown,
        count=1,
    )


def _anti_pattern(markdown):
    # the refactored solution stays markdown: its page links are resolved and checked by the build
    return ANTI_PATTERN.subn(
        lambda match: _header(
            match["aka"],
            [
                _row("Category", escape(match["category"])),
                _row("Refactored solution", match["solution"]),
            ],
        ),
        markdown,
        count=1,
    )


def _step_links(markdown, label):
    links = []
    for segment in STEP_LINKS.findall(markdown):
        if segment[0] == label:
            links += [link for link in LINK.findall(segment[1]) if link not in links]
    return links


def _uses(markdown):
    rows = [
        f'<span class="pe-header__label">{label}</span><span>{" · ".join(links)}</span>'
        for label, links in (("Applies", _step_links(markdown, "Applies")), ("Prevents", _step_links(markdown, "Prevents")))
        if links
    ]
    if not rows:
        return ""
    return f'<div class="pe-header__box pe-header__box--uses" markdown="span">{"".join(rows)}</div>\n'


def _use_case(markdown):
    # the skill and the step links stay markdown: the build resolves and checks the page links
    uses = _uses(markdown)
    modifier = "" if uses else " pe-header--use-case"
    return USE_CASE.subn(
        lambda match: (
            f'<div class="pe-header{modifier}" markdown="1">\n'
            + uses
            + _facts(
                [
                    _row("Group", escape(match["group"])),
                    _row("Primary actor", escape(match["actor"])),
                    _row("Skill", match["skill"]),
                ]
            )
            + "</div>"
        ),
        markdown,
        count=1,
    )
