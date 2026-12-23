using Jobsy.Core.Entities.Scholen;

namespace Jobsy.Core.Scholen.ParentQuestionnaire;

/// <param name="Position">0 (left end) to 100 (right end). Only for drawing: never print it.</param>
public readonly record struct ParentQuestionnaireChildAnswer(ParentQuestionSide Side, int Position);

/// <summary>What the child itself said for every question of the form, with the same limits as the passport.</summary>
public static class ParentQuestionnaireChildAnswers
{
    /// <summary>Null when the child's answers do not cover the whole form, so no comparison can have a gap.</summary>
    public static IReadOnlyDictionary<string, ParentQuestionnaireChildAnswer>? Read(ParentQuestionnaireForm form, PupilCode code)
    {
        var answers = ReferenceEquals(form, ParentQuestionnaireForm.G78V4)
            ? FromProfile(form, PupilG78V4Profile.From(code.Result!, code.Progress))
            : FromItems(form, code.Progress?.AnswersJson);
        return answers.Count == form.Questions.Count ? answers : null;
    }

    private static Dictionary<string, ParentQuestionnaireChildAnswer> FromProfile(ParentQuestionnaireForm form, PupilG78V4Profile profile)
        => form.Questions
            .Where(q => profile.Mean(q.Id) is not null)
            .ToDictionary(
                q => q.Id,
                q => new ParentQuestionnaireChildAnswer(
                    SideOf(profile, q),
                    PupilG78V4Profile.IndexFromMean(profile.Mean(q.Id)!.Value)),
                StringComparer.Ordinal);

    private static ParentQuestionSide SideOf(PupilG78V4Profile profile, ParentQuestion question)
    {
        var mean = profile.Mean(question.Id)!.Value;
        var band = question.Theme switch
        {
            ParentQuestionTheme.Personality => PupilG78V4Coherence.TraitIsHigh(profile, question.Id) switch
            {
                true => PupilG78V4Band.Right,
                false => PupilG78V4Band.Left,
                null => PupilG78V4Band.Mix,
            },
            ParentQuestionTheme.Interests => PupilG78V4Selection.InterestBand(mean),
            ParentQuestionTheme.Skills => PupilG78V4Selection.SkillBand(mean),
            _ => PupilG78V4Selection.Band(mean),
        };
        return band switch
        {
            PupilG78V4Band.Left => ParentQuestionSide.Low,
            PupilG78V4Band.Right => ParentQuestionSide.High,
            _ => ParentQuestionSide.Middle,
        };
    }

    private static Dictionary<string, ParentQuestionnaireChildAnswer> FromItems(ParentQuestionnaireForm form, string? answersJson)
        => form.ParseAnswers(answersJson).ToDictionary(
            a => a.Key,
            a => new ParentQuestionnaireChildAnswer(ParentQuestionSides.Of(a.Value), ParentQuestionSides.PositionOf(a.Value)),
            StringComparer.Ordinal);
}
