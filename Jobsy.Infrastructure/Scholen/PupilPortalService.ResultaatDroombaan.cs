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

public sealed partial class PupilPortalService
{
    public async Task<(PupilResultPageDto? Ok, PupilErrorDto? Error, int StatusCode)> GetResultAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        var def = await ResolveDefAsync(schoolClass, code, cancellationToken);
        await EnsureResultAsync(code, def, cancellationToken);
        if (code.Result is null && IsG78V3ResultBuildFailed(code.Progress))
        {
            return (null, new PupilErrorDto("result_build_failed", "Je verhaal kon nu niet worden gemaakt."), 503);
        }

        if (code.Status != PupilCodeStatus.Completed || code.Result is null)
        {
            return (null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        var story = _story.Render(code.Result, code.Progress);
        var dream = _story.RenderDreamRoute(code.Result, code.Progress, PupilClassContext.From(schoolClass));
        var likes = ResolveChipLabels(ParseTagList(code.Progress?.LikesJson));
        var dislikes = ResolveChipLabels(ParseTagList(code.Progress?.DislikesJson));
        if (!string.IsNullOrWhiteSpace(code.Progress?.LikeOtherWord))
        {
            likes = likes.Concat([code.Progress!.LikeOtherWord!]).ToList();
        }

        if (!string.IsNullOrWhiteSpace(code.Progress?.DislikeOtherWord))
        {
            dislikes = dislikes.Concat([code.Progress!.DislikeOtherWord!]).ToList();
        }

        var schoolName = await _db.Schools.AsNoTracking()
            .Where(s => s.Id == schoolClass.SchoolId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? "";

        IReadOnlyList<PupilG78JobSuggestionDto>? jobSuggestions = null;
        PupilG78PortraitDto? portrait = null;
        if (def.Set == PupilQuestionSet.Groep78 && code.Result is not null)
        {
            jobSuggestions = PupilG78JobSuggestions.Build(code.Result, code.Progress);
            portrait = PupilG78Portrait.Build(code.Result, code.Progress);
        }

        var flags = await _features.GetAsync(cancellationToken);
        var resultRow = code.Result!;
        var templateKeys = PupilStoryTemplates.TryParse(resultRow.StoryKeysJson)
                         ?? PupilStoryTemplates.SelectKeys(resultRow, likes);
        var g78Scoring = def.Set == PupilQuestionSet.Groep78
            ? PupilG78ScoringSnapshot.From(resultRow, code.Progress)
            : null;
        var partial = new PupilResultPageDto(
            ClassLabel: schoolClass.Name,
            CodeDisplay: pupil.FindFirst(PupilClaimTypes.CodeDisplay)?.Value ?? "",
            SchoolName: schoolName,
            Story: story,
            Likes: likes,
            Dislikes: dislikes,
            DreamJob: dream,
            DreamJobKey: code.Result?.DreamJobKey ?? code.Progress?.DreamJobKey,
            TotalItems: def.Bank.AllItems.Count,
            QuestionSet: def.Set,
            JobSuggestions: jobSuggestions,
            G78Scoring: g78Scoring,
            G78Portrait: portrait);
        var jobChips = await PupilJobExploreDayLinks.BuildChipsAsync(
            partial,
            portrait is { Jobs.Count: > 0 } ? portrait.Jobs.Select(j => j.JobKey).ToList() : templateKeys.JobIdeaKeys,
            _occupationDays,
            flags.OccupationDayInLifeEnabled,
            cancellationToken);
        return (partial with { JobExploreChips = jobChips }, null, 200);
    }

    public async Task<(PupilDreamJobResponse? Ok, PupilErrorDto? Error, int StatusCode)> SaveDreamJobAsync(
        ClaimsPrincipal pupil,
        string? key,
        string? displayTitle,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        if (code.Status != PupilCodeStatus.Completed || code.Result is null || code.Progress is null)
        {
            return (null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        if (string.IsNullOrWhiteSpace(key))
        {
            return (null, new PupilErrorDto("invalid_key", "Kies een beroep uit de lijst."), 400);
        }

        var trimmed = key.Trim();
        if (!PupilDreamJobFit.IsKnownJobKey(trimmed))
        {
            return (null, new PupilErrorDto("invalid_key", "Onbekend beroep."), 400);
        }

        var storeKey = string.Equals(trimmed, PupilDreamJobFit.UndecidedKey, StringComparison.OrdinalIgnoreCase)
            ? PupilDreamJobFit.UndecidedKey
            : DreamJobCatalog.All.First(j =>
                string.Equals(j.Key, trimmed, StringComparison.OrdinalIgnoreCase)).Key;

        code.Progress.DreamJobKey = storeKey;
        code.Progress.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        code.Result.DreamJobKey = storeKey;
        var display = string.IsNullOrWhiteSpace(displayTitle) ? null : displayTitle.Trim();
        if (display is { Length: > 96 })
        {
            display = display[..96];
        }

        code.Progress.DreamJobDisplayTitle = display;
        code.Result.DreamJobDisplayTitle = display;

        var fit = PupilDreamJobFit.Evaluate(code.Result, code.Progress, storeKey);
        code.Result.FitSnapshotJson = fit is null ? null : PupilDreamJobFit.SerializeSnapshot(fit.Snapshot);
        await _db.SaveChangesAsync(cancellationToken);

        var dream = _story.RenderDreamRoute(code.Result, code.Progress, PupilClassContext.From(ctx.Class!));
        return (new PupilDreamJobResponse(storeKey, dream), null, 200);
    }

    public async Task<(PupilVoPassportDto? Ok, PupilErrorDto? Error, int StatusCode)> GetVoPassportAsync(
        ClaimsPrincipal pupil,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var enabled = await VoPassportExtrasEnabledAsync(ctx.Class!, cancellationToken);
        if (!enabled)
        {
            return (new PupilVoPassportDto(false, [], null, [], null, null, []), null, 200);
        }

        return (MapVoPassportDto(ctx.Code!.Progress, enabled: true), null, 200);
    }

    public async Task<(PupilVoPassportDto? Ok, PupilErrorDto? Error, int StatusCode)> SaveVoPassportAsync(
        ClaimsPrincipal pupil,
        PupilVoPassportSaveRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var enabled = await VoPassportExtrasEnabledAsync(ctx.Class!, cancellationToken);
        if (!enabled)
        {
            return (null, new PupilErrorDto("disabled", "Deze stap is niet beschikbaar."), 404);
        }

        var code = ctx.Code!;
        if (code.Status != PupilCodeStatus.Completed || code.Progress is null)
        {
            return (null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        var progress = code.Progress;
        var fav = (request.FavoriteSubjects ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).Take(6).ToList();
        var side = (request.SideJobAvailability ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).Take(6).ToList();
        var learn = (request.LearningGoals ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).Take(5).ToList();
        var own = string.IsNullOrWhiteSpace(request.OwnWords) ? null : request.OwnWords.Trim()[..Math.Min(500, request.OwnWords.Trim().Length)];

        progress.VoFavoriteSubjectsJson = fav.Count > 0 ? JsonSerializer.Serialize(fav) : null;
        progress.VoProfileKey = string.IsNullOrWhiteSpace(request.ProfileKey) ? null : request.ProfileKey.Trim();
        progress.VoSideJobAvailabilityJson = side.Count > 0 ? JsonSerializer.Serialize(side) : null;
        progress.VoTravelModeKey = string.IsNullOrWhiteSpace(request.TravelModeKey) ? null : request.TravelModeKey.Trim();
        progress.VoOwnWords = own;
        progress.VoLearningGoalsJson = learn.Count > 0 ? JsonSerializer.Serialize(learn) : null;
        progress.UpdatedAtUtc = _clock.GetUtcNow().UtcDateTime;
        await _db.SaveChangesAsync(cancellationToken);

        return (MapVoPassportDto(progress, enabled: true), null, 200);
    }

    private async Task<bool> VoPassportExtrasEnabledAsync(SchoolClass schoolClass, CancellationToken cancellationToken)
    {
        if (schoolClass.QuestionSet != PupilQuestionSet.Vo)
        {
            return false;
        }

        var features = await _features.GetAsync(cancellationToken);
        return features.PupilPassportV2Enabled;
    }

    private static PupilVoPassportDto MapVoPassportDto(PupilProgress? progress, bool enabled)
        => new(
            enabled,
            ParseTagList(progress?.VoFavoriteSubjectsJson),
            progress?.VoProfileKey,
            ParseTagList(progress?.VoSideJobAvailabilityJson),
            progress?.VoTravelModeKey,
            progress?.VoOwnWords,
            ParseTagList(progress?.VoLearningGoalsJson));

    public async Task<(byte[]? Bytes, string? FileName, PupilErrorDto? Error, int StatusCode)> BuildPdfAsync(
        ClaimsPrincipal pupil,
        string? displayNameOnPdf = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        var schoolName = await _db.Schools.AsNoTracking()
            .Where(s => s.Id == schoolClass.SchoolId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? "";
        var display = pupil.FindFirst(PupilClaimTypes.CodeDisplay)?.Value ?? "";
        displayNameOnPdf = SanitizeDisplayName(displayNameOnPdf);

        if (schoolClass.QuestionSet == PupilQuestionSet.MboHbo)
        {
            var mhboState = PupilMboHboProgressState.Parse(code.Progress?.MboHboProgressJson);
            if (!mhboState.AllBlocksComplete())
            {
                return (null, null, new PupilErrorDto("not_completed", "Je paspoort komt vrij als alle 5 testen af zijn."), 409);
            }

            await _mboResults.BuildAsync(code.Id, cancellationToken);

            var mhboBytes = Passport.PupilMboHboPassportPdfRenderer.Render(
                code, schoolClass, schoolName, display, displayNameOnPdf);
            var mhboName = $"lobsy-mbo-hbo-paspoort-{SanitizeFilePart(schoolClass.Name)}.pdf";
            return (mhboBytes, mhboName, null, 200);
        }

        if (code.Status != PupilCodeStatus.Completed || code.Result is null)
        {
            return (null, null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        var features = await _features.GetAsync(cancellationToken);
        byte[] bytes;
        if (features.PupilPassportV2Enabled)
        {
            var passportModel = _passportModelBuilder.Build(
                code, schoolClass, schoolName, display, displayNameOnPdf, language ?? "nl");
            bytes = _passportV2.Render(passportModel);
        }
        else
        {
            var model = BuildPdfModel(code, schoolClass, schoolName, display);
            bytes = _pdf.Render(model);
        }

        var fileName = features.PupilPassportV2Enabled
            ? $"lobsy-dna-paspoort-{SanitizeFilePart(schoolClass.Name)}.pdf"
            : $"lobsy-ontdekkingsreis-{SanitizeFilePart(schoolClass.Name)}.pdf";
        return (bytes, fileName, null, 200);
    }

    public async Task<(PupilG78PassportWebDto? Ok, PupilErrorDto? Error, int StatusCode)> GetG78PassportWebAsync(
        ClaimsPrincipal pupil,
        string? displayNameOnPdf = null,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        var ctx = await ResolveSessionAsync(pupil, cancellationToken: cancellationToken);
        if (ctx.Error is not null)
        {
            return (null, ctx.Error, ctx.StatusCode);
        }

        var code = ctx.Code!;
        var schoolClass = ctx.Class!;
        var features = await _features.GetAsync(cancellationToken);
        if (!features.PupilPassportV2Enabled
            || schoolClass.QuestionSet != PupilQuestionSet.Groep78)
        {
            return (new PupilG78PassportWebDto(Enabled: false), null, 200);
        }

        if (code.Status != PupilCodeStatus.Completed || code.Result is null)
        {
            return (null, new PupilErrorDto("not_completed", "Je reis is nog niet klaar."), 409);
        }

        var schoolName = await _db.Schools.AsNoTracking()
            .Where(s => s.Id == schoolClass.SchoolId)
            .Select(s => s.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? "";
        var display = pupil.FindFirst(PupilClaimTypes.CodeDisplay)?.Value ?? "";
        displayNameOnPdf = SanitizeDisplayName(displayNameOnPdf);
        var passportModel = _passportModelBuilder.Build(
            code, schoolClass, schoolName, display, displayNameOnPdf, language ?? "nl");
        var dto = PupilPassportWebMapper.ToGroep78Web(passportModel, enabled: true);
        var dayEnabled = (await _features.GetAsync(cancellationToken)).OccupationDayInLifeEnabled;
        dto = await PupilPassportDayLinkEnricher.WithDayLinksAsync(
            dto,
            passportModel.TopJobKeys,
            _occupationDays,
            dayEnabled,
            cancellationToken);
        dto = PupilPassportWebMapper.WithoutStaffMatchPercents(dto);
        return (dto, null, 200);
    }

    private static string? SanitizeDisplayName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var trimmed = name.Trim();
        if (trimmed.Length > 48)
        {
            trimmed = trimmed[..48];
        }

        return trimmed;
    }

    private PupilReportPdfModel BuildPdfModel(
        PupilCode code,
        SchoolClass schoolClass,
        string schoolName,
        string displayCode)
    {
        var result = code.Result!;
        var classContext = PupilClassContext.From(schoolClass);
        var story = _story.Render(result, code.Progress);
        var dream = _story.RenderDreamRoute(result, code.Progress, classContext);
        var likes = ResolveChipLabels(ParseTagList(code.Progress?.LikesJson));
        var dislikes = ResolveChipLabels(ParseTagList(code.Progress?.DislikesJson));
        if (!string.IsNullOrWhiteSpace(code.Progress?.LikeOtherWord))
        {
            likes = likes.Concat([code.Progress!.LikeOtherWord!]).ToList();
        }

        if (!string.IsNullOrWhiteSpace(code.Progress?.DislikeOtherWord))
        {
            dislikes = dislikes.Concat([code.Progress!.DislikeOtherWord!]).ToList();
        }

        var date = DateOnly.FromDateTime(result.CompletedAtUtc == default
            ? _clock.GetUtcNow().UtcDateTime
            : result.CompletedAtUtc);

        return new PupilReportPdfModel(
            SchoolName: schoolName,
            ClassName: schoolClass.Name,
            DisplayCode: displayCode,
            Date: date,
            StoryBody: story.Body,
            Tiles: story.Tiles.Select(t => (t.KidLabel, t.Explanation)).ToList(),
            Likes: likes,
            Dislikes: dislikes,
            JobIdeas: story.JobIdeas,
            DreamJobTitle: string.IsNullOrWhiteSpace(dream.JobKey)
                           || string.Equals(dream.JobKey, PupilDreamJobFit.UndecidedKey, StringComparison.OrdinalIgnoreCase)
                ? null
                : dream.JobTitle,
            RouteSteps: dream.RouteSteps,
            Encouragement: dream.Encouragement,
            Footer: PupilVerhaalCopy.Get("LeerlingPdf.Footer", classContext));
    }

    private static List<string> ResolveChipLabels(IReadOnlyList<string> keys)
        => keys.Select(ChipDutch).ToList();

    private static string ChipDutch(string key) => key switch
    {
        "sport" => "Sport",
        "buiten" => "Buiten zijn",
        "dieren" => "Dieren",
        "gamen" => "Gamen",
        "tekenen" => "Tekenen",
        "muziek" => "Muziek",
        "koken" => "Koken of bakken",
        "fietsen-repareren" => "Fietsen repareren",
        "bouwen" => "Bouwen & knutselen",
        "techniek" => "Techniek",
        "lezen" => "Lezen",
        "dansen" => "Dansen",
        "theater" => "Theater",
        "filmpjes" => "Filmpjes maken",
        "mode" => "Mode",
        "kleine-kinderen" => "Kleine kinderen",
        "natuur" => "Natuur",
        "autos" => "Auto's & motoren",
        "computers" => "Computers",
        "puzzels" => "Puzzels",
        "rekenen" => "Rekenen",
        "talen" => "Talen",
        "reizen" => "Reizen",
        "programmeren" => "Programmeren",
        "voor-de-klas" => "Voor de klas praten",
        "lang-stilzitten" => "Lang stilzitten",
        "hard-werken-kou" => "Hard werken in de kou",
        "veel-lezen" => "Veel lezen",
        "alleen-werken" => "Alleen werken",
        "druk-lawaai" => "Druk en lawaai",
        "vies-worden" => "Vies worden",
        _ => key
    };

    private static string SanitizeFilePart(string name)
    {
        var cleaned = new string(name.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray());
        return string.IsNullOrWhiteSpace(cleaned) ? "klas" : cleaned.ToLowerInvariant();
    }

    private static (List<string> Likes, List<string> Dislikes, PupilErrorDto? Error) ValidateChips(PupilChipsRequest request)
    {
        var allowedLike = PupilInterestChipCatalog.LikeChips.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        var allowedDislike = PupilInterestChipCatalog.DislikeChips.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);

        var likes = (request.Likes ?? [])
            .Where(k => !string.IsNullOrWhiteSpace(k) && allowedLike.Contains(k.Trim()))
            .Select(k => k.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var dislikes = (request.Dislikes ?? [])
            .Where(k => !string.IsNullOrWhiteSpace(k) && allowedDislike.Contains(k.Trim()))
            .Select(k => k.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        // Exclusivity: a chip can't be in both groups.
        var overlap = likes.Intersect(dislikes, StringComparer.Ordinal).ToList();
        if (overlap.Count > 0)
        {
            foreach (var key in overlap)
            {
                dislikes.Remove(key);
            }
        }

        // Pauze-eiland: vrije-tekst LikeOther/DislikeOther niet meer via chips-endpoint (kolommen blijven voor bestaande data).
        return (likes, dislikes, null);
    }

    public async Task<(bool Ok, PupilErrorDto? Error, int StatusCode)> ClearLoginPauseAsync(
        ClaimsPrincipal staff,
        Guid classId,
        CancellationToken cancellationToken = default)
    {
        var canTeach = await _scope.CanTeachClassAsync(staff, classId, cancellationToken);
        var canManage = await _scope.CanManageClassAsync(staff, classId, cancellationToken);
        if (!canTeach && !canManage)
        {
            return (false, new PupilErrorDto("not_found", "Klas niet gevonden."), 404);
        }

        var schoolClass = await _db.SchoolClasses.FirstOrDefaultAsync(c => c.Id == classId, cancellationToken);
        if (schoolClass is null)
        {
            return (false, new PupilErrorDto("not_found", "Klas niet gevonden."), 404);
        }

        schoolClass.LoginPausedUntilUtc = null;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null, 200);
    }
}
