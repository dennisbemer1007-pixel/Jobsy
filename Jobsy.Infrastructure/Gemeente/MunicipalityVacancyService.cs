using System.Text.Json;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Gemeente;

public sealed class MunicipalityVacancyService(
    JobsyDbContext db,
    IVacancyProductService products,
    IVacancyCategoryService categories) : IMunicipalityVacancyService
{
    private const string PlaceFieldKey = "gemeentePlaats";

    public async Task<MunicipalityVacancyListDto> GetListAsync(Guid municipalityId, CancellationToken cancellationToken = default)
    {
        var municipality = await db.Municipalities.AsNoTracking()
            .Include(m => m.Company)
            .FirstAsync(m => m.Id == municipalityId, cancellationToken);

        var vacancies = await db.Vacancies.AsNoTracking()
            .Where(v => v.CompanyId == municipality.CompanyId)
            .OrderByDescending(v => v.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var ids = vacancies.Select(v => v.Id).ToList();
        var impressions = await db.VacancySearchImpressions.AsNoTracking()
            .Where(i => ids.Contains(i.VacancyId))
            .GroupBy(i => i.VacancyId)
            .Select(g => new { VacancyId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var impMap = impressions.ToDictionary(x => x.VacancyId, x => x.Count);

        var apps = await db.Applications.AsNoTracking()
            .Where(a => ids.Contains(a.VacancyId))
            .GroupBy(a => a.VacancyId)
            .Select(g => new { VacancyId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var appMap = apps.ToDictionary(x => x.VacancyId, x => x.Count);

        var rows = vacancies.Select(v => MapRow(v, municipality.Name, impMap.GetValueOrDefault(v.Id), appMap.GetValueOrDefault(v.Id))).ToList();
        return new MunicipalityVacancyListDto(
            municipality.Name,
            new MunicipalityVacancySummaryDto(
                vacancies.Count,
                vacancies.Count(v => v.Status == VacancyStatus.Active),
                vacancies.Count(v => v.Status == VacancyStatus.Archived),
                impressions.Sum(x => x.Count),
                apps.Sum(x => x.Count)),
            rows);
    }

    public async Task<Guid> SaveVacancyAsync(
        Guid municipalityId,
        Guid actorUserId,
        MunicipalityVacancyDraftRequest request,
        CancellationToken cancellationToken = default)
    {
        var municipality = await db.Municipalities
            .Include(m => m.Company)
            .FirstAsync(m => m.Id == municipalityId, cancellationToken);

        Vacancy vacancy;
        if (request.Id is Guid existingId)
        {
            vacancy = await db.Vacancies.FirstOrDefaultAsync(
                v => v.Id == existingId && v.CompanyId == municipality.CompanyId,
                cancellationToken) ?? throw new InvalidOperationException("Vacature niet gevonden.");
        }
        else
        {
            vacancy = new Vacancy
            {
                Id = Guid.NewGuid(),
                CompanyId = municipality.CompanyId,
                CreatedVia = VacancySource.Manual,
                Status = VacancyStatus.Draft,
                CreatedAtUtc = DateTime.UtcNow,
                Location = municipality.Company.Location,
                ContentModerationPassed = true
            };
            db.Vacancies.Add(vacancy);
        }

        vacancy.Title = request.Title.Trim();
        vacancy.Description = request.Description.Trim();
        vacancy.Kind = ParseKind(request.Kind);
        vacancy.SuitableFor65Plus = request.SuitableFor65Plus;
        vacancy.RecruitsAbroad = request.RecruitsAbroad;
        vacancy.WorkTypeLabels = WorkTypeLabels.CombineStored(
            string.IsNullOrWhiteSpace(request.Sector) ? null : [request.Sector.Trim()]);
        vacancy.WorkTypes = WorkTypeLabels.Combine(WorkTypeLabels.SplitStored(vacancy.WorkTypeLabels));
        vacancy.MinHoursPerWeek = request.HoursPerWeek;
        vacancy.MaxHoursPerWeek = request.HoursPerWeek;
        if (request.StartDate is DateOnly start)
        {
            vacancy.StartDate = start;
            vacancy.EndDate = start.AddMonths(3);
        }
        else if (vacancy.StartDate == default)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            vacancy.StartDate = today;
            vacancy.EndDate = today.AddMonths(3);
        }

        vacancy.CategoryFieldsJson = MergePlaceJson(vacancy.CategoryFieldsJson, request.Place);
        vacancy.HourlyWage = vacancy.HourlyWage <= 0 ? 14m : vacancy.HourlyWage;
        vacancy.SalaryTableId ??= await ResolveSalaryTableIdAsync(municipality.CompanyId, cancellationToken);
        vacancy.CategoryId ??= await ResolveDefaultCategoryIdAsync(cancellationToken);

        await db.SaveChangesAsync(cancellationToken);

        if (request.Publish && vacancy.Status == VacancyStatus.Draft)
        {
            await products.PublishAsync(
                vacancy,
                new VacancyPublishOptions(Highlight: false, PushBom: false, Extend: false),
                actorUserId,
                allowPendingApproval: true,
                cancellationToken);
        }

        return vacancy.Id;
    }

    private static MunicipalityVacancyRowDto MapRow(Vacancy v, string municipalityName, int impressions, int applications)
    {
        var place = ReadPlace(v.CategoryFieldsJson) ?? "—";
        var sector = WorkTypeLabels.SplitStored(v.WorkTypeLabels).FirstOrDefault() ?? "—";
        var hours = v.MinHoursPerWeek is > 0 ? $"{v.MinHoursPerWeek:0} uur" : "—";
        var status = v.Status switch
        {
            VacancyStatus.Active => "Open",
            VacancyStatus.Archived => "Gesloten",
            _ => "Concept"
        };
        return new MunicipalityVacancyRowDto(
            v.Id,
            v.Title,
            KindLabel(v.Kind, v.SuitableFor65Plus),
            sector,
            $"{municipalityName} · {place}",
            hours,
            status,
            impressions,
            applications,
            v.Status == VacancyStatus.Draft);
    }

    private static string KindLabel(VacancyKind kind, bool suitableFor65Plus) => kind switch
    {
        VacancyKind.Volunteer => "Vrijwilligerswerk",
        VacancyKind.Internship => "Stage",
        _ when suitableFor65Plus => "Geschikt voor 65+",
        _ => "Reguliere vacature"
    };

    private static VacancyKind ParseKind(string? kind) => kind?.Trim().ToLowerInvariant() switch
    {
        "vrijwilligerswerk" => VacancyKind.Volunteer,
        "stage" => VacancyKind.Internship,
        _ => VacancyKind.Regular
    };

    internal static string? ReadPlaceForFilter(string? json) => ReadPlace(json);

    private static string? ReadPlace(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty(PlaceFieldKey, out var el))
            {
                return el.GetString();
            }
        }
        catch (JsonException)
        {
            // ignore
        }

        return null;
    }

    private static string MergePlaceJson(string? existing, string? place)
    {
        var dict = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(existing))
        {
            try
            {
                using var doc = JsonDocument.Parse(existing);
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    dict[prop.Name] = prop.Value.GetString();
                }
            }
            catch (JsonException)
            {
                // ignore
            }
        }

        if (!string.IsNullOrWhiteSpace(place))
        {
            dict[PlaceFieldKey] = place.Trim();
        }

        return JsonSerializer.Serialize(dict);
    }

    private async Task<Guid?> ResolveSalaryTableIdAsync(Guid companyId, CancellationToken cancellationToken)
    {
        return await db.CompanySalaryTables.AsNoTracking()
            .Where(t => t.CompanyId == companyId)
            .Select(t => (Guid?)t.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<Guid?> ResolveDefaultCategoryIdAsync(CancellationToken cancellationToken)
    {
        var cats = await categories.GetActiveAsync(cancellationToken);
        return cats.FirstOrDefault(c =>
                string.Equals(c.PlacementKind, nameof(VacancyKind.Regular), StringComparison.OrdinalIgnoreCase))
            ?.Id;
    }
}
