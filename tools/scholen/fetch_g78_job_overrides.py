#!/usr/bin/env python3
"""Download Pexels replacements for PupilG78JobPhotoCatalog.YoungWorkerOverrideKeys only."""
from __future__ import annotations

import json
import sys
from io import BytesIO
from pathlib import Path

import requests
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
SOURCES = ROOT / "tools/scholen/g78_job_pexels_sources.json"
WWW = ROOT / "Jobsy.Web/wwwroot/leerling/werelden/img/jobs"
EMBED = ROOT / "Jobsy.Infrastructure/Assets/JobPhoto"
DOCS_JSON = ROOT / "docs/scholen/g78-job-photo-licenses.json"
DOCS_MD = ROOT / "docs/scholen/g78-job-photo-licenses.md"
OUT_W = 1200
OUT_H = 900

OVERRIDES = [
    "installateur",
    "architect",
    "fotograaf",
    "bakker",
    "bioloog",
    "wetenschapper",
    "verpleegkundige",
    "verzorgende-ig",
    "apotheker",
    "makelaar",
    "marketeer",
    "evenementenorganisator",
    "cabinepersoneel",
]


def fetch_portrait(pexels_id: int, focus_y: float) -> bytes:
    """4:3 portrait crop (matches ESCO tiles / passport framing)."""
    url = f"https://images.pexels.com/photos/{pexels_id}/pexels-photo-{pexels_id}.jpeg?auto=compress&cs=tinysrgb&w=1800"
    r = requests.get(url, timeout=120, headers={"User-Agent": "Jobsy-g78-override-fetch/1"})
    r.raise_for_status()
    im = Image.open(BytesIO(r.content)).convert("RGB")
    w, h = im.size
    crop_h = int(round(w * 3 / 4))
    if crop_h > h:
        scale = crop_h / h
        im = im.resize((int(w * scale), crop_h), Image.Resampling.LANCZOS)
        w, h = im.size
    top = int(max(0, min(h - crop_h, (h - crop_h) * focus_y * 2.2)))
    im = im.crop((0, top, w, top + crop_h)).resize((OUT_W, OUT_H), Image.Resampling.LANCZOS)
    out = BytesIO()
    im.save(out, format="WEBP", quality=88, method=6)
    return out.getvalue()


def main() -> int:
    src = json.loads(SOURCES.read_text(encoding="utf-8"))
    WWW.mkdir(parents=True, exist_ok=True)
    EMBED.mkdir(parents=True, exist_ok=True)
    license_rows: dict[str, dict] = {}
    for key in OVERRIDES:
        if key not in src:
            print(f"missing source for {key}", file=sys.stderr)
            return 1
        meta = src[key]
        data = fetch_portrait(int(meta["pexels_id"]), float(meta.get("focus_y", 0.22)))
        name = f"{key}.webp"
        (WWW / name).write_bytes(data)
        (EMBED / name).write_bytes(data)
        license_rows[key] = {
            "jobKey": key,
            "file": name,
            "pexels_id": meta["pexels_id"],
            "credit": meta["credit"],
            "url": f"https://www.pexels.com/photo/{meta['pexels_id']}/",
        }
        print("ok", name)

    DOCS_JSON.write_text(json.dumps(license_rows, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    lines = [
        "# Groep 7/8 jonge-arbeider vervangfoto's (Pexels)",
        "",
        "Alleen voor beroepen waar de standaard ESCO-foto een duidelijk oudere persoon toont.",
        "Overige catalogusberoepen blijven de oorspronkelijke ESCO-webp gebruiken.",
        "",
        "| Bestand | Beroep | Pexels | Credit |",
        "| --- | --- | --- | --- |",
    ]
    for key in OVERRIDES:
        row = license_rows[key]
        lines.append(
            f"| `{row['file']}` | {key} | [#{row['pexels_id']}]({row['url']}) | {row['credit']} |"
        )
    DOCS_MD.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(f"Wrote {len(OVERRIDES)} override photos.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())