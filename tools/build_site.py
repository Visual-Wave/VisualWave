"""Builds the documentation site into _site/ from site/ and docs/manual/.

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

SUMMARIES = {
    "getting-started": "설치, 한 번에 설정하기, 첫 수정",
    "scripts": "장면, 파일 종류, 여러 줄 쓰기",
    "characters": "등장과 퇴장, 표정, 위치, 흔들기",
    "backgrounds-and-effects": "배경, CG, 장면 전환, 배경음",
    "dialogue": "타자 효과, 글자 꾸미기, 이름표",
    "choices": "선택지, 전역 변수, 조건",
    "resources": "번호와 파일을 잇는 목록",
    "handlers": "화면을 그리는 코드 만들기",
    "runtime-api": "진행, 저장, 변수 다루기",
    "custom-options": "게임만의 연출 옵션 선언",
    "ai-mcp": "MCP 서버와 도구",
    "limitations": "알려진 한계와 해결 방법",
}
ART = {"art-day.png": "Day.png", "art-night.png": "Night.png",
       "art-idle.png": "Haneul_Idle.png", "art-smile.png": "Haneul_Smile.png"}
CALLOUTS = {"참고": "callout", "팁": "callout callout-tip", "주의": "callout callout-warn"}
LANG_NAMES = {"vwso": "대본 (.vwso)", "vwsor": "리소스 목록 (.vwsor)", "vwsmr": "전역 설정 (.vwsmr)",
              "csharp": "C#", "json": "JSON", "powershell": "PowerShell", "text": "주소"}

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


def render_article(topic, source):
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
        return (f'<div class="codeblock"><div class="codeblock-head"><span>{LANG_NAMES.get(lang, lang)}</span>'
                f'<button type="button" class="copy" data-copy="{ident}" hidden>복사</button></div>'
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

    def callout(match):
        kind = match.group(1)
        return f'<div class="{CALLOUTS[kind]}" role="note"><p><strong>{kind}</strong> {match.group(2)}</p></div>'

    body = re.sub(r"<blockquote>\s*<p><strong>(참고|팁|주의)</strong>\s*(.*?)</p>\s*</blockquote>", callout, body, flags=re.S)
    body = body.replace(' loading="lazy">', ' fetchpriority="high">', 1)
    body = body.replace("<table>", '<div class="table-wrap"><table>').replace("</table>", "</table></div>")
    body = re.sub(r'href="(?:\d+-)?([a-z-]+)\.md"', r'href="\1.html"', body)
    return body, converter.toc_tokens


def header(current):
    def link(href, text):
        here = ' aria-current="page"' if href == current else ""
        return f'<a href="{href}"{here}>{text}</a>'

    return f"""<header class="top">
  <div class="container top-row">
    <a class="brand" href="index.html"><svg width="22" height="22" viewBox="0 0 22 22" aria-hidden="true"><path d="M1 8c3-4 6-4 10 0s7 4 10 0M1 15c3-4 6-4 10 0s7 4 10 0" fill="none" stroke="currentColor" stroke-width="2.4"/></svg>Visual Wave</a>
    <nav aria-label="주 메뉴">{link("getting-started.html", "시작하기")}{link("scripts.html", "매뉴얼")}{link("ai-mcp.html", "AI 도우미")}<a href="{REPO}">GitHub</a></nav>
    <div class="search" hidden>
      <label class="visually-hidden" for="q">매뉴얼 검색</label>
      <input id="q" type="search" placeholder="매뉴얼 검색" autocomplete="off">
      <ul class="search-results" hidden></ul>
    </div>
  </div>
</header>"""


def page(current, title, description, main):
    return f"""<!doctype html>
<html lang="ko">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{html.escape(title)}</title>
<meta name="description" content="{html.escape(description)}">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=IBM+Plex+Mono:wght@400;600&family=IBM+Plex+Sans+KR:wght@400;600;700&display=swap">
<link rel="stylesheet" href="assets/style.css">
<link rel="icon" href="assets/icon.svg" type="image/svg+xml">
</head>
<body>
{header(current)}
<main>
{main}
</main>
<footer><div class="container">MIT 라이선스로 공개합니다. 소스와 문제 신고는 <a href="{REPO}">Visual-Wave/VisualWave</a> 저장소에 있습니다.</div></footer>
<script src="search.js"></script>
<script src="assets/site.js"></script>
</body>
</html>
"""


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

    pages = []
    for path in sorted(MANUAL.glob("*.md")):
        topic = path.stem.split("-", 1)[1]
        source = path.read_text(encoding="utf-8")
        title = source.lstrip().splitlines()[0].lstrip("# ").strip()
        body, toc = render_article(topic, source)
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

        onpage = f"<h2>이 문서의 내용</h2><ul>{entries(toc)}</ul>" if toc else ""
        pager = []
        if index > 0:
            pager.append(f'<a href="{pages[index - 1][0]}.html">이전: {pages[index - 1][1]}</a>')
        if index + 1 < len(pages):
            pager.append(f'<a href="{pages[index + 1][0]}.html">다음: {pages[index + 1][1]}</a>')
        crumbs = f'<nav class="crumbs" aria-label="현재 위치"><a href="index.html">Visual Wave</a> / <a href="index.html#manual">매뉴얼</a> / {title}</nav>'
        main = f"""<div class="container doc">
  <nav class="side" aria-label="매뉴얼 목차"><details open><summary>매뉴얼 목차</summary><ul>{side}</ul></details></nav>
  <article class="article">
{crumbs}
{body}
<nav class="pager" aria-label="앞뒤 문서">{"".join(pager)}</nav>
  </article>
  <nav class="onpage" aria-label="이 문서의 내용">{onpage}</nav>
</div>"""
        nav_current = {"getting-started": "getting-started.html", "ai-mcp": "ai-mcp.html"}.get(topic, "scripts.html")
        (OUT / f"{topic}.html").write_text(
            page(nav_current, f"{title} | Visual Wave", f"Visual Wave 매뉴얼: {SUMMARIES[topic]}", main), encoding="utf-8")

        for chunk in re.split(r"(?=<h[23] id=)", body):
            heading = re.match(r'<h[23] id="([^"]+)">(.*?)</h[23]>', chunk, re.S)
            search.append({
                "url": f"{topic}.html" + (f"#{heading.group(1)}" if heading else ""),
                "title": title,
                "heading": plain(heading.group(2)) if heading else "",
                "text": plain(re.sub(r"<div class=\"codeblock-head\">.*?</div>", "", chunk)),
            })

    index_items = "\n".join(
        f'<li><a href="{topic}.html">{title}</a><p>{SUMMARIES[topic]}</p></li>' for topic, title, _, _ in pages)
    home = (SITE / "home.html").read_text(encoding="utf-8").replace("<!-- manual-index -->", index_items)
    home = re.sub(r'<pre data-lang="(\w+)">(.*?)</pre>',
                  lambda m: f"<pre>{highlight(html.unescape(m.group(2)), m.group(1))}</pre>", home, flags=re.S)
    (OUT / "index.html").write_text(
        page("index.html", "Visual Wave 문서", "텍스트 대본으로 비주얼 노벨을 만드는 Unity 패키지", home), encoding="utf-8")
    (OUT / "search.js").write_text("window.VW_SEARCH = " + json.dumps(search, ensure_ascii=False) + ";\n", encoding="utf-8")

    # A broken link or picture fails the build.
    broken = []
    for file in OUT.glob("*.html"):
        for target in re.findall(r'(?:href|src)="([^"]+)"', file.read_text(encoding="utf-8")):
            if target.startswith(("http:", "https:", "#")):
                continue
            name = target.split("#")[0]
            if name and not (OUT / name).exists():
                broken.append(f"{file.name}: {target}")
    if broken:
        raise SystemExit("broken links:\n" + "\n".join(broken))
    print(f"built {len(pages) + 1} pages, {len(search)} search entries into {OUT}")


if __name__ == "__main__":
    build()
