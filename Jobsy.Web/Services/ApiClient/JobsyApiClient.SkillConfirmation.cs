using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Jobsy.Web.Services;

public sealed partial class JobsyApiClient
{
    public async Task<IReadOnlyList<SkillConfirmationSkillItem>> GetSkillConfirmationSkillsAsync(CancellationToken ct = default)
    {
        try
        {
            return await GetApiJsonAsync<List<SkillConfirmationSkillItem>>("api/me/skill-confirmation/skills", ct) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public async Task<IReadOnlyList<SkillConfirmationRequestItem>> GetSkillConfirmationRequestsAsync(CancellationToken ct = default)
    {
        try
        {
            return await GetApiJsonAsync<List<SkillConfirmationRequestItem>>("api/me/skill-confirmation/requests", ct) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public async Task<(bool Ok, string? Error)> SendSkillConfirmationRequestAsync(
        IReadOnlyList<Guid> skillIds,
        string referentName,
        string email,
        string suggestedRole,
        bool sendConsent,
        bool profileConsent,
        CancellationToken ct = default)
    {
        var response = await PostApiJsonAsync(
            "api/me/skill-confirmation/request",
            new
            {
                skillIds,
                referentName,
                email,
                suggestedRole,
                sendConsent,
                profileConsent
            },
            ct);
        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        return (false, ExtractJsonString(body, "error"));
    }

    public async Task<SkillConfirmationPublicView?> OpenSkillConfirmationPublicAsync(string token, CancellationToken ct = default)
    {
        try
        {
            return await GetApiJsonAsync<SkillConfirmationPublicView>($"api/public/skill-confirmation/{token}", ct);
        }
        catch
        {
            return null;
        }
    }

    public async Task<(bool Ok, string? Error)> SubmitSkillConfirmationPublicAsync(
        string token,
        string roleText,
        bool truthConsent,
        bool processingConsent,
        IReadOnlyList<SkillConfirmationSubmitAnswer> answers,
        CancellationToken ct = default)
    {
        var response = await PostApiJsonAsync(
            $"api/public/skill-confirmation/{token}/submit",
            new
            {
                roleText,
                truthConsent,
                processingConsent,
                answers
            },
            ct);
        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        return (false, ExtractJsonString(body, "error"));
    }

    public sealed record SkillConfirmationSkillItem(
        Guid Id,
        string Label,
        string? TestName,
        string Origin,
        bool HiddenFromEmployers,
        string? ConfirmerRole,
        string? ConfirmerName,
        DateTime? ConfirmedAtUtc,
        DateTime? ValidUntilUtc,
        string? CandidateOnlyChoice,
        Guid? LastRequestId);

    public sealed record SkillConfirmationRequestItem(
        Guid Id,
        string DisplayStatus,
        string ReferentName,
        string SuggestedRole,
        DateTime CreatedAtUtc,
        DateTime ClosesAtUtc,
        IReadOnlyList<string> SkillLabels);

    public sealed record SkillConfirmationPublicView(
        string State,
        string ReferentName,
        string CandidateName,
        string SuggestedRole,
        IReadOnlyList<SkillConfirmationPublicSkill> Skills,
        DateTime ClosesAtUtc,
        bool AlreadyAnswered);

    public sealed record SkillConfirmationPublicSkill(
        [property: JsonPropertyName("skillId")] Guid SkillId,
        string Label);

    public sealed record SkillConfirmationSubmitAnswer(Guid SkillId, string? Choice, string? Comment);
}
