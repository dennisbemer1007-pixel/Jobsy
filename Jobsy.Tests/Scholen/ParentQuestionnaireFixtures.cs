using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;

namespace Jobsy.Tests.Scholen;

/// <summary>Completed groep 7/8 pupils, seen by a parent.</summary>
internal static class ParentQuestionnaireFixtures
{
    internal static PupilCode V4(IReadOnlyDictionary<int, int> answers)
    {
        var (result, progress) = PupilG78V4Fixtures.Completed(answers);
        return Code(result, progress);
    }

    internal static PupilCode V3(int answer = 3)
    {
        var (result, progress) = PupilG78V3PortraitFixtures.Mockup();
        progress.AnswersJson = JsonSerializer.Serialize(
            ParentQuestionnaireForm.G78V3.Questions.ToDictionary(q => q.Id, _ => answer));
        return Code(result, progress);
    }

    /// <summary>The parent gives the child's own answer, except where <paramref name="differs"/> says so.</summary>
    internal static Dictionary<string, int> ParentSees(PupilCode code, Func<int, bool>? differs = null)
    {
        var form = ParentQuestionnaireForm.For(code)!;
        var child = ParentQuestionnaireChildAnswers.Read(form, code)!;
        return form.Questions.Select((q, i) => (q.Id, i)).ToDictionary(
            q => q.Id,
            q => (child[q.Id].Side, differs?.Invoke(q.i) == true) switch
            {
                (ParentQuestionSide.Low, false) => 2,
                (ParentQuestionSide.High, false) => 4,
                (ParentQuestionSide.Middle, false) => 3,
                (ParentQuestionSide.Low, true) => 5,
                (ParentQuestionSide.High, true) => 1,
                _ => 4,
            },
            StringComparer.Ordinal);
    }

    internal static ParentQuestionnaireComparisonDto Compare(
        PupilCode code,
        IReadOnlyDictionary<string, int> parent,
        string language = "nl")
    {
        var form = ParentQuestionnaireForm.For(code)!;
        return ParentQuestionnaireComparisonBuilder.Build(form, ParentQuestionnaireChildAnswers.Read(form, code)!, parent, language);
    }

    private static PupilCode Code(PupilResult result, PupilProgress progress) => new()
    {
        Id = result.PupilCodeId,
        Status = PupilCodeStatus.Completed,
        Result = result,
        Progress = progress,
        CodeLookupHash = "hash",
        CodeProtected = "protected",
        CreatedAtUtc = DateTime.UtcNow,
        SchoolClass = new SchoolClass
        {
            Id = Guid.NewGuid(),
            Name = "8A",
            Level = SchoolLevel.Groep78,
            Year = 8,
            QuestionSet = PupilQuestionSet.Groep78,
        },
    };
}
