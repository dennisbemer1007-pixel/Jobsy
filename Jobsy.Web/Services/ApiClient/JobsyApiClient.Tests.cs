using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using Jobsy.Core.Enums;
using Jobsy.Core.Privacy;
using Jobsy.Core.Reports.TestReflection;
using Jobsy.Core.Rules;
using Jobsy.Web.Models;
using Jobsy.Web.Services.Careers;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public Task DownloadDeepAnalysisReportAsync(IJSRuntime js, string kind, CancellationToken ct = default)
        => DownloadDeepAnalysisReportAsync(js, kind, lang: null, ct);

    public async Task DownloadDeepAnalysisReportAsync(
        IJSRuntime js, string kind, string? lang, CancellationToken ct = default)
    {
        var url = $"api/me/deep-analysis/report?kind={Uri.EscapeDataString(kind)}";
        if (!string.IsNullOrWhiteSpace(lang))
        {
            url += $"&lang={Uri.EscapeDataString(lang)}";
        }

        var response = await _http.GetAsync(url, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ExtractMessage(body) ?? "Rapport downloaden mislukt.");
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? $"Lobsy-{kind}-rapport.pdf";
        var base64 = Convert.ToBase64String(bytes);
        await SendBrowserDownloadAsync(js, fileName, base64, "application/pdf");
    }

    public async Task DownloadSampleAssessmentReportAsync(
        IJSRuntime js, string kind, string? lang, CancellationToken ct = default)
    {
        var url = $"api/assessments/{Uri.EscapeDataString(kind)}/sample-report.pdf";
        if (!string.IsNullOrWhiteSpace(lang))
        {
            url += $"?lang={Uri.EscapeDataString(lang)}";
        }

        var response = await _http.GetAsync(url, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ExtractMessage(body) ?? "Voorbeeld-PDF downloaden mislukt.");
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? $"Lobsy-{kind}-voorbeeld.pdf";
        var base64 = Convert.ToBase64String(bytes);
        await SendBrowserDownloadAsync(js, fileName, base64, "application/pdf");
    }

    public async Task<SampleAssessmentReportPreviewState?> GetSampleAssessmentReportPreviewAsync(
        string kind, string? lang, CancellationToken ct = default)
    {
        var url = $"api/assessments/{Uri.EscapeDataString(kind)}/sample-report-preview";
        if (!string.IsNullOrWhiteSpace(lang))
        {
            url += $"?lang={Uri.EscapeDataString(lang)}";
        }

        try
        {
            return await _http.GetFromJsonAsync<SampleAssessmentReportPreviewState>(url, ct);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized
                                               or HttpStatusCode.NotFound
                                               or HttpStatusCode.Forbidden)
        {
            return null;
        }
    }

    public async Task<CandidateCompetencyState?> GetMyCompetenciesAsync(CancellationToken ct = default)
        => (await GetMeJsonAsync<CandidateCompetencyState>("api/me/competencies", ct)).Value;

    public async Task<WhoAmIState?> GetMyWhoAmIAsync(CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<WhoAmIState>("api/me/who-am-i", ct);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
        {
            return null;
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            // Circuit budget exceeded (e.g. slow OpenAI path) — treat as soft miss for retry UI.
            return null;
        }
    }

    public async Task<WhoAmIState> SaveMyWhoAmIAsync(bool includeOnCv, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync("api/me/who-am-i", new { includeOnCv }, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ExtractMessage(body) ?? "Persoonsprofiel opslaan mislukt.");
        }

        return await response.Content.ReadFromJsonAsync<WhoAmIState>(cancellationToken: ct)
               ?? new WhoAmIState();
    }

    public async Task<CandidateCompetencyState> SaveMyCompetenciesAsync(
        IReadOnlyDictionary<int, int> answers,
        bool complete,
        CancellationToken ct = default)
    {
        var payload = new
        {
            answers = answers.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value),
            complete
        };
        var response = await _http.PutAsJsonAsync("api/me/competencies", payload, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new TestSaveClientException(
                ExtractCode(body) ?? "error",
                ExtractMessage(body) ?? "Competentietest opslaan mislukt.");
        }

        return await response.Content.ReadFromJsonAsync<CandidateCompetencyState>(cancellationToken: ct)
               ?? new CandidateCompetencyState();
    }

    public async Task<CandidatePersonalityState?> GetMyPersonalityAsync(CancellationToken ct = default)
        => (await GetMeJsonAsync<CandidatePersonalityState>("api/me/personality", ct)).Value;

    public async Task<CandidatePersonalityState> SaveMyPersonalityAsync(
        IReadOnlyDictionary<int, int> answers,
        bool complete,
        CancellationToken ct = default)
    {
        var payload = new
        {
            answers = answers.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value),
            complete
        };
        var response = await _http.PutAsJsonAsync("api/me/personality", payload, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new TestSaveClientException(
                ExtractCode(body) ?? "error",
                ExtractMessage(body) ?? "Persoonlijkheidstest opslaan mislukt.");
        }

        return await response.Content.ReadFromJsonAsync<CandidatePersonalityState>(cancellationToken: ct)
               ?? new CandidatePersonalityState();
    }

    public async Task<CandidateCultureState?> GetMyCultureAsync(CancellationToken ct = default)
        => (await GetMeJsonAsync<CandidateCultureState>("api/me/culture", ct)).Value;

    public async Task<CandidateCultureState> SaveMyCultureAsync(
        IReadOnlyDictionary<int, int> answers,
        bool complete,
        CancellationToken ct = default)
    {
        var payload = new
        {
            answers = answers.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value),
            complete
        };
        var response = await _http.PutAsJsonAsync("api/me/culture", payload, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new TestSaveClientException(
                ExtractCode(body) ?? "error",
                ExtractMessage(body) ?? "Cultuurscan opslaan mislukt.");
        }

        return await response.Content.ReadFromJsonAsync<CandidateCultureState>(cancellationToken: ct)
               ?? new CandidateCultureState();
    }

    public async Task<CandidateValuesState?> GetMyValuesAsync(CancellationToken ct = default)
        => (await GetMeJsonAsync<CandidateValuesState>("api/me/values", ct)).Value;

    public async Task<CandidateValuesState> SaveMyValuesAsync(
        IReadOnlyDictionary<int, int> answers,
        bool complete,
        CancellationToken ct = default)
    {
        var payload = new
        {
            answers = answers.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value),
            complete
        };
        var response = await _http.PutAsJsonAsync("api/me/values", payload, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new TestSaveClientException(
                ExtractCode(body) ?? "error",
                ExtractMessage(body) ?? "Waardenscan opslaan mislukt.");
        }

        return await response.Content.ReadFromJsonAsync<CandidateValuesState>(cancellationToken: ct)
               ?? new CandidateValuesState();
    }

    public async Task<CareerPathPlanApiModel?> GetCareerPathAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await _http.GetAsync("api/me/career-path", ct);
            if (response.StatusCode is HttpStatusCode.NoContent or HttpStatusCode.NotFound)
            {
                return null;
            }

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var body = await response.Content.ReadAsStringAsync(ct);
            if (string.IsNullOrWhiteSpace(body) || body.Trim() == "null")
            {
                return null;
            }

            return JsonSerializer.Deserialize<CareerPathPlanApiModel>(body, CaseInsensitiveJson);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public async Task ClearCareerDreamAsync(CancellationToken ct = default)
    {
        var response = await _http.DeleteAsync("api/me/career-path/dream", ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw CareerApiErrorException.FromResponse(response.StatusCode, body);
        }
    }

    public Task<CareerPathPlanApiModel?> GenerateCareerPathAsync(string dreamTitle, CancellationToken ct = default)
        => GenerateCareerPathAsync(catalogKey: null, freeText: dreamTitle, force: false, ct);

    public async Task<CareerPathPlanApiModel?> GenerateCareerPathAsync(
        string? catalogKey,
        string? freeText,
        bool force = false,
        CancellationToken ct = default)
        => await GenerateCareerPathAsync(catalogKey, freeText, force, planLanguage: null, ct);

    public async Task<CareerPathPlanApiModel?> GenerateCareerPathAsync(
        string? catalogKey,
        string? freeText,
        bool force,
        string? planLanguage,
        CancellationToken ct = default)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(
                "api/me/career-path",
                new { catalogKey, freeText, force, planLanguage },
                ct);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(ct);
                throw CareerApiErrorException.FromResponse(response.StatusCode, body);
            }

            return await response.Content.ReadFromJsonAsync<CareerPathPlanApiModel>(cancellationToken: ct);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<CareerDreamOptionsApiModel?> GetCareerDreamOptionsAsync(string? q = null, CancellationToken ct = default)
    {
        try
        {
            var url = "api/me/career-path/dream-options";
            if (!string.IsNullOrWhiteSpace(q))
            {
                url += "?q=" + Uri.EscapeDataString(q);
            }

            return await _http.GetFromJsonAsync<CareerDreamOptionsApiModel>(url, ct);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<ArchivedCareerPlanApiModel>> GetArchivedCareerPlansAsync(CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<ArchivedCareerPlanApiModel>>("api/me/career-path/archived", ct)
                   ?? [];
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }

    public async Task<CareerPathPlanApiModel?> RestoreArchivedCareerPlanAsync(Guid planId, CancellationToken ct = default)
    {
        var response = await _http.PostAsync(
            $"api/me/career-path/archived/{planId:D}/restore",
            content: null,
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw CareerApiErrorException.FromResponse(response.StatusCode, body);
        }

        return await response.Content.ReadFromJsonAsync<CareerPathPlanApiModel>(cancellationToken: ct);
    }

    public async Task<CareerPathPlanApiModel?> CompleteCareerStepAsync(string stepKey, CancellationToken ct = default)
    {
        var response = await _http.PostAsync(
            $"api/me/career-path/steps/{Uri.EscapeDataString(stepKey)}/complete",
            content: null,
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw CareerApiErrorException.FromResponse(response.StatusCode, body);
        }

        return await response.Content.ReadFromJsonAsync<CareerPathPlanApiModel>(cancellationToken: ct);
    }

    public async Task<CareerPathPlanApiModel?> UncompleteCareerStepAsync(string stepKey, CancellationToken ct = default)
    {
        var response = await _http.PostAsync(
            $"api/me/career-path/steps/{Uri.EscapeDataString(stepKey)}/uncomplete",
            content: null,
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw CareerApiErrorException.FromResponse(response.StatusCode, body);
        }

        return await response.Content.ReadFromJsonAsync<CareerPathPlanApiModel>(cancellationToken: ct);
    }

    public async Task<CareerPathPlanApiModel?> ClaimCareerCourseAsync(string courseName, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/me/career-path/courses/claim", new { courseName }, ct);
        if (response.StatusCode == HttpStatusCode.Gone)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw CareerApiErrorException.TryParse(response.StatusCode, body)
                  ?? new CareerApiErrorException("use_passport_proof", HttpStatusCode.Gone);
        }

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw CareerApiErrorException.FromResponse(response.StatusCode, body);
        }

        return await response.Content.ReadFromJsonAsync<CareerPathPlanApiModel>(cancellationToken: ct);
    }

    public async Task<CandidateCareerInterestState?> GetMyCareerInterestsAsync(CancellationToken ct = default)
        => (await GetMeJsonAsync<CandidateCareerInterestState>("api/me/career-interests", ct)).Value;

    public async Task<CandidateCareerInterestState> SaveMyCareerInterestsAsync(
        IReadOnlyDictionary<int, int> answers,
        bool complete,
        CancellationToken ct = default)
    {
        var payload = new
        {
            answers = answers.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value),
            complete
        };
        var response = await _http.PutAsJsonAsync("api/me/career-interests", payload, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new TestSaveClientException(
                ExtractCode(body) ?? "error",
                ExtractMessage(body) ?? "Beroepentest opslaan mislukt.");
        }

        return await response.Content.ReadFromJsonAsync<CandidateCareerInterestState>(cancellationToken: ct)
               ?? new CandidateCareerInterestState();
    }

    public async Task<RoleFitCheckState?> GetMyRoleFitAsync(CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<RoleFitCheckState>("api/me/role-fit", ct);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
        {
            return null;
        }
    }

    public async Task<CandidateKompasState?> GetMyKompasAsync(CancellationToken ct = default)
    {
        var result = await GetMyKompasResultAsync(ct);
        return result.Value;
    }

    public Task<MeGetResult<CandidateKompasState>> GetMyKompasResultAsync(CancellationToken ct = default)
    {
        if (_meCache is null)
        {
            return GetMeJsonAsync<CandidateKompasState>("api/me/kompas", ct);
        }

        return _meCache.GetOrCreateAsync(
            KompasCacheKey,
            token => GetMeJsonAsync<CandidateKompasState>("api/me/kompas", token),
            ct: ct);
    }

    public Task<MeGetResult<CandidateDnaSummary>> GetMyKompasDnaResultAsync(CancellationToken ct = default)
    {
        if (_meCache is null)
        {
            return GetMeJsonAsync<CandidateDnaSummary>("api/me/kompas/dna", ct);
        }

        return _meCache.GetOrCreateAsync(
            KompasDnaCacheKey,
            token => GetMeJsonAsync<CandidateDnaSummary>("api/me/kompas/dna", token),
            ct: ct);
    }

    public async Task<RoleFitCheckState> EvaluateRoleFitAsync(
        string jobTitle,
        Guid? vacancyId = null,
        CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/me/role-fit", new { jobTitle, vacancyId }, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ExtractMessage(body) ?? "Functie-fit toetsen mislukt.");
        }

        return await response.Content.ReadFromJsonAsync<RoleFitCheckState>(cancellationToken: ct)
               ?? new RoleFitCheckState();
    }

    public async Task<List<TrainingOfferCard>> GetTrainingOffersAsync(
        string? jobTitle,
        string campaign,
        CancellationToken ct = default)
    {
        try
        {
            var qs = $"api/me/training-offers?campaign={Uri.EscapeDataString(campaign)}";
            if (!string.IsNullOrWhiteSpace(jobTitle))
            {
                qs += "&jobTitle=" + Uri.EscapeDataString(jobTitle);
            }

            return await _http.GetFromJsonAsync<List<TrainingOfferCard>>(qs, ct) ?? [];
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }

    public async Task<List<PassportCourseCard>> GetPassportTrainingOffersAsync(
        string? skill,
        CancellationToken ct = default)
    {
        try
        {
            var qs = "api/me/training-offers/passport";
            if (!string.IsNullOrWhiteSpace(skill))
            {
                qs += "?skill=" + Uri.EscapeDataString(skill);
            }

            return await _http.GetFromJsonAsync<List<PassportCourseCard>>(qs, ct) ?? [];
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }

    public async Task<TrainingTrackedLink> TrackTrainingOfferAsync(
        Guid offerId,
        string campaign,
        CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync(
            $"api/me/training-offers/{offerId:D}/track",
            new { campaign },
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ExtractMessage(body) ?? "Opleiding openen mislukt.");
        }

        return await response.Content.ReadFromJsonAsync<TrainingTrackedLink>(cancellationToken: ct)
               ?? new TrainingTrackedLink();
    }

    public async Task<DeepAnalysisState?> GetDeepAnalysisAsync(string kind, CancellationToken ct = default)
    {
        try
        {
            return await ReadDeepAnalysisCoreAsync(kind, ct);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return null;
        }
    }

    /// <summary>
    /// Player load. Throws when the call fails so the page can leave the skeleton
    /// and show retry. Drops a legacy question bank if the API still sends one.
    /// </summary>
    public async Task<DeepAnalysisState> GetDeepAnalysisForPlayAsync(string kind, CancellationToken ct = default)
    {
        var state = await ReadDeepAnalysisCoreAsync(kind, ct);
        if (state is null)
        {
            throw new InvalidOperationException("deep_analysis_unavailable");
        }

        return state;
    }

    private async Task<DeepAnalysisState?> ReadDeepAnalysisCoreAsync(string kind, CancellationToken ct)
    {
        using var response = await _http.GetAsync(
            $"api/me/deep-analysis?kind={Uri.EscapeDataString(kind)}",
            HttpCompletionOption.ResponseHeadersRead,
            ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        return await DeepAnalysisWireReader.ReadAsync(stream, ct);
    }

    public async Task<TestReflectionState?> GetTestReflectionAsync(string kind, string? lang, CancellationToken ct = default)
    {
        var url = $"api/me/test-reflection/{Uri.EscapeDataString(kind)}";
        if (!string.IsNullOrWhiteSpace(lang))
        {
            url += $"?lang={Uri.EscapeDataString(lang)}";
        }

        try
        {
            return await GetApiJsonAsync<TestReflectionState>(url, ct);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
        {
            return null;
        }
    }

    public async Task SaveTestReflectionFeedbackAsync(
        string kind,
        TestReflectionFeedback feedback,
        TestDepthLevel level = TestDepthLevel.Full,
        CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync(
            $"api/me/test-reflection/{Uri.EscapeDataString(kind)}/feedback",
            new { feedback = feedback.ToString(), level },
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ExtractMessage(body) ?? "Feedback opslaan mislukt.");
        }
    }

    public async Task<AssessmentAdjustmentState?> GetAssessmentAdjustmentsAsync(
        string kind,
        string variant = "quick",
        CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<AssessmentAdjustmentState>(
                $"api/assessments/{Uri.EscapeDataString(kind)}/adjustments?variant={Uri.EscapeDataString(variant)}",
                ct);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<AssessmentRetakeStartResult> StartAssessmentRetakeAsync(
        string kind,
        string variant = "quick",
        CancellationToken ct = default)
    {
        var response = await _http.PostAsync(
            $"api/assessments/{Uri.EscapeDataString(kind)}/retake?variant={Uri.EscapeDataString(variant)}",
            null,
            ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            throw new AssessmentAdjustmentLimitClientException(body);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(ExtractMessage(body) ?? "Opnieuw doen starten mislukt.");
        }

        return System.Text.Json.JsonSerializer.Deserialize<AssessmentRetakeStartResult>(
                   body,
                   CaseInsensitiveJson)
               ?? new AssessmentRetakeStartResult();
    }

    public async Task<IReadOnlyList<AssessmentHistoryItem>> GetAssessmentHistoryAsync(
        string kind,
        string variant = "quick",
        CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<List<AssessmentHistoryItem>>(
                       $"api/assessments/{Uri.EscapeDataString(kind)}/history?variant={Uri.EscapeDataString(variant)}",
                       ct)
                   ?? [];
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }

    public async Task<DeepAnalysisCheckout> StartDeepAnalysisCheckoutAsync(
        string kind,
        bool waiverAccepted,
        string? locale = null,
        CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync(
            $"api/me/deep-analysis/checkout?kind={Uri.EscapeDataString(kind)}",
            new { waiverAccepted, locale },
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            var code = ExtractCode(body);
            throw new DeepPayClientException(code ?? "error", ExtractMessage(body) ?? "Checkout starten mislukt.");
        }

        return await response.Content.ReadFromJsonAsync<DeepAnalysisCheckout>(cancellationToken: ct)
               ?? new DeepAnalysisCheckout();
    }

    public async Task<string> GetDeepAnalysisPaymentModeAsync(CancellationToken ct = default)
    {
        try
        {
            var dto = await _http.GetFromJsonAsync<DeepPayModeDto>("api/me/deep-analysis/payment-mode", ct);
            return dto?.Mode ?? "unavailable";
        }
        catch
        {
            return "unavailable";
        }
    }

    public async Task<DeepTestCheckoutStatus?> GetDeepAnalysisCheckoutStatusAsync(
        Guid checkoutId,
        CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"api/me/deep-analysis/checkout/{checkoutId:D}", ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DeepTestCheckoutStatus>(cancellationToken: ct);
    }

    public async Task<DeepTestCheckoutStatus?> GetDeepAnalysisCheckoutByPaymentIdAsync(
        string paymentId,
        CancellationToken ct = default)
    {
        var response = await _http.PostAsync(
            $"api/me/deep-analysis/checkout/{Uri.EscapeDataString(paymentId)}/complete",
            null,
            ct);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<DeepTestCheckoutStatus>(cancellationToken: ct);
    }

    public async Task StubPayDeepAnalysisCheckoutAsync(Guid checkoutId, CancellationToken ct = default)
    {
        var response = await _http.PostAsync(
            $"api/me/deep-analysis/checkout/{checkoutId:D}/stub-pay",
            null,
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new DeepPayClientException(ExtractCode(body) ?? "error", ExtractMessage(body) ?? "Stub-pay mislukt.");
        }
    }

    [Obsolete("Use StartDeepAnalysisCheckoutAsync with waiver.")]
    public Task<DeepAnalysisState> CompleteDeepAnalysisCheckoutAsync(string paymentId, CancellationToken ct = default)
        => throw new NotSupportedException("Complete checkout shim no longer unlocks; use status polling.");

    private static string? ExtractCode(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("code", out var code))
            {
                return code.GetString();
            }
        }
        catch
        {
            // ignore
        }

        return null;
    }

    private sealed record DeepPayModeDto(string Mode);

    public async Task<DeepAnalysisState> SaveDeepAnalysisAsync(
        string kind,
        IReadOnlyDictionary<int, int> answers,
        bool complete,
        CancellationToken ct = default)
    {
        var payload = new
        {
            answers = answers.ToDictionary(kv => kv.Key.ToString(), kv => kv.Value),
            complete
        };
        var response = await _http.PutAsJsonAsync(
            $"api/me/deep-analysis?kind={Uri.EscapeDataString(kind)}",
            payload,
            ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(ExtractMessage(body) ?? "Diepte-analyse opslaan mislukt.");
        }

        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        return await DeepAnalysisWireReader.ReadAsync(stream, ct) ?? new DeepAnalysisState();
    }

    public async Task<MockInterviewReply> ContinueMockInterviewAsync(
        Guid vacancyId,
        IReadOnlyList<MockInterviewChatMessage> messages,
        CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/mock-interview", new
        {
            vacancyId,
            messages = messages.Select(m => new { role = m.Role, content = m.Content })
        }, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(TryExtractMessage(body) ?? (string.IsNullOrWhiteSpace(body) ? response.ReasonPhrase : body));
        }

        return await response.Content.ReadFromJsonAsync<MockInterviewReply>(cancellationToken: ct)
               ?? throw new InvalidOperationException("Geen antwoord van de oefenchat.");
    }

    public async Task<AssistantChatReply> SendAssistantChatAsync(
        IReadOnlyList<AssistantChatMessage> messages,
        string? pagePath = null,
        string? pageContextLine = null,
        CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/assistant/chat", new
        {
            messages = messages.Select(m => new { role = m.Role, content = m.Content }),
            pagePath,
            pageContextLine
        }, ct);
        if (!response.IsSuccessStatusCode)
        {
            throw await ApiErrorException.FromResponseAsync(response, ct);
        }

        return await response.Content.ReadFromJsonAsync<AssistantChatReply>(cancellationToken: ct)
               ?? throw new InvalidOperationException("Geen antwoord van de assistant.");
    }
}
