using System.Text.Json;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Rules;

namespace Jobsy.Core.Scholen.ParentQuestionnaire;

/// <summary>How the parent answers: between two sides (A/B), how much fun, or how often.</summary>
public enum ParentAnswerScale
{
    Sides,
    Fun,
    Often,
}

/// <summary>What one question measures, in the order of the passport.</summary>
public enum ParentQuestionTheme
{
    Personality,
    Interests,
    Skills,
    Work,
}

/// <summary>Where an answer lies: the first side, the middle or the second side.</summary>
public enum ParentQuestionSide
{
    Low = -1,
    Middle = 0,
    High = 1,
}

internal static class ParentQuestionSides
{
    internal static ParentQuestionSide Of(int answer) => answer switch
    {
        <= 2 => ParentQuestionSide.Low,
        >= 4 => ParentQuestionSide.High,
        _ => ParentQuestionSide.Middle,
    };

    /// <summary>0 for answer 1, 100 for answer 5.</summary>
    internal static int PositionOf(int answer) => (answer - 1) * 25;
}

/// <param name="Low">What answers 1 and 2 say about the child, short enough to stand behind "Je kind:".</param>
/// <param name="TalkQuestion">A question the parent can ask the child when they see this differently.</param>
public sealed record ParentQuestionText(
    string Title,
    string Question,
    string StatementA,
    string StatementB,
    string Low,
    string Middle,
    string High,
    string TalkQuestion);

/// <param name="Id">g78-4: the dimension code. g78-3: the id of the item the child answered.</param>
public sealed record ParentQuestion(
    string Id,
    ParentQuestionTheme Theme,
    ParentAnswerScale Scale,
    ParentQuestionText Nl,
    ParentQuestionText En)
{
    public ParentQuestionText Text(string? language) => PupilVerhaalLocalized.IsEnglish(language) ? En : Nl;
}

/// <summary>
/// The parent questions that belong to one version of the child's questions. g78-4 has one question for everything the
/// passport shows (5 + 6 + 6 + 4), so parent and child can be laid side by side one to one.
/// </summary>
public sealed class ParentQuestionnaireForm
{
    public static readonly ParentQuestionnaireForm G78V4 = new(PupilG78ScoringVersions.V4, ParentQuestionsG78V4.All);
    public static readonly ParentQuestionnaireForm G78V3 = new(PupilG78ScoringVersions.V3, ParentQuestionsG78V3.All);

    private ParentQuestionnaireForm(string scoringVersion, IReadOnlyList<ParentQuestion> questions)
    {
        ScoringVersion = scoringVersion;
        Questions = questions;
    }

    public string ScoringVersion { get; }

    public IReadOnlyList<ParentQuestion> Questions { get; }

    /// <summary>Null when the child is not done, or did a version without parent questions.</summary>
    public static ParentQuestionnaireForm? For(PupilCode code)
    {
        if (code.Status != PupilCodeStatus.Completed || code.SchoolClass?.QuestionSet != PupilQuestionSet.Groep78)
        {
            return null;
        }

        return code.Result?.ScoringVersion switch
        {
            PupilG78ScoringVersions.V4 => G78V4,
            PupilG78ScoringVersions.V3 => G78V3,
            _ => null,
        };
    }

    /// <summary>Only valid answers to questions of this form; answers to another version are left out.</summary>
    public Dictionary<string, int> ParseAnswers(string? json)
    {
        var known = new Dictionary<string, int>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(json))
        {
            return known;
        }

        try
        {
            var saved = JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? [];
            foreach (var question in Questions)
            {
                if (saved.TryGetValue(question.Id, out var value) && LikertAnswerJson.IsValidAnswer(value))
                {
                    known[question.Id] = value;
                }
            }
        }
        catch (JsonException)
        {
            known.Clear();
        }

        return known;
    }

    public bool IsComplete(IReadOnlyDictionary<string, int> answers)
        => Questions.All(q => answers.ContainsKey(q.Id));
}
