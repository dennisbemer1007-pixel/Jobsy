#!/usr/bin/env python3
"""Build a contactsheet of all G78 job photo stems for Dennis review."""
from __future__ import annotations

import sys
from pathlib import Path

try:
    from PIL import Image, ImageDraw, ImageFont
except ImportError:
    print("pip install Pillow", file=sys.stderr)
    raise

REPO = Path(__file__).resolve().parents[2]
JOBS = REPO / "Jobsy.Web/wwwroot/leerling/werelden/img/jobs"
OUT = Path("/opt/cursor/artifacts/g78-fotos/g78-job-photos-contactsheet.png")

STEMS = [
    "helpen",
    "helpen-hero",
    "zorg-dieren",
    "zorg-dieren-hero",
    "onderzoek",
    "onderzoek-hero",
    "creatief",
    "creatief-hero",
    "buiten-groen",
    "buiten-groen-hero",
    "sport",
    "sport-hero",
]

COLS = 4
CELL_W, CELL_H = 400, 340
LABEL_H = 36
PAD = 12


def main() -> None:
    OUT.parent.mkdir(parents=True, exist_ok=True)
    rows = (len(STEMS) + COLS - 1) // COLS
    w = COLS * CELL_W + (COLS + 1) * PAD
    h = rows * (CELL_H + LABEL_H) + (rows + 1) * PAD + 48
    sheet = Image.new("RGB", (w, h), (245, 247, 250))
    draw = ImageDraw.Draw(sheet)
    try:
        title_font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 22)
        label_font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 16)
    except OSError:
        title_font = label_font = ImageFont.load_default()

    draw.text((PAD, PAD), "G78 beroepenfoto's (Pexels, lokaal .webp)", fill=(20, 30, 40), font=title_font)

    for i, stem in enumerate(STEMS):
        col = i % COLS
        row = i // COLS
        x0 = PAD + col * (CELL_W + PAD)
        y0 = 48 + PAD + row * (CELL_H + LABEL_H + PAD)
        path = JOBS / f"{stem}.webp"
        if not path.is_file():
            raise SystemExit(f"missing {path}")
        img = Image.open(path).convert("RGB")
        img.thumbnail((CELL_W, CELL_H), Image.Resampling.LANCZOS)
        ix = x0 + (CELL_W - img.width) // 2
        iy = y0 + (CELL_H - img.height) // 2
        sheet.paste(img, (ix, iy))
        draw.rectangle([x0, y0, x0 + CELL_W, y0 + CELL_H], outline=(200, 205, 212), width=1)
        draw.text((x0 + 8, y0 + CELL_H + 6), stem, fill=(50, 60, 70), font=label_font)

    sheet.save(OUT, optimize=True)
    print(f"wrote {OUT} ({OUT.stat().st_size} bytes)")


if __name__ == "__main__":
    main()