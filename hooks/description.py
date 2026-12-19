"""Sets the page description for search engines and link previews.

Pattern pages take their intent, anti-pattern pages the first sentence of their causes,
use case pages their goal.
"""

import re

SECTIONS = (("Intent", False), ("Causes", True), ("Goal", False))


def plain(text):
    text = re.sub(r"\[([^\]]+)\]\([^)]*\)", r"\1", text)
    return re.sub(r"[*_`]", "", text).strip()


def on_page_markdown(markdown, page, config, files):
    if page.meta.get("description"):
        return markdown
    for section, first_sentence in SECTIONS:
        match = re.search(rf"^## {section}\s*\n\s*\n(.+?)\s*$", markdown, re.MULTILINE)
        if match:
            text = plain(match.group(1))
            if first_sentence:
                text = re.split(r"(?<=\.)\s", text, maxsplit=1)[0]
            page.meta["description"] = text
            break
    return markdown
