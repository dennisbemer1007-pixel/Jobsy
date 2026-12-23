using System.Security.Claims;
using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Scholen;

/// <summary>
/// Questions for the parent about the child, and the comparison with what the child said. Every method returns null when
/// the feature is off or the parent session is no longer valid.
/// </summary>
public interface IParentQuestionnaireService
{
    Task<ParentQuestionnaireStatusDto?> GetStatusAsync(ClaimsPrincipal parent, CancellationToken cancellationToken = default);

    Task<ParentQuestionnaireQuestionDto?> GetQuestionAsync(
        ClaimsPrincipal parent,
        int number,
        string? language,
        CancellationToken cancellationToken = default);

    Task<ParentQuestionnaireStatusDto?> SaveAnswerAsync(
        ClaimsPrincipal parent,
        int number,
        int value,
        CancellationToken cancellationToken = default);

    /// <summary>Null too when the parent has not answered every question yet.</summary>
    Task<ParentQuestionnaireComparisonDto?> GetComparisonAsync(
        ClaimsPrincipal parent,
        string? language,
        CancellationToken cancellationToken = default);

    /// <summary>For the parent's own PDFs. <paramref name="code"/> must come from a checked parent session.</summary>
    Task<ParentQuestionnaireComparisonDto?> FindComparisonAsync(
        PupilCode code,
        string? language,
        CancellationToken cancellationToken = default);

    Task<bool> EraseAsync(ClaimsPrincipal parent, CancellationToken cancellationToken = default);
}

public sealed class ParentQuestionnaireService : IParentQuestionnaireService
{
    private readonly JobsyDbContext _db;
    private readonly IPlatformFeatureService _features;
    private readonly TimeProvider _clock;

    public ParentQuestionnaireService(JobsyDbContext db, IPlatformFeatureService features, TimeProvider? clock = null)
    {
        _db = db;
        _features = features;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<ParentQuestionnaireStatusDto?> GetStatusAsync(
        ClaimsPrincipal parent,
        CancellationToken cancellationToken = default)
    {
        if (await FindCodeAsync(parent, cancellationToken) is not { } code)
        {
            return null;
        }

        return FormFor(code) is { } form
            ? Status(form, form.ParseAnswers((await FindRowAsync(code, cancellationToken))?.AnswersJson))
            : new ParentQuestionnaireStatusDto(Available: false, 0, 0, null);
    }

    public async Task<ParentQuestionnaireQuestionDto?> GetQuestionAsync(
        ClaimsPrincipal parent,
        int number,
        string? language,
        CancellationToken cancellationToken = default)
    {
        if (await FindCodeAsync(parent, cancellationToken) is not { } code
            || FormFor(code) is not { } form
            || QuestionAt(form, number) is not { } question)
        {
            return null;
        }

        var answers = form.ParseAnswers((await FindRowAsync(code, cancellationToken))?.AnswersJson);
        var text = question.Text(language);
        return new ParentQuestionnaireQuestionDto(
            number,
            form.Questions.Count,
            ParentQuestionnaireUi.Get($"Ouder.PQ.Theme.{question.Theme}", language),
            ParentQuestionnaireUi.Get($"Ouder.PQ.Lead.{question.Scale}", language),
            text.Question,
            text.StatementA,
            text.StatementB,
            Enumerable.Range(1, 5).Select(v => ParentQuestionnaireUi.Get($"Ouder.PQ.Answer.{question.Scale}.{v}", language)).ToList(),
            answers.TryGetValue(question.Id, out var current) ? current : null);
    }

    public async Task<ParentQuestionnaireStatusDto?> SaveAnswerAsync(
        ClaimsPrincipal parent,
        int number,
        int value,
        CancellationToken cancellationToken = default)
    {
        if (!LikertAnswerJson.IsValidAnswer(value)
            || await FindCodeAsync(parent, cancellationToken) is not { } code
            || FormFor(code) is not { } form
            || QuestionAt(form, number) is not { } question)
        {
            return null;
        }

        var row = await _db.PupilParentObserverAnswers.FirstOrDefaultAsync(r => r.PupilCodeId == code.Id, cancellationToken);
        if (row is null)
        {
            row = new PupilParentObserverAnswers { PupilCodeId = code.Id };
            _db.PupilParentObserverAnswers.Add(row);
        }

        var answers = form.ParseAnswers(IsCurrent(row, code) ? row.AnswersJson : null);
        answers[question.Id] = value;
        row.AnswersJson = JsonSerializer.Serialize(answers);
        row.ParentCodeVersion = code.ParentCodeVersion;
        row.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        await _db.SaveChangesAsync(cancellationToken);
        return Status(form, answers);
    }

    public async Task<ParentQuestionnaireComparisonDto?> GetComparisonAsync(
        ClaimsPrincipal parent,
        string? language,
        CancellationToken cancellationToken = default)
        => await FindCodeAsync(parent, cancellationToken) is { } code
            ? await BuildComparisonAsync(code, language, cancellationToken)
            : null;

    public async Task<ParentQuestionnaireComparisonDto?> FindComparisonAsync(
        PupilCode code,
        string? language,
        CancellationToken cancellationToken = default)
        => await IsEnabledAsync(cancellationToken) ? await BuildComparisonAsync(code, language, cancellationToken) : null;

    public async Task<bool> EraseAsync(ClaimsPrincipal parent, CancellationToken cancellationToken = default)
    {
        if (await FindCodeAsync(parent, cancellationToken) is not { } code)
        {
            return false;
        }

        await RemoveAnswersAsync(_db, code.Id, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>Marks the parent's answers for removal; the caller saves, together with its own change.</summary>
    internal static async Task RemoveAnswersAsync(JobsyDbContext db, Guid pupilCodeId, CancellationToken cancellationToken)
        => db.PupilParentObserverAnswers.RemoveRange(
            await db.PupilParentObserverAnswers.Where(r => r.PupilCodeId == pupilCodeId).ToListAsync(cancellationToken));

    private async Task<PupilCode?> FindCodeAsync(ClaimsPrincipal parent, CancellationToken cancellationToken)
        => await IsEnabledAsync(cancellationToken)
            ? await ParentPassportService.FindOpenCodeAsync(_db, _clock, parent, cancellationToken)
            : null;

    private async Task<bool> IsEnabledAsync(CancellationToken cancellationToken)
        => await _features.GetAsync(cancellationToken) is { ParentQuestionnaireEnabled: true, PupilPassportV2Enabled: true };

    private async Task<ParentQuestionnaireComparisonDto?> BuildComparisonAsync(
        PupilCode code,
        string? language,
        CancellationToken cancellationToken)
    {
        if (ParentQuestionnaireForm.For(code) is not { } form
            || ParentQuestionnaireChildAnswers.Read(form, code) is not { } child)
        {
            return null;
        }

        var parent = form.ParseAnswers((await FindRowAsync(code, cancellationToken))?.AnswersJson);
        return form.IsComplete(parent)
            ? ParentQuestionnaireComparisonBuilder.Build(form, child, parent, language)
            : null;
    }

    private async Task<PupilParentObserverAnswers?> FindRowAsync(PupilCode code, CancellationToken cancellationToken)
        => await _db.PupilParentObserverAnswers.AsNoTracking()
                .FirstOrDefaultAsync(r => r.PupilCodeId == code.Id, cancellationToken) is { } row && IsCurrent(row, code)
            ? row
            : null;

    private static bool IsCurrent(PupilParentObserverAnswers row, PupilCode code)
        => row.ParentCodeVersion == code.ParentCodeVersion;

    /// <summary>No questions when the comparison could not be complete afterwards.</summary>
    private static ParentQuestionnaireForm? FormFor(PupilCode code)
        => ParentQuestionnaireForm.For(code) is { } form && ParentQuestionnaireChildAnswers.Read(form, code) is not null
            ? form
            : null;

    private static ParentQuestion? QuestionAt(ParentQuestionnaireForm form, int number)
        => form.Questions.ElementAtOrDefault(number - 1);

    private static ParentQuestionnaireStatusDto Status(ParentQuestionnaireForm form, IReadOnlyDictionary<string, int> answers)
    {
        var next = form.Questions.Select((q, i) => (q.Id, Number: i + 1)).FirstOrDefault(q => !answers.ContainsKey(q.Id));
        return new ParentQuestionnaireStatusDto(true, form.Questions.Count, answers.Count, next.Number == 0 ? null : next.Number);
    }
}
