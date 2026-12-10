#!/usr/bin/env python3
"""Generate G78 v3 bank C# files from docs/g78-3/items-g78-3.json."""
from __future__ import annotations

import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
JSON_PATH = ROOT / "docs/g78-3/items-g78-3.json"
CORE = ROOT / "Jobsy.Core/Scholen"

WORLD = {
    "Koraalrif": "PupilWorld.Koraalrif",
    "Schatgrot": "PupilWorld.Schatgrot",
    "Vuurtoren": "PupilWorld.Vuurtoren",
    "Lagune": "PupilWorld.Lagune",
}

MODEL = {
    "Competence": "AssessmentKind.Competence",
    "Career": "AssessmentKind.Career",
    "Values": "AssessmentKind.Values",
}

ROLE = {
    "scored": "PupilItemRole.Scored",
    "consistency-pair-1": "PupilItemRole.ConsistencyPair1",
    "consistency-pair-2": "PupilItemRole.ConsistencyPair2",
    "attention": "PupilItemRole.Attention",
}

CATALOG_PREFIX = {
    "CompetencyTestCatalog": "Rules.CompetencyTestCatalog",
    "CareerTestCatalog": "Rules.CareerTestCatalog",
    "SchwartzValuesCatalog": "Rules.SchwartzValuesCatalog",
}


def cat_ref(name: str | None) -> str:
    if not name:
        return "null"
    prefix, _, tail = name.partition(".")
    base = CATALOG_PREFIX.get(prefix)
    if not base:
        raise ValueError(f"Unknown catalog: {name}")
    return f"{base}.{tail}"


def cs_escape(s: str) -> str:
    return s.replace("\\", "\\\\").replace('"', '\\"')


def map_item(item: dict) -> tuple[str, dict]:
    """Returns (Q() line, metadata for strings)."""
    iid = item["id"]
    world = WORLD[item["world"]]
    role = ROLE[item["role"]]
    model = item.get("model")
    kind = MODEL.get(model, "AssessmentKind.Competence") if model else "AssessmentKind.Competence"

    cat_a = cat_ref(item.get("categoryA"))
    cat_b = cat_ref(item.get("categoryB"))

    keyed = item.get("keyedSide")
    if keyed == "B":
        high = "PupilPole.B"
    else:
        high = "PupilPole.A"

    # Single-scale: Category holds the keyed scale; other side is null category in JSON
    if item["keying"] == "single" and keyed == "B":
        # category on B in JSON -> PupilQuestion.Category = that scale, CategoryB null
        line = (
            f"Q({iid}, {world}, {kind}, {cat_b}, highPole: PupilPole.B, "
            f"role: {role})"
        )
    elif item["keying"] == "single" and keyed == "A":
        line = f"Q({iid}, {world}, {kind}, {cat_a}, role: {role})"
    elif item["keying"] == "contrast":
        line = (
            f"Q({iid}, {world}, {kind}, {cat_a}, categoryB: {cat_b}, role: {role})"
        )
    else:
        # control
        line = f'Q({iid}, {world}, {kind}, "", role: {role})'

    meta = {
        "id": iid,
        "textSource": item.get("textSource"),
        "textA": item.get("textA"),
        "textB": item.get("textB"),
        "voorbeeld": item.get("voorbeeld"),
        "jeA": item.get("jeA"),
        "jeB": item.get("jeB"),
        "datA": item.get("datA"),
        "datB": item.get("datB"),
        "role": item.get("role"),
    }
    return line, meta


def main() -> None:
    data = json.loads(JSON_PATH.read_text(encoding="utf-8"))
    items = sorted(data["items"], key=lambda x: x["position"])

    q_lines: list[str] = []
    nl_entries: list[tuple[str, str]] = []
    je_a: list[tuple[int, str]] = []
    je_b: list[tuple[int, str]] = []
    dat_a: list[tuple[int, str]] = []
    dat_b: list[tuple[int, str]] = []

    for item in items:
        line, meta = map_item(item)
        q_lines.append(line)

        ts = meta["textSource"]
        iid = meta["id"]
        if ts in ("new-v2", "g78-3-draft-unchanged"):
            nl_entries.append((f"LeerlingQ.{iid}.A", meta["textA"]))
            nl_entries.append((f"LeerlingQ.{iid}.B", meta["textB"]))
            nl_entries.append((f"LeerlingQ.{iid}.Voorbeeld", meta["voorbeeld"]))

        if meta["role"] == "scored":
            in_v3_je = (9061 <= iid <= 9068) or (9201 <= iid <= 9252)
            if in_v3_je and meta["jeA"]:
                je_a.append((iid, meta["jeA"]))
            if in_v3_je and meta["jeB"]:
                je_b.append((iid, meta["jeB"]))
            if meta["datA"]:
                dat_a.append((iid, meta["datA"]))
            if meta["datB"]:
                dat_b.append((iid, meta["datB"]))

    bank_cs = f"""using Jobsy.Core.Enums;

namespace Jobsy.Core.Scholen;

/// <summary>G78 contrast question bank (scoring version g78-3). 80 items per docs/g78-3/items-g78-3.json.</summary>
public sealed class PupilQuestionBankG78V3 : PupilQuestionBankBase
{{
    public const int ScoringVersion = 3;
    public const string ScoringVersionKey = "g78-3";
    public const int Count = 80;

    public PupilQuestionBankG78V3()
        : base(BuildQuestions(), ScoringVersion)
    {{
    }}

    private static IReadOnlyList<PupilQuestion> BuildQuestions()
        =>
        [
{chr(10).join("            " + ln + "," for ln in q_lines)}
        ];

    private static PupilQuestion Q(
        int id,
        PupilWorld world,
        AssessmentKind model,
        string categoryA,
        string? categoryB = null,
        PupilPole highPole = PupilPole.A,
        PupilItemRole role = PupilItemRole.Scored)
        => new(
            id,
            world,
            model,
            categoryA,
            Reverse: false,
            TextKeyA: $"LeerlingQ.{{id}}.A",
            TextKeyB: $"LeerlingQ.{{id}}.B",
            ExampleKey: $"LeerlingQ.{{id}}.Voorbeeld",
            CategoryB: categoryB,
            HighPole: highPole,
            Role: role);
}}
"""
    (CORE / "PupilQuestionBankG78V3.cs").write_text(bank_cs, encoding="utf-8")

    nl_lines = [
        'namespace Jobsy.Core.Scholen;',
        "",
        '/// <summary>Dutch strings for G78 v3 items not in v2 (9061–9085, 9201–9252).</summary>',
        "public static class PupilQuestionBankNlStringsG78V3",
        "{",
        "    private static readonly Dictionary<string, string> All = Build();",
        "",
        "    public static void MergeInto(IDictionary<string, string> target)",
        "    {",
        "        foreach (var (k, v) in All)",
        "            target[k] = v;",
        "    }",
        "",
        "    public static bool TryGet(string key, out string value) => All.TryGetValue(key, out value!);",
        "",
        "    private static Dictionary<string, string> Build()",
        "    {",
        '        var nl = new Dictionary<string, string>(StringComparer.Ordinal);',
    ]
    for k, v in nl_entries:
        nl_lines.append(f'        nl["{k}"] = "{cs_escape(v)}";')
    nl_lines.extend(["        return nl;", "    }", "}"])
    (CORE / "PupilQuestionBankNlStringsG78V3.cs").write_text("\n".join(nl_lines) + "\n", encoding="utf-8")

    def je_file(class_name: str, toward_b: bool, entries: list[tuple[int, str]]) -> None:
        dict_name = "TowardB" if toward_b else "TowardA"
        lines = [
            "namespace Jobsy.Core.Scholen;",
            "",
            f'/// <summary>Je-forms for g78-3 items 9061+ (pole {"B" if toward_b else "A"}).</summary>',
            f"public static class {class_name}",
            "{",
            f"    private static readonly Dictionary<int, string> {dict_name} = Build();",
            "",
            "    public static bool TryGet(int id, bool towardB, out string je)",
            "    {",
            "        if (towardB)",
            "        {",
            f"            return {dict_name}.TryGetValue(id, out je!);",
            "        }",
            "",
            f"        return !towardB && {dict_name}.TryGetValue(id, out je!);",
            "    }",
            "",
            f"    private static Dictionary<int, string> Build() => new()",
            "    {",
        ]
        for iid, text in sorted(entries):
            lines.append(f'        [{iid}] = "{cs_escape(text)}",')
        lines.extend(["    };", "}"])
        # Fix TryGet for unified API - use separate classes merged in wrapper
        (CORE / f"{class_name}.cs").write_text("\n".join(lines) + "\n", encoding="utf-8")

    # Unified Je forms class
    je_lines = [
        "namespace Jobsy.Core.Scholen;",
        "",
        '/// <summary>Hand-reviewed je/jij clauses for g78-3 (9061–9068 and 9201–9252).</summary>',
        "public static class PupilQuestionBankJeFormsG78V3",
        "{",
        "    private static readonly Dictionary<int, string> TowardA = BuildA();",
        "    private static readonly Dictionary<int, string> TowardB = BuildB();",
        "",
        "    public static bool TryGet(int id, bool towardB, out string je)",
        "    {",
        "        if (towardB)",
        "        {",
        "            return TowardB.TryGetValue(id, out je!);",
        "        }",
        "",
        "        return TowardA.TryGetValue(id, out je!);",
        "    }",
        "",
        "    private static Dictionary<int, string> BuildA() => new()",
        "    {",
    ]
    for iid, text in sorted(je_a):
        je_lines.append(f'        [{iid}] = "{cs_escape(text)}",')
    je_lines.extend([
        "    };",
        "",
        "    private static Dictionary<int, string> BuildB() => new()",
        "    {",
    ])
    for iid, text in sorted(je_b):
        je_lines.append(f'        [{iid}] = "{cs_escape(text)}",')
    je_lines.extend(["    };", "}"])
    (CORE / "PupilQuestionBankJeFormsG78V3.cs").write_text("\n".join(je_lines) + "\n", encoding="utf-8")

    dat_lines = [
        "namespace Jobsy.Core.Scholen;",
        "",
        '/// <summary>Dat-forms (subordinate clauses) for all 75 scored g78-3 ids.</summary>',
        "public static class PupilQuestionBankDatFormsG78V3",
        "{",
        "    private static readonly Dictionary<int, string> TowardA = BuildA();",
        "    private static readonly Dictionary<int, string> TowardB = BuildB();",
        "",
        "    public static bool TryGet(int id, bool towardB, out string dat)",
        "    {",
        "        if (towardB)",
        "        {",
        "            return TowardB.TryGetValue(id, out dat!);",
        "        }",
        "",
        "        return TowardA.TryGetValue(id, out dat!);",
        "    }",
        "",
        "    private static Dictionary<int, string> BuildA() => new()",
        "    {",
    ]
    for iid, text in sorted(dat_a):
        dat_lines.append(f'        [{iid}] = "{cs_escape(text)}",')
    dat_lines.extend([
        "    };",
        "",
        "    private static Dictionary<int, string> BuildB() => new()",
        "    {",
    ])
    for iid, text in sorted(dat_b):
        dat_lines.append(f'        [{iid}] = "{cs_escape(text)}",')
    dat_lines.extend(["    };", "}"])
    (CORE / "PupilQuestionBankDatFormsG78V3.cs").write_text("\n".join(dat_lines) + "\n", encoding="utf-8")

    print(f"Generated bank ({len(q_lines)} items), nl ({len(nl_entries)} strings), je, dat")


if __name__ == "__main__":
    main()