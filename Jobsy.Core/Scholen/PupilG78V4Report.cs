using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Core.Scholen;

/// <summary>One sentence (or two that belong together) plus the answers it is based on.</summary>
public sealed record PupilG78V4Line(int Paragraph, string Text, IReadOnlyList<int> EvidenceItemIds);

public sealed record PupilG78V4Tile(string ModelKey, IReadOnlyList<PupilG78V4Line> Lines)
{
    public string Text => string.Join(' ', Lines.Select(l => l.Text));
}

public sealed record PupilG78V4Card(string Code, string Title, string Text, IReadOnlyList<int> EvidenceItemIds);

/// <summary>
/// Everything g78-4 says about one pupil, built from one selection so web, PDF and staff views agree.
/// Deterministic: same answers, same text.
/// </summary>
public sealed record PupilG78V4Report(
    PupilG78V4Profile Profile,
    PupilG78V4Selection Selection,
    IReadOnlyList<PupilG78V4Line> Story,
    IReadOnlyList<PupilG78V4Tile> Tiles,
    IReadOnlyList<PupilG78V4Card> StrengthCards,
    IReadOnlyList<PupilG78V4Card> GrowthCards,
    IReadOnlyList<PupilG78ScaleDto> Personality,
    IReadOnlyList<PupilG78ScaleDto> WorkPreferences)
{
    public const string StrengthNuance = "Dit laat je het vaakst zien";
    public const string GrowthStretch = "Hier kun je nóg sterker in worden";

    public const string FlatInterests =
        "Je vindt veel verschillende dingen ongeveer even leuk — dat betekent dat je nog breed aan het ontdekken bent";

    public const string QuietTeamPlayer =
        "Je hoeft niet de drukste in de groep te zijn om geweldig samen te werken — juist doordat je rustig luistert, werk je fijn met anderen samen.";

    /// <summary>Four paragraphs: who you are, what makes you happy, what you are good at, where you feel at home.</summary>
    public string Body => string.Join(
        PupilG78FactStory.ParagraphBreak,
        Story.GroupBy(l => l.Paragraph).OrderBy(g => g.Key).Select(g => string.Join(' ', g.Select(l => l.Text))));

    public IEnumerable<string> AllTexts()
        => Story.Select(l => l.Text)
            .Concat(Tiles.Select(t => t.Text))
            .Concat(StrengthCards.Concat(GrowthCards).Select(c => c.Text))
            .Concat(Personality.Concat(WorkPreferences).SelectMany(s => s.Evidence.Prepend(s.Text)));

    public static PupilG78V4Report Build(PupilG78V4Profile profile)
    {
        var selection = PupilG78V4Selection.From(profile);
        var story = PupilG78V4StoryBuilder.Story(profile, selection);
        var quoted = story.SelectMany(l => l.EvidenceItemIds).ToHashSet();
        return new PupilG78V4Report(
            profile,
            selection,
            story,
            PupilG78V4StoryBuilder.Tiles(profile, selection, story),
            selection.Strengths.Select(StrengthCard).ToList(),
            selection.Growth.Select(g => GrowthCard(profile, g)).ToList(),
            PupilG78V4Scales.Personality(profile, selection, quoted),
            PupilG78V4Scales.WorkPreferences(profile, quoted));
    }

    /// <summary>What the page says about a skill that is neither a strength nor a growth point.</summary>
    internal static string OtherSkillText(double mean) => PupilG78V4Selection.SkillBand(mean) switch
    {
        PupilG78V4Band.Right => "Dit doe je vaak.",
        PupilG78V4Band.Mix => "Dit doe je soms.",
        _ => "Dit doe je af en toe.",
    };

    /// <summary>What the strength says about this pupil, without the explanation of the word.</summary>
    internal static string StrengthText(PupilG78V4Strength strength)
        => strength.IsClear ? PupilG78V4CompetencyTexts.For(strength.Code).Strength : $"{StrengthNuance}.";

    /// <summary>What the growth point says about this pupil, without the explanation of the word and the practice tip.</summary>
    internal static string GrowthText(PupilG78V4Profile profile, PupilG78V4Growth growth)
    {
        if (growth.IsStretch)
        {
            return $"{GrowthStretch}.";
        }

        var text = PupilG78V4CompetencyTexts.For(growth.Code);
        return PupilG78V4Coherence.GrowthOpeningFits(profile, growth.Code)
            ? $"{text.GrowthOpening} {text.GrowthRest}"
            : "Hier kun je nog verder in groeien.";
    }

    private static PupilG78V4Card StrengthCard(PupilG78V4Strength strength)
    {
        var text = PupilG78V4CompetencyTexts.For(strength.Code);
        return new PupilG78V4Card(
            strength.Code,
            text.Title,
            $"{text.WhatIsIt} {StrengthText(strength)}",
            PupilG78V4Profile.ItemIds(strength.Code));
    }

    private static PupilG78V4Card GrowthCard(PupilG78V4Profile profile, PupilG78V4Growth growth)
    {
        var text = PupilG78V4CompetencyTexts.For(growth.Code);
        var tip = $"{PupilG78V4CompetencyTexts.PracticeTipLead} {text.PracticeTip}";
        var saysItself = !growth.IsStretch && PupilG78V4Coherence.GrowthOpeningFits(profile, growth.Code);
        var body = $"{(saysItself ? "" : text.WhatIsIt + " ")}{GrowthText(profile, growth)} {tip}";

        return new PupilG78V4Card(growth.Code, text.Title, body, PupilG78V4Profile.ItemIds(growth.Code));
    }
}
