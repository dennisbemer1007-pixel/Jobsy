using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Gemeente;

public sealed partial class MunicipalityVacancyService(
    JobsyDbContext db,
    IVacancyProductService products,
    IVacancyCategoryService categories,
    IGeocodingService geocoding,
    TimeProvider? clock = null) : IMunicipalityVacancyService
{
    public const string PlaceFieldKey = "gemeentePlaats";
    public const string SalaryFieldKey = "salaryText";

    private static readonly CultureInfo Nl = CultureInfo.GetCultureInfo("nl-NL");
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;

    /// <summary>Kinds offered in the gemeente form, in mockup order.</summary>
    public static readonly IReadOnlyList<string> FormKinds =
    [
        MunicipalityCatalog.KindRegulier,
        MunicipalityCatalog.KindStage,
        MunicipalityCatalog.KindInclusief,
        MunicipalityCatalog.Kind65Plus,
        MunicipalityCatalog.KindVrijwillig,
    ];

    [GeneratedRegex(@"\d{1,3}(?:\.\d{3})+(?:,\d{1,2})?|\d+(?:[,.]\d{1,2})?", RegexOptions.CultureInvariant)]
    private static partial Regex AmountRegex();

    [GeneratedRegex(@"^\s*(\d{1,2})\s*(?:[-–]\s*(\d{1,2}))?\s*(?:uur)?\s*$", RegexOptions.CultureInvariant)]
    private static partial Regex HoursRegex();

    public async Task<MunicipalityVacanciesPageDto> GetPageAsync(Guid municipalityId, CancellationToken cancellationToken = default)
    {
        await MunicipalityDemoScope.ApplyAsync(db, municipalityId, cancellationToken);
        var municipality = await db.Municipalities.AsNoTracking()
            .FirstAsync(m => m.Id == municipalityId, cancellationToken);
        var vacancies = await db.Vacancies.AsNoTracking()
            .Include(v => v.Category)
            .Where(v => v.CompanyId == municipality.CompanyId)
            .ToListAsync(cancellationToken);
        var ids = vacancies.Select(v => v.Id).ToList();

        var clicks = await db.VacancyClicks.AsNoTracking()
            .Where(c => ids.Contains(c.VacancyId))
            .GroupBy(c => c.VacancyId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);
        var applications = await db.Applications.AsNoTracking()
            .Where(a => ids.Contains(a.VacancyId))
            .Select(a => new { a.VacancyId, a.Status, a.RespondedAt, a.CreatedAt })
            .ToListAsync(cancellationToken);
        var appCounts = applications.GroupBy(a => a.VacancyId).ToDictionary(g => g.Key, g => g.Count());

        var now = _clock.GetUtcNow().UtcDateTime;
        var yearStart = new DateTime(now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var filled = applications.Count(a => a.Status == ApplicationStatus.Hired && (a.RespondedAt ?? a.CreatedAt) >= yearStart);

        var rows = vacancies
            .OrderBy(v => StatusOrder(v.Status))
            .ThenByDescending(v => v.PublishedAtUtc ?? v.CreatedAtUtc)
            .Select(v => MapRow(v, clicks.GetValueOrDefault(v.Id), appCounts.GetValueOrDefault(v.Id)))
            .ToList();

        return new MunicipalityVacanciesPageDto(
            municipality.Name,
            municipality.HrContactEmail,
            new MunicipalityVacancySummaryDto(
                vacancies.Count(v => v.Status == VacancyStatus.Active),
                vacancies.Count(v => v.Status == VacancyStatus.Draft),
                vacancies.Count(v => v.Status == VacancyStatus.PendingApproval),
                clicks.Values.Sum(),
                applications.Count,
                filled),
            rows,
            FormKinds.Select(k => new MunicipalityOptionDto(k, MunicipalityCatalog.KindLabel(k))).ToList(),
            WorkTypeLabels.All.Select(s => new MunicipalityOptionDto(s, s)).ToList());
    }

    public async Task<MunicipalityVacancyFormDto?> GetFormAsync(Guid municipalityId, Guid vacancyId, CancellationToken cancellationToken = default)
    {
        await MunicipalityDemoScope.ApplyAsync(db, municipalityId, cancellationToken);
        var companyId = await CompanyIdAsync(municipalityId, cancellationToken);
        var v = await db.Vacancies.AsNoTracking()
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == vacancyId && x.CompanyId == companyId, cancellationToken);
        if (v is null)
        {
            return null;
        }

        return new MunicipalityVacancyFormDto(
            v.Id,
            v.Title,
            FormKindOf(v),
            WorkTypeLabels.SplitStored(v.WorkTypeLabels).FirstOrDefault() ?? string.Empty,
            MunicipalityCatalog.CategoryField(v.CategoryFieldsJson, PlaceFieldKey) ?? string.Empty,
            WageText(v) ?? string.Empty,
            HoursText(v) ?? string.Empty,
            v.EndDate == default ? string.Empty : v.EndDate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
            v.Description);
    }

    public async Task<MunicipalityVacancySaveResultDto> SaveAsync(
        Guid municipalityId,
        Guid actorUserId,
        MunicipalityVacancySaveRequest request,
        CancellationToken cancellationToken = default)
    {
        await MunicipalityDemoScope.ApplyAsync(db, municipalityId, cancellationToken);
        var municipality = await db.Municipalities
            .Include(m => m.Company)
            .FirstAsync(m => m.Id == municipalityId, cancellationToken);

        Vacancy? vacancy = null;
        if (request.Id is { } existingId)
        {
            vacancy = await db.Vacancies.FirstOrDefaultAsync(
                v => v.Id == existingId && v.CompanyId == municipality.CompanyId,
                cancellationToken);
            if (vacancy is null)
            {
                return Failed("Deze vacature hoort niet bij jouw gemeente.", new Dictionary<string, string>());
            }

            if (vacancy.Status is VacancyStatus.Archived or VacancyStatus.Fulfilled)
            {
                return Failed("Deze vacature is gesloten. Kies eerst Heropenen.", new Dictionary<string, string>());
            }
        }

        var publishNow = request.Publish && vacancy?.Status is null or VacancyStatus.Draft;
        var requireAll = request.Publish || vacancy?.Status is VacancyStatus.Active or VacancyStatus.PendingApproval;
        var today = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);
        var parsed = Validate(request, requireAll, today);
        if (parsed.Errors.Count > 0)
        {
            return Failed("Controleer de velden die rood zijn.", parsed.Errors);
        }

        var place = (request.Place ?? string.Empty).Trim();
        GeoPoint? location = null;
        var previousPlace = vacancy is null ? null : MunicipalityCatalog.CategoryField(vacancy.CategoryFieldsJson, PlaceFieldKey);
        if (place.Length > 0 && !string.Equals(previousPlace, place, StringComparison.OrdinalIgnoreCase))
        {
            var geo = await geocoding.GeocodeAsync(place, cancellationToken);
            if (geo is null)
            {
                if (requireAll)
                {
                    return Failed("Controleer de velden die rood zijn.", new Dictionary<string, string>
                    {
                        ["place"] = "We vinden deze plaats niet. Vul een plaats of werkadres in, bijvoorbeeld Hulst, Industrieweg 12."
                    });
                }
            }
            else
            {
                location = new GeoPoint(geo.Latitude, geo.Longitude);
            }
        }

        if (vacancy is null)
        {
            vacancy = new Vacancy
            {
                Id = Guid.NewGuid(),
                CompanyId = municipality.CompanyId,
                CreatedVia = VacancySource.Manual,
                Status = VacancyStatus.Draft,
                CreatedAtUtc = DateTime.UtcNow,
                Location = location ?? municipality.Company.Location,
                ContentModerationPassed = true
            };
            db.Vacancies.Add(vacancy);
        }
        else if (location is not null)
        {
            vacancy.Location = location;
        }

        var kind = string.IsNullOrWhiteSpace(request.Kind) ? MunicipalityCatalog.KindRegulier : request.Kind.Trim();
        vacancy.Title = request.Title.Trim();
        vacancy.Description = (request.Description ?? string.Empty).Trim();
        vacancy.Kind = MunicipalityCatalog.PlacementKindFor(kind);
        vacancy.SuitableFor65Plus = kind == MunicipalityCatalog.Kind65Plus;
        vacancy.CategoryId = await ResolveCategoryIdAsync(kind, cancellationToken) ?? vacancy.CategoryId;
        var sector = WorkTypeLabels.All.FirstOrDefault(s => string.Equals(s, request.Sector?.Trim(), StringComparison.OrdinalIgnoreCase));
        vacancy.WorkTypeLabels = WorkTypeLabels.CombineStored(sector is null ? null : [sector]);
        vacancy.WorkTypes = WorkTypeLabels.Combine(WorkTypeLabels.SplitStored(vacancy.WorkTypeLabels));
        vacancy.MinHoursPerWeek = parsed.MinHours;
        vacancy.MaxHoursPerWeek = parsed.MaxHours;
        vacancy.HourlyWage = parsed.HourlyWage ?? 0m;
        if (parsed.OpenUntil is { } until)
        {
            vacancy.EndDate = until;
        }

        if (vacancy.StartDate == default || vacancy.Status == VacancyStatus.Draft)
        {
            vacancy.StartDate = today;
        }

        vacancy.CategoryFieldsJson = MergeFields(vacancy.CategoryFieldsJson, new Dictionary<string, string?>
        {
            [PlaceFieldKey] = place.Length == 0 ? null : place,
            [SalaryFieldKey] = string.IsNullOrWhiteSpace(request.Wage) ? null : request.Wage.Trim(),
        });
        vacancy.SalaryTableId ??= await db.CompanySalaryTables.AsNoTracking()
            .Where(t => t.CompanyId == municipality.CompanyId)
            .Select(t => (Guid?)t.Id)
            .FirstOrDefaultAsync(cancellationToken);

        await db.SaveChangesAsync(cancellationToken);

        if (!publishNow)
        {
            return new MunicipalityVacancySaveResultDto(
                true,
                vacancy.Id,
                vacancy.Status == VacancyStatus.Draft ? "Opgeslagen als concept." : "Wijzigingen opgeslagen.",
                new Dictionary<string, string>());
        }

        var outcome = await products.PublishAsync(
            vacancy,
            new VacancyPublishOptions(Highlight: false, PushBom: false, Extend: false),
            actorUserId,
            allowPendingApproval: true,
            cancellationToken);
        if (!outcome.Succeeded)
        {
            return new MunicipalityVacancySaveResultDto(
                false,
                vacancy.Id,
                $"Opgeslagen als concept, maar plaatsen lukte niet: {outcome.ErrorMessage}",
                new Dictionary<string, string>());
        }

        return new MunicipalityVacancySaveResultDto(
            true,
            vacancy.Id,
            outcome.PendingApproval || outcome.Vacancy.Status == VacancyStatus.PendingApproval
                ? "De vacature wacht op controle. Na goedkeuring staat ze op de banenkaart."
                : "De vacature staat op de banenkaart.",
            new Dictionary<string, string>());
    }

    public async Task<MunicipalityActionResultDto> CloseAsync(Guid municipalityId, Guid vacancyId, CancellationToken cancellationToken = default)
    {
        var vacancy = await FindAsync(municipalityId, vacancyId, cancellationToken);
        if (vacancy is null)
        {
            return new MunicipalityActionResultDto(false, "Deze vacature hoort niet bij jouw gemeente.");
        }

        var outcome = await products.DeactivateAsync(vacancy, cancellationToken);
        return outcome.Succeeded
            ? new MunicipalityActionResultDto(true, $"{vacancy.Title} is gesloten en staat niet meer op de banenkaart.")
            : new MunicipalityActionResultDto(false, outcome.ErrorMessage ?? "Sluiten lukte niet.");
    }

    public async Task<MunicipalityActionResultDto> ReopenAsync(Guid municipalityId, Guid vacancyId, CancellationToken cancellationToken = default)
    {
        var vacancy = await FindAsync(municipalityId, vacancyId, cancellationToken);
        if (vacancy is null)
        {
            return new MunicipalityActionResultDto(false, "Deze vacature hoort niet bij jouw gemeente.");
        }

        if (vacancy.Status is not (VacancyStatus.Archived or VacancyStatus.Fulfilled))
        {
            return new MunicipalityActionResultDto(false, "Alleen gesloten vacatures kun je heropenen.");
        }

        var today = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);
        if (vacancy.EndDate < today)
        {
            vacancy.Status = VacancyStatus.Draft;
            vacancy.ClosedAtUtc = null;
            await db.SaveChangesAsync(cancellationToken);
            return new MunicipalityActionResultDto(true, $"{vacancy.Title} staat weer als concept klaar. Kies een nieuwe datum bij Open tot en plaats de vacature.");
        }

        vacancy.Status = VacancyStatus.Draft;
        vacancy.ClosedAtUtc = null;
        vacancy.StartDate = today;
        await db.SaveChangesAsync(cancellationToken);
        var outcome = await products.PublishAsync(
            vacancy,
            new VacancyPublishOptions(Highlight: false, PushBom: false, Extend: false),
            null,
            allowPendingApproval: true,
            cancellationToken);
        return outcome.Succeeded
            ? new MunicipalityActionResultDto(true, $"{vacancy.Title} is heropend.")
            : new MunicipalityActionResultDto(false, $"{vacancy.Title} staat als concept klaar, maar plaatsen lukte niet: {outcome.ErrorMessage}");
    }

    internal sealed record ParsedForm(
        Dictionary<string, string> Errors,
        decimal? MinHours,
        decimal? MaxHours,
        decimal? HourlyWage,
        DateOnly? OpenUntil);

    internal static ParsedForm Validate(MunicipalityVacancySaveRequest request, bool requireAll, DateOnly today)
    {
        var errors = new Dictionary<string, string>();
        var title = (request.Title ?? string.Empty).Trim();
        if (title.Length == 0)
        {
            errors["title"] = "Vul een functietitel in.";
        }
        else if (title.Length > 120)
        {
            errors["title"] = "Houd de functietitel korter dan 120 tekens.";
        }

        var kind = (request.Kind ?? string.Empty).Trim();
        if (kind.Length > 0 && !FormKinds.Contains(kind))
        {
            errors["kind"] = "Kies een soort vacature.";
        }

        var sector = (request.Sector ?? string.Empty).Trim();
        if (sector.Length > 0 && !WorkTypeLabels.All.Contains(sector, StringComparer.OrdinalIgnoreCase))
        {
            errors["sector"] = "Kies een sector.";
        }
        else if (requireAll && sector.Length == 0)
        {
            errors["sector"] = "Kies een sector.";
        }

        if (requireAll && string.IsNullOrWhiteSpace(request.Place))
        {
            errors["place"] = "Vul de plaats of het werkadres in. Die gebruiken we voor de pin op de banenkaart.";
        }

        decimal? min = null, max = null;
        var hoursText = (request.HoursPerWeek ?? string.Empty).Trim();
        if (hoursText.Length > 0)
        {
            var m = HoursRegex().Match(hoursText);
            if (!m.Success)
            {
                errors["hours"] = "Vul het aantal uren per week in, bijvoorbeeld 32 of 32-36.";
            }
            else
            {
                min = decimal.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
                max = m.Groups[2].Success ? decimal.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : min;
                if (min < 1 || max > 60 || max < min)
                {
                    errors["hours"] = "Vul tussen 1 en 60 uur per week in.";
                }
            }
        }
        else if (requireAll)
        {
            errors["hours"] = "Vul het aantal uren per week in.";
        }

        decimal? hourly = null;
        var wage = (request.Wage ?? string.Empty).Trim();
        if (wage.Length > 0)
        {
            hourly = ParseHourlyWage(wage, max);
            var volunteer = kind == MunicipalityCatalog.KindVrijwillig;
            if (hourly is null && !volunteer)
            {
                errors["wage"] = "Vul een bedrag in, bijvoorbeeld € 16,40 per uur of schaal 5 (€ 2.650 – € 3.290).";
            }
        }
        else if (requireAll)
        {
            errors["wage"] = "Vul het loon per uur of de schaal in.";
        }

        DateOnly? until = null;
        var untilText = (request.OpenUntil ?? string.Empty).Trim();
        if (untilText.Length > 0)
        {
            if (DateOnly.TryParseExact(untilText, ["yyyy-MM-dd", "dd-MM-yyyy", "d-M-yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            {
                until = d;
                if (requireAll && d < today)
                {
                    errors["openUntil"] = "Kies een datum vanaf vandaag.";
                }
                else if (d > today.AddYears(1))
                {
                    errors["openUntil"] = "Kies een datum binnen een jaar.";
                }
            }
            else
            {
                errors["openUntil"] = "Vul een datum in als dd-mm-jjjj.";
            }
        }
        else if (requireAll)
        {
            errors["openUntil"] = "Vul in tot wanneer de vacature open staat.";
        }

        var description = (request.Description ?? string.Empty).Trim();
        if (requireAll && description.Length < 20)
        {
            errors["description"] = "Schrijf een korte omschrijving van minstens 20 tekens.";
        }
        else if (description.Length > 4000)
        {
            errors["description"] = "Houd de omschrijving korter dan 4000 tekens.";
        }

        return new ParsedForm(errors, min, max, hourly, until);
    }

    /// <summary>
    /// Hourly wage from the honest wage text: amounts below 100 (or marked "per uur") are hourly,
    /// larger amounts are monthly and converted with the stated hours.
    /// </summary>
    internal static decimal? ParseHourlyWage(string text, decimal? hoursPerWeek)
    {
        var euro = text.IndexOf('€', StringComparison.Ordinal);
        var match = AmountRegex().Match(text, euro >= 0 ? euro : 0);
        if (!match.Success)
        {
            return null;
        }

        var raw = match.Value;
        var thousands = raw.Contains(',', StringComparison.Ordinal) || (raw.Length > 4 && raw[^4] == '.');
        var normalized = thousands ? raw.Replace(".", string.Empty, StringComparison.Ordinal) : raw;
        var amount = decimal.Parse(normalized.Replace(',', '.'), CultureInfo.InvariantCulture);

        if (amount <= 0)
        {
            return null;
        }

        var perHour = amount < 100m || text.Contains("per uur", StringComparison.OrdinalIgnoreCase) || text.Contains("/uur", StringComparison.OrdinalIgnoreCase);
        if (perHour)
        {
            return decimal.Round(amount, 2);
        }

        var hours = hoursPerWeek is > 0 ? hoursPerWeek.Value : 36m;
        return decimal.Round(amount * 12m / 52m / hours, 2);
    }

    private static MunicipalityVacancySaveResultDto Failed(string message, Dictionary<string, string> errors)
        => new(false, null, message, errors);

    private async Task<Guid> CompanyIdAsync(Guid municipalityId, CancellationToken cancellationToken)
        => await db.Municipalities.AsNoTracking()
            .Where(m => m.Id == municipalityId)
            .Select(m => m.CompanyId)
            .FirstAsync(cancellationToken);

    private async Task<Vacancy?> FindAsync(Guid municipalityId, Guid vacancyId, CancellationToken cancellationToken)
    {
        await MunicipalityDemoScope.ApplyAsync(db, municipalityId, cancellationToken);
        var companyId = await CompanyIdAsync(municipalityId, cancellationToken);
        return await db.Vacancies.FirstOrDefaultAsync(v => v.Id == vacancyId && v.CompanyId == companyId, cancellationToken);
    }

    private async Task<Guid?> ResolveCategoryIdAsync(string kind, CancellationToken cancellationToken)
    {
        var slug = MunicipalityCatalog.CategorySlugForKind(kind);
        var active = await categories.GetActiveAsync(cancellationToken);
        return active.FirstOrDefault(c => string.Equals(c.Slug, slug, StringComparison.OrdinalIgnoreCase))?.Id
               ?? active.FirstOrDefault(c => string.Equals(c.Slug, "regulier", StringComparison.OrdinalIgnoreCase))?.Id;
    }

    private static int StatusOrder(VacancyStatus status) => status switch
    {
        VacancyStatus.Active => 0,
        VacancyStatus.PendingApproval => 1,
        VacancyStatus.Draft => 2,
        _ => 3,
    };

    private static string FormKindOf(Vacancy v)
    {
        var kinds = MunicipalityCatalog.KindsOf(v.Category?.Slug, v.Kind, v.SuitableFor65Plus);
        return kinds.FirstOrDefault(FormKinds.Contains) ?? MunicipalityCatalog.KindRegulier;
    }

    internal static string? HoursText(Vacancy v)
    {
        if (v.MinHoursPerWeek is not > 0)
        {
            return null;
        }

        var min = v.MinHoursPerWeek.Value.ToString("0", CultureInfo.InvariantCulture);
        return v.MaxHoursPerWeek is { } max && max > v.MinHoursPerWeek
            ? $"{min}-{max.ToString("0", CultureInfo.InvariantCulture)}"
            : min;
    }

    private static string? WageText(Vacancy v)
    {
        var stored = MunicipalityCatalog.CategoryField(v.CategoryFieldsJson, SalaryFieldKey);
        if (!string.IsNullOrWhiteSpace(stored))
        {
            return stored;
        }

        return v.HourlyWage > 0 ? $"€ {v.HourlyWage.ToString("0.00", Nl)} per uur" : null;
    }

    private static MunicipalityVacancyRowDto MapRow(Vacancy v, int clicks, int applications)
    {
        var (key, label, tone) = v.Status switch
        {
            VacancyStatus.Active => ("open", "Open", "ok"),
            VacancyStatus.PendingApproval => ("pending", "Wacht op controle", "warn"),
            VacancyStatus.Draft => ("draft", "Concept", "muted"),
            _ => ("closed", "Gesloten", "muted"),
        };

        var parts = new List<string>();
        var place = MunicipalityCatalog.CategoryField(v.CategoryFieldsJson, PlaceFieldKey);
        if (!string.IsNullOrWhiteSpace(place))
        {
            parts.Add(place.Split(',')[0].Trim());
        }

        if (HoursText(v) is { } hours)
        {
            parts.Add($"{hours.Replace("-", "–", StringComparison.Ordinal)} uur");
        }

        if (WageText(v) is { } wage)
        {
            parts.Add(wage);
        }

        parts.Add(key switch
        {
            "draft" => "Nog niet geplaatst",
            "closed" => v.ClosedAtUtc is { } closed ? $"Gesloten op {closed:dd-MM-yyyy}" : "Gesloten",
            _ => v.EndDate == default ? string.Empty : $"Open tot {v.EndDate:dd-MM-yyyy}",
        });

        var kinds = MunicipalityCatalog.KindsOf(v.Category?.Slug, v.Kind, v.SuitableFor65Plus);
        return new MunicipalityVacancyRowDto(
            v.Id,
            v.Title,
            MunicipalityCatalog.KindColor(kinds.Contains(MunicipalityCatalog.Kind65Plus) ? MunicipalityCatalog.Kind65Plus : kinds[0]),
            key,
            label,
            tone,
            string.Join(" · ", parts.Where(p => p.Length > 0)),
            clicks,
            applications);
    }

    private static string MergeFields(string? existing, IReadOnlyDictionary<string, string?> updates)
    {
        var dict = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(existing))
        {
            try
            {
                using var doc = JsonDocument.Parse(existing);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    foreach (var prop in doc.RootElement.EnumerateObject())
                    {
                        dict[prop.Name] = prop.Value.Clone();
                    }
                }
            }
            catch (JsonException)
            {
            }
        }

        foreach (var (k, value) in updates)
        {
            if (value is null)
            {
                dict.Remove(k);
            }
            else
            {
                dict[k] = JsonSerializer.SerializeToElement(value);
            }
        }

        return JsonSerializer.Serialize(dict);
    }
}
