using Jobsy.Core.Rules;

namespace Jobsy.Web.Onboarding;

/// <summary>Server-provided seed data for client-only onboarding steps (render once, no circuit input).</summary>
public sealed class OnboardingClientStepSeed
{
    public IReadOnlyList<MiniQuestionSeed> MiniQuestions { get; init; } = [];
    public bool HasConsent { get; init; }
    public bool ConsentRequested { get; init; }
    public IReadOnlyList<string> DreamTitles { get; init; } = [];
    public string? DreamCurrent { get; init; }
    public bool NoWorkExperience { get; init; }
    public IReadOnlyList<JobSeed> Jobs { get; init; } = [];
    public string? Education { get; init; }
    public IReadOnlyDictionary<int, int> MiniAnswers { get; init; } = new Dictionary<int, int>();

    /// <summary>1-based index of the single mini question shown on SSR steps 7–10.</summary>
    public int MiniActiveQuestion { get; init; } = 1;

    /// <param name="Format">Set for module items: decides the question line, the labels and the number of answers.</param>
    public sealed record MiniQuestionSeed(int Id, string Text, AssessmentItemFormat? Format = null)
    {
        public int MaxAnswer => Format is { } format ? AssessmentModuleCatalog.MaxAnswer(format) : 5;

        public bool IsAnswered(int score) => score >= 1 && score <= MaxAnswer;
    }

    public sealed record JobSeed(string Employer, string? StartMonth, string? EndMonth, bool IsCurrent);
}
