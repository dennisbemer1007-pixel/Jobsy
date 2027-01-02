using System.Net;
using System.Net.Http.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Scholen.PupilPassport;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public async Task<IReadOnlyList<PupilSchoolOptionDto>> GetPupilSchoolsAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<List<PupilSchoolOptionDto>>("api/pupil/schools", ct) ?? [];

    public async Task<IReadOnlyList<PupilClassOptionDto>?> GetPupilClassesAsync(
        Guid schoolId,
        CancellationToken ct = default)
        => await GetApiJsonAsync<List<PupilClassOptionDto>>(
            $"api/pupil/schools/{schoolId:D}/classes", ct);

    public async Task<PupilProgressStateDto?> GetPupilProgressAsync(CancellationToken ct = default)
    {
        using var response = await _http.GetAsync("api/pupil/progress", ct);
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            throw new HttpRequestException("pupil session lost", null, response.StatusCode);
        }

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException(
                $"pupil progress failed: {(int)response.StatusCode} {body}",
                null,
                response.StatusCode);
        }

        try
        {
            return await ReadApiJsonAsync<PupilProgressStateDto>(response.Content, ct);
        }
        catch (Exception ex)
        {
            throw new HttpRequestException("pupil progress deserialize failed", ex);
        }
    }

    public async Task<PupilJourneyThemeResponse?> SavePupilJourneyThemeAsync(
        string themeKey,
        CancellationToken ct = default)
    {
        using var response = await PutApiJsonAsync(
            "api/pupil/progress/journey-theme",
            new PupilJourneyThemeRequest(themeKey),
            ct);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await ReadApiJsonAsync<PupilJourneyThemeResponse>(response.Content, ct);
    }

    public async Task<(PupilProgressStateDto? Ok, int StatusCode, string? ErrorBody)> RespondG78V3ReviewOfferAsync(
        bool accept,
        CancellationToken ct = default)
    {
        using var response = await PostApiJsonAsync(
            "api/pupil/progress/g78v3-review-offer",
            new PupilG78V3ReviewChoiceRequest(accept),
            ct);
        if (response.IsSuccessStatusCode)
        {
            var ok = await ReadApiJsonAsync<PupilProgressStateDto>(response.Content, ct);
            return (ok, (int)response.StatusCode, null);
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        return (null, (int)response.StatusCode, body);
    }

    public async Task<(PupilAnswerResponse? Ok, int StatusCode, string? ErrorBody)> SavePupilAnswerAsync(
        string itemId,
        int value,
        CancellationToken ct = default)
    {
        using var response = await PutApiJsonAsync(
            $"api/pupil/progress/answers/{Uri.EscapeDataString(itemId)}",
            new PupilAnswerRequest(value),
            ct);
        if (response.IsSuccessStatusCode)
        {
            var ok = await ReadApiJsonAsync<PupilAnswerResponse>(response.Content, ct);
            return (ok, (int)response.StatusCode, null);
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        return (null, (int)response.StatusCode, body);
    }

    public async Task<PupilChipsResponse?> SavePupilChipsAsync(
        PupilChipsRequest request,
        CancellationToken ct = default)
    {
        using var response = await PutApiJsonAsync("api/pupil/progress/chips", request, ct);
        if (response.IsSuccessStatusCode)
        {
            return await ReadApiJsonAsync<PupilChipsResponse>(response.Content, ct);
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        throw new HttpRequestException(body, null, response.StatusCode);
    }

    public async Task<PupilPuzzleResponse?> SavePupilPuzzleAsync(
        string puzzleKey,
        PupilPuzzleRequest request,
        CancellationToken ct = default)
    {
        using var response = await PutApiJsonAsync(
            $"api/pupil/progress/puzzles/{Uri.EscapeDataString(puzzleKey)}",
            request,
            ct);
        response.EnsureSuccessStatusCode();
        return await ReadApiJsonAsync<PupilPuzzleResponse>(response.Content, ct);
    }

    public async Task<PupilVakScoresResponse?> PutPupilVakScoresAsync(
        IReadOnlyList<PupilVakScoreInput> scores,
        CancellationToken ct = default)
    {
        using var response = await PutApiJsonAsync(
            "api/pupil/progress/vakscores",
            new PupilVakScoresRequest(scores),
            ct);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await ReadApiJsonAsync<PupilVakScoresResponse>(response.Content, ct);
    }

    public async Task<PupilResultPageDto?> GetPupilResultAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<PupilResultPageDto>("api/pupil/result", ct);

    /// <summary>Raw result response so callers can handle 409 <c>not_completed</c> / result-pending.</summary>
    public Task<HttpResponseMessage> GetPupilResultResponseAsync(CancellationToken ct = default)
        => _http.GetAsync("api/pupil/result", ct);

    public async Task<PupilDreamJobResponse?> SavePupilDreamJobAsync(string key, string? displayTitle = null, CancellationToken ct = default)
    {
        using var response = await PutApiJsonAsync("api/pupil/dreamjob", new PupilDreamJobRequest(key, displayTitle), ct);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await ReadApiJsonAsync<PupilDreamJobResponse>(response.Content, ct);
    }

    public async Task<PupilG78PassportWebDto?> GetPupilG78PassportAsync(
        string? displayName = null,
        string? language = null,
        CancellationToken ct = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(displayName))
        {
            query.Add($"naam={Uri.EscapeDataString(displayName)}");
        }

        if (!string.IsNullOrWhiteSpace(language))
        {
            query.Add($"lang={Uri.EscapeDataString(language)}");
        }

        var q = query.Count == 0
            ? "api/pupil/passport/g78"
            : $"api/pupil/passport/g78?{string.Join("&", query)}";
        using var response = await _http.GetAsync(q, ct);
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            throw new HttpRequestException("pupil session lost", null, response.StatusCode);
        }

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new HttpRequestException("pupil passport not completed", null, response.StatusCode);
        }

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await ReadApiJsonAsync<PupilG78PassportWebDto>(response.Content, ct);
    }

    public async Task<OccupationDayResponse?> GetPupilOccupationDayAsync(
        Guid escoId,
        string? language = null,
        CancellationToken ct = default)
    {
        var lang = string.IsNullOrWhiteSpace(language) ? "nl" : language.Trim();
        var response = await _http.GetAsync(
            $"api/pupil/occupation-day-in-life/{escoId:D}?lang={Uri.EscapeDataString(lang)}",
            ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            throw new HttpRequestException("pupil session lost", null, response.StatusCode);
        }

        response.EnsureSuccessStatusCode();
        return await ReadApiJsonAsync<OccupationDayResponse>(response.Content, ct);
    }

    public async Task<PupilVoPassportDto?> GetPupilVoPassportAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<PupilVoPassportDto>("api/pupil/vo-passport", ct);

    public async Task<PupilVoPassportDto?> SavePupilVoPassportAsync(
        PupilVoPassportSaveRequest request,
        CancellationToken ct = default)
    {
        using var response = await PutApiJsonAsync("api/pupil/vo-passport", request, ct);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await ReadApiJsonAsync<PupilVoPassportDto>(response.Content, ct);
    }

    /// <summary>
    /// Story PDF from the API (<c>GET /leerling/pdf</c>). The web host proxies this
    /// so the pupil link does not 404 on the web origin.
    /// </summary>
    public async Task<(byte[]? Bytes, string FileName, int StatusCode)> GetPupilStoryPdfAsync(
        string? queryString = null,
        CancellationToken ct = default)
    {
        var path = BuildPupilStoryPdfPath(queryString);
        using var response = await _http.GetAsync(path, ct);
        if (!response.IsSuccessStatusCode)
        {
            return (null, "lobsy-verhaal.pdf", (int)response.StatusCode);
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                       ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? "lobsy-verhaal.pdf";
        return (bytes, fileName, (int)response.StatusCode);
    }

    public async Task ClearTeacherLoginPauseAsync(Guid classId, CancellationToken ct = default)
    {
        using var response = await _http.PostAsync(
            $"api/teacher/classes/{classId:D}/login-pause/clear",
            null,
            ct);
        response.EnsureSuccessStatusCode();
    }

    internal static string BuildPupilStoryPdfPath(string? queryString)
    {
        var raw = queryString?.Trim();
        if (string.IsNullOrEmpty(raw))
        {
            return "leerling/pdf";
        }

        raw = raw.TrimStart('?').TrimEnd('?');
        while (raw.Contains("??", StringComparison.Ordinal))
        {
            raw = raw.Replace("??", "?", StringComparison.Ordinal);
        }

        return string.IsNullOrEmpty(raw) ? "leerling/pdf" : $"leerling/pdf?{raw}";
    }

    public async Task<PupilG78FeedbackFormDto?> GetPupilG78FeedbackFormAsync(CancellationToken ct = default)
        => await GetApiJsonAsync<PupilG78FeedbackFormDto>("api/pupil/feedback/form", ct);

    public async Task<PupilG78FeedbackSubmitResponse?> SubmitPupilG78FeedbackAsync(
        PupilG78FeedbackSubmitRequest request,
        CancellationToken ct = default)
    {
        using var response = await PostApiJsonAsync("api/pupil/feedback", request, ct);
        return response.IsSuccessStatusCode
            ? await ReadApiJsonAsync<PupilG78FeedbackSubmitResponse>(response.Content, ct)
            : null;
    }

    public async Task<PupilG78FeedbackSubmitResponse?> SkipPupilG78FeedbackAsync(CancellationToken ct = default)
    {
        using var response = await PostApiJsonAsync(
            "api/pupil/feedback/skip",
            new PupilG78FeedbackSubmitRequest(null, null, null, null, null),
            ct);
        return response.IsSuccessStatusCode
            ? await ReadApiJsonAsync<PupilG78FeedbackSubmitResponse>(response.Content, ct)
            : null;
    }

    public async Task<AdminPupilFeedbackAggregateDto?> GetAdminPupilFeedbackAsync(
        AdminPupilFeedbackQuery query,
        CancellationToken ct = default)
    {
        var q =
            $"api/admin/schools/feedback-leerlingen?period={Uri.EscapeDataString(query.Period)}&tipsPage={query.TipsPage}";
        if (query.SchoolId is Guid schoolId)
        {
            q += $"&schoolId={schoolId:D}";
        }

        if (!string.IsNullOrWhiteSpace(query.TestVersion))
        {
            q += $"&testVersion={Uri.EscapeDataString(query.TestVersion)}";
        }

        return await GetApiJsonAsync<AdminPupilFeedbackAggregateDto>(q, ct);
    }
}
