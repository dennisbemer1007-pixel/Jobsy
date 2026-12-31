using System.Globalization;
using System.Text.Json;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Interfaces;
using Jobsy.Core.Media;
using Jobsy.Core.Privacy;
using Jobsy.Core.Rules;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Jobsy.Infrastructure.Ops;

public static partial class AcceptatieGemeenteZeelandDemoEnsurer
{
    /// <summary>Column order of <see cref="SectorCountsPerGemeente"/>.</summary>
    internal static readonly IReadOnlyList<string> VacancySectorOrder =
    [
        WorkTypeLabels.Zorg, WorkTypeLabels.Winkel, WorkTypeLabels.Kantoor, WorkTypeLabels.Productie, WorkTypeLabels.Horeca,
        WorkTypeLabels.Schoonmaak, WorkTypeLabels.Bouw, WorkTypeLabels.Logistiek, WorkTypeLabels.Tuinbouw,
    ];

    /// <summary>Employer vacancies per sector over the whole province (sum of <see cref="SectorCountsPerGemeente"/>).</summary>
    internal static IReadOnlyList<(string Sector, int Count)> SectorCounts
        => VacancySectorOrder.Select((sector, k) => (sector, Kernen.Sum(kern => SectorCountsPerGemeente[kern.Name][k]))).ToList();

    private static List<string> SectorsFor(Kern kern, int salt)
        => SectorCountsPerGemeente[kern.Name]
            .SelectMany((count, k) => Enumerable.Repeat(VacancySectorOrder[k], count))
            .Select((sector, k) => (sector, order: Spread(k, salt, 1_000_000)))
            .OrderBy(x => x.order)
            .Select(x => x.sector)
            .ToList();

    private static readonly IReadOnlyDictionary<string, string> SectorEmployer = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [WorkTypeLabels.Zorg] = "zorg",
        [WorkTypeLabels.Horeca] = "branding",
        [WorkTypeLabels.Logistiek] = "sloehaven",
        [WorkTypeLabels.Tuinbouw] = "kassen",
        [WorkTypeLabels.Productie] = "kanaal",
        [WorkTypeLabels.Winkel] = "winkel",
        [WorkTypeLabels.Bouw] = "bouw",
        [WorkTypeLabels.Kantoor] = "kantoor",
        [WorkTypeLabels.Schoonmaak] = "schoon",
    };

    /// <summary>
    /// Demo employer behaviour per sector (not a source figure): applicants per vacancy, share of applications
    /// the employer reacts to, reaction delay in days, and chance an invite ends in a hire.
    /// </summary>
    private sealed record SectorBehaviour(double Demand, int RespondPercent, int MinDays, int MaxDays, int HirePercent);

    private static readonly IReadOnlyDictionary<string, SectorBehaviour> Behaviour = new Dictionary<string, SectorBehaviour>(StringComparer.Ordinal)
    {
        [WorkTypeLabels.Zorg] = new(0.9, 85, 1, 4, 55),
        [WorkTypeLabels.Horeca] = new(1.8, 55, 1, 3, 40),
        [WorkTypeLabels.Logistiek] = new(2.2, 70, 2, 5, 45),
        [WorkTypeLabels.Tuinbouw] = new(1.1, 50, 3, 9, 35),
        [WorkTypeLabels.Winkel] = new(2.4, 65, 2, 6, 40),
        [WorkTypeLabels.Bouw] = new(0.8, 60, 3, 8, 50),
        [WorkTypeLabels.Productie] = new(1.6, 75, 2, 6, 45),
        [WorkTypeLabels.Kantoor] = new(2.6, 80, 4, 10, 35),
        [WorkTypeLabels.Schoonmaak] = new(1.0, 45, 3, 10, 40),
    };

    private const int ListingDays = 75;

    private enum DemoKind
    {
        Regular,
        Uitzend,
        Flex,
        Stage,
        Senior,
        Volunteer,
        Inclusief,
    }

    internal sealed record SeedVacancy(Guid Id, Kern Kern, string Sector, GeoPoint Location, DateTime PublishedAtUtc, DateTime ListingEndUtc, bool AcceptsApplications);

    private static DemoKind KindFor(int index)
        => Spread(index, 607, 100) switch
        {
            < 52 => DemoKind.Regular,
            < 62 => DemoKind.Uitzend,
            < 70 => DemoKind.Flex,
            < 83 => DemoKind.Stage,
            < 90 => DemoKind.Senior,
            < 94 => DemoKind.Volunteer,
            _ => DemoKind.Inclusief,
        };

    private static async Task<List<SeedVacancy>> SeedVacanciesAsync(JobsyDbContext db, DateTime now, CancellationToken ct)
    {
        var categories = await db.VacancyCategories.AsNoTracking()
            .Where(c => c.Slug == "uitzendbureau" || c.Slug == "inclusief")
            .ToDictionaryAsync(c => c.Slug, c => c.Id, ct);
        var existing = await db.Vacancies.IgnoreQueryFilters()
            .Where(v => v.DemoMunicipalityId == ProvinceId)
            .ToDictionaryAsync(v => v.Id, ct);

        var result = new List<SeedVacancy>();
        var touched = new HashSet<Guid>();
        var index = 0;
        var stageCount = 0;
        for (var g = 0; g < Kernen.Count; g++)
        {
            var kern = Kernen[g];
            var sectors = SectorsFor(kern, 601 + g);
            for (var n = 0; n < kern.Vacancies; n++, index++)
            {
                var sector = sectors[n];
                var kind = KindFor(index);
                var employerKey = kind switch
                {
                    DemoKind.Volunteer => "welzijn",
                    DemoKind.Uitzend => "uitzend",
                    _ => LocalEmployer.GetValueOrDefault((kern.Name, sector)) ?? SectorEmployer[sector],
                };
                var r = Spread(index, 641, 300);
                var published = now.AddDays(-(2 + (r * r / 310))).AddHours(-Spread(index, 643, 10));
                var title = TitleFor(sector, kind);
                var v = Upsert(db, existing, Id($"vacancy:{kern.Name}:{n}"), Id("company:" + employerKey), kern, index);
                touched.Add(v.Id);
                v.Title = title;
                v.Description = $"{title} in {kern.Name}. Demovacature voor de gemeente-acceptatie.";
                v.HourlyWage = kind is DemoKind.Stage or DemoKind.Volunteer ? 0m : 14.40m + (Spread(index, 37, 500) / 100m);
                v.WorkTypeLabels = sector;
                v.WorkTypes = WorkTypeLabels.Parse(sector);
                v.Status = VacancyStatus.Active;
                v.CreatedAtUtc = published.AddDays(-1);
                v.PublishedAtUtc = published;
                v.ClosedAtUtc = null;
                v.StartDate = DateOnly.FromDateTime(published);
                v.EndDate = DateOnly.FromDateTime(published.AddDays(ListingDays));
                v.Kind = kind switch
                {
                    DemoKind.Flex => VacancyKind.Flex,
                    DemoKind.Stage => VacancyKind.Internship,
                    DemoKind.Volunteer => VacancyKind.Volunteer,
                    _ => VacancyKind.Regular,
                };
                v.CategoryId = kind switch
                {
                    DemoKind.Uitzend when categories.TryGetValue("uitzendbureau", out var u) => u,
                    DemoKind.Inclusief when categories.TryGetValue("inclusief", out var c) => c,
                    _ => null,
                };
                v.SuitableFor65Plus = kind == DemoKind.Senior;
                v.RequiredTransport = Spread(index, 653, 5) == 1 ? TransportMode.Car : TransportMode.None;
                v.RequiredDrivingLicense = Spread(index, 659, 6) == 2 ? "B" : null;
                v.MinHoursPerWeek = kind is DemoKind.Senior or DemoKind.Volunteer ? 4 + Spread(index, 43, 3) * 4 : 8 + Spread(index, 43, 4) * 4;
                v.MaxHoursPerWeek = v.MinHoursPerWeek + 8 + Spread(index, 47, 3) * 4;
                v.ScheduleJson = ScheduleFor(index);
                v.FlexibleTimes = kind == DemoKind.Flex;
                var fields = new Dictionary<string, string>();
                if (kind is not (DemoKind.Stage or DemoKind.Volunteer))
                {
                    fields[VacancyCategoryExtraFields.ContractType] = kind switch
                    {
                        DemoKind.Uitzend => "Tijdelijk",
                        DemoKind.Flex => "Oproep",
                        _ => Spread(index, 661, 3) == 0 ? "Vast" : "Tijdelijk",
                    };
                }

                if (kind == DemoKind.Stage)
                {
                    fields[VacancyCategoryExtraFields.EducationLevel] = (stageCount++ % 3) switch { 0 => "MBO", 1 => "VMBO", _ => "HBO" };
                }

                if (kind == DemoKind.Senior)
                {
                    fields[VacancyCategoryExtraFields.PhysicalLoad] = Spread(index, 107, 10) < 6 ? "Licht" : "Middel";
                }

                v.CategoryFieldsJson = JsonSerializer.Serialize(fields);
                result.Add(new SeedVacancy(v.Id, kern, sector, v.Location!, published, published.AddDays(ListingDays), true));
            }
        }

        SeedMunicipalityVacancies(db, existing, touched, result, now);
        foreach (var stale in existing.Values.Where(v => !touched.Contains(v.Id)))
        {
            stale.Status = VacancyStatus.Archived;
            stale.ClosedAtUtc ??= now;
        }

        await db.SaveChangesAsync(ct);
        return result;
    }

    private static void SeedMunicipalityVacancies(
        JobsyDbContext db,
        Dictionary<Guid, Vacancy> existing,
        HashSet<Guid> touched,
        List<SeedVacancy> result,
        DateTime now)
    {
        (string Key, string Title, string Sector, string Place, VacancyStatus Status, int PublishedDaysAgo, int? ClosedDaysAgo, string Contract)[] rows =
        [
            ("buitendienst", "Medewerker buitendienst groen", WorkTypeLabels.Tuinbouw, "Goes", VacancyStatus.Active, 18, null, "Tijdelijk"),
            ("klantcontact", "Medewerker klantcontactcentrum", WorkTypeLabels.Kantoor, "Goes", VacancyStatus.Active, 9, null, "Vast"),
            ("schoonmaak", "Schoonmaker stadskantoor", WorkTypeLabels.Schoonmaak, "Goes", VacancyStatus.PendingApproval, 0, null, "Tijdelijk"),
            ("zwembad", "Toezichthouder zwembad", WorkTypeLabels.Horeca, "Goes", VacancyStatus.Draft, 0, null, "Oproep"),
            ("milieustraat", "Medewerker milieustraat", WorkTypeLabels.Logistiek, "Goes", VacancyStatus.Fulfilled, 95, 61, "Vast"),
            ("bibliotheek", "Assistent bibliotheek", WorkTypeLabels.Kantoor, "Goes", VacancyStatus.Archived, 140, 100, "Tijdelijk"),
        ];

        for (var i = 0; i < rows.Length; i++)
        {
            var r = rows[i];
            var kern = KernOf(r.Place);
            var v = Upsert(db, existing, Id("gm-vacancy:" + r.Key), GemeenteCompanyId(r.Place), kern, 500 + i);
            touched.Add(v.Id);
            var published = r.Status is VacancyStatus.Draft or VacancyStatus.PendingApproval ? (DateTime?)null : now.AddDays(-r.PublishedDaysAgo);
            v.Title = r.Title;
            v.Description = $"{r.Title} bij de gemeente in {r.Place}. Demovacature voor de gemeente-acceptatie.";
            v.HourlyWage = 15.20m + i;
            v.WorkTypeLabels = r.Sector;
            v.WorkTypes = WorkTypeLabels.Parse(r.Sector);
            v.Status = r.Status;
            v.CreatedAtUtc = (published ?? now).AddDays(-3);
            v.PublishedAtUtc = published;
            v.ClosedAtUtc = r.ClosedDaysAgo is { } c ? now.AddDays(-c) : null;
            v.StartDate = DateOnly.FromDateTime(published ?? now);
            v.EndDate = DateOnly.FromDateTime(now.AddMonths(3));
            v.Kind = VacancyKind.Regular;
            v.CategoryId = null;
            v.SuitableFor65Plus = false;
            v.MinHoursPerWeek = 24;
            v.MaxHoursPerWeek = 32;
            v.ScheduleJson = ScheduleFor(i * 2);
            v.CategoryFieldsJson = JsonSerializer.Serialize(new Dictionary<string, string>
            {
                [VacancyCategoryExtraFields.ContractType] = r.Contract,
                [Gemeente.MunicipalityVacancyService.PlaceFieldKey] = r.Place,
                [Gemeente.MunicipalityVacancyService.SalaryFieldKey] = "€ " + v.HourlyWage.ToString("0.00", CultureInfo.GetCultureInfo("nl-NL")) + " per uur",
            });
            if (published is { } p)
            {
                result.Add(new SeedVacancy(v.Id, kern, r.Sector, v.Location!, p, v.ClosedAtUtc ?? now, false));
            }
        }
    }

    private static Vacancy Upsert(JobsyDbContext db, Dictionary<Guid, Vacancy> existing, Guid id, Guid companyId, Kern kern, int index)
    {
        if (!existing.TryGetValue(id, out var v))
        {
            v = new Vacancy { Id = id, CreatedVia = VacancySource.Manual, ContentModerationPassed = true };
            db.Vacancies.Add(v);
            existing[id] = v;
        }

        v.CompanyId = companyId;
        v.Location = Near(kern, index, 0.0018);
        v.IsTestData = true;
        v.MaxApplications = 5;
        v.DemoMunicipalityId = ProvinceId;
        return v;
    }

    private static string TitleFor(string sector, DemoKind kind)
    {
        var baseTitle = sector switch
        {
            WorkTypeLabels.Zorg => "Helpende in de thuiszorg",
            WorkTypeLabels.Horeca => "Medewerker bediening",
            WorkTypeLabels.Logistiek => "Orderpicker",
            WorkTypeLabels.Tuinbouw => "Medewerker kas",
            WorkTypeLabels.Winkel => "Winkelmedewerker",
            WorkTypeLabels.Bouw => "Bouwplaatsmedewerker",
            WorkTypeLabels.Productie => "Productiemedewerker",
            WorkTypeLabels.Kantoor => "Administratief medewerker",
            _ => "Schoonmaker",
        };
        return kind switch
        {
            DemoKind.Stage => "Stage: " + baseTitle.ToLowerInvariant(),
            DemoKind.Volunteer => "Vrijwilliger: " + baseTitle.ToLowerInvariant(),
            _ => baseTitle,
        };
    }

    private static string ScheduleFor(int index)
    {
        var payload = new SchedulePayload();
        var evening = index % 3 == 0;
        foreach (var day in new[] { "Ma", "Di", "Wo", "Do", "Vr" })
        {
            payload.Slots[day] = evening ? ["Avond"] : ["Ochtend", "Middag"];
        }

        if (index % 4 == 1)
        {
            payload.Slots["Za"] = ["Middag"];
        }

        return JsonSerializer.Serialize(payload, CamelJson);
    }

    private sealed record PlannedEvent(DateTime AtUtc, ApplicationStatus? Status);

    private sealed record PlannedApplication(DemoSeeker Seeker, DateTime CreatedAtUtc, List<PlannedEvent> Events);

    /// <summary>
    /// Demo candidates apply after onboarding; employers react per sector through the real status
    /// transitions (viewed, invited, rejected, hired). A hire fills the vacancy; open applications then
    /// become "filled elsewhere". Applications without any reaction stay pending.
    /// </summary>
    private static async Task<int> SeedApplicationsAsync(
        JobsyDbContext db,
        List<SeedVacancy> vacancies,
        List<DemoSeeker> seekers,
        DateTime now,
        CancellationToken ct)
    {
        var ready = seekers.Where(s => s.ReadyAtUtc is not null).ToList();
        var applicationsPerSeeker = new Dictionary<Guid, int>();
        var vacancyRows = await db.Vacancies.IgnoreQueryFilters()
            .Where(v => v.DemoMunicipalityId == ProvinceId)
            .ToDictionaryAsync(v => v.Id, ct);
        var count = 0;
        var seq = 0;

        for (var vi = 0; vi < vacancies.Count; vi++)
        {
            var vacancy = vacancies[vi];
            var row = vacancyRows[vacancy.Id];
            var behaviour = Behaviour[vacancy.Sector];
            var horizon = vacancy.ListingEndUtc < now ? vacancy.ListingEndUtc : now;
            var planned = new List<PlannedApplication>();
            if (vacancy.AcceptsApplications)
            {
                var kindFactor = row.Kind switch { VacancyKind.Internship => 0.6, VacancyKind.Volunteer => 0.5, _ => 1.0 };
                var target = Math.Min(row.MaxApplications, (int)(behaviour.Demand * kindFactor * (0.2 + (Spread(vi, 701, 160) / 100.0))));
                var pool = ready
                    .Where(s => s.Kern.Region == vacancy.Kern.Region)
                    .OrderBy(s => s.Roles.Contains(vacancy.Sector) ? 0 : 1)
                    .ThenBy(s => Spread((s.Index * 7) + vi, 613, 1000))
                    .ToList();
                foreach (var seeker in pool)
                {
                    if (planned.Count >= target)
                    {
                        break;
                    }

                    if (applicationsPerSeeker.GetValueOrDefault(seeker.Id) >= 3)
                    {
                        continue;
                    }

                    var from = seeker.ReadyAtUtc!.Value > vacancy.PublishedAtUtc ? seeker.ReadyAtUtc.Value : vacancy.PublishedAtUtc;
                    var created = from.AddHours(6 + Spread((seeker.Index * 31) + vi, 617, 24 * 18));
                    if (created > horizon.AddHours(-6))
                    {
                        continue;
                    }

                    seq++;
                    planned.Add(new PlannedApplication(seeker, created, PlanEmployer(behaviour, created, seq)));
                    applicationsPerSeeker[seeker.Id] = applicationsPerSeeker.GetValueOrDefault(seeker.Id) + 1;
                }
            }

            var filledAt = planned
                .SelectMany(p => p.Events.Where(e => e.Status == ApplicationStatus.Hired && e.AtUtc <= horizon).Select(e => (DateTime?)e.AtUtc))
                .Min();
            foreach (var plan in planned.OrderBy(p => p.CreatedAtUtc))
            {
                if (filledAt is { } f && plan.CreatedAtUtc >= f)
                {
                    continue;
                }

                AddApplication(db, vacancy, plan, filledAt, horizon);
                count++;
            }

            if (!GemeenteCompanyIds.Contains(row.CompanyId))
            {
                if (filledAt is { } filled)
                {
                    row.Status = VacancyStatus.Fulfilled;
                    row.ClosedAtUtc = filled;
                    row.EndDate = DateOnly.FromDateTime(filled);
                }
                else if (vacancy.ListingEndUtc <= now)
                {
                    row.Status = VacancyStatus.Archived;
                    row.ClosedAtUtc = vacancy.ListingEndUtc;
                }
            }

            AddClicks(db, vacancy, planned, seekers, behaviour, vi, filledAt ?? horizon);
        }

        await db.SaveChangesAsync(ct);
        return count;
    }

    private static List<PlannedEvent> PlanEmployer(SectorBehaviour behaviour, DateTime created, int seq)
    {
        var events = new List<PlannedEvent>();
        if (Spread(seq, 619, 100) >= behaviour.RespondPercent)
        {
            return events;
        }

        var reacted = created
            .AddDays(behaviour.MinDays + Spread(seq, 621, behaviour.MaxDays - behaviour.MinDays + 1))
            .AddHours(Spread(seq, 623, 8));
        events.Add(new PlannedEvent(reacted.AddHours(-(2 + Spread(seq, 625, 18))), null));
        if (Spread(seq, 627, 100) < 35)
        {
            events.Add(new PlannedEvent(reacted, ApplicationStatus.Rejected));
            return events;
        }

        events.Add(new PlannedEvent(reacted, ApplicationStatus.EmployerContacting));
        if (Spread(seq, 629, 100) < behaviour.HirePercent)
        {
            events.Add(new PlannedEvent(reacted.AddDays(5 + Spread(seq, 631, 16)), ApplicationStatus.Hired));
        }
        else if (Spread(seq, 633, 100) < 50)
        {
            events.Add(new PlannedEvent(reacted.AddDays(7 + Spread(seq, 637, 8)), ApplicationStatus.Rejected));
        }

        return events;
    }

    private static void AddApplication(JobsyDbContext db, SeedVacancy vacancy, PlannedApplication plan, DateTime? filledAt, DateTime horizon)
    {
        var seeker = plan.Seeker;
        var mode = TravelReach.Fastest(TransportLabels.ParseMany(seeker.Transport));
        var (minutes, km) = TravelReach.Estimate(
            seeker.Home.Latitude, seeker.Home.Longitude, vacancy.Location.Latitude, vacancy.Location.Longitude, mode);
        var created = plan.CreatedAtUtc;
        var app = new Application
        {
            Id = Id($"application:{vacancy.Id}:{seeker.Id}"),
            VacancyId = vacancy.Id,
            CandidateUserId = seeker.Id,
            CandidateName = seeker.Name,
            CandidateEmail = seeker.Email,
            CandidateCity = seeker.Kern.Name,
            PreferredTransport = seeker.Transport,
            EstimatedTravelMinutes = minutes,
            DistanceKm = Math.Round(km, 1),
            CandidateAgeYears = seeker.Age,
            SnapshotDateOfBirth = seeker.DateOfBirth,
            SnapshotHomeLatitude = seeker.Home.Latitude,
            SnapshotHomeLongitude = seeker.Home.Longitude,
            ConsentAcceptedAt = created,
            ConsentVersion = PrivacyConstants.CurrentConsentVersion,
            WorkPermitConfirmed = true,
            EmailVerifiedAt = created,
            CreatedAt = created,
            DemoMunicipalityId = ProvinceId,
        };
        db.Applications.Add(app);
        db.ApplicationStatusHistories.Add(
            ApplicationStatusTransitions.CreateCreated(app, ApplicationStatusActorKind.Candidate, seeker.Id, created));

        var cutoff = filledAt ?? horizon;
        foreach (var e in plan.Events)
        {
            var isWinningHire = filledAt is { } f && e.Status == ApplicationStatus.Hired && e.AtUtc == f;
            if (e.AtUtc > cutoff || (e.AtUtc == cutoff && !isWinningHire))
            {
                break;
            }

            if (e.Status is null)
            {
                db.ApplicationStatusHistories.Add(ApplicationStatusTransitions.NewEmployerViewed(app.Id, null, e.AtUtc));
                continue;
            }

            var row = ApplicationStatusTransitions.SetStatus(app, e.Status.Value, ApplicationStatusActorKind.Employer, null, e.AtUtc);
            if (row is not null)
            {
                db.ApplicationStatusHistories.Add(row);
            }
        }

        if (filledAt is { } filled && app.Status is ApplicationStatus.Pending or ApplicationStatus.EmployerContacting)
        {
            var row = ApplicationStatusTransitions.SetStatus(
                app, ApplicationStatus.FilledElsewhere, ApplicationStatusActorKind.System, null, filled, setRespondedAt: false);
            if (row is not null)
            {
                db.ApplicationStatusHistories.Add(row);
            }
        }
    }

    private static void AddClicks(
        JobsyDbContext db,
        SeedVacancy vacancy,
        List<PlannedApplication> planned,
        List<DemoSeeker> seekers,
        SectorBehaviour behaviour,
        int vi,
        DateTime until)
    {
        var clicks = 0;
        foreach (var plan in planned.Where(p => p.CreatedAtUtc < until))
        {
            db.VacancyClicks.Add(new VacancyClick
            {
                Id = Id($"click:{vacancy.Id}:{clicks++}"),
                VacancyId = vacancy.Id,
                UserId = plan.Seeker.Id,
                CreatedAt = plan.CreatedAtUtc.AddMinutes(-(5 + Spread(plan.Seeker.Index + vi, 701, 175))),
                DemoMunicipalityId = ProvinceId,
            });
        }

        var viewers = seekers.Where(s => s.Kern.Region == vacancy.Kern.Region).ToList();
        var extra = 2 + Spread(vi, 643, Math.Max(2, (int)(behaviour.Demand * 5)));
        var span = Math.Max(1, (until - vacancy.PublishedAtUtc).TotalHours);
        for (var c = 0; c < extra && viewers.Count > 0; c++)
        {
            var viewer = viewers[Spread((vi * 17) + c, 647, viewers.Count)];
            var at = vacancy.PublishedAtUtc.AddHours(span * (c + 1) / (extra + 1));
            if (at < viewer.StartedAtUtc)
            {
                continue;
            }

            db.VacancyClicks.Add(new VacancyClick
            {
                Id = Id($"click:{vacancy.Id}:{clicks++}"),
                VacancyId = vacancy.Id,
                UserId = viewer.Id,
                CreatedAt = at,
                DemoMunicipalityId = ProvinceId,
            });
        }
    }

    /// <summary>
    /// Match snapshots from the production scorer, over this gemeente's open demo vacancies only
    /// (the public discovery index never contains them). Skipped when no service provider is given.
    /// </summary>
    private static async Task<int> SeedMatchSnapshotsAsync(
        JobsyDbContext db,
        IServiceProvider? services,
        List<DemoSeeker> seekers,
        ILogger logger,
        CancellationToken ct)
    {
        var matcher = services?.GetService<IProfileVacancyMatchService>();
        var snapshots = services?.GetService<ICandidateMatchSnapshotService>();
        if (matcher is null || snapshots is null)
        {
            logger.LogInformation("Zeeland demo: no match services available, match snapshots skipped.");
            return 0;
        }

        if (services!.GetService<JobsyDbContext>() is { } scoped)
        {
            scoped.DemoMunicipalityScopeId = ProvinceId;
        }

        var open = await db.Vacancies.AsNoTracking()
            .Include(v => v.Company)
            .Include(v => v.IntermediaryCompany)
            .Where(v => v.DemoMunicipalityId == ProvinceId && v.Status == VacancyStatus.Active)
            .ToListAsync(ct);
        var records = open.Select(VacancyDiscoveryIndex.ToRecord).ToList();
        var written = 0;
        foreach (var seeker in seekers.Where(s => s.ReadyAtUtc is not null))
        {
            var context = await matcher.TryLoadForUserIdAsync(seeker.Id, ct);
            if (context is null)
            {
                continue;
            }

            var transport = TravelReach.Fastest(TransportLabels.ParseMany(context.Prefs.PreferredTransport));
            var scored = await matcher.ScoreAsync(
                context,
                records.Select(record =>
                {
                    int? travel = null;
                    if (context.HomeLatitude is double lat && context.HomeLongitude is double lng)
                    {
                        travel = TravelReach.Estimate(lat, lng, record.Latitude, record.Longitude, transport).TravelMinutes;
                    }

                    return (record, travel);
                }),
                ct);
            var byId = records.ToDictionary(r => r.Id);
            var matches = new List<CandidateMatchedVacancyDto>();
            foreach (var match in ProfileVacancyMatchCalculator.RankScored(scored.Values))
            {
                if (!byId.TryGetValue(match.VacancyId, out var record))
                {
                    continue;
                }

                var why = match.Why.Select(w => w.Text).ToList();
                if (match.IsBroadMatch
                    && !string.IsNullOrWhiteSpace(match.MatchRationale)
                    && !why.Contains(match.MatchRationale, StringComparer.Ordinal))
                {
                    why.Insert(0, match.MatchRationale);
                }

                matches.Add(new CandidateMatchedVacancyDto(
                    record.Id,
                    record.Title,
                    record.CompanyName,
                    VacancyImageUrls.ForCard(record.ImageUrl, record.CompanyLogoUrl, record.Id, record.WorkTypeLabelList?.FirstOrDefault(), record.OccupationEscoId, record.Title),
                    VacancyImageUrls.Normalize(record.CompanyLogoUrl),
                    match.TotalPercent,
                    match.ColorBand,
                    why,
                    match.Gaps.Select(g => g.Text).ToList(),
                    match.IsBroadMatch,
                    match.MatchRationale,
                    match.Gaps.Select(g => $"{g.Kind}:{g.Code}").ToList()));
            }

            await snapshots.SaveComputedAsync(seeker.Id, matches, await snapshots.ComputeInputFingerprintAsync(seeker.Id, ct), ct);
            written++;
        }

        return written;
    }
}
