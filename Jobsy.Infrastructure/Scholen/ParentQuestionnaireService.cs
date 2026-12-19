using System.Globalization;
using System.Security.Claims;
using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.PerspectiveComparison;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.ParentQuestionnaire;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Scholen.Passport;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Scholen;

public interface IParentQuestionnaireService
{
    Task<ParentQuestionnairePortalDto?> BuildPortalStatusAsync(
        PupilCode code,
        CancellationToken cancellationToken = default);

    Task<(ParentQuestionnaireQuestionDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetQuestionAsync(
        ClaimsPrincipal parent,
        int displayNumber,
        string? language,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, ParentPassportErrorDto? Error, int StatusCode)> SaveAnswerAsync(
        ClaimsPrincipal parent,
        int displayNumber,
        int answer,
        CancellationToken cancellationToken = default);

    Task<(ParentQuestionnaireComparisonPortalDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetComparisonAsync(
        ClaimsPrincipal parent,
        string? displayName,
        string? language,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, ParentPassportErrorDto? Error, int StatusCode)> BuildConversationPdfAsync(
        ClaimsPrincipal parent,
        string? displayName,
        string? language,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, ParentPassportErrorDto? Error, int StatusCode)> RestartAsync(
        ClaimsPrincipal parent,
        CancellationToken cancellationToken = default);
}

public sealed class ParentQuestionnaireService : IParentQuestionnaireService
{
    private readonly JobsyDbContext _db;
    private readonly IParentQuestionnaireGate _gate;
    private readonly IParentPassportConversationPdfService _conversationPdf;
    private readonly TimeProvider _clock;

    public ParentQuestionnaireService(
        JobsyDbContext db,
        IParentQuestionnaireGate gate,
        IParentPassportConversationPdfService conversationPdf,
        TimeProvider? clock = null)
    {
        _db = db;
        _gate = gate;
        _conversationPdf = conversationPdf;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<ParentQuestionnairePortalDto?> BuildPortalStatusAsync(
        PupilCode code,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return null;
        }

        if (!ParentQuestionnaireEligibility.ChildHasRequiredG78V3Answers(code))
        {
            return new ParentQuestionnairePortalDto(false, false, false, false, 0);
        }

        var row = await _db.PupilParentQuestionnaires.AsNoTracking()
            .FirstOrDefaultAsync(q => q.PupilCodeId == code.Id, cancellationToken);
        var parentAnswers = ParseAnswers(row?.AnswersJson);
        var answered = CountAnswered(parentAnswers);
        var completed = row?.CompletedAtUtc is not null && answered == ParentQuestionnaireCatalog.QuestionCount;

        return new ParentQuestionnairePortalDto(
            FeatureEnabled: true,
            Eligible: true,
            Completed: completed,
            CanStart: true,
            AnsweredCount: answered);
    }

    public async Task<(ParentQuestionnaireQuestionDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetQuestionAsync(
        ClaimsPrincipal parent,
        int displayNumber,
        string? language,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return (null, NotEnabled(), 404);
        }

        var (code, err, status) = await ResolveTrackedCodeAsync(parent, cancellationToken);
        if (code is null)
        {
            return (null, err, status);
        }

        if (!ParentQuestionnaireEligibility.ChildHasRequiredG78V3Answers(code))
        {
            return (null, NotEnabled(), 404);
        }

        if (displayNumber is < 1 or > ParentQuestionnaireCatalog.QuestionCount)
        {
            return (null, Invalid(), 400);
        }

        var def = ParentQuestionnaireCatalog.All[displayNumber - 1];
        var row = await EnsureQuestionnaireRowAsync(code.Id, cancellationToken);
        var answers = ParseAnswers(row.AnswersJson);
        answers.TryGetValue(def.ItemId, out var current);

        var scale = ParentQuestionnaireScaleLabels.ScaleKeys
            .Select(t => new ParentQuestionnaireScaleOptionDto(t.Value, ScaleLabel(t.Key, language)))
            .ToList();

        var prompt = PupilVerhaalLocalized.IsEnglish(language)
            ? $"What do you think fits {DisplayNameHint(language)} best?"
            : $"Wat past volgens jou het best bij {DisplayNameHint(language)}?";

        return (new ParentQuestionnaireQuestionDto(
            def.ItemId,
            displayNumber,
            ParentQuestionnaireCatalog.QuestionCount,
            def.ThemeBadge,
            FormatSituation(def.SituationPrompt, language),
            prompt,
            def.ChildOptionA,
            def.ChildOptionB,
            def.ParentOptionA,
            def.ParentOptionB,
            scale,
            answers.ContainsKey(def.ItemId) ? current : null,
            displayNumber > 1,
            displayNumber < ParentQuestionnaireCatalog.QuestionCount), null, 200);
    }

    public async Task<(bool Ok, ParentPassportErrorDto? Error, int StatusCode)> SaveAnswerAsync(
        ClaimsPrincipal parent,
        int displayNumber,
        int answer,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return (false, NotEnabled(), 404);
        }

        if (!BipolarContrastAnswers.IsValid(answer))
        {
            return (false, Invalid(), 400);
        }

        var (code, err, status) = await ResolveTrackedCodeAsync(parent, cancellationToken);
        if (code is null)
        {
            return (false, err, status);
        }

        if (!ParentQuestionnaireEligibility.ChildHasRequiredG78V3Answers(code))
        {
            return (false, NotEnabled(), 404);
        }

        if (displayNumber is < 1 or > ParentQuestionnaireCatalog.QuestionCount)
        {
            return (false, Invalid(), 400);
        }

        var def = ParentQuestionnaireCatalog.All[displayNumber - 1];
        var row = await EnsureQuestionnaireRowAsync(code.Id, cancellationToken);
        var answers = ParseAnswers(row.AnswersJson);
        answers[def.ItemId] = answer;
        row.AnswersJson = LikertAnswerJson.Serialize(answers, maxQuestionId: 10_000);
        row.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        if (CountAnswered(answers) == ParentQuestionnaireCatalog.QuestionCount)
        {
            row.CompletedAtUtc ??= row.UpdatedAtUtc;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return (true, null, 200);
    }

    public async Task<(ParentQuestionnaireComparisonPortalDto? Ok, ParentPassportErrorDto? Error, int StatusCode)> GetComparisonAsync(
        ClaimsPrincipal parent,
        string? displayName,
        string? language,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return (null, NotEnabled(), 404);
        }

        var (code, err, status) = await ResolveCodeAsync(parent, cancellationToken);
        if (code is null)
        {
            return (null, err, status);
        }

        var built = await TryBuildComparisonAsync(code, displayName, language, cancellationToken);
        return built is null
            ? (null, NotEnabled(), 404)
            : (built, null, 200);
    }

    public async Task<(byte[]? Bytes, string? FileName, ParentPassportErrorDto? Error, int StatusCode)> BuildConversationPdfAsync(
        ClaimsPrincipal parent,
        string? displayName,
        string? language,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return (null, null, NotEnabled(), 404);
        }

        var (code, err, status) = await ResolveCodeAsync(parent, cancellationToken);
        if (code is null)
        {
            return (null, null, err, status);
        }

        var comparison = await TryBuildComparisonAsync(code, displayName, language, cancellationToken);
        if (comparison is null)
        {
            return (null, null, NotEnabled(), 404);
        }

        var bytes = _conversationPdf.Render(comparison, code, displayName, language);
        var fileName = PupilVerhaalLocalized.IsEnglish(language)
            ? "lobsy-conversation-card.pdf"
            : "lobsy-gesprekskaart.pdf";
        return (bytes, fileName, null, 200);
    }

    public async Task<(bool Ok, ParentPassportErrorDto? Error, int StatusCode)> RestartAsync(
        ClaimsPrincipal parent,
        CancellationToken cancellationToken = default)
    {
        if (!await _gate.IsEnabledAsync(cancellationToken))
        {
            return (false, NotEnabled(), 404);
        }

        var (code, err, status) = await ResolveTrackedCodeAsync(parent, cancellationToken);
        if (code is null)
        {
            return (false, err, status);
        }

        if (!ParentQuestionnaireEligibility.ChildHasRequiredG78V3Answers(code))
        {
            return (false, NotEnabled(), 404);
        }

        var row = await _db.PupilParentQuestionnaires
            .FirstOrDefaultAsync(q => q.PupilCodeId == code.Id, cancellationToken);
        var now = _clock.GetUtcNow().UtcDateTime;
        if (row is null)
        {
            _db.PupilParentQuestionnaires.Add(new PupilParentQuestionnaire
            {
                PupilCodeId = code.Id,
                AnswersJson = "{}",
                StartedAtUtc = now,
                UpdatedAtUtc = now,
                Attempt = 1,
            });
        }
        else
        {
            row.AnswersJson = "{}";
            row.CompletedAtUtc = null;
            row.UpdatedAtUtc = now;
            row.Attempt += 1;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return (true, null, 200);
    }

    private async Task<ParentQuestionnaireComparisonPortalDto?> TryBuildComparisonAsync(
        PupilCode code,
        string? displayName,
        string? language,
        CancellationToken cancellationToken)
    {
        if (!ParentQuestionnaireEligibility.ChildHasRequiredG78V3Answers(code))
        {
            return null;
        }

        var row = await _db.PupilParentQuestionnaires.AsNoTracking()
            .FirstOrDefaultAsync(q => q.PupilCodeId == code.Id, cancellationToken);
        if (row?.CompletedAtUtc is null)
        {
            return null;
        }

        var childAnswers = LikertAnswerJson.Parse(code.Progress!.AnswersJson, 10_000);
        var parentAnswers = ParseAnswers(row.AnswersJson);
        if (CountAnswered(parentAnswers) != ParentQuestionnaireCatalog.QuestionCount)
        {
            return null;
        }

        var name = NormalizeDisplayName(displayName, language);
        var core = ParentQuestionnaireComparisonBuilder.Build(childAnswers, parentAnswers, name);
        return MapComparison(core, language, name);
    }

    private static ParentQuestionnaireComparisonPortalDto MapComparison(
        PerspectiveComparisonResult core,
        string? language,
        string name)
    {
        var diffCount = core.DifferenceCount;
        var en = PupilVerhaalLocalized.IsEnglish(language);
        var headline = en
            ? $"You know {name} well — and there are {diffCount} nice conversation topics"
            : $"Je kent {name} goed — en er zijn {diffCount} mooie gesprekspunten";
        var lead = en
            ? $"Of the {core.TotalItems} questions, you agreed on {core.AgreementCount} and looked at {diffCount} differently. Differences are not wrong — they are fun to talk about."
            : $"Van de {core.TotalItems} vragen dachten jullie bij {core.AgreementCount} hetzelfde en bij {diffCount} net anders. Dat is geen probleem — juist leuk om over te praten.";

        var agreements = core.Agreements.Select(a =>
        {
            var def = ParentQuestionnaireCatalog.Find(a.ItemId)!;
            var section = def.ThemeBadge.Split('·')[0].Trim();
            return new ParentQuestionnaireAgreementCardDto(
                def.DisplayNumber,
                en ? $"Question {def.DisplayNumber} · {section}" : $"Vraag {def.DisplayNumber} · {section}",
                a.Headline,
                a.Summary);
        }).ToList();

        var differences = core.Differences.Select(d => new ParentQuestionnaireDifferenceCardDto(
            d.DisplayOrder,
            en ? $"{d.DisplayOrder}. {d.Headline}" : $"{d.DisplayOrder}. {d.Headline}",
            en ? "What your child chose" : "Wat je kind koos",
            d.SubjectQuote,
            en ? "What you chose" : "Wat jij koos",
            d.ObserverQuote,
            d.WarmNote)).ToList();

        var talks = core.ConversationStarters
            .Select(c => new ParentQuestionnaireTalkCardDto(c.Category, c.Question))
            .ToList();

        return new ParentQuestionnaireComparisonPortalDto(
            true,
            core.TotalItems,
            core.AgreementCount,
            diffCount,
            headline,
            lead,
            agreements,
            differences,
            talks);
    }

    private async Task<PupilParentQuestionnaire> EnsureQuestionnaireRowAsync(Guid codeId, CancellationToken ct)
    {
        var row = await _db.PupilParentQuestionnaires.FirstOrDefaultAsync(q => q.PupilCodeId == codeId, ct);
        if (row is not null)
        {
            return row;
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        row = new PupilParentQuestionnaire
        {
            PupilCodeId = codeId,
            AnswersJson = "{}",
            StartedAtUtc = now,
            UpdatedAtUtc = now,
            Attempt = 1,
        };
        _db.PupilParentQuestionnaires.Add(row);
        await _db.SaveChangesAsync(ct);
        return row;
    }

    private static Dictionary<int, int> ParseAnswers(string? json)
        => LikertAnswerJson.Parse(json, maxQuestionId: 10_000);

    private static int CountAnswered(IReadOnlyDictionary<int, int> answers)
    {
        var n = 0;
        foreach (var id in ParentQuestionnaireCatalog.ItemIds)
        {
            if (answers.TryGetValue(id, out var v) && BipolarContrastAnswers.IsValid(v))
            {
                n++;
            }
        }

        return n;
    }

    private async Task<(PupilCode? Code, ParentPassportErrorDto? Error, int StatusCode)> ResolveCodeAsync(
        ClaimsPrincipal parent,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(parent.FindFirst(ParentPassportClaimTypes.PupilCodeId)?.Value, out var codeId))
        {
            return (null, Invalid(), 404);
        }

        var code = await _db.PupilCodes.AsNoTracking()
            .Include(c => c.Result)
            .Include(c => c.Progress)
            .Include(c => c.SchoolClass)!.ThenInclude(c => c!.School)
            .FirstOrDefaultAsync(c => c.Id == codeId, cancellationToken);

        return IsParentSessionValid(parent, code)
            ? (code, null, 200)
            : (null, Invalid(), 404);
    }

    private async Task<(PupilCode? Code, ParentPassportErrorDto? Error, int StatusCode)> ResolveTrackedCodeAsync(
        ClaimsPrincipal parent,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(parent.FindFirst(ParentPassportClaimTypes.PupilCodeId)?.Value, out var codeId))
        {
            return (null, Invalid(), 404);
        }

        var code = await _db.PupilCodes
            .Include(c => c.Result)
            .Include(c => c.Progress)
            .Include(c => c.SchoolClass)!.ThenInclude(c => c!.School)
            .FirstOrDefaultAsync(c => c.Id == codeId, cancellationToken);

        return IsParentSessionValid(parent, code)
            ? (code, null, 200)
            : (null, Invalid(), 404);
    }

    private bool IsParentSessionValid(ClaimsPrincipal parent, PupilCode? code)
    {
        if (code?.SchoolClass?.School is null
            || !code.SchoolClass.School.IsActive
            || code.Status != PupilCodeStatus.Completed
            || code.Result is null)
        {
            return false;
        }

        if (!long.TryParse(parent.FindFirst(ParentPassportClaimTypes.AccessExpiresUtc)?.Value, out var expiresUnix)
            || !int.TryParse(parent.FindFirst(ParentPassportClaimTypes.ParentCodeVersion)?.Value, out var version))
        {
            return false;
        }

        if (_clock.GetUtcNow() >= DateTimeOffset.FromUnixTimeSeconds(expiresUnix)
            || code.ParentCodeVersion != version)
        {
            return false;
        }

        return true;
    }

    private static string ScaleLabel(string key, string? language)
        => PupilLeerlingScholenStrings.TryGet(key, language ?? "nl", out var label)
            ? label
            : ParentQuestionnaireScaleLabels.LabelNl(int.Parse(key[^1].ToString(), CultureInfo.InvariantCulture));

    private static string FormatSituation(string prompt, string? language)
    {
        if (PupilVerhaalLocalized.IsEnglish(language))
        {
            return prompt.StartsWith("Stel je voor:", StringComparison.Ordinal)
                ? "Imagine: " + prompt["Stel je voor:".Length..].Trim()
                : prompt;
        }

        return prompt.StartsWith("Stel je voor:", StringComparison.Ordinal)
            ? prompt
            : "Stel je voor: " + prompt;
    }

    private static string DisplayNameHint(string? language)
        => PupilVerhaalLocalized.IsEnglish(language) ? "your child" : "je kind";

    private static string NormalizeDisplayName(string? displayName, string? language)
    {
        if (!string.IsNullOrWhiteSpace(displayName))
        {
            return displayName.Trim();
        }

        return PupilVerhaalLocalized.IsEnglish(language) ? "your child" : "je kind";
    }

    private static ParentPassportErrorDto NotEnabled() => new("not_enabled", "not_enabled");
    private static ParentPassportErrorDto Invalid() => new("invalid", "invalid");
}
