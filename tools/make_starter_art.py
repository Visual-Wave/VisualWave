"""Draws the starter art (original flat illustrations) as SVG and renders it to PNG with headless Edge.

Run:  python tools/make_starter_art.py
Writes into package/Starter~/Resources/Art and Resources/Audio.
"""
import math
import os
import random
import struct
import subprocess
import tempfile
import wave

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ART = os.path.join(ROOT, "package", "Starter~", "Resources", "Art")
AUDIO = os.path.join(ROOT, "package", "Starter~", "Resources", "Audio")
EDGE = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"


def room(night):
    wall = "#2b3350" if night else "#e9dcc6"
    wall_shade = "#242b45" if night else "#ddccb0"
    sky_top, sky_bottom = ("#0d1433", "#3b4a86") if night else ("#7fc4ee", "#e4f4fb")
    far = "#27315c" if night else "#a9cfe0"
    near = "#1b2244" if night else "#86b4c9"
    floor = "#3a2c2c" if night else "#a9794f"
    plank = "#32262a" if night else "#97693f"
    frame = "#4a3b3a" if night else "#7a5436"
    table = "#5b463f" if night else "#8a5d3b"
    leaf = "#2f5747" if night else "#4f9a6a"
    orb = ('<circle cx="1180" cy="270" r="62" fill="#f3ecc4"/>'
           '<circle cx="1205" cy="252" r="56" fill="#0f1838"/>') if night else \
          '<circle cx="1190" cy="265" r="66" fill="#ffe28a"/>'
    scatter = random.Random(7)
    stars = "".join(
        f'<circle cx="{scatter.randint(500, 1420)}" cy="{scatter.randint(140, 380)}" r="{scatter.choice((2, 2, 3, 4))}" fill="#dfe6ff" opacity="{scatter.uniform(0.35, 0.95):.2f}"/>'
        for _ in range(46)) if night else ""
    towers = [(500, 430, 120), (640, 360, 90), (750, 470, 140), (910, 400, 100), (1030, 500, 160), (1215, 420, 110), (1345, 480, 95)]
    city = "".join(f'<rect x="{x}" y="{y}" width="{w}" height="{690 - y}" fill="{near if i % 2 else far}"/>' for i, (x, y, w) in enumerate(towers))
    windows = "".join(
        f'<rect x="{x + 16 + c * 30}" y="{y + 22 + r * 38}" width="14" height="20" fill="#ffd97d" opacity="0.85"/>'
        for i, (x, y, w) in enumerate(towers) for r in range(5) for c in range((w - 20) // 30)
        if (i * 7 + r * 3 + c * 5) % 4 == 0 and y + 22 + r * 38 < 660) if night else ""
    lamp_glow = '<ellipse cx="1650" cy="390" rx="290" ry="250" fill="url(#glow)"/>' if night else ""
    return f'''<svg xmlns="http://www.w3.org/2000/svg" width="1920" height="1080" viewBox="0 0 1920 1080">
<defs>
  <linearGradient id="sky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{sky_top}"/><stop offset="1" stop-color="{sky_bottom}"/></linearGradient>
  <radialGradient id="glow"><stop offset="0" stop-color="#ffd58a" stop-opacity="0.45"/><stop offset="1" stop-color="#ffd58a" stop-opacity="0"/></radialGradient>
</defs>
<rect width="1920" height="1080" fill="{wall}"/>
<rect y="640" width="1920" height="170" fill="{wall_shade}"/>
<g><rect x="450" y="90" width="1020" height="610" rx="14" fill="{frame}"/>
<rect x="480" y="120" width="960" height="550" fill="url(#sky)"/>{stars}{orb}{city}{windows}
<rect x="950" y="120" width="20" height="550" fill="{frame}"/><rect x="480" y="385" width="960" height="16" fill="{frame}"/>
<rect x="420" y="690" width="1080" height="34" rx="8" fill="{frame}"/></g>
<rect y="810" width="1920" height="270" fill="{floor}"/>
{"".join(f'<rect x="0" y="{y}" width="1920" height="5" fill="{plank}"/>' for y in (868, 940, 1024))}
<g transform="translate(180 500)"><path d="M70 200 C-20 150 -10 60 40 40 C50 110 90 130 100 190Z" fill="{leaf}"/><path d="M100 190 C90 80 130 0 190 0 C200 90 150 150 115 200Z" fill="{leaf}"/><path d="M115 200 C150 120 220 100 250 130 C225 190 170 210 120 215Z" fill="{leaf}"/><path d="M50 200H165L150 312H66Z" fill="#b8573f"/></g>
<g transform="translate(1540 250)"><rect x="104" y="150" width="14" height="420" fill="{frame}"/><path d="M40 160 L182 160 L150 60 L72 60Z" fill="#e7b463"/><rect x="50" y="562" width="122" height="14" rx="6" fill="{frame}"/></g>{lamp_glow}
<g><rect x="1330" y="770" width="420" height="30" rx="10" fill="{table}"/><rect x="1370" y="800" width="24" height="160" fill="{table}"/><rect x="1686" y="800" width="24" height="160" fill="{table}"/>
<path d="M1470 712H1540V752C1540 778 1470 778 1470 752Z" fill="#f4f0e8"/><path d="M1540 722C1570 722 1570 752 1540 752" stroke="#f4f0e8" stroke-width="10" fill="none"/></g>
</svg>'''


def person(smile):
    skin, skin_shade, hair, coat, shirt = "#f3cdb0", "#e2b394", "#3d2b33", "#3f6f8f", "#f6f1e8"
    if smile:
        eyes = ('<path d="M240 250q22-24 44 0" stroke="#3a2420" stroke-width="10" fill="none" stroke-linecap="round"/>'
                '<path d="M342 250q22-24 44 0" stroke="#3a2420" stroke-width="10" fill="none" stroke-linecap="round"/>')
        mouth = '<path d="M270 312q43 6 86 0q-6 46-43 46t-43-46Z" fill="#8e3b41"/><path d="M290 344q23-14 46 0q-10 14-23 14t-23-14Z" fill="#e07d7d"/>'
    else:
        eyes = ('<ellipse cx="262" cy="248" rx="14" ry="19" fill="#3a2420"/><circle cx="267" cy="241" r="5" fill="#fff"/>'
                '<ellipse cx="364" cy="248" rx="14" ry="19" fill="#3a2420"/><circle cx="369" cy="241" r="5" fill="#fff"/>')
        mouth = '<path d="M290 326q23 16 46 0" stroke="#8e3b41" stroke-width="9" fill="none" stroke-linecap="round"/>'
    return f'''<svg xmlns="http://www.w3.org/2000/svg" width="600" height="900" viewBox="0 0 600 900">
<path d="M148 250C130 90 220 40 310 40c110 0 190 70 170 240-8 90 30 170 30 170-60 30-120 14-150-20H250c-40 50-110 56-160 30 0 0 66-70 58-210Z" fill="{hair}"/>
<path d="M262 350h90v90l-45 34-45-34Z" fill="{skin_shade}"/>
<path d="M70 900c0-260 60-420 190-462l47 46 47-46c130 42 196 202 196 462Z" fill="{coat}"/>
<path d="M258 440l49 46 49-46 26 460H232Z" fill="{shirt}"/>
<path d="M260 438l-44 40 58 70 33-64Zm94 0l44 40-58 70-33-64Z" fill="#335a76"/>
<path d="M176 640c-10 90-10 170-6 260M430 640c10 90 10 170 6 260" stroke="#335a76" stroke-width="12" fill="none"/>
<ellipse cx="190" cy="258" rx="22" ry="34" fill="{skin}"/><ellipse cx="426" cy="258" rx="22" ry="34" fill="{skin}"/>
<path d="M192 210c0-90 50-120 116-120s116 30 116 120v40c0 90-66 146-116 146s-116-56-116-146Z" fill="{skin}"/>
<path d="M182 232c-12-110 40-176 130-176 96 0 140 62 128 172-40-8-66-44-74-82-32 56-108 92-184 86Z" fill="{hair}"/>
<path d="M226 206q34-18 66-4M334 202q32-14 66 4" stroke="{hair}" stroke-width="8" fill="none" stroke-linecap="round"/>
{eyes}
<ellipse cx="236" cy="296" rx="26" ry="14" fill="#f0978a" opacity="0.45"/><ellipse cx="390" cy="296" rx="26" ry="14" fill="#f0978a" opacity="0.45"/>
<path d="M312 268q-6 20 8 24" stroke="{skin_shade}" stroke-width="7" fill="none" stroke-linecap="round"/>
{mouth}
<circle cx="190" cy="300" r="9" fill="#e7b463"/>
</svg>'''


def render(svg, name, width, height, work):
    source = os.path.join(work, name + ".svg")
    with open(source, "w", encoding="utf-8") as handle:
        handle.write(svg)
    target = os.path.join(ART, name + ".png")
    url = "file:///" + source.replace("\\", "/")
    subprocess.run([EDGE, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=1",
                    "--default-background-color=00000000", f"--user-data-dir={os.path.join(work, 'profile')}",
                    f"--window-size={width},{height}", f"--screenshot={target}", url],
                   check=True, capture_output=True, timeout=60)


def chime():
    rate, seconds = 22050, 0.7
    count = int(rate * seconds)
    frames = b"".join(
        struct.pack("<h", int(5600 * math.exp(-5 * i / count) * (math.sin(2 * math.pi * 880 * i / rate) + 0.6 * math.sin(2 * math.pi * 1318 * i / rate))))
        for i in range(count))
    with wave.open(os.path.join(AUDIO, "Chime.wav"), "wb") as out:
        out.setnchannels(1)
        out.setsampwidth(2)
        out.setframerate(rate)
        out.writeframes(frames)


def main():
    os.makedirs(ART, exist_ok=True)
    os.makedirs(AUDIO, exist_ok=True)
    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as work:
        render(room(False), "Day", 1920, 1080, work)
        render(room(True), "Night", 1920, 1080, work)
        render(person(False), "Haneul_Idle", 600, 900, work)
        render(person(True), "Haneul_Smile", 600, 900, work)
    chime()


if __name__ == "__main__":
    main()
