"""Builds the documentation site into _site/ from site/ and docs/manual/.

Korean is the site root; every other language in site/locales.json gets a folder of its own,
with its manual in docs/manual/<code>/ and its home page in site/home.<code>.html.

Usage: python tools/build_site.py   (needs: pip install markdown)
"""
import html
import json
import re
import shutil
from pathlib import Path

import markdown
from markdown.extensions.toc import slugify_unicode

ROOT = Path(__file__).resolve().parent.parent
SITE = ROOT / "site"
MANUAL = ROOT / "docs" / "manual"
OUT = ROOT / "_site"
REPO = "https://github.com/Visual-Wave/VisualWave"
BASE_URL = "https://visual-wave.github.io/VisualWave/"
DEFAULT = "ko"
LOCALES = json.loads((SITE / "locales.json").read_text(encoding="utf-8"))

ART = {"art-day.png": "Day.png", "art-night.png": "Night.png",
       "art-idle.png": "Haneul_Idle.png", "art-smile.png": "Haneul_Smile.png"}

TOKEN = {
    "vwso": re.compile(r'(?P<com>//.*$)|(?P<str>"[^"\n]*")|(?P<opt>\?[A-Za-z]+_?[A-Za-z0-9]*|!(?:LA|GV)_[A-Za-z]+(?:_(?:Plus|Minus|Set)_)?)'
                       r'|(?P<key>^SS#\S+|^ES$)|(?P<cmd>^(?:DCH|CH|BG|Line|BCH|SFX|BGM|CG|CustomEF|JMP|LineBG)(?![A-Za-z])(?:_[0-9]+)*:?|^#+[A-Za-z_]+)', re.M),
    "csharp": re.compile(r'(?P<com>//.*$)|(?P<str>"[^"\n]*")|(?P<key>\b(?:using|public|sealed|class|override|void|var|out|if|new|in|string|base)\b)', re.M),
}
TOKEN["vwsor"] = TOKEN["vwsmr"] = TOKEN["vwso"]


def highlight(code, lang):
    """code is raw text; returns escaped HTML with token spans."""
    pattern = TOKEN.get(lang)
    if not pattern:
        return html.escape(code, quote=False)
    parts, last = [], 0
    for match in pattern.finditer(code):
        parts.append(html.escape(code[last:match.start()], quote=False))
        parts.append(f'<span class="t-{match.lastgroup}">{html.escape(match.group(), quote=False)}</span>')
        last = match.end()
    parts.append(html.escape(code[last:], quote=False))
    return "".join(parts)


def plain(fragment):
    return re.sub(r"\s+", " ", html.unescape(re.sub(r"<[^>]+>", " ", fragment))).strip()


def render_article(source, strings):
    converter = markdown.Markdown(extensions=["tables", "fenced_code", "toc"],
                                  extension_configs={"toc": {"slugify": slugify_unicode, "toc_depth": "2-3"}})
    body = converter.convert(source)
    count = 0

    def code_block(match):
        nonlocal count
        count += 1
        lang = match.group(1) or "text"
        code = html.unescape(match.group(2)).rstrip("\n")
        ident = f"code-{count}"
        return (f'<div class="codeblock"><div class="codeblock-head"><span>{strings["code_labels"].get(lang, lang)}</span>'
                f'<button type="button" class="copy" data-copy="{ident}" hidden>{strings["copy"]}</button></div>'
                f'<pre><code id="{ident}">{highlight(code, lang)}</code></pre></div>')

    body = re.sub(r'<pre><code(?: class="language-([\w-]+)")?>(.*?)</code></pre>', code_block, body, flags=re.S)

    def image(match):
        tag = match.group(1)
        alt = re.search(r'alt="([^"]*)"', tag).group(1)
        src = re.search(r'src="([^"]*)"', tag).group(1)
        return f'<figure><a href="{src}"><img src="{src}" alt="{alt}" loading="lazy"></a><figcaption>{alt}</figcaption></figure>'

    # Images that stand alone become captioned figures; neighbours share one paragraph in Markdown.
    body = re.sub(r"<p>((?:\s*<img [^>]+>)+\s*)</p>",
                  lambda m: re.sub(r"(<img [^>]+>)", image, m.group(1)), body)

    callouts = strings["callouts"]

    def callout(match):
        kind = match.group(1)
        return f'<div class="{callouts[kind]}" role="note"><p><strong>{kind}</strong> {match.group(2)}</p></div>'

    words = "|".join(map(re.escape, callouts))
    body = re.sub(rf"<blockquote>\s*<p><strong>({words})</strong>\s*(.*?)</p>\s*</blockquote>", callout, body, flags=re.S)
    body = body.replace(' loading="lazy">', ' fetchpriority="high">', 1)
    body = body.replace("<table>", '<div class="table-wrap"><table>').replace("</table>", "</table></div>")
    body = re.sub(r'href="(?:\d+-)?([a-z-]+)\.md"', r'href="\1.html"', body)
    return body, converter.toc_tokens


def path_between(source, target, filename):
    """Relative link from a page of one language to the same page of another."""
    up = "" if source == DEFAULT else "../"
    down = "" if target == DEFAULT else f"{target}/"
    return f"{up}{down}{filename}"


def header(code, current, filename):
    strings = LOCALES[code]

    def link(href, text):
        here = ' aria-current="page"' if href == current else ""
        return f'<a href="{href}"{here}>{text}</a>'

    languages = "".join(
        f'<li><a href="{path_between(code, other, filename)}" lang="{locale["html_lang"]}" hreflang="{locale["html_lang"]}"'
        f'{" aria-current=" + chr(34) + "true" + chr(34) if other == code else ""}>{locale["name"]}</a></li>'
        for other, locale in LOCALES.items())
    return f"""<header class="top">
  <div class="container top-row">
    <a class="brand" href="index.html"><svg width="22" height="22" viewBox="0 0 22 22" aria-hidden="true"><path d="M1 8c3-4 6-4 10 0s7 4 10 0M1 15c3-4 6-4 10 0s7 4 10 0" fill="none" stroke="currentColor" stroke-width="2.4"/></svg><span>Visual Wave</span></a>
    <nav aria-label="{strings["main_menu"]}">{link("getting-started.html", strings["nav_start"])}{link("scripts.html", strings["nav_manual"])}{link("ai-mcp.html", strings["nav_ai"])}<a href="{REPO}">GitHub</a></nav>
    <div class="search" hidden>
      <label class="visually-hidden" for="q">{strings["search"]}</label>
      <input id="q" type="search" placeholder="{strings["search"]}" autocomplete="off">
      <ul class="search-results" hidden></ul>
    </div>
    <details class="lang"><summary aria-label="{strings["language_menu"]}: {strings["name"]}">{strings["name"]}</summary><ul>{languages}</ul></details>
  </div>
</header>"""


def page(code, current, filename, title, description, main):
    strings = LOCALES[code]
    fonts = "".join(f"&family={family}:wght@400;600;700" for family in strings["fonts"])
    alternates = "\n".join(
        f'<link rel="alternate" hreflang="{locale["html_lang"]}" href="{BASE_URL}{"" if other == DEFAULT else other + "/"}{filename}">'
        for other, locale in LOCALES.items())
    repo_link = f'<a href="{REPO}">Visual-Wave/VisualWave</a>'
    data = " ".join(f'data-{name.replace("_", "-")}="{html.escape(strings[name])}"' for name in ("copied", "copy_failed", "no_results"))
    text = f"""<!doctype html>
<html lang="{strings["html_lang"]}" {data}>
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{html.escape(title)}</title>
<meta name="description" content="{html.escape(description)}">
{alternates}
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=IBM+Plex+Mono:wght@400;600{fonts}&display=swap">
<link rel="stylesheet" href="assets/style.css">
<link rel="icon" href="assets/icon.svg" type="image/svg+xml">
</head>
<body>
{header(code, current, filename)}
<main>
{main}
</main>
<footer><div class="container">{strings["footer"].replace("{repo}", repo_link)}</div></footer>
<script src="search.js"></script>
<script src="assets/site.js"></script>
</body>
</html>
"""
    if code != DEFAULT:
        # Pictures, styles and scripts are shared and live one folder up.
        text = re.sub(r'((?:src|href)=")((?:img|assets)/)', r"\1../\2", text)
    return text


def build_language(code, topics):
    strings = LOCALES[code]
    summaries = strings["summaries"]
    source_folder = MANUAL if code == DEFAULT else MANUAL / code
    home_file = SITE / ("home.html" if code == DEFAULT else f"home.{code}.html")
    out = OUT if code == DEFAULT else OUT / code
    out.mkdir(parents=True, exist_ok=True)

    paths = sorted(source_folder.glob("*.md"))
    if [path.name for path in paths] != topics:
        raise SystemExit(f"{code}: the manual files differ from the Korean set: {sorted(set(topics) ^ {p.name for p in paths})}")

    pages = []
    for path in paths:
        topic = path.stem.split("-", 1)[1]
        source = path.read_text(encoding="utf-8")
        title = source.lstrip().splitlines()[0].lstrip("# ").strip()
        body, toc = render_article(source, strings)
        pages.append((topic, title, body, toc))

    search = []
    for index, (topic, title, body, toc) in enumerate(pages):
        here = ' aria-current="page"'
        side = "".join(
            f'<li><a href="{other}.html"{here if other == topic else ""}>{name}</a></li>'
            for other, name, _, _ in pages)

        def entries(items):
            return "".join(
                f'<li><a href="#{item["id"]}">{item["name"]}</a>'
                f'{"<ul>" + entries(item["children"]) + "</ul>" if item["children"] else ""}</li>'
                for item in items)

        onpage = f'<h2>{strings["onpage"]}</h2><ul>{entries(toc)}</ul>' if toc else ""
        pager = []
        if index > 0:
            pager.append(f'<a href="{pages[index - 1][0]}.html">{strings["previous"]}{pages[index - 1][1]}</a>')
        if index + 1 < len(pages):
            pager.append(f'<a href="{pages[index + 1][0]}.html">{strings["next"]}{pages[index + 1][1]}</a>')
        crumbs = (f'<nav class="crumbs" aria-label="{strings["crumbs"]}"><a href="index.html">Visual Wave</a> / '
                  f'<a href="index.html#manual">{strings["manual"]}</a> / {title}</nav>')
        main = f"""<div class="container doc">
  <nav class="side" aria-label="{strings["toc"]}"><details open><summary>{strings["toc"]}</summary><ul>{side}</ul></details></nav>
  <article class="article">
{crumbs}
{body}
<nav class="pager" aria-label="{strings["pager"]}">{"".join(pager)}</nav>
  </article>
  <nav class="onpage" aria-label="{strings["onpage"]}">{onpage}</nav>
</div>"""
        nav_current = {"getting-started": "getting-started.html", "ai-mcp": "ai-mcp.html"}.get(topic, "scripts.html")
        (out / f"{topic}.html").write_text(
            page(code, nav_current, f"{topic}.html", f"{title} | Visual Wave", strings["manual_description"] + summaries[topic], main),
            encoding="utf-8")

        for chunk in re.split(r"(?=<h[23] id=)", body):
            heading = re.match(r'<h[23] id="([^"]+)">(.*?)</h[23]>', chunk, re.S)
            search.append({
                "url": f"{topic}.html" + (f"#{heading.group(1)}" if heading else ""),
                "title": title,
                "heading": plain(heading.group(2)) if heading else "",
                "text": plain(re.sub(r"<div class=\"codeblock-head\">.*?</div>", "", chunk)),
            })

    index_items = "\n".join(
        f'<li><a href="{topic}.html">{title}</a><p>{summaries[topic]}</p></li>' for topic, title, _, _ in pages)
    home = home_file.read_text(encoding="utf-8").replace("<!-- manual-index -->", index_items)
    home = re.sub(r'<pre data-lang="(\w+)">(.*?)</pre>',
                  lambda m: f"<pre>{highlight(html.unescape(m.group(2)), m.group(1))}</pre>", home, flags=re.S)
    (out / "index.html").write_text(
        page(code, "index.html", "index.html", strings["home_title"], strings["home_description"], home), encoding="utf-8")
    (out / "search.js").write_text("window.VW_SEARCH = " + json.dumps(search, ensure_ascii=False) + ";\n", encoding="utf-8")
    return len(pages) + 1, len(search)


def check_links():
    """A broken link or picture fails the build."""
    broken = []
    for file in OUT.rglob("*.html"):
        for target in re.findall(r'(?:href|src)="([^"]+)"', file.read_text(encoding="utf-8")):
            if target.startswith(("http:", "https:", "#")):
                continue
            name = target.split("#")[0]
            if name and not (file.parent / name).is_file():
                broken.append(f"{file.relative_to(OUT)}: {target}")
    if broken:
        raise SystemExit("broken links:\n" + "\n".join(broken))


def build():
    if OUT.exists():
        shutil.rmtree(OUT)
    shutil.copytree(SITE / "img", OUT / "img")
    shutil.copytree(SITE / "assets", OUT / "assets")
    art = ROOT / "package" / "Starter~" / "Resources" / "Art"
    for target, source in ART.items():
        shutil.copyfile(art / source, OUT / "img" / target)
    (OUT / "assets" / "icon.svg").write_text(
        '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 22 22"><path d="M1 8c3-4 6-4 10 0s7 4 10 0M1 15c3-4 6-4 10 0s7 4 10 0" '
        'fill="none" stroke="#6bb2f2" stroke-width="2.4"/></svg>\n', encoding="utf-8")
    (OUT / ".nojekyll").write_text("", encoding="utf-8")

    topics = [path.name for path in sorted(MANUAL.glob("*.md"))]
    totals = [build_language(code, topics) for code in LOCALES]
    check_links()
    print(f"built {sum(t[0] for t in totals)} pages in {len(LOCALES)} languages, "
          f"{sum(t[1] for t in totals)} search entries into {OUT}")


if __name__ == "__main__":
    build()
