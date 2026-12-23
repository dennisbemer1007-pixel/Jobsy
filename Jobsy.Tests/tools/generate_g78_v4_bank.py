#!/usr/bin/env python3
"""Generate the g78-4 bank C# files from docs/g78-4/blauwdruk-g78-4.md (texts are copied literally)."""
from __future__ import annotations

import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "docs/g78-4/blauwdruk-g78-4.md"
BANK = ROOT / "Jobsy.Core/Scholen/PupilQuestionBankG78V4.cs"
STRINGS = ROOT / "Jobsy.Core/Scholen/PupilQuestionBankNlStringsG78V4.cs"
COMPETENCIES = ROOT / "Jobsy.Core/Scholen/PupilG78V4CompetencyTexts.cs"
SCALES = ROOT / "Jobsy.Core/Scholen/PupilG78V4ScaleTexts.cs"
INTERESTS = ROOT / "Jobsy.Core/Scholen/PupilG78V4InterestTexts.cs"

QUOTED = r'\*"(.+)"\*\s*$'
RIASEC = {"Realistic", "Investigative", "Artistic", "Social", "Enterprising", "Conventional"}


def parse(lines: list[str]) -> list[dict]:
    items: list[dict] = []
    world = category = None
    for line in lines:
        if m := re.match(r"### Deel \d — `PupilWorld\.(\w+)`", line):
            world = m.group(1)
            continue
        if line.startswith("## 2."):
            break
        if line.startswith("#### "):
            category = re.search(r"`(\w+)`", line).group(1)
            continue
        if m := re.match(r"- \*\*(94\d\d)\*\*(?: \(`([+-])`(?:, omgekeerd)?\))?:\s*(.*)$", line):
            item = {"id": int(m.group(1)), "world": world, "category": category, "reverse": m.group(2) == "-"}
            if m.group(3):
                item["text"] = re.match(QUOTED, m.group(3)).group(1)
            items.append(item)
            continue
        for label, key in (("Links \\(1\\)", "text"), ("Rechts \\(5\\)", "textB"), ("Kreeft-uitleg", "imagine")):
            if m := re.match(rf"\s+- \*\*{label}:\*\*\s*{QUOTED}", line):
                items[-1][key] = m.group(1)
    return sorted(items, key=lambda i: i["id"])


def parse_competencies(lines: list[str]) -> list[dict]:
    blocks: list[dict] = []
    for line in lines[lines.index("### 2.1 De 6 competentie-bouwstenen") :]:
        if line.startswith("### 2.2"):
            break
        if m := re.match(r"#### \d\. (.+)$", line):
            blocks.append({"title": m.group(1)})
            continue
        for label, key in (
            ("Wat is deze competentie?", "what"),
            ("Als dit een kracht van jou is:", "strength"),
            ("Als je hier nog in kunt groeien:", "growth"),
        ):
            prefix = f"- **{label}** "
            if line.startswith(prefix):
                blocks[-1][key] = line[len(prefix) :].replace('*"', '"').replace('"*', '"').strip()
    for block in blocks:
        growth, tip = block["growth"].split(" **Oefentip voor deze week:** ")
        opening, rest = re.match(r"(.+?[.!?]) (.+)$", growth).groups()
        block.update(opening=opening, rest=rest, tip=tip)
    return blocks


def parse_scales(lines: list[str]) -> list[dict]:
    scales: list[dict] = []
    for line in lines[lines.index("### 2.3 Vaste teksten bij de schuifbalken") :]:
        if line.startswith("### 2.4"):
            break
        if m := re.match(r"#### (.+) \(`(\w+)`\)$", line):
            scales.append({"title": m.group(1), "code": m.group(2)})
        elif scales and (m := re.match(r"- \*\*(Uitleg|Kanten|Links|Midden|Rechts):\*\* (.+)$", line)):
            scales[-1][m.group(1)] = m.group(2)
    return scales


def parse_interests(lines: list[str]) -> list[dict]:
    interests: list[dict] = []
    for line in lines[lines.index("### 2.4 Vaste teksten bij de 6 interesses") :]:
        if m := re.match(r"#### .+ \(`(\w+)`\)$", line):
            interests.append({"code": m.group(1)})
        elif interests and (m := re.match(r"- \*\*(Tekst|Kop|Kreeft|Label):\*\* (.+)$", line)):
            interests[-1][m.group(1)] = m.group(2)
    return interests


def model(category: str) -> str:
    if category.startswith("BigFive"):
        return "Personality"
    if category in RIASEC:
        return "Career"
    return "Culture" if category.startswith("Env") else "Competence"


def category_ref(category: str) -> str:
    if category in RIASEC:
        return f"CareerTestCatalog.{category}"
    if category.startswith("BigFive"):
        return f"PupilG78V4Dimensions.{category[len('BigFive'):]}"
    return f"PupilG78V4Dimensions.{category}"


def cs(text: str) -> str:
    return '"' + text.replace("\\", "\\\\").replace('"', '\\"') + '"'


def main() -> None:
    lines = SOURCE.read_text(encoding="utf-8").split("\n")
    items = parse(lines)
    assert [i["id"] for i in items] == list(range(9401, 9481))

    rows = []
    for i in items:
        flags = ", reverse: true" if i["reverse"] else ""
        flags += ", bipolar: true" if "textB" in i else ""
        rows.append(
            f"            Q({i['id']}, PupilWorld.{i['world']}, AssessmentKind.{model(i['category'])}, "
            f"{category_ref(i['category'])}{flags}),"
        )

    BANK.write_text(
        """using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <summary>
/// G78 bank g78-4: 80 items, four independent constructs, one per world. Generated from docs/g78-4/blauwdruk-g78-4.md
/// by Jobsy.Tests/tools/generate_g78_v4_bank.py. Id order is the round-robin display order.
/// </summary>
public sealed class PupilQuestionBankG78V4 : PupilQuestionBankBase
{
    public const int ScoringVersion = 4;
    public const int MinId = 9401;
    public const int MaxId = 9480;
    public const int Count = 80;

    public PupilQuestionBankG78V4()
        : base(BuildQuestions(), ScoringVersion)
    {
    }

    private static IReadOnlyList<PupilQuestion> BuildQuestions()
        =>
        [
"""
        + "\n".join(rows)
        + """
        ];

    private static PupilQuestion Q(
        int id,
        PupilWorld world,
        AssessmentKind model,
        string category,
        bool reverse = false,
        bool bipolar = false)
        => new(
            id,
            world,
            model,
            category,
            reverse,
            TextKeyA: bipolar ? $"LeerlingQ.{id}.A" : $"LeerlingQ.{id}",
            ExampleKey: $"LeerlingQ.{id}.Voorbeeld",
            TextKeyB: bipolar ? $"LeerlingQ.{id}.B" : null);
}
""",
        encoding="utf-8",
    )

    texts = []
    for i in items:
        key = f"LeerlingQ.{i['id']}"
        if "textB" in i:
            texts.append(f"        [\"{key}.A\"] = {cs(i['text'])},")
            texts.append(f"        [\"{key}.B\"] = {cs(i['textB'])},")
        else:
            texts.append(f"        [\"{key}\"] = {cs(i['text'])},")
        texts.append(f"        [\"{key}.Voorbeeld\"] = {cs(i['imagine'])},")

    STRINGS.write_text(
        """namespace Jobsy.Core.Scholen;

/// <summary>
/// Dutch strings for g78-4 (9401–9480), copied literally from docs/g78-4/blauwdruk-g78-4.md
/// by Jobsy.Tests/tools/generate_g78_v4_bank.py.
/// </summary>
public static class PupilQuestionBankNlStringsG78V4
{
    private static readonly Dictionary<string, string> All = new(StringComparer.Ordinal)
    {
"""
        + "\n".join(texts)
        + """
    };

    public static void MergeInto(IDictionary<string, string> target)
    {
        foreach (var (k, v) in All)
        {
            target[k] = v;
        }
    }

    public static bool TryGet(string key, out string value) => All.TryGetValue(key, out value!);
}
""",
        encoding="utf-8",
    )

    codes = list(dict.fromkeys(i["category"] for i in items if model(i["category"]) == "Competence"))
    blocks = parse_competencies(lines)
    assert len(codes) == len(blocks) == 6
    cards = []
    for code, block in zip(codes, blocks):
        cards.append(
            "        new(\n"
            f"            PupilG78V4Dimensions.{code},\n"
            f"            {cs(block['title'])},\n"
            f"            {cs(block['what'])},\n"
            f"            {cs(block['strength'])},\n"
            f"            {cs(block['opening'])},\n"
            f"            {cs(block['rest'])},\n"
            f"            {cs(block['tip'])}),"
        )

    COMPETENCIES.write_text(
        """namespace Jobsy.Core.Scholen;

/// <summary>One competency block. <see cref="GrowthOpening"/> is the first sentence of the growth text: the only part that says something about the pupil.</summary>
public sealed record PupilG78V4CompetencyText(
    string Code,
    string Title,
    string WhatIsIt,
    string Strength,
    string GrowthOpening,
    string GrowthRest,
    string PracticeTip);

/// <summary>
/// B1 competency texts for g78-4, copied literally from docs/g78-4/blauwdruk-g78-4.md (section 2.1)
/// by Jobsy.Tests/tools/generate_g78_v4_bank.py.
/// </summary>
public static class PupilG78V4CompetencyTexts
{
    public const string PracticeTipLead = "Oefentip voor deze week:";

    public static readonly IReadOnlyList<PupilG78V4CompetencyText> All =
    [
"""
        + "\n".join(cards)
        + """
    ];

    public static PupilG78V4CompetencyText For(string code)
        => All.First(t => string.Equals(t.Code, code, StringComparison.Ordinal));
}
""",
        encoding="utf-8",
    )

    scales = parse_scales(lines)
    assert len(scales) == 9
    rows = []
    for scale in scales:
        left, right = scale["Kanten"].split(" ↔ ")
        rows.append(
            "        new(\n"
            f"            {category_ref(scale['code'])},\n"
            f"            {cs(scale['title'])},\n"
            f"            {cs(scale['Uitleg'])},\n"
            f"            {cs(left)},\n"
            f"            {cs(right)},\n"
            f"            {cs(scale['Links'])},\n"
            f"            {cs(scale['Midden'])},\n"
            f"            {cs(scale['Rechts'])}),"
        )

    SCALES.write_text(
        """namespace Jobsy.Core.Scholen;

/// <summary>Fixed B1 texts of one slider: the two ends, and one sentence for left, the middle and right.</summary>
public sealed record PupilG78V4ScaleText(
    string Code,
    string Title,
    string Explains,
    string LeftEnd,
    string RightEnd,
    string Left,
    string Middle,
    string Right);

/// <summary>
/// Slider texts for g78-4, copied literally from docs/g78-4/blauwdruk-g78-4.md (section 2.3)
/// by Jobsy.Tests/tools/generate_g78_v4_bank.py.
/// </summary>
public static class PupilG78V4ScaleTexts
{
    public static readonly IReadOnlyList<PupilG78V4ScaleText> All =
    [
"""
        + "\n".join(rows)
        + """
    ];

    public static PupilG78V4ScaleText For(string code)
        => All.First(t => string.Equals(t.Code, code, StringComparison.Ordinal));
}
""",
        encoding="utf-8",
    )

    interests = parse_interests(lines)
    assert {i["code"] for i in interests} == RIASEC
    rows = [
        "        new(\n"
        f"            {category_ref(i['code'])},\n"
        f"            {cs(i['Tekst'])},\n"
        f"            {cs(i['Kop'])},\n"
        f"            {cs(i['Kreeft'])},\n"
        f"            {cs(i['Label'])}),"
        for i in interests
    ]

    INTERESTS.write_text(
        """using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen;

/// <param name="Lead">Fits after "Iemand" in the line above the story.</param>
/// <param name="Coach">Fits after "Kijk eens wat jij leuk vindt, zoals".</param>
/// <param name="Tag">What the pupil likes, never what the pupil is good at.</param>
public sealed record PupilG78V4InterestText(string Code, string Text, string Lead, string Coach, string Tag);

/// <summary>
/// Interest texts for g78-4, copied literally from docs/g78-4/blauwdruk-g78-4.md (section 2.4)
/// by Jobsy.Tests/tools/generate_g78_v4_bank.py. Examples only name activities from the four items of that interest.
/// </summary>
public static class PupilG78V4InterestTexts
{
    public static readonly IReadOnlyList<PupilG78V4InterestText> All =
    [
"""
        + "\n".join(rows)
        + """
    ];

    public static PupilG78V4InterestText For(string code)
        => All.First(t => string.Equals(t.Code, code, StringComparison.Ordinal));
}
""",
        encoding="utf-8",
    )


if __name__ == "__main__":
    main()
