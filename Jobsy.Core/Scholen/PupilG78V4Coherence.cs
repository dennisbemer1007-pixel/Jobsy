namespace Jobsy.Core.Scholen;

/// <summary>
/// Anti-contradiction rules of the g78-4 blueprint (section 2.2, A6). Two lines that would clash are never both written:
/// the competency or work-environment line wins, the personality trait stays out of the text.
/// </summary>
public static class PupilG78V4Coherence
{
    private enum Side
    {
        Low,
        High,
    }

    private sealed record TraitClash(string Trait, Side Side, Func<PupilG78V4Profile, PupilG78V4Selection, bool> When);

    private static readonly IReadOnlyList<TraitClash> TraitClashes =
    [
        new(PupilG78V4Dimensions.Zorgvuldigheid, Side.Low, (p, s) =>
            IsStrong(s, PupilG78V4Dimensions.PlannenEnOrganiseren)
            || IsMainInterest(s, 'C')
            || HasBand(p, PupilG78V4Dimensions.EnvStructuurVsVrijheid, PupilG78V4Band.Left)),
        new(PupilG78V4Dimensions.Zorgvuldigheid, Side.High, (_, s) =>
            IsGrowth(s, PupilG78V4Dimensions.PlannenEnOrganiseren)),
        new(PupilG78V4Dimensions.Openheid, Side.Low, (p, s) =>
            IsStrong(s, PupilG78V4Dimensions.CreatiefDenken)
            || IsMainInterest(s, 'A')
            || HasBand(p, PupilG78V4Dimensions.EnvStructuurVsVrijheid, PupilG78V4Band.Right)),
        new(PupilG78V4Dimensions.Openheid, Side.High, (_, s) =>
            IsGrowth(s, PupilG78V4Dimensions.CreatiefDenken)),
        new(PupilG78V4Dimensions.Extraversie, Side.High, (p, s) =>
            IsGrowth(s, PupilG78V4Dimensions.Communiceren)
            || HasBand(p, PupilG78V4Dimensions.EnvSamenVsAlleen, PupilG78V4Band.Right)
            || HasBand(p, PupilG78V4Dimensions.EnvRustVsDynamiek, PupilG78V4Band.Left)),
        new(PupilG78V4Dimensions.Extraversie, Side.Low, (p, _) =>
            HasBand(p, PupilG78V4Dimensions.EnvRustVsDynamiek, PupilG78V4Band.Right)),
        new(PupilG78V4Dimensions.Vriendelijkheid, Side.Low, (p, s) =>
            IsStrong(s, PupilG78V4Dimensions.Samenwerken)
            || IsMainInterest(s, 'S')
            || HasBand(p, PupilG78V4Dimensions.EnvBetekenisVsResultaat, PupilG78V4Band.Left)),
        new(PupilG78V4Dimensions.Stabiliteit, Side.Low, (_, s) =>
            IsStrong(s, PupilG78V4Dimensions.ProblemenOplossen)),
    ];

    /// <summary>True when the trait may be named next to everything else the report says about this pupil.</summary>
    public static bool MayMentionTrait(PupilG78V4Profile profile, PupilG78V4Selection selection, string trait)
    {
        return TraitIsHigh(profile, trait) is not { } high || MayMentionTraitSide(profile, selection, trait, high);
    }

    /// <summary>The same rule for one side of a trait: a single answer may clash too when the pupil is in the middle.</summary>
    public static bool MayMentionTraitSide(PupilG78V4Profile profile, PupilG78V4Selection selection, string trait, bool high)
    {
        var side = high ? Side.High : Side.Low;
        return !TraitClashes.Any(c => c.Trait == trait && c.Side == side && c.When(profile, selection));
    }

    /// <summary>Environment answers that clash with another clear environment preference.</summary>
    public static bool MayMentionSide(PupilG78V4Profile profile, PupilG78V4Fact fact) => fact.ItemId switch
    {
        // "rustig zelfstandig" / "zelf rustig na" next to "een levendige plek"
        9469 or 9473 => profile.Raw(fact.ItemId) < 3
                        || !HasBand(profile, PupilG78V4Dimensions.EnvRustVsDynamiek, PupilG78V4Band.Right),
        // a predictable day next to choosing your own way, or a day full of surprises next to fixed rules
        9479 => !HasBand(
            profile,
            PupilG78V4Dimensions.EnvStructuurVsVrijheid,
            profile.Raw(9479) < 3 ? PupilG78V4Band.Right : PupilG78V4Band.Left),
        _ => true,
    };

    /// <summary>
    /// The first sentence of a growth text says how the pupil works now ("Soms doe je bij een groepsopdracht het liefst je eigen stuk").
    /// It is only used when the pupil really gave that answer ("soms" or more) and no other answer says the opposite.
    /// </summary>
    public static bool GrowthOpeningFits(PupilG78V4Profile profile, string competency) => competency switch
    {
        PupilG78V4Dimensions.Samenwerken => profile.Raw(9463) >= 3
            && !HasBand(profile, PupilG78V4Dimensions.EnvSamenVsAlleen, PupilG78V4Band.Left),
        PupilG78V4Dimensions.PlannenEnOrganiseren => !(profile.Raw(9446) >= 4)
            && profile.Raw(9407) >= 3
            && !HasBand(profile, PupilG78V4Dimensions.EnvStructuurVsVrijheid, PupilG78V4Band.Left),
        PupilG78V4Dimensions.Communiceren => !(profile.Raw(9447) >= 4) && profile.Raw(9465) >= 3,
        PupilG78V4Dimensions.CreatiefDenken => !(profile.Raw(9411) >= 4) && profile.Raw(9468) >= 3,
        _ => true,
    };

    /// <summary>Rule 2a: a quiet pupil who prefers working alone is described as "rustig en zelfstandig".</summary>
    public static bool IsQuietAndIndependent(PupilG78V4Profile profile)
        => IsQuiet(profile) && HasBand(profile, PupilG78V4Dimensions.EnvSamenVsAlleen, PupilG78V4Band.Right);

    /// <summary>Rule 2b: quiet and good at working together is one positive combination, not a contradiction.</summary>
    public static bool IsQuietTeamPlayer(PupilG78V4Profile profile, PupilG78V4Selection selection)
        => IsQuiet(profile)
           && profile.Mean(PupilG78V4Dimensions.Samenwerken) >= PupilG78V4Selection.StrengthMin
           && !IsGrowth(selection, PupilG78V4Dimensions.Samenwerken);

    public static bool HasBand(PupilG78V4Profile profile, string environment, PupilG78V4Band band)
        => profile.Mean(environment) is { } mean && PupilG78V4Selection.Band(mean) == band;

    public static bool IsStrong(PupilG78V4Selection selection, string competency)
        => selection.Strengths.Any(s => s.Code == competency);

    public static bool IsGrowth(PupilG78V4Selection selection, string competency)
        => selection.Growth.Any(g => g.Code == competency);

    /// <summary>Checks a finished report. Empty means: every claim is grounded and nothing contradicts.</summary>
    public static IReadOnlyList<string> Lint(PupilG78V4Report report)
    {
        var issues = new List<string>();
        var strong = report.Selection.Strengths.Select(s => s.Code).ToHashSet(StringComparer.Ordinal);
        issues.AddRange(report.Selection.Growth.Where(g => strong.Contains(g.Code)).Select(g => $"strength is also growth: {g.Code}"));

        var lines = report.Story.Concat(report.Tiles.SelectMany(t => t.Lines)).ToList();
        foreach (var line in lines)
        {
            if (line.EvidenceItemIds.Count == 0)
            {
                issues.Add($"no evidence: {line.Text}");
            }

            issues.AddRange(line.EvidenceItemIds
                .Where(id => id is < PupilQuestionBankG78V4.MinId or > PupilQuestionBankG78V4.MaxId
                             || (report.Profile.Answers.Count > 0 && report.Profile.Raw(id) is null))
                .Select(id => $"evidence {id} was not answered: {line.Text}"));
        }

        foreach (var scale in report.Personality.Concat(report.WorkPreferences))
        {
            if (scale.EvidenceItemIds.Count == 0)
            {
                issues.Add($"no evidence: {scale.Title}");
            }

            if (report.Profile.Personality.ContainsKey(scale.Key)
                && !MayMentionTrait(report.Profile, report.Selection, scale.Key)
                && scale.Evidence.Count > 0)
            {
                issues.Add($"slider quotes a clashing trait: {scale.Key}");
            }
        }

        issues.AddRange(report.AllTexts().Where(t => t.Contains('%')).Select(t => $"percent sign: {t}"));
        issues.AddRange(report.AllTexts().Where(string.IsNullOrWhiteSpace).Select(_ => "empty text"));
        issues.AddRange(Enumerable.Range(1, PupilG78V4StoryBuilder.ParagraphCount).Where(p => report.Story.All(l => l.Paragraph != p)).Select(p => $"empty paragraph {p}"));

        if (IsQuiet(report.Profile)
            && lines.Any(l => l.Text.Contains("groepsprater", StringComparison.OrdinalIgnoreCase)))
        {
            issues.Add("quiet pupil is called a groepsprater");
        }

        foreach (var trait in PupilG78V4Dimensions.Personality)
        {
            var items = PupilG78V4Profile.ItemIds(trait);
            if (!MayMentionTrait(report.Profile, report.Selection, trait)
                && lines.Any(l => l.EvidenceItemIds.Any(items.Contains) && l.EvidenceItemIds.All(items.Contains)))
            {
                issues.Add($"trait clashes with another line: {trait}");
            }
        }

        return issues;
    }

    internal static bool? TraitIsHigh(PupilG78V4Profile profile, string trait)
        => TraitSide(profile, trait) is { } side ? side == Side.High : null;

    private static bool IsQuiet(PupilG78V4Profile profile)
        => profile.Mean(PupilG78V4Dimensions.Extraversie) <= PupilG78V4Selection.TraitLowMax;

    private static bool IsMainInterest(PupilG78V4Selection selection, char letter)
        => selection.Interests.Any(i => i.IsClear && PupilG78V4Dimensions.LetterOf(i.Code) == letter);

    private static Side? TraitSide(PupilG78V4Profile profile, string trait) => profile.Mean(trait) switch
    {
        >= PupilG78V4Selection.TraitHighMin => Side.High,
        <= PupilG78V4Selection.TraitLowMax => Side.Low,
        _ => null,
    };
}
