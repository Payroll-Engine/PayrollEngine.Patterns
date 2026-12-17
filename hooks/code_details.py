"""Collapses the code and output of the sections Structural code and Real-world code on pattern and anti-pattern pages.

Heading and introduction stay visible; the code blocks and their output follow in a closed details element.
Runs on the rendered page, so the markdown, the snippets and llms-full.txt stay unchanged.
"""

import logging
import re

log = logging.getLogger("mkdocs.hooks.code_details")

SECTION = re.compile(
    r'(<h2 id="(?:structural-code|real-world-code)">.*?</h2>)(.*?)(?=<h2 |\Z)',
    re.DOTALL,
)
CODE_START = '<div class="highlight">'


def _collapse(match):
    heading, body = match[1], match[2]
    start = body.find(CODE_START)
    if start < 0:
        return match[0]
    intro, code = body[:start], body[start:].rstrip()
    return (
        f"{heading}{intro}"
        '<details class="pe-code">\n<summary>Code and output</summary>\n'
        f"{code}\n</details>\n"
    )


def on_page_content(html, page, config, files):
    uri = page.file.src_uri
    if not uri.startswith(("patterns/", "antipatterns/")):
        return html
    html, count = SECTION.subn(_collapse, html)
    if count != 2:
        log.warning(f"Expected sections Structural code and Real-world code in {uri}, found {count}")
    return html
