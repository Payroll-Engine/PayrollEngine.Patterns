"""Renders the header line of a pattern or anti-pattern page as two boxes: the alternative names, and the facts.

Pattern facts: category, maturity and type. Anti-pattern facts: category and refactored solution.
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


def _row(label, value):
    return f'<span class="pe-header__label">{label}</span><span class="pe-header__value">{value}</span>'


def _type(status):
    return f'<span class="pe-marking pe-marking--{status}"></span>{status.capitalize()}'


def _header(aka, rows):
    names = "".join(f"<li>{escape(name)}</li>" for name in aka.split(", "))
    return (
        '<div class="pe-header" markdown="1">\n'
        '<div class="pe-header__box pe-header__box--aka">'
        f'<span class="pe-header__label">Also known as</span><ul>{names}</ul></div>\n'
        f'<div class="pe-header__box pe-header__box--facts" markdown="span">{"".join(rows)}</div>\n'
        "</div>"
    )


def on_page_markdown(markdown, page, config, files):
    uri = page.file.src_uri
    if uri.startswith("patterns/"):
        markdown, count = _pattern(markdown, page.meta.get("status"), config)
    elif uri.startswith("antipatterns/"):
        markdown, count = _anti_pattern(markdown)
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
