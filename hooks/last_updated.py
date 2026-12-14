"""Shows the build date below the title of the home page."""

from mkdocs.utils import get_build_datetime

# strftime("%B") follows the locale of the build machine
MONTHS = ("January", "February", "March", "April", "May", "June",
          "July", "August", "September", "October", "November", "December")


def on_page_content(html, page, config, files):
    if not page.is_homepage:
        return html
    date = get_build_datetime()
    stamp = f'<p class="pe-updated">Last updated: {date.day} {MONTHS[date.month - 1]} {date.year}</p>'
    return html.replace("</h1>", "</h1>\n" + stamp, 1)
