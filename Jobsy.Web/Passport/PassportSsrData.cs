using Jobsy.Core.Features;
using Jobsy.Core.Rules;
using Jobsy.Web.Components.Candidate.Dna;
using Jobsy.Web.Features;
using Jobsy.Web.Localization;
using Jobsy.Web.Models;
using Jobsy.Web.Navigation;
using Jobsy.Web.Services;

namespace Jobsy.Web.Passport;

internal static class PassportSsrData
{
    internal sealed record PageData(
        string ActiveTab,
        bool IsHome,
        PassportHomeModel.Model Home,
        string? ErrorMessage,
        bool Saved,
        FeatureFlagSnapshot Flags,
        MeProfile Profile,
        CandidateKompasState? Kompas,
        CandidateDnaSummary? Dna,
        PassportSsrDisplay.CardModel Card,
        PassportSsrDisplay.DnaPanelModel DnaPanel,
        string? FirstName,
        bool FromDiscovery,
        PassportSsrFitHtml.Panel? FitPanel,
        bool ProactiveMatchingEnabled,
        PassportSsrCareerHtml.Panel? CareerPanel,
        PassportSsrProofHtml.Panel? ProofPanel,
        PassportSsrSkillsHtml.Panel? SkillsPanel);

    internal static async Task<PageData?> LoadAsync(
        JobsyApiClient api,
        IFeatureFlags featureFlags,
        CultureState culture,
        string? tabRaw,
        string? errorMessage,
        bool saved,
        bool fromDiscovery = false,
        string? checkTitle = null,
        CancellationToken cancellationToken = default)
    {
        var flags = await featureFlags.GetAsync(cancellationToken);
        if (!flags.CandidatePassportEnabled)
        {
            return null;
        }

        var tab = PassportTabs.Normalize(tabRaw);
        var isHome = string.IsNullOrWhiteSpace(tabRaw);
        var dnaTask = api.GetMyKompasDnaResultAsync(cancellationToken);
        var kompasTask = api.GetMyKompasResultAsync(cancellationToken);
        var profileTask = api.GetMyProfileAsync(cancellationToken);
        var applicationsTask = api.GetMyApplicationsAsync(cancellationToken);
        var likesTask = isHome && flags.EmployersEnabled
            ? LoadLikeCountAsync(api, cancellationToken)
            : Task.FromResult(0);
        await Task.WhenAll(dnaTask, kompasTask, profileTask, applicationsTask, likesTask);

        var dnaResult = await dnaTask;
        var kompasResult = await kompasTask;
        var profile = await profileTask ?? new MeProfile();

        CandidateDnaSummary? dna = !dnaResult.TemporarilyUnavailable ? dnaResult.Value : null;
        CandidateKompasState? kompas = !kompasResult.TemporarilyUnavailable ? kompasResult.Value : null;

        var card = PassportSsrDisplay.BuildCard(
            culture,
            profile,
            kompas,
            dna,
            flags.EmployersEnabled);
        var applicationCount = (await applicationsTask).Count;
        var dnaPanel = PassportSsrDisplay.BuildDnaPanel(culture, profile, kompas, dna);
        var firstName = string.IsNullOrWhiteSpace(profile.FirstName)
            ? profile.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()
            : profile.FirstName.Trim();

        var home = PassportHomeModel.Build(
            new PassportHomeModel.Inputs(
                kompas,
                card,
                profile.TestAiConsentAt is not null,
                HasLikesOrApplications: applicationCount > 0 || await likesTask > 0,
                HasApplications: applicationCount > 0,
                flags.EmployersEnabled),
            culture);

        PassportSsrFitHtml.Panel? fitPanel = null;
        if (tab == PassportTabs.Fit && !isHome && (flags.EmployersEnabled || flags.FutureJobsForYouEnabled))
        {
            fitPanel = await PassportSsrFitHtml.LoadPanelAsync(
                api,
                culture,
                flags,
                profile,
                kompas,
                checkTitle,
                cancellationToken);
        }

        PassportSsrCareerHtml.Panel? careerPanel = null;
        if (tab == PassportTabs.Career && !isHome)
        {
            careerPanel = await PassportSsrCareerHtml.LoadPanelAsync(api, profile, cancellationToken);
        }

        PassportSsrProofHtml.Panel? proofPanel = null;
        if (tab == PassportTabs.Proof && !isHome)
        {
            var proofPanelRaw = await PassportSsrProofHtml.LoadPanelAsync(
                api,
                profile,
                flags,
                kompas,
                cancellationToken);
            proofPanel = proofPanelRaw with
            {
                HintText = PassportSsrProofHtml.FormatHint(culture, proofPanelRaw.Strength)
            };
        }

        PassportSsrSkillsHtml.Panel? skillsPanel = null;
        if (flags.SkillConfirmationEnabled && tab == PassportTabs.Skills && !isHome)
        {
            skillsPanel = await PassportSsrSkillsHtml.LoadPanelAsync(api, cancellationToken);
        }

        return new PageData(
            tab,
            isHome,
            home,
            errorMessage,
            saved,
            flags,
            profile,
            kompas,
            dna,
            card,
            dnaPanel,
            firstName,
            fromDiscovery,
            fitPanel,
            flags.ProactiveMatchingEnabled,
            careerPanel,
            proofPanel,
            skillsPanel);
    }

    private static async Task<int> LoadLikeCountAsync(JobsyApiClient api, CancellationToken cancellationToken)
    {
        try
        {
            return (await api.GetMyLikesAsync(cancellationToken)).Count;
        }
        catch (HttpRequestException)
        {
            return 0;
        }
    }
}
