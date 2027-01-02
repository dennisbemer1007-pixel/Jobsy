using System.Security.Claims;
using System.Text.Json;
using Jobsy.Core.Authorization;
using Jobsy.Core.Careers;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Features;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.PupilPassport;
using Jobsy.Core.Scholen.MboHbo;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Scholen;

public interface IPupilPortalService
{
    Task<IReadOnlyList<PupilSchoolOptionDto>> ListSchoolsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PupilClassOptionDto>?> ListClassesAsync(
        Guid schoolId,
        CancellationToken cancellationToken = default);

    Task<(PupilLoginResponse? Ok, PupilErrorDto? Error, int StatusCode)> LoginAsync(
        PupilLoginRequest request,
        string? clientIp,
        string? userAgent,
        CancellationToken cancellationToken = default);

    Task<(PupilProgressStateDto? Ok, PupilErrorDto? Error, int StatusCode)> GetProgressAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default);

    Task<(PupilJourneyThemeResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveJourneyThemeAsync(
        ClaimsPrincipal pupil,
        string themeKey,
        CancellationToken cancellationToken = default);

    Task<(PupilAnswerResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveAnswerAsync(
        ClaimsPrincipal pupil,
        string itemId,
        int value,
        CancellationToken cancellationToken = default);

    Task<(PupilProgressStateDto? Ok, PupilErrorDto? Error, int StatusCode)> RespondG78V3ReviewOfferAsync(
        ClaimsPrincipal pupil,
        bool accept,
        CancellationToken cancellationToken = default);

    Task<(PupilVakScoresResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveVakScoresAsync(
        ClaimsPrincipal pupil,
        PupilVakScoresRequest request,
        CancellationToken cancellationToken = default);

    Task<(PupilChipsResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveChipsAsync(
        ClaimsPrincipal pupil,
        PupilChipsRequest request,
        CancellationToken cancellationToken = default);

    Task<(PupilPuzzleResponse? Ok, PupilErrorDto? Error, int StatusCode)> SavePuzzleAsync(
        ClaimsPrincipal pupil,
        string puzzleKey,
        PupilPuzzleRequest request,
        CancellationToken cancellationToken = default);

    Task<(PupilResultPageDto? Ok, PupilErrorDto? Error, int StatusCode)> GetResultAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default);

    Task<(PupilDreamJobResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveDreamJobAsync(
        ClaimsPrincipal pupil,
        string? key,
        string? displayTitle,
        CancellationToken cancellationToken = default);

    Task<(PupilVoPassportDto? Ok, PupilErrorDto? Error, int StatusCode)> GetVoPassportAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default);

    Task<(PupilVoPassportDto? Ok, PupilErrorDto? Error, int StatusCode)> SaveVoPassportAsync(
        ClaimsPrincipal pupil,
        PupilVoPassportSaveRequest request,
        CancellationToken cancellationToken = default);

    Task<(byte[]? Bytes, string? FileName, PupilErrorDto? Error, int StatusCode)> BuildPdfAsync(
        ClaimsPrincipal pupil,
        string? displayNameOnPdf = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    Task<(PupilG78PassportWebDto? Ok, PupilErrorDto? Error, int StatusCode)> GetG78PassportWebAsync(
        ClaimsPrincipal pupil,
        string? displayNameOnPdf = null,
        string? language = null,
        CancellationToken cancellationToken = default);

    Task<(bool Ok, PupilErrorDto? Error, int StatusCode)> ClearLoginPauseAsync(
        ClaimsPrincipal staff,
        Guid classId,
        CancellationToken cancellationToken = default);

    Task<(PupilG78FeedbackFormDto? Ok, PupilErrorDto? Error, int StatusCode)> GetG78FeedbackFormAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default);

    Task<(PupilG78FeedbackSubmitResponse? Ok, PupilErrorDto? Error, int StatusCode)> SubmitG78FeedbackAsync(
        ClaimsPrincipal pupil,
        PupilG78FeedbackSubmitRequest request,
        bool explicitSkip,
        CancellationToken cancellationToken = default);

    ClaimsPrincipal CreatePrincipal(PupilLoginResponse login);
}

public sealed partial class PupilPortalService : IPupilPortalService
{
    public const string GenericCodeError = "invalid_code";
    public const string WindowClosedError = "window_closed";
    public const string LoginPausedError = "login_paused";
    public const string CooldownError = "cooldown";
    public const string SchoolInactiveError = "school_inactive";
    public const string SessionInvalidError = "session_invalid";

    private readonly JobsyDbContext _db;
    private readonly IPupilCodeService _codes;
    private readonly IPupilLoginProtection _protection;
    private readonly IPupilQuestionSetRegistry _registry;
    private readonly IPupilResultBuilder _results;
    private readonly IPupilMboHboResultBuilder _mboResults;
    private readonly ISchoolScopeService _scope;
    private readonly IMemoryCache _cache;
    private readonly IPupilStoryRenderer _story;
    private readonly IPupilReportPdfService _pdf;
    private readonly IPupilPassportPdfService _passportV2;
    private readonly PupilPassportPdfModelBuilder _passportModelBuilder;
    private readonly IPlatformFeatureService _features;
    private readonly IG78ContrastQuestionsGate _g78Contrast;
    private readonly IOccupationDayInLifeReader _occupationDays;
    private readonly TimeProvider _clock;
    private readonly ILogger<PupilPortalService> _logger;
    private readonly IPupilG78FeedbackService _g78Feedback;

    public PupilPortalService(
        JobsyDbContext db,
        IPupilCodeService codes,
        IPupilLoginProtection protection,
        IPupilQuestionSetRegistry registry,
        IPupilResultBuilder results,
        IPupilMboHboResultBuilder mboResults,
        ISchoolScopeService scope,
        IMemoryCache cache,
        IPupilStoryRenderer story,
        IPupilReportPdfService pdf,
        IPupilPassportPdfService passportV2,
        PupilPassportPdfModelBuilder passportModelBuilder,
        IPlatformFeatureService features,
        IG78ContrastQuestionsGate g78Contrast,
        IOccupationDayInLifeReader occupationDays,
        ILogger<PupilPortalService> logger,
        IPupilG78FeedbackService g78Feedback,
        TimeProvider? clock = null)
    {
        _db = db;
        _codes = codes;
        _protection = protection;
        _registry = registry;
        _results = results;
        _mboResults = mboResults;
        _scope = scope;
        _cache = cache;
        _story = story;
        _pdf = pdf;
        _passportV2 = passportV2;
        _passportModelBuilder = passportModelBuilder;
        _features = features;
        _g78Contrast = g78Contrast;
        _occupationDays = occupationDays;
        _logger = logger;
        _g78Feedback = g78Feedback;
        _clock = clock ?? TimeProvider.System;
    }
}
