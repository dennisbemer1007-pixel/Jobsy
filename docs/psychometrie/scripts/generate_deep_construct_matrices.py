#!/usr/bin/env python3
"""Emit DEEP_*_CONSTRUCT_MATRIX.md from DeepAnalysis*Items.cs (NL reference stems)."""
from __future__ import annotations

import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
CORE = ROOT / "Jobsy.Core" / "Rules"
DOCS = ROOT / "docs" / "psychometrie"

SPECS = [
    (
        "COMPETENCE_DEEP_CONSTRUCT_MATRIX.md",
        "DeepAnalysisCompetenceItems.cs",
        "Competentie diepteanalyse (Big Five / IPIP-NEO facetten)",
        "Holland/IPIP-NEO workplace adaptatie; 150 items, 5 traits × 6 facetten × 5 stems. "
        "Bron inspiratie: publieke IPIP/O*NET domain descriptions (geen gekopieerde items). "
        "Betrouwbaarheid/normen: **nog te bepalen met pilotdata (n≈300)**.",
    ),
    (
        "RIASEC_DEEP_CONSTRUCT_MATRIX.md",
        "DeepAnalysisCareerItems.cs",
        "RIASEC diepteanalyse (Holland)",
        "200 items, ~33–34 per type (R-I-A-S-E-C). Theorie: Holland (1997) vocational interests. "
        "Betrouwbaarheid/normen: **nog te bepalen met pilotdata (n≈300)**.",
    ),
    (
        "VALUES_DEEP_CONSTRUCT_MATRIX.md",
        "DeepAnalysisValuesItems.cs",
        "Werkwaarden diepteanalyse (Schwartz workplace drivers)",
        "150 items, 30 per driver (Autonomie, Verbinding, Prestatie, Stabiliteit, Impact). "
        "Betrouwbaarheid/normen: **nog te bepalen met pilotdata (n≈300)**.",
    ),
    (
        "CULTURE_DEEP_CONSTRUCT_MATRIX.md",
        "DeepAnalysisCultureItems.cs",
        "Werkcultuur diepteanalyse",
        "150 beschrijvingen van een werkplek: 6 cultuurdimensies × 25 (15 F, 10 R), steeds 5 items per werksituatie. "
        "Elk item gaat over de organisatie en nooit over de kandidaat; persoonlijkheid meten we alleen in de "
        "competentie-/persoonlijkheidstest. Betrouwbaarheid/normen: **nog te bepalen met pilotdata (n≈300)**.\n\n"
        "**Eerste versie (id 1–150):** 6 cultuurdimensies × 15 + 5 persoonlijkheidsfacetten × 12, bewaard in "
        "`DeepAnalysisCultureItemsV1.cs` en `culture-v1-{lang}.json`. Wie daarop begon, rondt daarop af; afgeronde "
        "resultaten houden hun rapport en scores. De id's van de antwoorden bepalen de versie "
        "(`DeepAnalysisCatalog.UsesLegacyCultureBank`). Normgemiddelden tellen alleen de huidige versie.",
    ),
]

ITEM_RE = re.compile(
    r"\(\s*(?:[\w.\"]+)\s*,\s*(true|false)\s*,\s*\"([^\"]+)\"\s*\)",
    re.MULTILINE,
)
DOMAIN_RE = re.compile(r"[\w.]+Catalog\.(\w+)|\"([^\"]+)\"|\b(Openheid|Consciëntieusheid|Extraversie|Vriendelijkheid|EmotioneleStabiliteit|Autonomy|Connection|Achievement|Stability|Impact)\b")


def domain_from_token(token: str) -> str:
    m = re.search(r"\.(\w+)\s*$", token)
    if m:
        return m.group(1)
    return token.strip('"')


def parse_items(path: Path) -> list[tuple[str, bool, str]]:
    text = path.read_text(encoding="utf-8")
    current_domain = "?"
    out: list[tuple[str, bool, str]] = []
    for line in text.splitlines():
        dm = re.search(r"//\s*(\w[\w\s&]+)\s*—", line)
        if dm:
            current_domain = dm.group(1).strip()
        for rev, prompt in ITEM_RE.findall(line):
            if "Domains" in prompt:
                continue
            out.append((current_domain, rev == "true", prompt))
    return out


def parse_situations(path: Path) -> list[tuple[str, bool, str]]:
    """The culture bank groups its items per work situation instead of naming the domain on every line."""
    domain = "?"
    out: list[tuple[str, bool, str]] = []
    for line in path.read_text(encoding="utf-8").splitlines():
        situation = re.search(r"new\(CulturePersonalityCatalog\.(\w+),", line)
        if situation:
            domain = situation.group(1)
        item = re.search(r'^\s*\((true|false), "([^"]+)"\),$', line)
        if item:
            out.append((domain, item.group(1) == "true", item.group(2)))
    return out


def write_matrix(filename: str, cs_name: str, title: str, intro: str) -> None:
    culture = cs_name == "DeepAnalysisCultureItems.cs"
    items = parse_situations(CORE / cs_name) if culture else parse_items(CORE / cs_name)
    first_id = 151 if culture else 1
    lines = [
        f"# {title}",
        "",
        f"**Catalogus:** `Jobsy.Core/Rules/{cs_name}` · **Runtime:** `DeepAnalysisCatalog`",
        f"**Vertalingen:** `Jobsy.Core/Data/DeepItems/{{kind}}-{{lang}}.json` (nl = embedded stems)",
        "",
        intro,
        "",
        "**v3 free tier (25):** blijft v2-subset (`QuickScanFreeTierV3`); diep-scores zijn **andere itembank** "
        "maar zelfde domeinen/schalen → vergelijkbare interpretatie, geen stille herberekening Quick-Scan.",
        "",
        "| Id | Domein | Keying | NL stem (referentie) |",
        "|----|--------|--------|----------------------|",
    ]
    for i, (domain, rev, prompt) in enumerate(items, start=first_id):
        key = "R" if rev else "F"
        safe = prompt.replace("|", "\\|")
        lines.append(f"| {i} | {domain} | {key} | {safe} |")
    lines.extend(["", "**Legenda:** F = forward; R = reverse (`6 −` ruwe score).", ""])
    (DOCS / filename).write_text("\n".join(lines), encoding="utf-8")
    print(f"Wrote {(DOCS / filename)} ({len(items)} rows)")


def main() -> None:
    for spec in SPECS:
        write_matrix(*spec)


if __name__ == "__main__":
    main()
