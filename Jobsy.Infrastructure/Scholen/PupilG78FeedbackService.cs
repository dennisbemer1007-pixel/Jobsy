using System.Globalization;
using System.Text.Json;
using Jobsy.Core.Contracts.Scholen;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.QuestionSets;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Scholen;

public interface IPupilG78FeedbackService
{
    Task<(PupilG78FeedbackFormDto? Ok, PupilErrorDto? Error, int StatusCode)> GetFormAsync(
        PupilCode code,
        SchoolClass schoolClass,
        PupilQuestionSetDef def,
        CancellationToken cancellationToken = default);

    Task<(PupilG78FeedbackSubmitResponse? Ok, PupilErrorDto? Error, int StatusCode)> SubmitOrSkipAsync(
        PupilCode code,
        SchoolClass schoolClass,
        PupilQuestionSetDef def,
        PupilG78FeedbackSubmitRequest request,
        bool explicitSkip,
        CancellationToken cancellationToken = default);

    Task<AdminPupilFeedbackAggregateDto> GetAdminAggregateAsync(
        AdminPupilFeedbackQuery query,
        CancellationToken cancellationToken = default);
}

public sealed class PupilG78FeedbackService : IPupilG78FeedbackService
{
    private readonly JobsyDbContext _db;
    private readonly TimeProvider _clock;
    private static readonly TimeZoneInfo Amsterdam =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Amsterdam");

    public PupilG78FeedbackService(JobsyDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public Task<(PupilG78FeedbackFormDto? Ok, PupilErrorDto? Error, int StatusCode)> GetFormAsync(
        PupilCode code,
        SchoolClass schoolClass,
        PupilQuestionSetDef def,
        CancellationToken cancellationToken = default)
    {
        if (!PupilG78FeedbackEligibility.CanAccessFeedbackForm(def, code, code.FeedbackGegeven))
        {
            return Task.FromResult<(PupilG78FeedbackFormDto?, PupilErrorDto?, int)>(
                (null, new PupilErrorDto("forbidden", "Geen toegang."), 403));
        }

        var answers = ParseAnswers(code.Progress?.AnswersJson);
        var partKeys = PupilG78FeedbackEligibility.CompletedPartKeys(def, code, answers);
        var themeKey = PupilJourneyTheme.NormalizeOrDefault(code.Progress?.JourneyThemeKey);
        var parts = partKeys.Select(k => BuildPartDto(k, themeKey)).ToList();

        return Task.FromResult<(PupilG78FeedbackFormDto?, PupilErrorDto?, int)>(
            (new PupilG78FeedbackFormDto(true, code.FeedbackGegeven, parts, themeKey), null, 200));
    }

    public async Task<(PupilG78FeedbackSubmitResponse? Ok, PupilErrorDto? Error, int StatusCode)> SubmitOrSkipAsync(
        PupilCode code,
        SchoolClass schoolClass,
        PupilQuestionSetDef def,
        PupilG78FeedbackSubmitRequest request,
        bool explicitSkip,
        CancellationToken cancellationToken = default)
    {
        if (code.FeedbackGegeven)
        {
            return (new PupilG78FeedbackSubmitResponse(true, false), null, 200);
        }

        if (!PupilG78FeedbackEligibility.CanAccessFeedbackForm(def, code, feedbackGegeven: false))
        {
            return (null, new PupilErrorDto("forbidden", "Geen toegang."), 403);
        }

        var saveFeedback = !explicitSkip && !IsEmptySubmission(request);
        string? validationError = null;
        if (saveFeedback && !ValidateSubmission(request, out validationError))
        {
            return (null, new PupilErrorDto("invalid", validationError ?? "Ongeldige invoer."), 400);
        }

        await using var tx = _db.Database.IsRelational()
            ? await _db.Database.BeginTransactionAsync(cancellationToken)
            : null;
        var updated = 0;
        if (_db.Database.IsRelational())
        {
            updated = await _db.PupilCodes
                .Where(p => p.Id == code.Id && !p.FeedbackGegeven)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(p => p.FeedbackGegeven, true),
                    cancellationToken);
        }
        else
        {
            var tracked = await _db.PupilCodes.FirstAsync(p => p.Id == code.Id, cancellationToken);
            if (!tracked.FeedbackGegeven)
            {
                tracked.FeedbackGegeven = true;
                updated = 1;
            }
        }

        if (updated == 0)
        {
            if (tx is not null)
            {
                await tx.RollbackAsync(cancellationToken);
            }

            return (new PupilG78FeedbackSubmitResponse(true, false), null, 200);
        }

        if (saveFeedback)
        {
            var (isoYear, isoWeek) = CurrentIsoWeekAmsterdam();
            var schoolId = schoolClass.SchoolId;
            var testVersion = code.Result!.ScoringVersion;
            var feedbackId = Guid.NewGuid();
            var row = new AnonymousPupilFeedback
            {
                Id = feedbackId,
                TestVersion = testVersion,
                SchoolId = schoolId,
                IsoYear = isoYear,
                IsoWeek = isoWeek,
                OverallFun = request.OverallFun,
                Length = request.Length,
                Recognition = request.Recognition,
            };

            var allowed = PupilG78FeedbackEligibility.CompletedPartKeys(
                def,
                code,
                ParseAnswers(code.Progress?.AnswersJson));

            foreach (var part in request.Parts ?? [])
            {
                if (!allowed.Contains(part.PartKey, StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (part.Fun is null && !part.Difficult)
                {
                    continue;
                }

                if (part.Fun is not null && !PupilG78FeedbackConstants.IsValidPartFun(part.Fun))
                {
                    if (tx is not null)
                    {
                        await tx.RollbackAsync(cancellationToken);
                    }

                    return (null, new PupilErrorDto("invalid", "Ongeldig antwoord."), 400);
                }

                row.Parts.Add(new AnonymousPupilFeedbackPart
                {
                    FeedbackId = feedbackId,
                    PartKey = part.PartKey.ToLowerInvariant(),
                    Fun = part.Fun,
                    Difficult = part.Difficult,
                });
            }

            _db.AnonymousPupilFeedbacks.Add(row);

            var tip = NormalizeTip(request.Tip);
            if (tip is not null)
            {
                _db.AnonymousPupilFeedbackTips.Add(new AnonymousPupilFeedbackTip
                {
                    Id = Guid.NewGuid(),
                    TestVersion = testVersion,
                    SchoolId = schoolId,
                    IsoYear = isoYear,
                    IsoWeek = isoWeek,
                    Text = tip,
                });
            }
        }

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            if (tx is not null)
            {
                await tx.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            if (tx is not null)
            {
                await tx.RollbackAsync(cancellationToken);
            }

            return (null, new PupilErrorDto("save_failed", "Dat lukte niet. Probeer het nog een keer of kies Overslaan."), 500);
        }

        code.FeedbackGegeven = true;
        return (new PupilG78FeedbackSubmitResponse(true, saveFeedback), null, 200);
    }

    public async Task<AdminPupilFeedbackAggregateDto> GetAdminAggregateAsync(
        AdminPupilFeedbackQuery query,
        CancellationToken cancellationToken = default)
    {
        var (minYear, minWeek) = PeriodCutoff(query.Period);
        var feedbackQuery = _db.AnonymousPupilFeedbacks.AsNoTracking();
        var tipQuery = _db.AnonymousPupilFeedbackTips.AsNoTracking();

        if (query.SchoolId is Guid schoolId)
        {
            feedbackQuery = feedbackQuery.Where(f => f.SchoolId == schoolId);
            tipQuery = tipQuery.Where(t => t.SchoolId == schoolId);
        }

        if (!string.IsNullOrWhiteSpace(query.TestVersion))
        {
            var ver = query.TestVersion.Trim();
            feedbackQuery = feedbackQuery.Where(f => f.TestVersion == ver);
            tipQuery = tipQuery.Where(t => t.TestVersion == ver);
        }

        if (minYear is not null)
        {
            feedbackQuery = feedbackQuery.Where(f =>
                f.IsoYear > minYear.Value || (f.IsoYear == minYear && f.IsoWeek >= minWeek!.Value));
            tipQuery = tipQuery.Where(t =>
                t.IsoYear > minYear.Value || (t.IsoYear == minYear && t.IsoWeek >= minWeek!.Value));
        }

        var count = await feedbackQuery.CountAsync(cancellationToken);
        if (count < PupilG78FeedbackConstants.MinAdminAggregateCount)
        {
            var emptyMsg = count == 0
                ? "Er is nog geen feedback voor deze keuze."
                : "Er zijn nog te weinig antwoorden om te tonen.";
            return new AdminPupilFeedbackAggregateDto(
                count,
                false,
                emptyMsg,
                [],
                new Dictionary<string, int>(),
                new Dictionary<string, int>(),
                new Dictionary<string, int>(),
                [],
                query.TipsPage,
                0,
                0,
                null);
        }

        var feedbackRows = await feedbackQuery.ToListAsync(cancellationToken);
        var feedbackIds = feedbackRows.Select(f => f.Id).ToList();
        var parts = feedbackIds.Count == 0
            ? []
            : await _db.AnonymousPupilFeedbackParts.AsNoTracking()
                .Where(p => feedbackIds.Contains(p.FeedbackId))
                .ToListAsync(cancellationToken);

        var partAgg = BuildPartAggregates(parts);

        var overall = CountLabeled(feedbackRows, PupilG78FeedbackConstants.OverallFunAdminLabelsInOrder, f => PupilG78FeedbackConstants.OverallFunAdminLabel(f.OverallFun));
        var length = CountLabeled(feedbackRows, PupilG78FeedbackConstants.LengthAdminLabelsInOrder, f => PupilG78FeedbackConstants.LengthAdminLabel(f.Length));
        var recognition = CountLabeled(feedbackRows, PupilG78FeedbackConstants.RecognitionAdminLabelsInOrder, f => PupilG78FeedbackConstants.RecognitionAdminLabel(f.Recognition));

        const int tipsPerPage = 20;
        var tipsTotal = await tipQuery.CountAsync(cancellationToken);
        var tipsPages = Math.Max(1, (int)Math.Ceiling(tipsTotal / (double)tipsPerPage));
        var page = Math.Clamp(query.TipsPage, 1, tipsPages);
        var allTipTexts = await tipQuery.Select(t => t.Text).ToListAsync(cancellationToken);
        var tips = allTipTexts
            .OrderBy(_ => Random.Shared.Next())
            .Skip((page - 1) * tipsPerPage)
            .Take(tipsPerPage)
            .ToList();

        var maxDifficult = partAgg.Count > 0 ? partAgg.Max(p => p.CountDifficult) : 0;
        partAgg = partAgg.Select(p => p with
        {
            HighlightDifficult = maxDifficult > 0 && p.CountDifficult == maxDifficult,
        }).ToList();

        var focusParts = partAgg.Where(p => p.HighlightDifficult).ToList();
        var focusNote = focusParts.Count > 0
            ? "Bekijk eerst: " + string.Join(", ", focusParts.Select(p =>
                string.IsNullOrWhiteSpace(p.Subtitle) ? p.Title : $"{p.Title} — {p.Subtitle}")) + "."
            : null;

        return new AdminPupilFeedbackAggregateDto(
            count,
            true,
            "",
            partAgg,
            overall,
            length,
            recognition,
            tips,
            page,
            tipsPages,
            tipsTotal,
            focusNote);
    }

    private static List<AdminPupilFeedbackPartAggregateDto> BuildPartAggregates(List<AnonymousPupilFeedbackPart> parts)
    {
        var groups = parts.GroupBy(p => p.PartKey.ToLowerInvariant(), StringComparer.OrdinalIgnoreCase);
        var list = new List<AdminPupilFeedbackPartAggregateDto>();
        foreach (var key in PupilG78FeedbackConstants.PartKeysInOrder)
        {
            var g = groups.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.OrdinalIgnoreCase));
            var rows = g?.ToList() ?? [];
            var leuk = 0;
            var oke = 0;
            var niet = 0;
            var diff = 0;
            var funFilled = 0;
            foreach (var row in rows)
            {
                if (row.Difficult)
                {
                    diff++;
                }

                if (row.Fun is null)
                {
                    continue;
                }

                funFilled++;
                switch (row.Fun)
                {
                    case PupilG78FeedbackConstants.FunLeuk:
                        leuk++;
                        break;
                    case PupilG78FeedbackConstants.FunOke:
                        oke++;
                        break;
                    case PupilG78FeedbackConstants.FunNietLeuk:
                        niet++;
                        break;
                }
            }

            var responseCount = rows.Count;
            double? avg = funFilled > 0
                ? (niet * 1.0 + oke * 2.0 + leuk * 3.0) / funFilled
                : null;

            list.Add(new AdminPupilFeedbackPartAggregateDto(
                key,
                PupilG78FeedbackConstants.NeutralAdminPartTitle(key),
                PupilG78FeedbackConstants.NeutralAdminPartSubtitle(key),
                avg,
                leuk,
                oke,
                niet,
                diff,
                responseCount,
                false));
        }

        return list;
    }

    private static Dictionary<string, int> CountLabeled(
        List<AnonymousPupilFeedback> rows,
        IReadOnlyList<string> labelOrder,
        Func<AnonymousPupilFeedback, string> label)
    {
        var dict = labelOrder.ToDictionary(l => l, _ => 0, StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var key = label(row);
            if (!dict.TryGetValue(key, out var c))
            {
                c = 0;
            }

            dict[key] = c + 1;
        }

        return dict;
    }

    private (int IsoYear, int IsoWeek) CurrentIsoWeekAmsterdam()
    {
        var utc = _clock.GetUtcNow().UtcDateTime;
        var local = TimeZoneInfo.ConvertTimeFromUtc(utc, Amsterdam);
        return (ISOWeek.GetYear(local), ISOWeek.GetWeekOfYear(local));
    }

    private (int? minYear, int? minWeek) PeriodCutoff(string period)
        => period switch
        {
            "12w" => CutoffWeeks(12),
            "all" => (null, null),
            _ => CutoffWeeks(4),
        };

    private (int, int) CutoffWeeks(int weeks)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(_clock.GetUtcNow().UtcDateTime, Amsterdam);
        var start = local.AddDays(-7 * weeks);
        return (ISOWeek.GetYear(start), ISOWeek.GetWeekOfYear(start));
    }

    private static bool IsEmptySubmission(PupilG78FeedbackSubmitRequest request)
        => request.OverallFun is null
           && string.IsNullOrWhiteSpace(request.Length)
           && string.IsNullOrWhiteSpace(request.Recognition)
           && (request.Parts is null || request.Parts.All(p => p.Fun is null && !p.Difficult))
           && string.IsNullOrWhiteSpace(request.Tip);

    private static bool ValidateSubmission(PupilG78FeedbackSubmitRequest request, out string? error)
    {
        error = null;
        if (request.OverallFun is int fun && !PupilG78FeedbackConstants.TryParseOverallFun(fun, out _))
        {
            error = "Ongeldige score.";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(request.Length) && !PupilG78FeedbackConstants.IsValidLength(request.Length))
        {
            error = "Ongeldige keuze.";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(request.Recognition)
            && !PupilG78FeedbackConstants.IsValidRecognition(request.Recognition))
        {
            error = "Ongeldige keuze.";
            return false;
        }

        var tip = request.Tip;
        if (tip is not null && tip.Length > PupilG78FeedbackConstants.MaxTipLength)
        {
            error = "Je tip is te lang.";
            return false;
        }

        return true;
    }

    private static string? NormalizeTip(string? tip)
    {
        if (string.IsNullOrWhiteSpace(tip))
        {
            return null;
        }

        var t = tip.Trim();
        return t.Length == 0 ? null : t[..Math.Min(t.Length, PupilG78FeedbackConstants.MaxTipLength)];
    }

    private static PupilG78FeedbackPartDto BuildPartDto(string partKey, string themeKey)
    {
        partKey = partKey.ToLowerInvariant();
        var titleKey = partKey switch
        {
            "pauze-eiland" => PupilJourneyTheme.WorldTitleKey(themeKey, "pauze-eiland"),
            "vakken" => "Leerling.Vakken.Heading",
            "droombaan" => "Leerling.G78.Dream.Kicker",
            _ => PupilJourneyTheme.WorldTitleKey(themeKey, partKey),
        };
        string? subtitleKey = partKey switch
        {
            "koraalrif" or "schatgrot" or "vuurtoren" or "lagune" => PupilG78V4ReisSection.KickerKey(partKey),
            "pauze-eiland" => "Leerling.World.Island.Sub",
            "droombaan" => "Leerling.G78.Dream.Question",
            _ => null,
        };

        var iconUrl = partKey switch
        {
            "vakken" => "/leerling/werelden/img/vakken-boek.png",
            "droombaan" => "/leerling/werelden/img/zeekaart-390w.jpg",
            _ => PupilJourneyTheme.WorldBandImagePath(themeKey, partKey).Replace(".jpg", "-390w.jpg", StringComparison.Ordinal),
        };

        return new PupilG78FeedbackPartDto(partKey, titleKey, subtitleKey, iconUrl);
    }

    private static Dictionary<string, int> ParseAnswers(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json)
                   ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }
    }
}
