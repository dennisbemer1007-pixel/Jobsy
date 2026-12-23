using Jobsy.Core.Contracts.Scholen;

namespace Jobsy.Core.Scholen;

/// <summary>
/// The five personality and four work-environment sliders of g78-4, for the page, the passport and the parent view.
/// The sentences are fixed (<see cref="PupilG78V4ScaleTexts"/>); under them stand only answers the pupil really gave.
/// </summary>
internal static class PupilG78V4Scales
{
    private const int MaxAnswers = 2;

    public static IReadOnlyList<PupilG78ScaleDto> Personality(
        PupilG78V4Profile profile,
        PupilG78V4Selection selection,
        IReadOnlySet<int> alreadyQuoted)
        => PupilG78V4Dimensions.Personality
            .Where(t => profile.Mean(t) is not null)
            .Select(t => Trait(profile, selection, alreadyQuoted, t))
            .ToList();

    public static IReadOnlyList<PupilG78ScaleDto> WorkPreferences(PupilG78V4Profile profile, IReadOnlySet<int> alreadyQuoted)
        => PupilG78V4Dimensions.Environment
            .Where(d => profile.Mean(d) is not null)
            .Select(d =>
            {
                var copy = PupilG78V4ScaleTexts.For(d);
                var band = PupilG78V4Selection.Band(profile.Mean(d)!.Value);
                var answers = Quotes(profile, alreadyQuoted, d, band, f => PupilG78V4Coherence.MayMentionSide(profile, f));
                return Scale(profile, copy, TextFor(copy, band), answers);
            })
            .ToList();

    private static PupilG78ScaleDto Trait(
        PupilG78V4Profile profile,
        PupilG78V4Selection selection,
        IReadOnlySet<int> alreadyQuoted,
        string trait)
    {
        var copy = PupilG78V4ScaleTexts.For(trait);
        var band = PupilG78V4Coherence.TraitIsHigh(profile, trait) switch
        {
            true => PupilG78V4Band.Right,
            false => PupilG78V4Band.Left,
            null => PupilG78V4Band.Mix,
        };
        if (!PupilG78V4Coherence.MayMentionTrait(profile, selection, trait))
        {
            return Scale(profile, copy, OtherAnswersDiffer(band == PupilG78V4Band.Right ? copy.RightEnd : copy.LeftEnd), []);
        }

        var answers = Quotes(
            profile,
            alreadyQuoted,
            trait,
            band,
            f => PupilG78V4Coherence.MayMentionTraitSide(profile, selection, trait, high: IsRight(profile, f.ItemId)));
        return Scale(profile, copy, TextFor(copy, band), answers);
    }

    /// <summary>The slider shows one side while a skill or preference shows the other: say so, instead of picking one.</summary>
    internal static string OtherAnswersDiffer(string end)
        => $"Bij deze vragen koos je vaker voor deze kant: {end}. In je andere antwoorden zie je ook iets anders. Dat kan allebei.";

    private static string TextFor(PupilG78V4ScaleText copy, PupilG78V4Band band) => band switch
    {
        PupilG78V4Band.Left => copy.Left,
        PupilG78V4Band.Right => copy.Right,
        _ => copy.Middle,
    };

    /// <summary>A clear side shows answers from that side; the middle shows at most one answer from each side.</summary>
    private static List<PupilG78V4Fact> Quotes(
        PupilG78V4Profile profile,
        IReadOnlySet<int> alreadyQuoted,
        string dimension,
        PupilG78V4Band band,
        Func<PupilG78V4Fact, bool> mayMention)
    {
        var facts = PupilG78V4Evidence.AllFactsFor(profile, dimension)
            .Where(mayMention)
            .OrderBy(f => alreadyQuoted.Contains(f.ItemId))
            .ThenByDescending(f => f.Strength)
            .ToList();
        return band == PupilG78V4Band.Mix
            ? facts.GroupBy(f => IsRight(profile, f.ItemId)).OrderBy(g => g.Key).Select(g => g.First()).ToList()
            : facts.Where(f => IsRight(profile, f.ItemId) == (band == PupilG78V4Band.Right)).Take(MaxAnswers).ToList();
    }

    private static bool IsRight(PupilG78V4Profile profile, int itemId)
        => PupilG78V4Profile.ItemScore(PupilG78V4Profile.Question(itemId), profile.Raw(itemId)!.Value) > 3;

    private static PupilG78ScaleDto Scale(
        PupilG78V4Profile profile,
        PupilG78V4ScaleText copy,
        string text,
        IReadOnlyList<PupilG78V4Fact> answers) => new(
            copy.Code,
            copy.Title,
            copy.Explains,
            copy.LeftEnd,
            copy.RightEnd,
            PupilG78V4Profile.IndexFromMean(profile.Mean(copy.Code)!.Value),
            text,
            answers.Select(a => char.ToUpperInvariant(a.Clause[0]) + a.Clause[1..] + ".").ToList(),
            PupilG78V4Profile.ItemIds(copy.Code)
                .Where(id => profile.Answers.Count == 0 || profile.Raw(id) is not null)
                .ToList());
}
