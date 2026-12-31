using System.Diagnostics;
using Jobsy.Core.Entities;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Rules;
using Jobsy.Core.Scholen;
using Jobsy.Core.ValueObjects;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Gemeente;
using Jobsy.Infrastructure.Ops;
using Jobsy.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Jobsy.Tests.Gemeente;

/// <summary>
/// The Zeeland demo dashboard is fed by real records (pupil answers, onboarding, tests, applications with
/// status history, clicks) that run through the production pipelines; these tests pin that down.
/// </summary>
public sealed class ZeelandDemoRecordsTests(ITestOutputHelper output)
{
    private static readonly DateTime Now = MunicipalityDashboardTests.Now;
    private static readonly Guid M = AcceptatieGemeenteZeelandDemoEnsurer.ProvinceId;

    [Fact]
    public async Task Seed_is_fast_and_matches_the_source_proportions()
    {
        await using var host = ZeelandDemoHost.Create();
        var watch = Stopwatch.StartNew();
        Assert.True(await host.SeedAsync(Now));
        output.WriteLine($"Zeeland demo seed: {watch.ElapsedMilliseconds} ms");

        await using var db = host.Open();
        var seekers = await db.Users.IgnoreQueryFilters().Where(u => u.DemoMunicipalityId == M && u.IsActive).ToListAsync();
        Assert.Equal(480, seekers.Count);
        Assert.All(seekers, u =>
        {
            Assert.True(u.IsTestAccount);
            Assert.False(u.OpenForWork);
            Assert.EndsWith("@jobsy.local", u.Email, StringComparison.Ordinal);
        });

        var expectedSeekers = new Dictionary<string, int>
        {
            ["Middelburg"] = 67,
            ["Vlissingen"] = 61,
            ["Veere"] = 29,
            ["Goes"] = 54,
            ["Kapelle"] = 18,
            ["Borsele"] = 31,
            ["Reimerswaal"] = 31,
            ["Terneuzen"] = 75,
            ["Hulst"] = 37,
            ["Sluis"] = 31,
            ["Schouwen-Duiveland"] = 46,
        };
        var expectedVacancies = new Dictionary<string, int>
        {
            ["Middelburg"] = 66,
            ["Vlissingen"] = 52,
            ["Veere"] = 23,
            ["Goes"] = 89,
            ["Kapelle"] = 16,
            ["Borsele"] = 27,
            ["Reimerswaal"] = 31,
            ["Terneuzen"] = 83,
            ["Hulst"] = 23,
            ["Sluis"] = 25,
            ["Schouwen-Duiveland"] = 39,
        };
        Assert.Equal(expectedSeekers, AcceptatieGemeenteZeelandDemoEnsurer.Kernen.ToDictionary(k => k.Name, k => k.Seekers));
        Assert.Equal(expectedVacancies, AcceptatieGemeenteZeelandDemoEnsurer.Kernen.ToDictionary(k => k.Name, k => k.Vacancies));

        var vacancies = await db.Vacancies.IgnoreQueryFilters().Where(v => v.DemoMunicipalityId == M).ToListAsync();
        Assert.Equal(480, vacancies.Count);
        var employerVacancies = vacancies.Where(v => v.CompanyId != AcceptatieGemeenteZeelandDemoEnsurer.HrCompanyId).ToList();
        Assert.Equal(474, employerVacancies.Count);
        var perSector = employerVacancies.GroupBy(v => v.WorkTypeLabels).ToDictionary(g => g.Key!, g => g.Count());
        Assert.Equal(AcceptatieGemeenteZeelandDemoEnsurer.SectorCounts.Where(s => s.Count > 0).ToDictionary(s => s.Sector, s => s.Count), perSector);
        foreach (var kern in AcceptatieGemeenteZeelandDemoEnsurer.Kernen)
        {
            var ids = Enumerable.Range(0, kern.Vacancies).Select(n => AcceptatieGemeenteZeelandDemoEnsurer.Id($"vacancy:{kern.Name}:{n}")).ToHashSet();
            var mine = employerVacancies.Where(v => ids.Contains(v.Id)).ToList();
            Assert.Equal(kern.Vacancies, mine.Count);
            var expected = AcceptatieGemeenteZeelandDemoEnsurer.VacancySectorOrder
                .Select((sector, k) => (sector, count: AcceptatieGemeenteZeelandDemoEnsurer.SectorCountsPerGemeente[kern.Name][k]))
                .Where(x => x.count > 0)
                .ToDictionary(x => x.sector, x => x.count);
            Assert.Equal(expected, mine.GroupBy(v => v.WorkTypeLabels!).ToDictionary(g => g.Key, g => g.Count()));
        }

        Assert.Contains(employerVacancies, v => v.CompanyId == AcceptatieGemeenteZeelandDemoEnsurer.Id("company:renesse"));
        Assert.Contains(employerVacancies, v => v.CompanyId == AcceptatieGemeenteZeelandDemoEnsurer.Id("company:sloegebied"));
        Assert.True(employerVacancies.Select(v => v.CompanyId).Distinct().Count() >= 8);
        Assert.Contains(employerVacancies, v => v.Kind == VacancyKind.Internship);
        Assert.Contains(employerVacancies, v => v.Kind == VacancyKind.Volunteer);
        Assert.Contains(employerVacancies, v => v.Kind == VacancyKind.Flex);
        Assert.Contains(employerVacancies, v => v.SuitableFor65Plus);
        Assert.All(employerVacancies.Where(v => v.Kind is VacancyKind.Internship or VacancyKind.Volunteer), v => Assert.Equal(0m, v.HourlyWage));

        db.DemoMunicipalityScopeId = M;
        var seekerIds = seekers.Select(s => s.Id).ToList();
        output.WriteLine($"Seekers {seekers.Count}; onboarding finished {await db.CandidateOnboardings.CountAsync(o => seekerIds.Contains(o.UserId) && o.FinishReached)}; competency tests {await db.CandidateCompetencies.CountAsync(c => seekerIds.Contains(c.UserId))}; career tests {await db.CandidateCareerInterests.CountAsync(c => seekerIds.Contains(c.UserId))}; match snapshots {await db.CandidateMatchSnapshots.CountAsync(s => seekerIds.Contains(s.UserId))}");
        output.WriteLine("Vacancies: " + string.Join(", ", vacancies.GroupBy(v => v.Status).Select(g => $"{g.Key} {g.Count()}")));
        output.WriteLine("Applications: " + string.Join(", ", (await db.Applications.ToListAsync()).GroupBy(a => a.Status).Select(g => $"{g.Key} {g.Count()}")) + $"; history {await db.ApplicationStatusHistories.CountAsync()}; clicks {await db.VacancyClicks.CountAsync()}");
        output.WriteLine($"Pupil codes {await db.PupilCodes.CountAsync()}; completed {await db.PupilCodes.CountAsync(c => c.Status == PupilCodeStatus.Completed)}; in progress {await db.PupilCodes.CountAsync(c => c.Status == PupilCodeStatus.InProgress)}; results {await db.PupilResults.CountAsync()}; classes {await db.SchoolClasses.CountAsync()}");

        var ages = AcceptatieGemeenteZeelandDemoEnsurer.SeekerAges();
        Assert.Equal(187, ages.Count(a => a < 25));
        Assert.Equal(141, ages.Count(a => a is >= 25 and < 45));
        Assert.Equal(152, ages.Count(a => a >= 45));
        Assert.Contains(ages, a => a >= 65);
        Assert.All(ages, a => Assert.InRange(a, 16, 74));
    }

    [Fact]
    public async Task Pupil_results_and_school_aggregates_come_from_the_pipeline()
    {
        await using var host = ZeelandDemoHost.Create();
        Assert.True(await host.SeedAsync(Now));
        await using var db = host.Open();

        var classIds = AcceptatieGemeenteZeelandDemoEnsurer.SeededClassIds().ToList();
        var codes = await db.PupilCodes.Where(c => classIds.Contains(c.SchoolClassId)).ToListAsync();
        var completed = codes.Where(c => c.Status == PupilCodeStatus.Completed).Select(c => c.Id).ToHashSet();
        var results = await db.PupilResults.Where(r => completed.Contains(r.PupilCodeId)).ToListAsync();
        Assert.Equal(completed.Count, results.Count);
        Assert.True(results.Select(r => (r.CompletedAtUtc.Year, r.CompletedAtUtc.Month)).Distinct().Count() >= 3);
        Assert.Contains(codes, c => c.Status == PupilCodeStatus.InProgress);
        Assert.All(codes, c => Assert.StartsWith("zld-demo-", c.CodeLookupHash, StringComparison.Ordinal));

        var schoolIds = AcceptatieGemeenteZeelandDemoEnsurer.Schools.Select(s => AcceptatieGemeenteZeelandDemoEnsurer.Id("school:" + s.Key)).ToList();
        var yearAggregates = await db.SchoolYearAggregates.Where(a => a.SchoolId != null && schoolIds.Contains(a.SchoolId.Value)).ToListAsync();
        var classAggregates = await db.SchoolClassAggregates.Where(a => a.SchoolId != null && schoolIds.Contains(a.SchoolId.Value)).ToListAsync();
        Assert.NotEmpty(classAggregates);
        Assert.Equal(
            completed.Count,
            yearAggregates.Where(a => a.QuestionSet == PupilQuestionSet.Groep78).Sum(a => a.CompletedCount));

        var zout = AcceptatieGemeenteZeelandDemoEnsurer.Id("school:zout");
        var smallClass = AcceptatieGemeenteZeelandDemoEnsurer.Schools.Single(s => s.Key == "zout").Classes.Single(c => c.Completed < SchoolAnonymity.MinGroupSize);
        Assert.Equal(
            smallClass.Completed,
            codes.Count(c => c.SchoolClassId == AcceptatieGemeenteZeelandDemoEnsurer.ClassId(AcceptatieGemeenteZeelandDemoEnsurer.Schools.Single(s => s.Key == "zout"), smallClass) && c.Status == PupilCodeStatus.Completed));
        Assert.Contains(classAggregates, a => a.SchoolId == zout);
        Assert.DoesNotContain(classAggregates, a => a.SchoolId == zout && a.ClassLabel == smallClass.Name);
        var kreek = AcceptatieGemeenteZeelandDemoEnsurer.Id("school:kreek");
        Assert.DoesNotContain(classAggregates, a => a.SchoolId == kreek);
        var vloedlijn = AcceptatieGemeenteZeelandDemoEnsurer.Id("school:vloedlijn");
        Assert.Equal(
            MunicipalityConsentStatus.Declined,
            (await db.MunicipalitySchoolLinks.SingleAsync(l => l.SchoolId == vloedlijn)).ConsentStatus);

        Assert.False(await db.SchoolYearAggregates.AnyAsync(a => a.SchoolId == null && a.CompletedCount > 0));
    }

    [Fact]
    public async Task Demo_schools_have_real_names_marked_demo_and_brin_codes_that_never_match_a_real_school()
    {
        await using var host = ZeelandDemoHost.Create();
        Assert.True(await host.SeedAsync(Now));
        await using var db = host.Open();

        var schools = await db.Schools.Where(s => s.DemoMunicipalityId == M).ToListAsync();
        Assert.Equal(AcceptatieGemeenteZeelandDemoEnsurer.Schools.Count, schools.Count);
        Assert.All(schools, s =>
        {
            Assert.EndsWith(" (Demo)", s.Name, StringComparison.Ordinal);
            Assert.StartsWith("DEMO-ZLD-", s.BrinCode, StringComparison.Ordinal);
            Assert.Null(MunicipalitySchoolPortalService.NormalizeBrin(s.BrinCode));
        });
    }

    [Fact]
    public async Task Applications_follow_the_real_status_flow_with_dated_history()
    {
        await using var host = ZeelandDemoHost.Create();
        Assert.True(await host.SeedAsync(Now));
        await using var db = host.Open();
        db.DemoMunicipalityScopeId = M;

        var apps = await db.Applications.ToListAsync();
        Assert.True(apps.Count > 150, $"applications: {apps.Count}");
        Assert.All(apps, a => Assert.Equal(M, a.DemoMunicipalityId));
        foreach (var status in new[] { ApplicationStatus.Pending, ApplicationStatus.Rejected, ApplicationStatus.EmployerContacting, ApplicationStatus.Hired, ApplicationStatus.FilledElsewhere })
        {
            Assert.Contains(apps, a => a.Status == status);
        }

        var history = (await db.ApplicationStatusHistories.ToListAsync()).ToLookup(h => h.ApplicationId);
        foreach (var app in apps)
        {
            var rows = history[app.Id].OrderBy(h => h.OccurredAtUtc).ToList();
            Assert.Equal(ApplicationStatusEventKind.Created, rows[0].Kind);
            Assert.Equal(app.CreatedAt, rows[0].OccurredAtUtc);
            Assert.All(rows, r => Assert.True(r.OccurredAtUtc <= Now));
            var last = rows.LastOrDefault(r => r.Kind == ApplicationStatusEventKind.StatusChanged);
            Assert.Equal(app.Status, last?.ToStatus ?? ApplicationStatus.Pending);
        }

        var vacancies = await db.Vacancies.Where(v => v.DemoMunicipalityId == M).ToDictionaryAsync(v => v.Id);
        foreach (var hired in apps.Where(a => a.Status == ApplicationStatus.Hired))
        {
            var vacancy = vacancies[hired.VacancyId];
            Assert.Equal(VacancyStatus.Fulfilled, vacancy.Status);
            var at = history[hired.Id].Single(h => h.ToStatus == ApplicationStatus.Hired).OccurredAtUtc;
            Assert.Equal(at, vacancy.ClosedAtUtc);
            Assert.DoesNotContain(apps, a => a.VacancyId == vacancy.Id && a.CreatedAt >= at);
        }

        Assert.True(await db.VacancyClicks.CountAsync() > apps.Count);
        var sectorsWithoutReaction = vacancies.Values
            .Where(v => v.PublishedAtUtc <= Now.AddDays(-14) && v.CompanyId != AcceptatieGemeenteZeelandDemoEnsurer.HrCompanyId)
            .Where(v => !apps.Any(a => a.VacancyId == v.Id && a.CreatedAt <= v.PublishedAtUtc!.Value.AddDays(14)))
            .Select(v => v.WorkTypeLabels)
            .Distinct()
            .Count();
        Assert.True(sectorsWithoutReaction >= 3);
    }

    [Fact]
    public async Task Candidate_tests_are_stored_like_the_app_but_never_reach_norming_or_research()
    {
        await using var host = ZeelandDemoHost.Create();
        Assert.True(await host.SeedAsync(Now));
        await using var db = host.Open();
        db.DemoMunicipalityScopeId = M;

        var seekerIds = await db.Users.Where(u => u.DemoMunicipalityId == M).Select(u => u.Id).ToListAsync();
        var competencies = await db.CandidateCompetencies.Where(c => seekerIds.Contains(c.UserId)).ToListAsync();
        var interests = await db.CandidateCareerInterests.Where(c => seekerIds.Contains(c.UserId)).ToListAsync();
        Assert.True(competencies.Count > 100);
        Assert.True(interests.Count > 80);
        Assert.All(competencies, c =>
        {
            Assert.Equal(CandidateCompetencyStatuses.Completed, c.Status);
            Assert.NotNull(c.ModuleScoresJson);
            Assert.NotNull(c.SamenwerkenPercent);
        });
        Assert.All(interests, c => Assert.False(string.IsNullOrEmpty(c.HollandCode)));

        Assert.Equal(0, await db.PsychometricResponses.CountAsync());
        var someone = competencies[0].UserId;
        var version = competencies[0].QuickScanVersion;
        var answers = QuickScanAssessmentBridge.ParseAnswers(AssessmentKind.Competence, competencies[0].AnswersJson, version);
        Assert.Empty(await AssessmentModuleSession.AnonymousAnswersAsync(
            db, someone, AssessmentKind.Competence, version, answers, false, null, Now, default));
    }

    [Fact]
    public async Task Demo_people_applications_and_clicks_are_invisible_outside_the_gemeente_scope()
    {
        await using var host = ZeelandDemoHost.Create();
        Assert.True(await host.SeedAsync(Now));
        await using var plain = host.Open();
        await using var other = host.Open();
        other.DemoMunicipalityScopeId = Guid.NewGuid();

        Assert.True(await plain.Users.IgnoreQueryFilters().CountAsync(u => u.DemoMunicipalityId == M) >= 480);
        Assert.True(await plain.Applications.IgnoreQueryFilters().AnyAsync(a => a.DemoMunicipalityId == M));
        Assert.True(await plain.VacancyClicks.IgnoreQueryFilters().AnyAsync(c => c.DemoMunicipalityId == M));
        foreach (var db in new[] { plain, other })
        {
            Assert.Equal(0, await db.Users.CountAsync(u => u.DemoMunicipalityId != null));
            Assert.Equal(0, await db.Applications.CountAsync());
            Assert.Equal(0, await db.VacancyClicks.CountAsync());
            Assert.Equal(0, await db.Vacancies.CountAsync(v => v.DemoMunicipalityId != null));
        }
    }

    [Fact]
    public async Task Match_snapshots_use_the_production_scorer_on_demo_vacancies_only()
    {
        await using var host = ZeelandDemoHost.Create();
        Assert.True(await host.SeedAsync(Now));
        await using var db = host.Open();
        db.DemoMunicipalityScopeId = M;

        var demoVacancyIds = (await db.Vacancies.Where(v => v.DemoMunicipalityId == M).Select(v => v.Id).ToListAsync()).ToHashSet();
        var seekerIds = await db.Users.Where(u => u.DemoMunicipalityId == M).Select(u => u.Id).ToListAsync();
        var snapshots = await db.CandidateMatchSnapshots.Where(s => seekerIds.Contains(s.UserId)).ToListAsync();
        Assert.True(snapshots.Count > 100, $"snapshots: {snapshots.Count}");
        var matches = snapshots.SelectMany(s => CandidateMatchSnapshotJson.Deserialize(s.MatchesJson)).ToList();
        Assert.NotEmpty(matches);
        Assert.All(matches, m => Assert.Contains(m.Id, demoVacancyIds));
    }

    [Fact]
    public async Task Seed_is_idempotent_within_a_month()
    {
        await using var host = ZeelandDemoHost.Create();
        Assert.True(await host.SeedAsync(Now));
        var first = await SnapshotAsync(host);
        Assert.True(await host.SeedAsync(Now.AddHours(1)));
        Assert.Equal(first, await SnapshotAsync(host));
    }

    [Fact]
    public async Task Reset_reseeds_demo_records_and_leaves_other_data_alone()
    {
        await using var host = ZeelandDemoHost.Create();
        Assert.True(await host.SeedAsync(Now));
        var before = await SnapshotAsync(host);

        var realUser = Guid.NewGuid();
        var realVacancy = Guid.NewGuid();
        var realApplication = Guid.NewGuid();
        var realSchool = Guid.NewGuid();
        var realClick = Guid.NewGuid();
        await using (var db = host.Open())
        {
            db.Users.Add(new User { Id = realUser, Email = "echt@jobsy.local", FullName = "Echt", Role = UserRole.Candidate });
            db.Vacancies.Add(new Vacancy { Id = realVacancy, CompanyId = Guid.NewGuid(), Title = "Echt", Location = new GeoPoint(51.5, 3.6), Status = VacancyStatus.Active });
            db.Applications.Add(new Application { Id = realApplication, VacancyId = realVacancy, CandidateUserId = realUser, CandidateName = "Echt", CandidateEmail = "echt@jobsy.local" });
            db.VacancyClicks.Add(new VacancyClick { Id = realClick, VacancyId = realVacancy, UserId = realUser });
            db.Schools.Add(new School { Id = realSchool, Name = "Echte school", BrinCode = "12AB" });

            var demoApp = await db.Applications.IgnoreQueryFilters().FirstAsync(a => a.DemoMunicipalityId == M);
            db.ApplicationStatusHistories.RemoveRange(db.ApplicationStatusHistories.Where(h => h.ApplicationId == demoApp.Id));
            db.Applications.Remove(demoApp);
            await db.SaveChangesAsync();
        }

        await using (var scope = host.Provider.CreateAsyncScope())
        {
            var reset = scope.ServiceProvider.GetRequiredService<IMunicipalityDemoResetService>();
            Assert.True((await reset.GetStatusAsync(M)).CanReset);
            Assert.False((await reset.GetStatusAsync(Guid.NewGuid())).CanReset);
            Assert.False((await reset.ResetAsync(Guid.NewGuid())).Ok);
            Assert.True((await reset.ResetAsync(M)).Ok);
        }

        await using (var db = host.Open())
        {
            Assert.True(await db.Users.AnyAsync(u => u.Id == realUser));
            Assert.True(await db.Vacancies.AnyAsync(v => v.Id == realVacancy));
            Assert.True(await db.Applications.AnyAsync(a => a.Id == realApplication));
            Assert.True(await db.VacancyClicks.AnyAsync(c => c.Id == realClick));
            Assert.True(await db.Schools.AnyAsync(s => s.Id == realSchool));
        }

        var after = await SnapshotAsync(host);
        Assert.Equal(before.Users, after.Users);
        Assert.Equal(before.Vacancies, after.Vacancies);
        Assert.Equal(before.PupilCodes, after.PupilCodes);
        Assert.True(after.Applications > 150);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task Reset_is_refused_outside_acceptatie_or_without_the_gemeente_feature(bool acceptatie, bool municipalities)
    {
        await using var host = ZeelandDemoHost.Create(acceptatie, municipalities);
        await using var scope = host.Provider.CreateAsyncScope();
        var reset = scope.ServiceProvider.GetRequiredService<IMunicipalityDemoResetService>();

        Assert.False((await reset.GetStatusAsync(M)).CanReset);
        Assert.False((await reset.ResetAsync(M)).Ok);
        await using var db = host.Open();
        Assert.False(await db.Users.IgnoreQueryFilters().AnyAsync(u => u.DemoMunicipalityId == M));
    }

    private sealed record Counts(int Users, int Vacancies, int Applications, int History, int Clicks, int PupilCodes, int PupilResults, int Snapshots, string ApplicationIds);

    private static async Task<Counts> SnapshotAsync(ZeelandDemoHost host)
    {
        await using var db = host.Open();
        db.DemoMunicipalityScopeId = M;
        var appIds = await db.Applications.OrderBy(a => a.Id).Select(a => a.Id).ToListAsync();
        return new Counts(
            await db.Users.CountAsync(u => u.DemoMunicipalityId == M),
            await db.Vacancies.CountAsync(v => v.DemoMunicipalityId == M),
            appIds.Count,
            await db.ApplicationStatusHistories.CountAsync(),
            await db.VacancyClicks.CountAsync(c => c.DemoMunicipalityId == M),
            await db.PupilCodes.CountAsync(),
            await db.PupilResults.CountAsync(),
            await db.CandidateMatchSnapshots.CountAsync(),
            string.Join(",", appIds));
    }
}
