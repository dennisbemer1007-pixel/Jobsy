using Jobsy.Core.Enums;
using Jobsy.Core.Rules;
using Jobsy.Web.Components.Candidate.Dna;
using Jobsy.Web.Discovery;
using Jobsy.Web.Localization;
using Jobsy.Web.Models;
using Jobsy.Web.Navigation;

namespace Jobsy.Web.Passport;

/// <summary>
/// The four candidate steps on the paspoort home: short test, details, matching work, apply.
/// Only real profile and test data decides what is done; nothing is filled in for the candidate.
/// </summary>
internal static class PassportHomeModel
{
    internal enum StepKind
    {
        ShortTest,
        Details,
        Match,
        Apply
    }

    internal enum StepState
    {
        Done,
        Now,
        Later
    }

    internal sealed record Step(int Number, StepKind Kind, StepState State, string Href);

    internal sealed record ResultTile(string LabelKey, string DotClass, string? Title, string? Text, IReadOnlyList<string> Chips);

    internal sealed record Model(
        IReadOnlyList<Step> Steps,
        int DoneCount,
        Step? Next,
        bool ShortTestDone,
        IReadOnlyList<ResultTile> Results)
    {
        public int Total => Steps.Count;

        public bool IsNew => DoneCount == 0;

        public bool AllDone => DoneCount == Total;
    }

    internal sealed record Inputs(
        CandidateKompasState? Kompas,
        PassportSsrDisplay.CardModel Card,
        bool HasConsent,
        bool HasLikesOrApplications,
        bool HasApplications,
        bool EmployersEnabled);

    private static readonly (AssessmentKind Kind, int Step)[] ShortTestParts =
    [
        (AssessmentKind.Competence, 7),
        (AssessmentKind.Career, 8),
        (AssessmentKind.Culture, 9),
        (AssessmentKind.Values, 10),
    ];

    /// <summary>Questions in the short test: the first block of each of the four tests.</summary>
    internal static int ShortTestQuestionCount => ShortTestParts.Length * OnboardingWizardCatalog.MiniLevelCount;

    internal const string DetailsHref = "/candidate/start?step=1&returnUrl=%2Fcandidate%2Fpaspoort";
    internal const string MatchHref = "/candidate/match";
    internal const string ApplyHref = "/banenkaart";
    internal const string ApplicationsHref = "/candidate/applications";

    internal static Model Build(Inputs input, CultureState culture)
    {
        var shortTestDone = ShortTestParts.All(p => Answered(input.Kompas, p.Kind) >= OnboardingWizardCatalog.MiniLevelCount);
        var detailsDone = !string.IsNullOrWhiteSpace(input.Card.City)
                          && !string.IsNullOrWhiteSpace(input.Card.Hours)
                          && !string.IsNullOrWhiteSpace(input.Card.Travel);

        var kinds = input.EmployersEnabled
            ? new[] { StepKind.ShortTest, StepKind.Details, StepKind.Match, StepKind.Apply }
            : new[] { StepKind.ShortTest, StepKind.Details };
        var steps = new List<Step>(kinds.Length);
        var nowAssigned = false;
        for (var i = 0; i < kinds.Length; i++)
        {
            var kind = kinds[i];
            var done = kind switch
            {
                StepKind.ShortTest => shortTestDone,
                StepKind.Details => detailsDone,
                StepKind.Match => input.HasLikesOrApplications,
                _ => input.HasApplications
            };
            var state = done ? StepState.Done : nowAssigned ? StepState.Later : StepState.Now;
            nowAssigned |= state == StepState.Now;
            steps.Add(new Step(i + 1, kind, state, StepHref(kind, input)));
        }

        return new Model(
            steps,
            steps.Count(s => s.State == StepState.Done),
            steps.FirstOrDefault(s => s.State == StepState.Now),
            shortTestDone,
            input.Kompas is null ? [] : BuildResults(input.Kompas, culture));
    }

    /// <summary>First part of the short test that still needs answers; consent comes first when missing.</summary>
    internal static string ShortTestHref(CandidateKompasState? kompas, bool hasConsent)
    {
        if (!hasConsent)
        {
            return "/candidate/start?step=7";
        }

        foreach (var (kind, step) in ShortTestParts)
        {
            if (Answered(kompas, kind) < OnboardingWizardCatalog.MiniLevelCount)
            {
                return DiscoverySsrUrls.Step(step);
            }
        }

        return PassportRedirects.BuildPassportUrl(PassportTabs.Tests);
    }

    private static string StepHref(StepKind kind, Inputs input) => kind switch
    {
        StepKind.ShortTest => ShortTestHref(input.Kompas, input.HasConsent),
        StepKind.Details => DetailsHref,
        StepKind.Match => MatchHref,
        _ => ApplyHref
    };

    private static int Answered(CandidateKompasState? kompas, AssessmentKind kind) => kind switch
    {
        AssessmentKind.Competence => kompas?.Competencies?.AnsweredCount ?? 0,
        AssessmentKind.Career => kompas?.CareerInterests?.AnsweredCount ?? 0,
        AssessmentKind.Culture => kompas?.Culture?.AnsweredCount ?? 0,
        _ => kompas?.Values?.AnsweredCount ?? 0
    };

    private static List<ResultTile> BuildResults(CandidateKompasState kompas, CultureState culture)
    {
        CandidateDnaViewBuilder.TextLookup t = k => culture[k];
        CandidateDnaViewBuilder.TextFormat format = (k, args) => culture.Format(k, args);
        var view = CandidateDnaViewBuilder.FromKompas(kompas, t, format, culture.Language);
        var tiles = new List<ResultTile>(4);
        foreach (var card in view.Cards)
        {
            if (string.IsNullOrWhiteSpace(card.TopLabel))
            {
                continue;
            }

            tiles.Add(card.Kind switch
            {
                AssessmentKind.Competence => new ResultTile("Pp.Results.Work", "pp-dot--work", card.Summary, null, []),
                AssessmentKind.Career when card.Bars.Count > 0 => new ResultTile(
                    "Pp.Results.Likes", "pp-dot--likes", null, null, card.Bars.Take(3).Select(b => b.Label).ToList()),
                AssessmentKind.Career => new ResultTile("Pp.Results.Likes", "pp-dot--likes", card.TopLabel, null, []),
                AssessmentKind.Culture => new ResultTile("Pp.Results.Home", "pp-dot--home", card.TopLabel, OtherThan(card.Summary, card.TopLabel), []),
                _ => new ResultTile("Pp.Results.Values", "pp-dot--values", card.TopLabel, OtherThan(card.Summary, card.TopLabel), [])
            });
        }

        return tiles;
    }

    private static string? OtherThan(string? text, string? same)
        => string.IsNullOrWhiteSpace(text) || string.Equals(text.Trim(), same?.Trim(), StringComparison.OrdinalIgnoreCase)
            ? null
            : text.Trim();
}
