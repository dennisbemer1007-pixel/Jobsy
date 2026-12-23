using System.Globalization;
using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen.Passport;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Scholen;

public interface IParentQuestionnaireService
{
    Task<(ParentQuestionnaireStatusDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetStatusAsync(
        ClaimsPrincipal parent,
        CancellationToken cancellationToken = default);

    Task<(ParentQuestionnaireQuestionDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetQuestionAsync(
        ClaimsPrincipal parent,
        string? itemId,
        string? language,
        string childDisplayName,
        CancellationToken cancellationToken = default);

    Task<(ParentQuestionnaireStatusDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> SaveAnswerAsync(
        ClaimsPrincipal parent,
        string itemId,
        int value,
        CancellationToken cancellationToken = default);

    Task<(ParentQuestionnaireComparisonDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetComparisonAsync(
        ClaimsPrincipal parent,
        string? language,
        string childDisplayName,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, ParentPassportErrorDto? Error, int StatusCode)> BuildConversationPdfAsync(
        ClaimsPrincipal parent,
        string? language,
        string childDisplayName,
        CancellationToken cancellationToken = default);

    Task ResetAsync(ClaimsPrincipal parent, CancellationToken cancellationToken = default);
}

public sealed class ParentQuestionnaireService : IParentQuestionnaireService
{
    private readonly JobsyDbContext _db;
    private readonly IParentQuestionnaireGate _gate;
    private readonly IParentConversationCardPdfService _pdf;
    private readonly TimeProvider _clock;

    public ParentQuestionnaireService(
        JobsyDbContext db,
        IParentQuestionnaireGate gate,
        IParentConversationCardPdfService pdf,
        TimeProvider? clock = null)
    {
        _db = db;
        _gate = gate;
        _pdf = pdf;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<(ParentQuestionnaireStatusDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetStatusAsync(
        ClaimsPrincipal parent,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return (null, new ParentPassportErrorDto("not_enabled", "not_enabled"), 404);
        }

        var (code, error, status) = await ResolveCodeAsync(parent, cancellationToken);
        if (code is null)
        {
            return (null, error, status);
        }

        if (!ParentQuestionnaireEligibility.ChildHasG78V3Answers(code))
        {
            return (new ParentQuestionnaireStatusDto(false, false, false, 0, null), null, 200);
        }

        var row = await LoadOrCreateRowAsync(code, cancellationToken);
        var answers = ParentQuestionnaireAnswersJson.Parse(row.AnswersJson);
        var completed = row.CompletedAtUtc is not null && ParentQuestionnaireAnswersJson.HasAllRequired(answers);
        var continueAt = completed
            ? null
            : ParentQuestionnaireCatalog.ItemIdsInOrder.FirstOrDefault(id => !answers.ContainsKey(id))
              ?? ParentQuestionnaireCatalog.ItemIdsInOrder[0];
        return (new ParentQuestionnaireStatusDto(true, true, completed, answers.Count, continueAt), null, 200);
    }

    public async Task<(ParentQuestionnaireQuestionDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetQuestionAsync(
        ClaimsPrincipal parent,
        string? itemId,
        string? language,
        string childDisplayName,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return (null, new ParentPassportErrorDto("not_enabled", "not_enabled"), 404);
        }

        var (code, error, status) = await ResolveCodeAsync(parent, cancellationToken);
        if (code is null || !ParentQuestionnaireEligibility.ChildHasG78V3Answers(code))
        {
            return (null, error ?? new ParentPassportErrorDto("invalid", "invalid"), status == 200 ? 404 : status);
        }

        string Resolve(string key) => ParentQuestionnaireUi.Get(key, language);
        var resolvedId = string.IsNullOrWhiteSpace(itemId)
            ? ParentQuestionnaireCatalog.ItemIdsInOrder[0]
            : itemId.Trim();
        if (!ParentQuestionnaireCatalog.IsCatalogItem(resolvedId))
        {
            return (null, new ParentPassportErrorDto("invalid", "invalid"), 400);
        }

        var row = await LoadOrCreateRowAsync(code, cancellationToken);
        var answers = ParentQuestionnaireAnswersJson.Parse(row.AnswersJson);
        answers.TryGetValue(resolvedId, out var current);
        var index = ParentQuestionnaireCatalog.IndexOf(resolvedId);

        var dto = new ParentQuestionnaireQuestionDto(
            resolvedId,
            index,
            ParentQuestionnaireCatalog.QuestionCount,
            Resolve(ParentQuestionnaireCatalog.SituationKey(resolvedId)),
            string.Format(Resolve("Ouder.PQ.Question.Lead"), childDisplayName),
            Resolve(ParentQuestionnaireCatalog.ParentSideKey(resolvedId, 'A')),
            Resolve(ParentQuestionnaireCatalog.ParentSideKey(resolvedId, 'B')),
            Resolve(ParentQuestionnaireCatalog.ThemeKey(resolvedId)),
            Resolve(ParentQuestionnaireCatalog.WorldLabelKey(resolvedId)),
            answers.ContainsKey(resolvedId) ? current : null,
            string.Format(Resolve("Ouder.PQ.Reassurance"), childDisplayName));

        return (dto, null, 200);
    }

    public async Task<(ParentQuestionnaireStatusDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> SaveAnswerAsync(
        ClaimsPrincipal parent,
        string itemId,
        int value,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return (null, new ParentPassportErrorDto("not_enabled", "not_enabled"), 404);
        }

        if (!ParentQuestionnaireCatalog.IsCatalogItem(itemId) || !LikertAnswerJson.IsValidAnswer(value))
        {
            return (null, new ParentPassportErrorDto("invalid", "invalid"), 400);
        }

        var (code, error, status) = await ResolveCodeAsync(parent, cancellationToken);
        if (code is null || !ParentQuestionnaireEligibility.ChildHasG78V3Answers(code))
        {
            return (null, error ?? new ParentPassportErrorDto("invalid", "invalid"), status == 200 ? 404 : status);
        }

        var row = await LoadOrCreateRowAsync(code, cancellationToken);
        var answers = ParentQuestionnaireAnswersJson.Parse(row.AnswersJson);
        answers[itemId] = value;
        row.AnswersJson = ParentQuestionnaireAnswersJson.Serialize(answers);
        row.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        row.CompletedAtUtc = ParentQuestionnaireAnswersJson.HasAllRequired(answers)
            ? row.CompletedAtUtc ?? row.UpdatedAtUtc
            : null;
        await _db.SaveChangesAsync(cancellationToken);

        var completed = row.CompletedAtUtc is not null;
        var continueAt = completed
            ? null
            : ParentQuestionnaireCatalog.ItemIdsInOrder.FirstOrDefault(id => !answers.ContainsKey(id));
        return (new ParentQuestionnaireStatusDto(true, true, completed, answers.Count, continueAt), null, 200);
    }

    public async Task<(ParentQuestionnaireComparisonDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetComparisonAsync(
        ClaimsPrincipal parent,
        string? language,
        string childDisplayName,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return (null, new ParentPassportErrorDto("not_enabled", "not_enabled"), 404);
        }

        var (code, error, status) = await ResolveCodeAsync(parent, cancellationToken);
        if (code is null || !ParentQuestionnaireEligibility.ChildHasG78V3Answers(code))
        {
            return (null, error ?? new ParentPassportErrorDto("invalid", "invalid"), status == 200 ? 404 : status);
        }

        string Resolve(string key) => ParentQuestionnaireUi.Get(key, language);
        var row = await _db.PupilParentObserverAnswers.AsNoTracking()
            .FirstOrDefaultAsync(r => r.PupilCodeId == code.Id, cancellationToken);
        if (row?.CompletedAtUtc is null)
        {
            return (null, new ParentPassportErrorDto("incomplete", "incomplete"), 400);
        }

        var subject = ParentQuestionnaireAnswersJson.Parse(code.Progress?.AnswersJson);
        var observer = ParentQuestionnaireAnswersJson.Parse(row.AnswersJson);
        var dto = ParentQuestionnaireComparisonBuilder.Build(subject, observer, Resolve, childDisplayName);
        return (dto, null, 200);
    }

    public async Task<(byte[]? Bytes, string? FileName, ParentPassportErrorDto? Error, int StatusCode)> BuildConversationPdfAsync(
        ClaimsPrincipal parent,
        string? language,
        string childDisplayName,
        CancellationToken cancellationToken = default)
    {
        var (comparison, error, status) = await GetComparisonAsync(parent, language, childDisplayName, cancellationToken);
        if (comparison is null)
        {
            return (null, null, error, status);
        }

        var bytes = _pdf.Render(comparison, childDisplayName, language ?? "nl");
        var fileName = language?.StartsWith("en", StringComparison.OrdinalIgnoreCase) == true
            ? "conversation-card.pdf"
            : "gesprekskaart.pdf";
        return (bytes, fileName, null, 200);
    }

    public async Task ResetAsync(ClaimsPrincipal parent, CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return;
        }

        var (code, _, _) = await ResolveCodeAsync(parent, cancellationToken);
        if (code is null)
        {
            return;
        }

        var row = await _db.PupilParentObserverAnswers.FirstOrDefaultAsync(r => r.PupilCodeId == code.Id, cancellationToken);
        if (row is null)
        {
            return;
        }

        row.AnswersJson = "{}";
        row.CompletedAtUtc = null;
        row.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<PupilParentObserverAnswers> LoadOrCreateRowAsync(PupilCode code, CancellationToken cancellationToken)
    {
        var row = await _db.PupilParentObserverAnswers.FirstOrDefaultAsync(r => r.PupilCodeId == code.Id, cancellationToken);
        if (row is not null)
        {
            if (row.ParentCodeVersion != code.ParentCodeVersion)
            {
                row.AnswersJson = "{}";
                row.CompletedAtUtc = null;
                row.ParentCodeVersion = code.ParentCodeVersion;
            }

            return row;
        }

        row = new PupilParentObserverAnswers
        {
            PupilCodeId = code.Id,
            ParentCodeVersion = code.ParentCodeVersion,
            AnswersJson = "{}",
            UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime
        };
        _db.PupilParentObserverAnswers.Add(row);
        await _db.SaveChangesAsync(cancellationToken);
        return row;
    }

    private async Task<(PupilCode? Code, ParentPassportErrorDto? Error, int StatusCode)> ResolveCodeAsync(
        ClaimsPrincipal parent,
        CancellationToken cancellationToken)
    {
        var codeIdClaim = parent.FindFirst(ParentPassportClaimTypes.PupilCodeId)?.Value;
        if (!Guid.TryParse(codeIdClaim, out var codeId))
        {
            return (null, new ParentPassportErrorDto("invalid", "invalid"), 401);
        }

        var code = await _db.PupilCodes
            .Include(c => c.SchoolClass)!.ThenInclude(c => c!.School)
            .Include(c => c.Progress)
            .Include(c => c.Result)
            .FirstOrDefaultAsync(c => c.Id == codeId, cancellationToken);

        if (code is null)
        {
            return (null, new ParentPassportErrorDto("invalid", "invalid"), 404);
        }

        return (code, null, 200);
    }
}
