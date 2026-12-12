#!/usr/bin/env python3
"""Regenerate Jobsy.Tests/asset-versions.json from App.razor + loader ?v= refs."""
from __future__ import annotations

import hashlib
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
WWW = ROOT / "Jobsy.Web" / "wwwroot"
OUT = ROOT / "Jobsy.Tests" / "asset-versions.json"
WEB_MANIFEST = ROOT / "Jobsy.Web" / "Hosting" / "wwwroot-asset-versions.json"

HTML_REF = re.compile(
    r"""(?i)(?:src|href)\s*=\s*["'](?!https?:|//|data:)([^"']+\?v=[^"']+)["']"""
)
JS_REF = re.compile(r"""["'](/(?:js|css|service-worker)[^"']+\?v=[^"']+)["']""")
CATALOG_REF = re.compile(
    r"""WwwrootAssetCatalog\.Url(?:LeadingSlash)?\(\s*["']([^"']+)["']\s*\)"""
)
JOB_MAP_MIN = "js/jobMap.min.js"
MAPS_BOOT_JS = "js/banenkaart-maps-boot.js"
JOB_MAP_REF = re.compile(r"(jobMap\.min\.js\?v=)([^\"'\s]+)")
MAPS_BOOT_REF = re.compile(r"(banenkaart-maps-boot\.js\?v=)([^\"'\s]+)")
APP_RAZOR = ROOT / "Jobsy.Web" / "Components" / "App.razor"


def collect_sources() -> list[Path]:
    files = [ROOT / "Jobsy.Web" / "Components" / "App.razor"]
    files.extend((ROOT / "Jobsy.Web" / "Components").rglob("*.razor"))
    files.extend(
        [
            ROOT / "Jobsy.Web" / "Banenkaart" / "BanenkaartSsrShells.cs",
            ROOT / "Jobsy.Web" / "Applications" / "ApplicationsSsrShells.cs",
            WWW / "js" / "app-core.js",
            WWW / "js" / "app-public.js",
            WWW / "js" / "lobsyPush.js",
            WWW / "js" / "banenkaart-maps-boot.js",
            ROOT / "Jobsy.Web" / "Hosting" / "PageAssetCatalog.cs",
            ROOT / "Jobsy.Web" / "Hosting" / "PageAssetCatalog.LeerlingTheme.cs",
            ROOT / "Jobsy.Web" / "Hosting" / "PageAssetCatalog.MboHbo.cs",
            ROOT / "Jobsy.Web" / "Scholen" / "PupilLeerlingSsrFrame.cs",
            ROOT / "Jobsy.Web" / "Scholen" / "ScholenPortalSsrFrame.cs",
            ROOT / "Jobsy.Web" / "Hosting" / "WerkgeverApkSsrHtml.cs",
            WWW / "service-worker.js",
            WWW / "service-worker.published.js",
        ]
    )
    seen: set[Path] = set()
    out: list[Path] = []
    for f in files:
        if f.exists() and f not in seen:
            seen.add(f)
            out.append(f)
    return out


def main() -> int:
    existing = json.loads(OUT.read_text()) if OUT.exists() else {}
    found: dict[str, str] = {}
    for src in collect_sources():
        text = src.read_text(encoding="utf-8")
        pattern = JS_REF if src.suffix == ".js" else HTML_REF
        for m in pattern.finditer(text):
            url = m.group(1)
            if "?v=" not in url:
                continue
            path_part, version = url.split("?v=", 1)
            path_part = path_part.lstrip("~/")
            if path_part.startswith("_framework/"):
                continue
            physical = WWW / path_part
            if not physical.is_file():
                continue
            prev = found.get(path_part)
            if prev is not None and prev != version:
                print(f"conflict: {path_part} has ?v={prev} and ?v={version}", file=sys.stderr)
                return 1
            found[path_part] = version

        for m in CATALOG_REF.finditer(text):
            path_part = m.group(1).lstrip("~/")
            if path_part.startswith("_framework/"):
                continue
            physical = WWW / path_part
            if not physical.is_file():
                continue
            version = found.get(path_part) or existing.get(path_part, {}).get("v")
            if not version:
                import datetime

                day = datetime.datetime.now(datetime.UTC).strftime("%Y%m%d")
                suffix = 1
                while True:
                    version = f"{day}-{suffix:02d}"
                    if not any(
                        e.get("v") == version
                        for e in existing.values()
                        if isinstance(e, dict)
                    ) and version not in found.values():
                        break
                    suffix += 1
                print(
                    f"assigned catalog version {version} for {path_part} (from {src.name})",
                    file=sys.stderr,
                )
            prev = found.get(path_part)
            if prev is not None and prev != version:
                print(f"conflict: {path_part} has ?v={prev} and ?v={version}", file=sys.stderr)
                return 1
            found[path_part] = version

    # Keep previously tracked keys (e.g. loader-only) and refresh hashes.
    keys = sorted(set(existing) | set(found))
    manifest: dict[str, dict[str, str]] = {}
    for path in keys:
        physical = WWW / path
        if not physical.is_file():
            print(f"skip missing: {path}", file=sys.stderr)
            continue
        version = found.get(path) or existing[path]["v"]
        digest = hashlib.sha256(physical.read_bytes()).hexdigest()
        manifest[path] = {"sha256": digest, "v": version}

    tie_maps_boot_version_to_jobmap(manifest)
    payload = json.dumps(manifest, indent=2) + "\n"
    OUT.write_text(payload, encoding="utf-8")
    WEB_MANIFEST.parent.mkdir(parents=True, exist_ok=True)
    WEB_MANIFEST.write_text(payload, encoding="utf-8")
    print(f"wrote {OUT.relative_to(ROOT)} ({len(manifest)} entries)")
    print(f"wrote {WEB_MANIFEST.relative_to(ROOT)}")
    sync_job_map_min_refs(manifest)
    sync_banenkaart_maps_boot_app_razor(manifest)
    return 0


def tie_maps_boot_version_to_jobmap(manifest: dict[str, dict[str, str]]) -> None:
    """Banenkaart SSR loads jobMap via maps-boot.js in App.razor — one ?v= busts the chain."""
    job = manifest.get(JOB_MAP_MIN)
    boot = manifest.get(MAPS_BOOT_JS)
    if job and boot and job.get("v"):
        boot["v"] = job["v"]


def sync_job_map_min_refs(manifest: dict[str, dict[str, str]]) -> None:
    """Single source of truth: asset-versions jobMap tag → all loader JS files."""
    entry = manifest.get(JOB_MAP_MIN)
    if not entry or not entry.get("v"):
        return
    version = entry["v"]
    for rel in ("js/app-core.js", "js/banenkaart-maps-boot.js"):
        path = WWW / rel
        if not path.is_file():
            continue
        text = path.read_text(encoding="utf-8")
        updated = JOB_MAP_REF.sub(rf"\g<1>{version}", text)
        if updated != text:
            path.write_text(updated, encoding="utf-8")
            print(f"synced {rel} jobMap.min.js ?v={version}")


def sync_banenkaart_maps_boot_app_razor(manifest: dict[str, dict[str, str]]) -> None:
    entry = manifest.get(MAPS_BOOT_JS)
    if not entry or not entry.get("v"):
        return
    if not APP_RAZOR.is_file():
        return
    version = entry["v"]
    text = APP_RAZOR.read_text(encoding="utf-8")
    updated = MAPS_BOOT_REF.sub(rf"\g<1>{version}", text)
    if updated != text:
        APP_RAZOR.write_text(updated, encoding="utf-8")
        print(f"synced App.razor banenkaart-maps-boot.js ?v={version}")


if __name__ == "__main__":
    raise SystemExit(main())
