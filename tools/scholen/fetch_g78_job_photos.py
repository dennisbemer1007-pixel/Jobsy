#!/usr/bin/env python3
"""Download, crop and export g78-4 job stem photos (Pexels, local assets). Run from repo root."""

from __future__ import annotations

import json
from io import BytesIO
from pathlib import Path

import requests
from PIL import Image

# Pexels License: free for commercial use, no attribution required (credit documented in docs).
STEMS: dict[str, dict] = {
    "helpen": {
        "pexels_id": 7217987,
        "credit": "Pavel Danilyuk (Pexels #7217987)",
        "focus_y": 0.22,
    },
    "zorg-dieren": {
        "pexels_id": 6235110,
        "credit": "Karola Glynn (Pexels #6235110)",
        "focus_y": 0.35,
    },
    "onderzoek": {
        "pexels_id": 2280568,
        "credit": "ThisIsEngineering (Pexels #2280568)",
        "focus_y": 0.28,
    },
    "creatief": {
        "pexels_id": 3182813,
        "credit": "fauxels (Pexels #3182813)",
        "focus_y": 0.32,
    },
    "buiten-groen": {
        "pexels_id": 3259622,
        "credit": "lukas (Pexels #3259622)",
        "focus_y": 0.30,
    },
    "sport": {
        "pexels_id": 841286,
        "credit": "Andrea Piacquadio (Pexels #841286)",
        "focus_y": 0.25,
    },
}

TILE_W, TILE_H = 1200, 900  # 4:3
HERO_W, HERO_H = 1200, 475  # banner crop for hero variant


def download(pexid: int) -> Image.Image:
    url = f"https://images.pexels.com/photos/{pexid}/pexels-photo-{pexid}.jpeg?auto=compress&cs=tinysrgb&w=1600"
    r = requests.get(url, timeout=120, headers={"User-Agent": "Jobsy-asset-fetch/1.0"})
    r.raise_for_status()
    return Image.open(BytesIO(r.content)).convert("RGB")


def crop_cover(im: Image.Image, out_w: int, out_h: int, focus_y: float) -> Image.Image:
    src_w, src_h = im.size
    scale = max(out_w / src_w, out_h / src_h)
    new_w, new_h = int(src_w * scale), int(src_h * scale)
    resized = im.resize((new_w, new_h), Image.Resampling.LANCZOS)
    left = (new_w - out_w) // 2
    top = int((new_h - out_h) * focus_y)
    top = max(0, min(top, new_h - out_h))
    return resized.crop((left, top, left + out_w, top + out_h))


def save_webp(im: Image.Image, path: Path) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    im.save(path, "WEBP", quality=88, method=6)


def main() -> None:
    root = Path(__file__).resolve().parents[2]
    web = root / "Jobsy.Web" / "wwwroot" / "leerling" / "werelden" / "img" / "jobs"
    embed = root / "Jobsy.Infrastructure" / "Assets" / "JobPhoto"
    lic_path = root / "docs" / "scholen" / "g78-job-photo-licenses.md"

    lines = [
        "# Groep 7/8 beroepenfoto's (g78 job stems)",
        "",
        "Fotorealistische stockfoto's voor leerling-droombaan, -resultaat en paspoort.",
        "Bron: [Pexels](https://www.pexels.com/license/) (gratis commercieel gebruik, geen attributie verplicht).",
        "",
        "| Bestand | Thema | Pexels | Credit |",
        "|---------|--------|--------|--------|",
    ]

    meta: dict[str, dict] = {}

    for stem, info in STEMS.items():
        im = download(info["pexels_id"])
        fy = info["focus_y"]
        tile = crop_cover(im, TILE_W, TILE_H, fy)
        hero = crop_cover(im, HERO_W, HERO_H, fy)
        for name, img in ((stem, tile), (f"{stem}-hero", hero)):
            rel = f"{name}.webp"
            save_webp(img, web / rel)
            save_webp(img, embed / rel)
            lines.append(
                f"| `{rel}` | {stem.replace('-', ' ')} | [#{info['pexels_id']}](https://www.pexels.com/photo/{info['pexels_id']}/) | {info['credit']} |"
            )
        meta[stem] = info

    lic_path.parent.mkdir(parents=True, exist_ok=True)
    lic_path.write_text("\n".join(lines) + "\n", encoding="utf-8")
    (root / "docs" / "scholen" / "g78-job-photo-licenses.json").write_text(
        json.dumps(meta, indent=2) + "\n", encoding="utf-8"
    )
    print(f"Wrote {len(STEMS) * 2} webp files to wwwroot and embedded assets.")
    print(f"License doc: {lic_path}")


if __name__ == "__main__":
    main()