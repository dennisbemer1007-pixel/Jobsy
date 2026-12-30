using System.Globalization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Gemeente;
using Jobsy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Gemeente;

/// <summary>
/// Gemeente dashboard: five tabs of anonymous totals. All small-number rules go through
/// <see cref="MunicipalityPrivacy"/>; schools only count with their own recorded consent.
/// </summary>
public sealed class MunicipalityDashboardService(JobsyDbContext db, TimeProvider? clock = null) : IMunicipalityDashboardService
{
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;

    public async Task<MunicipalityDashboardDto> GetDashboardAsync(
        Guid municipalityId,
        MunicipalityDashboardQuery query,
        CancellationToken cancellationToken = default)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var tab = MunicipalityCatalog.NormalizeTab(query.Tab);
        var period = MunicipalityPeriod.Resolve(query.Period, query.FromMonth, query.ToMonth, now);
        var compareKey = MunicipalityPeriod.NormalizeCompare(query.Compare);
        var compare = period.CompareWith(compareKey);
        var earliest = new[] { period.RangeStartUtc, compare?.RangeStartUtc ?? period.RangeStartUtc, now.AddMonths(-7) }.Min();

        var data = await MunicipalityAreaLoader.LoadAsync(db, municipalityId, now, earliest, cancellationToken);
        var consentEvents = await db.MunicipalitySchoolConsentEvents.AsNoTracking()
            .Where(e => e.MunicipalityId == municipalityId)
            .Select(e => new { e.SchoolId, e.Decision, e.AtUtc })
            .ToListAsync(cancellationToken);

        var builder = new MunicipalityDashboardBuilder(
            data,
            query,
            tab,
            period,
            compareKey,
            compare,
            consentEvents.Select(e => (e.SchoolId, e.Decision, e.AtUtc)).ToList());
        return builder.Build();
    }
}

internal sealed class MunicipalityDashboardBuilder
{
    private static readonly CultureInfo Nl = CultureInfo.GetCultureInfo("nl-NL");

    private readonly MunicipalityAreaData _data;
    private readonly string _tab;
    private readonly MunicipalityPeriod _period;
    private readonly string _compareKey;
    private readonly MunicipalityPeriod? _compare;
    private readonly IReadOnlyList<(Guid SchoolId, MunicipalityConsentStatus Decision, DateTime AtUtc)> _consentEvents;
    private readonly MunicipalityRegion? _region;
    private readonly AreaSchool? _school;
    private readonly (string Key, string Label, string ShortLabel, Jobsy.Core.Enums.PupilQuestionSet Set) _test;
    private readonly string _kind;
    private readonly string _sector;
    private readonly DateTime _end;
    private readonly DateTime? _compareEnd;

    private readonly List<AreaSchool> _schools;
    private readonly List<AreaJobSeeker> _seekers;
    private readonly List<AreaVacancy> _vacancies;
    private readonly HashSet<Guid> _vacancyIds;
    private readonly List<AreaApplication> _applications;

    public MunicipalityDashboardBuilder(
        MunicipalityAreaData data,
        MunicipalityDashboardQuery query,
        string tab,
        MunicipalityPeriod period,
        string compareKey,
        MunicipalityPeriod? compare,
        IReadOnlyList<(Guid SchoolId, MunicipalityConsentStatus Decision, DateTime AtUtc)> consentEvents)
    {
        _data = data;
        _tab = tab;
        _period = period;
        _compareKey = compareKey;
        _compare = compare;
        _consentEvents = consentEvents;
        _region = query.RegionId is { } rid ? data.Regions.FirstOrDefault(r => r.Id == rid) : null;
        var schoolFilterAllowed = tab is MunicipalityCatalog.TabScholen or MunicipalityCatalog.TabCompetenties;
        _test = schoolFilterAllowed ? MunicipalityCatalog.ResolveTest(query.Test) : MunicipalityCatalog.Tests[0];
        _school = schoolFilterAllowed && query.SchoolId is { } sid
            ? data.Schools.FirstOrDefault(s => s.SchoolId == sid && s.Shares && (_region is null || s.RegionId == _region.Id))
            : null;
        _kind = tab == MunicipalityCatalog.TabVacatures && MunicipalityCatalog.VacancyKinds.Any(k => k.Key == query.VacancyKind)
            ? query.VacancyKind!
            : string.Empty;
        _sector = tab == MunicipalityCatalog.TabVacatures && Jobsy.Core.Rules.WorkTypeLabels.All.Contains(query.Sector ?? string.Empty)
            ? query.Sector!
            : string.Empty;

        _end = Min(period.RangeEndUtc, data.NowUtc);
        if (compare is not null)
        {
            var shift = ((period.StartMonth.Year - compare.StartMonth.Year) * 12) + period.StartMonth.Month - compare.StartMonth.Month;
            _compareEnd = Min(_end.AddMonths(-shift), compare.RangeEndUtc);
        }

        _schools = data.Schools.Where(s => _region is null || s.RegionId == _region.Id).ToList();
        _seekers = data.JobSeekers.Where(j => _region is null || j.Kern.RegionId == _region.Id).ToList();
        _vacancies = data.Vacancies.Where(v => _region is null || v.Kern.RegionId == _region.Id).ToList();
        _vacancyIds = _vacancies.Select(v => v.Id).ToHashSet();
        _applications = data.Applications.Where(a => _vacancyIds.Contains(a.VacancyId)).ToList();
    }

    private string AreaName => _data.Municipality.Name;

    private string AreaShort => AreaName.StartsWith("Regio ", StringComparison.OrdinalIgnoreCase) ? AreaName[6..] : AreaName;

    private string WholeAreaLabel => AreaName.StartsWith("Regio ", StringComparison.OrdinalIgnoreCase) ? "Hele regio" : "Hele gemeente";

    public MunicipalityDashboardDto Build()
    {
        var sharing = _schools.Count(s => s.Shares);
        var openNow = _vacancies.Count(v => v.OpenAt(_data.NowUtc));
        var seekersNow = _seekers.Count(j => j.CompletedBy(_data.NowUtc));
        var badges = new MunicipalityTabBadgesDto(
            $"{sharing}/{_schools.Count}",
            MunicipalityPrivacy.Count(seekersNow),
            MunicipalityPrivacy.Count(openNow));

        return new MunicipalityDashboardDto(
            AreaName,
            AreaShort,
            _tab,
            Filters(),
            sharing,
            _schools.Count,
            DateOnly.FromDateTime(_data.NowUtc),
            _period.Label,
            _compare?.Label,
            _period.IsSchoolYear
                ? null
                : "Leerlingcijfers tellen tests die in deze periode zijn afgerond. Droombanen, interesses, vakken en competenties bewaren we per schooljaar.",
            badges,
            _tab == MunicipalityCatalog.TabSamenhang ? Samenhang() : null,
            _tab == MunicipalityCatalog.TabScholen ? Scholen() : null,
            _tab == MunicipalityCatalog.TabWerkzoekenden ? Werkzoekenden() : null,
            _tab == MunicipalityCatalog.TabCompetenties ? Competenties() : null,
            _tab == MunicipalityCatalog.TabVacatures ? Vacatures() : null);
    }

    // ------------------------------------------------------------------ filters

    private MunicipalityFiltersDto Filters()
    {
        var regions = new List<MunicipalityOptionDto> { new(string.Empty, $"{WholeAreaLabel} ({AreaShort})") };
        regions.AddRange(_data.Regions.Select(r => new MunicipalityOptionDto(r.Id.ToString(), r.Name)));
        var periods = new List<MunicipalityOptionDto>
        {
            new(MunicipalityPeriod.ThisSchoolYear, "Dit schooljaar"),
            new(MunicipalityPeriod.LastSchoolYear, "Vorig schooljaar"),
            new(MunicipalityPeriod.Last3Months, "Afgelopen 3 maanden"),
            new(MunicipalityPeriod.Last12Months, "Afgelopen 12 maanden"),
            new(MunicipalityPeriod.Custom, "Zelf kiezen (hele maanden)"),
        };
        var compares = new List<MunicipalityOptionDto>
        {
            new(MunicipalityPeriod.ComparePrevious, "Vorige periode"),
            new(MunicipalityPeriod.CompareLastYear, "Zelfde periode vorig jaar"),
            new(MunicipalityPeriod.CompareNone, "Geen vergelijking"),
        };
        var sharingSchools = _schools.Where(s => s.Shares).ToList();
        var schools = new List<MunicipalityOptionDto> { new(string.Empty, $"Alle {sharingSchools.Count} scholen") };
        schools.AddRange(sharingSchools.OrderBy(s => s.Name).Select(s => new MunicipalityOptionDto(s.SchoolId.ToString(), s.Name)));
        var tests = MunicipalityCatalog.Tests.Select(t => new MunicipalityOptionDto(t.Key, t.Label)).ToList();
        var kinds = new List<MunicipalityOptionDto> { new(string.Empty, "Alle 7 soorten") };
        kinds.AddRange(MunicipalityCatalog.VacancyKinds.Select(k => new MunicipalityOptionDto(k.Key, k.Label)));
        var sectors = new List<MunicipalityOptionDto> { new(string.Empty, "Alle sectoren") };
        sectors.AddRange(Jobsy.Core.Rules.WorkTypeLabels.All.OrderBy(s => s).Select(s => new MunicipalityOptionDto(s, s)));

        var chips = new List<string> { _region?.Name ?? WholeAreaLabel };
        chips.Add(_compare is null ? "Geen vergelijking" : $"Vergelijk: {_compare.Label}");
        if (_tab is MunicipalityCatalog.TabScholen or MunicipalityCatalog.TabCompetenties)
        {
            chips.Add(_school?.Name ?? "Alle scholen");
            chips.Add(_test.Label);
        }

        if (_tab == MunicipalityCatalog.TabVacatures)
        {
            if (_kind.Length > 0)
            {
                chips.Add(MunicipalityCatalog.KindLabel(_kind));
            }

            if (_sector.Length > 0)
            {
                chips.Add(_sector);
            }
        }

        return new MunicipalityFiltersDto(
            regions,
            periods,
            compares,
            schools,
            tests,
            kinds,
            sectors,
            _region?.Id.ToString() ?? string.Empty,
            _period.Key,
            MunicipalityPeriod.MonthKey(_period.StartMonth),
            MunicipalityPeriod.MonthKey(_period.EndMonthExclusive.AddMonths(-1)),
            _compareKey,
            _school?.SchoolId.ToString() ?? string.Empty,
            _test.Key,
            _kind,
            _sector,
            chips,
            chips.Count);
    }

    // ------------------------------------------------------------------ pupils (aggregates)

    private sealed record PupilTotals(
        int Completed,
        int Codes,
        int ContentN,
        Dictionary<string, int> Riasec,
        Dictionary<string, int> Dreams,
        Dictionary<string, int> Strong,
        Dictionary<string, int> Grow,
        int CompetencyN,
        Dictionary<string, int> Subjects,
        int SubjectN,
        Dictionary<string, int> PerMonth,
        bool HasAggregates);

    /// <summary>Whether pupil figures may be shown: at least 2 sharing schools inside a selected region.</summary>
    private bool PupilsVisible(IReadOnlyCollection<AreaSchool> schools)
        => _region is null || _school is not null || MunicipalityPrivacy.RegionVisible(schools.Count(s => s.Shares));

    private PupilTotals Pupils(IEnumerable<AreaSchool> schools, MunicipalityPeriod period, DateTime endUtc)
    {
        var ids = schools.Where(s => s.Shares).Select(s => s.SchoolId).ToHashSet();
        var years = period.SchoolYearStarts().ToHashSet();
        var aggregates = _data.YearAggregates
            .Where(a => a.SchoolId is { } id && ids.Contains(id) && a.QuestionSet == _test.Set && years.Contains(a.SchoolYearStart))
            .ToList();
        var months = period.Months().Where(m => m.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) < endUtc)
            .Select(MunicipalityPeriod.MonthKey)
            .ToHashSet();

        var perMonth = new Dictionary<string, int>(StringComparer.Ordinal);
        var completed = 0;
        foreach (var a in aggregates)
        {
            var bag = MunicipalityJsonCounts.Parse(a.CompletedPerMonthJson);
            if (bag.Count == 0)
            {
                completed += a.CompletedCount;
                continue;
            }

            foreach (var (month, n) in bag)
            {
                if (months.Contains(month))
                {
                    completed += n;
                    perMonth[month] = perMonth.GetValueOrDefault(month) + n;
                }
            }
        }

        return new PupilTotals(
            completed,
            aggregates.Sum(a => a.PupilCount),
            aggregates.Sum(a => a.CompletedCount),
            MunicipalityJsonCounts.Merge(aggregates.Select(a => MunicipalityJsonCounts.Parse(a.RiasecTop3CountsJson))),
            MunicipalityJsonCounts.Merge(aggregates.Select(a => MunicipalityJsonCounts.Parse(a.DreamJobCountsJson))),
            MunicipalityJsonCounts.Merge(aggregates.Select(a => MunicipalityJsonCounts.Parse(a.CompetencyStrongCountsJson))),
            MunicipalityJsonCounts.Merge(aggregates.Select(a => MunicipalityJsonCounts.Parse(a.CompetencyGrowCountsJson))),
            aggregates.Sum(a => a.CompetencyScoredCount),
            MunicipalityJsonCounts.Merge(aggregates.Select(a => MunicipalityJsonCounts.Parse(a.SubjectLikeCountsJson))),
            aggregates.Sum(a => a.SubjectScoredCount),
            perMonth,
            aggregates.Count > 0);
    }

    private IEnumerable<AreaSchool> SelectedSchools()
        => _school is null ? _schools : [_school];

    // ------------------------------------------------------------------ Samenhang

    private MunicipalitySamenhangDto Samenhang()
    {
        var hidden = HiddenTalent();
        var barriers = Barriers(includeCompetency: false);
        var sectorRows = SectorRows(_vacancies);
        return new MunicipalitySamenhangDto(
            Insights(hidden, barriers, sectorRows),
            Kpis(),
            hidden.Dto,
            RegionTiles(),
            barriers,
            BikeReach(),
            Interests(MunicipalityCatalog.Tests[0]));
    }

    private List<MunicipalityKpiDto> Kpis()
    {
        var kpis = new List<MunicipalityKpiDto>();
        var sharing = _schools.Count(s => s.Shares);
        int? sharingBefore = _compareEnd is { } ce ? SharingAt(ce) : null;
        kpis.Add(new MunicipalityKpiDto(
            "scholen",
            "Scholen die meedoen",
            new MunicipalityStat(sharing),
            $"van {_schools.Count}",
            $"{sharing} van {_schools.Count} gekoppelde scholen delen cijfers",
            sharingBefore is null ? null : sharing - sharingBefore,
            MonthEnds(6).Select(SharingAt).ToList() is { Count: > 1 } sp && sp.Any(v => v > 0) ? sp : null,
            "#10B981"));

        var pupils = PupilsVisible(_schools) ? Pupils(_schools, _period, _end) : null;
        if (pupils is not null && pupils.HasAggregates)
        {
            int? before = null;
            if (_compare is not null && _compareEnd is { } cend)
            {
                before = Pupils(_schools, _compare, cend).Completed;
            }

            var pct = MunicipalityPrivacy.Percent(pupils.Completed, pupils.Codes);
            kpis.Add(new MunicipalityKpiDto(
                "leerlingen",
                "Leerlingen met afgeronde test",
                MunicipalityPrivacy.Count(pupils.Completed),
                $"van {Fmt(pupils.Codes)}",
                pct.IsHidden
                    ? $"{FmtStat(MunicipalityPrivacy.Count(pupils.Completed))} van {Fmt(pupils.Codes)} uitgedeelde codes (groep 7 en 8)"
                    : $"{Fmt(pupils.Completed)} van {Fmt(pupils.Codes)} uitgedeelde codes ({pct.Value}%, groep 7 en 8)",
                MunicipalityPrivacy.Delta(pupils.Completed, before),
                MunicipalityPrivacy.Sparkline(PupilMonthSeries(6)),
                "#C89B3C"));
        }
        else
        {
            kpis.Add(new MunicipalityKpiDto(
                "leerlingen",
                "Leerlingen met afgeronde test",
                MunicipalityStat.Hidden,
                null,
                pupils is null ? "Minder dan 2 scholen in dit gebied delen cijfers" : "Nog geen afgeronde tests van scholen die cijfers delen",
                null,
                null,
                "#C89B3C"));
        }

        var seekers = _seekers.Count(j => j.CompletedBy(_end));
        int? seekersBefore = _compareEnd is { } se ? _seekers.Count(j => j.CompletedBy(se)) : null;
        kpis.Add(new MunicipalityKpiDto(
            "werkzoekenden",
            "Werkzoekenden met afgeronde start",
            MunicipalityPrivacy.Count(seekers),
            null,
            "volwassen gebruikers in het gebied",
            MunicipalityPrivacy.Delta(seekers, seekersBefore),
            MunicipalityPrivacy.Sparkline(MonthEnds(6).Select(e => _seekers.Count(j => j.CompletedBy(e))).ToList()),
            "#0D9488"));

        var open = _vacancies.Count(v => v.OpenAt(_end));
        int? openBefore = _compareEnd is { } oe ? _vacancies.Count(v => v.OpenAt(oe)) : null;
        kpis.Add(new MunicipalityKpiDto(
            "vacatures",
            "Open vacatures in de regio",
            MunicipalityPrivacy.Count(open),
            null,
            "alle 7 soorten op Lobsy samen",
            MunicipalityPrivacy.Delta(open, openBefore),
            MunicipalityPrivacy.Sparkline(MonthEnds(6).Select(e => _vacancies.Count(v => v.OpenAt(e))).ToList()),
            "#0EA5E9"));

        var apps = _applications.Count(a => InPeriod(a.CreatedAtUtc));
        int? appsBefore = _compare is null ? null : _applications.Count(a => InCompare(a.CreatedAtUtc));
        kpis.Add(new MunicipalityKpiDto(
            "sollicitaties",
            "Sollicitaties via Lobsy",
            MunicipalityPrivacy.Count(apps),
            null,
            "in deze periode via Lobsy",
            MunicipalityPrivacy.Delta(apps, appsBefore),
            MunicipalityPrivacy.Sparkline(MonthStarts(6).Select(m => _applications.Count(a => InMonth(a.CreatedAtUtc, m))).ToList()),
            "#2563EB"));

        var hires = _applications.Count(a => a.HiredAtUtc is { } h && InPeriod(h));
        int? hiresBefore = _compare is null ? null : _applications.Count(a => a.HiredAtUtc is { } h && InCompare(h));
        kpis.Add(new MunicipalityKpiDto(
            "aangenomen",
            "Aangenomen (gemeld in Lobsy)",
            MunicipalityPrivacy.Count(hires),
            null,
            "gemeld door werkgevers in Lobsy",
            MunicipalityPrivacy.Delta(hires, hiresBefore),
            MunicipalityPrivacy.Sparkline(MonthStarts(6).Select(m => _applications.Count(a => a.HiredAtUtc is { } h && InMonth(h, m))).ToList()),
            "#10B981"));
        return kpis;
    }

    private int SharingAt(DateTime atUtc)
        => _schools.Count(s =>
        {
            var last = _consentEvents.Where(e => e.SchoolId == s.SchoolId && e.AtUtc < atUtc).OrderByDescending(e => e.AtUtc).FirstOrDefault();
            return last.SchoolId != Guid.Empty ? last.Decision == MunicipalityConsentStatus.Granted : false;
        });

    private List<int> PupilMonthSeries(int count)
    {
        var ids = _schools.Where(s => s.Shares).Select(s => s.SchoolId).ToHashSet();
        var bag = MunicipalityJsonCounts.Merge(_data.YearAggregates
            .Where(a => a.SchoolId is { } id && ids.Contains(id) && a.QuestionSet == MunicipalityCatalog.Tests[0].Set)
            .Select(a => MunicipalityJsonCounts.Parse(a.CompletedPerMonthJson)));
        return MonthStarts(count).Select(m => bag.GetValueOrDefault(MunicipalityPeriod.MonthKey(DateOnly.FromDateTime(m)))).ToList();
    }

    private sealed record HiddenTalentResult(MunicipalityHiddenTalentDto Dto, string? TopSector, int TopFits, int TopNotSearching);

    private HiddenTalentResult HiddenTalent()
    {
        var openById = _vacancies.Where(v => v.OpenAt(_data.NowUtc)).ToDictionary(v => v.Id);
        var fits = new Dictionary<string, int>(StringComparer.Ordinal);
        var notSearching = new Dictionary<string, int>(StringComparer.Ordinal);
        var withMatches = 0;
        foreach (var seeker in _seekers.Where(j => j.CompletedBy(_data.NowUtc)))
        {
            var sectors = seeker.RecentMatches
                .Where(m => IsGood(m.ColorBand) && openById.ContainsKey(m.Id))
                .SelectMany(m => openById[m.Id].Sectors)
                .Distinct()
                .ToList();
            if (sectors.Count == 0)
            {
                continue;
            }

            withMatches++;
            var wanted = (seeker.Prefs?.Roles ?? [])
                .Select(r => Jobsy.Core.Rules.WorkTypeLabels.All.FirstOrDefault(a => string.Equals(a, r?.Trim(), StringComparison.OrdinalIgnoreCase)))
                .Where(r => r is not null)
                .ToHashSet(StringComparer.Ordinal);
            foreach (var sector in sectors)
            {
                fits[sector] = fits.GetValueOrDefault(sector) + 1;
                if (!wanted.Contains(sector))
                {
                    notSearching[sector] = notSearching.GetValueOrDefault(sector) + 1;
                }
            }
        }

        var rows = fits
            .Where(kv => kv.Value >= MunicipalityPrivacy.MinCount)
            .OrderByDescending(kv => notSearching.GetValueOrDefault(kv.Key))
            .ThenByDescending(kv => kv.Value)
            .Take(5)
            .Select(kv =>
            {
                var ns = notSearching.GetValueOrDefault(kv.Key);
                var fitStat = MunicipalityPrivacy.Count(kv.Value);
                var nsStat = MunicipalityPrivacy.Count(ns);
                return new MunicipalityPairedRowDto(
                    kv.Key,
                    null,
                    [
                        new MunicipalityBarRowDto("Past goed", null, fitStat, MunicipalityPct.Hidden, Fraction(fitStat, withMatches), "teal", $"{FmtStat(fitStat)} passen"),
                        new MunicipalityBarRowDto("Zoekt niet", null, nsStat, MunicipalityPct.Hidden, Fraction(nsStat, withMatches), "gold", $"{FmtStat(nsStat)} zoeken niet"),
                    ]);
            })
            .ToList();
        var top = fits
            .Where(kv => kv.Value >= MunicipalityPrivacy.MinCount && notSearching.GetValueOrDefault(kv.Key) >= MunicipalityPrivacy.MinCount)
            .OrderByDescending(kv => notSearching[kv.Key])
            .FirstOrDefault();
        return new HiddenTalentResult(
            new MunicipalityHiddenTalentDto(MunicipalityPrivacy.Count(withMatches), rows),
            top.Key,
            top.Key is null ? 0 : top.Value,
            top.Key is null ? 0 : notSearching[top.Key]);
    }

    private static bool IsGood(string? band)
        => string.Equals(band, "green", StringComparison.OrdinalIgnoreCase) || string.Equals(band, "orange", StringComparison.OrdinalIgnoreCase);

    private MunicipalityBarriersDto Barriers(bool includeCompetency)
    {
        var openById = _vacancies.Where(v => v.OpenAt(_data.NowUtc)).ToDictionary(v => v.Id);
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var good = 0;
        foreach (var seeker in _seekers.Where(j => j.CompletedBy(_data.NowUtc)))
        {
            foreach (var match in seeker.RecentMatches.Where(m => IsGood(m.ColorBand) && openById.ContainsKey(m.Id)))
            {
                good++;
                foreach (var b in MunicipalityCatalog.BarriersOf(match.GapCodes, seeker.HasCar))
                {
                    counts[b] = counts.GetValueOrDefault(b) + 1;
                }
            }
        }

        var rows = MunicipalityCatalog.Barriers
            .Where(b => includeCompetency || b.Key != "competentie")
            .Select(b =>
            {
                var n = counts.GetValueOrDefault(b.Key);
                var pct = MunicipalityPrivacy.Percent(n, good);
                return new MunicipalityBarRowDto(
                    b.Label,
                    includeCompetency ? b.Sub : null,
                    MunicipalityPrivacy.Count(n),
                    pct,
                    pct.Value is { } p ? p / 100.0 : 0,
                    b.Tone,
                    pct.Value is { } v ? $"{v}%" : MunicipalityPrivacy.SuppressedText);
            })
            .OrderByDescending(r => r.Pct.Value ?? -1)
            .ToList();
        if (!includeCompetency)
        {
            rows = rows.Take(5).ToList();
        }

        string? heroNumber = null;
        string? heroText = null;
        var top = rows.FirstOrDefault(r => r.Pct.Value is >= 5);
        if (top is not null)
        {
            var k = (int)Math.Round(100.0 / top.Pct.Value!.Value, MidpointRounding.AwayFromZero);
            heroNumber = k <= 1 ? "Bijna elke" : $"1 op de {k}";
            heroText = $"goede matches stokt op {top.Label.ToLower(Nl)}";
        }

        return new MunicipalityBarriersDto(MunicipalityPrivacy.Count(good), heroNumber, heroText, rows);
    }

    private MunicipalityBikeReachDto BikeReach()
    {
        var open = _data.Vacancies.Where(v => v.OpenAt(_data.NowUtc)).ToList();
        var radiusKm = Jobsy.Core.Rules.TravelReach.MaxCrowFliesKm(Jobsy.Core.Enums.TransportMode.Bike, (int)MunicipalityCatalog.BikeMinutes);
        var noCar = _seekers.Where(j => j.CompletedBy(_data.NowUtc) && !j.HasCar).ToList();
        var perKern = noCar.GroupBy(j => j.Kern.Name).ToDictionary(g => g.Key, g => g.Count());
        var kernen = _data.Kernen.Kernen.Where(k => _region is null || k.RegionId == _region.Id).ToList();
        var rows = new List<MunicipalityBarRowDto>();
        var weightedWithin = 0.0;
        var weightedTotal = 0;
        foreach (var kern in kernen.OrderByDescending(k => perKern.GetValueOrDefault(k.Name)).ThenBy(k => k.Name))
        {
            var people = perKern.GetValueOrDefault(kern.Name);
            var within = open.Count(v => Jobsy.Core.Rules.GeoDistance.HaversineKm(kern.Centre, v.Location) <= radiusKm);
            var pct = people >= MunicipalityPrivacy.MinCount ? MunicipalityPrivacy.Percent(within, open.Count) : MunicipalityPct.Hidden;
            if (people >= MunicipalityPrivacy.MinCount && open.Count > 0)
            {
                weightedWithin += people * (within / (double)open.Count);
                weightedTotal += people;
            }

            var peopleStat = MunicipalityPrivacy.Count(people);
            rows.Add(new MunicipalityBarRowDto(
                kern.Name,
                peopleStat.IsHidden ? MunicipalityPrivacy.SuppressedText : $"{people} zonder auto",
                peopleStat,
                pct,
                pct.Value is { } p ? p / 100.0 : 0,
                pct.Value is null ? "muted" : pct.Value >= 60 ? "teal" : pct.Value >= 45 ? "gold" : "coral",
                pct.Value is { } v ? $"{v}%" : MunicipalityPrivacy.SuppressedText));
        }

        var overall = weightedTotal >= MunicipalityPrivacy.MinCount && open.Count >= MunicipalityPrivacy.MinCount
            ? new MunicipalityPct((int)Math.Round(weightedWithin * 100.0 / weightedTotal, MidpointRounding.AwayFromZero))
            : MunicipalityPct.Hidden;
        return new MunicipalityBikeReachDto(
            MunicipalityPrivacy.Count(noCar.Count),
            overall,
            MunicipalityPrivacy.Percent(open.Count(v => v.NeedsCarOrLicense), open.Count),
            rows);
    }

    private List<MunicipalityRegionTileDto> RegionTiles()
    {
        var radiusKm = Jobsy.Core.Rules.TravelReach.MaxCrowFliesKm(Jobsy.Core.Enums.TransportMode.Bike, (int)MunicipalityCatalog.BikeMinutes);
        var open = _data.Vacancies.Where(v => v.OpenAt(_end)).ToList();
        var tiles = new List<MunicipalityRegionTileDto>();
        foreach (var region in _data.Regions.Where(r => _region is null || r.Id == _region.Id))
        {
            var schools = _data.Schools.Where(s => s.RegionId == region.Id).ToList();
            var schoolsVisible = MunicipalityPrivacy.RegionVisible(schools.Count(s => s.Shares));
            var pupils = schoolsVisible ? Pupils(schools, _period, _end) : null;
            var seekers = _data.JobSeekers.Where(j => j.Kern.RegionId == region.Id && j.CompletedBy(_end)).ToList();
            var regionOpen = open.Count(v => v.Kern.RegionId == region.Id);
            var noCar = seekers.Where(j => !j.HasCar).ToList();
            MunicipalityPct bike = MunicipalityPct.Hidden;
            if (noCar.Count >= MunicipalityPrivacy.MinCount && open.Count >= MunicipalityPrivacy.MinCount)
            {
                var avg = noCar.Average(j => open.Count(v => Jobsy.Core.Rules.GeoDistance.HaversineKm(j.Kern.Centre, v.Location) <= radiusKm) / (double)open.Count);
                bike = new MunicipalityPct((int)Math.Round(avg * 100, MidpointRounding.AwayFromZero));
            }

            tiles.Add(new MunicipalityRegionTileDto(
                region.Name,
                string.Join(" · ", region.Places.Select(p => p.PlaceName)),
                pupils is null ? MunicipalityPct.Hidden : MunicipalityPrivacy.Percent(pupils.Completed, pupils.Codes),
                "leerlingen (groep 7/8)",
                pupils is null ? MunicipalityStat.Hidden : MunicipalityPrivacy.Count(pupils.Completed),
                MunicipalityPrivacy.Count(seekers.Count),
                MunicipalityPrivacy.Count(regionOpen),
                bike,
                !schoolsVisible));
        }

        return tiles;
    }

    private MunicipalityInterestsDto Interests((string Key, string Label, string ShortLabel, Jobsy.Core.Enums.PupilQuestionSet Set) test)
    {
        var schools = SelectedSchools().ToList();
        var pupils = PupilsVisible(schools) ? Pupils(schools, _period, _end) : null;
        var pupilN = pupils?.ContentN ?? 0;
        var seekers = _seekers.Where(j => j.CompletedBy(_end) && j.Interests.Count > 0).ToList();
        var open = _vacancies.Where(v => v.OpenAt(_end)).ToList();
        var rows = new List<MunicipalityPairedRowDto>();
        foreach (var interest in MunicipalityCatalog.Interests)
        {
            var lines = new List<MunicipalityBarRowDto>();
            var pupilCount = pupils?.Riasec.GetValueOrDefault(interest.Code.ToString()) ?? 0;
            var pupilPct = MunicipalityPrivacy.Percent(pupilCount, pupilN);
            var samenhang = _tab == MunicipalityCatalog.TabSamenhang;
            lines.Add(new MunicipalityBarRowDto(
                "Leerlingen",
                null,
                MunicipalityPrivacy.Count(pupilCount),
                pupilPct,
                Pct(pupilPct),
                "gold",
                samenhang ? (pupilPct.Value is { } lp ? $"{lp}% leerlingen" : MunicipalityPrivacy.SuppressedText) : PctText(pupilPct, MunicipalityPrivacy.Count(pupilCount))));
            var seekerCount = seekers.Count(j => j.Interests.Contains(interest.Code));
            var seekerPct = MunicipalityPrivacy.Percent(seekerCount, seekers.Count);
            lines.Add(new MunicipalityBarRowDto(
                "Werkzoekenden",
                null,
                MunicipalityPrivacy.Count(seekerCount),
                seekerPct,
                Pct(seekerPct),
                "teal",
                samenhang ? (seekerPct.Value is { } wp ? $"{wp}% werkzoekenden" : MunicipalityPrivacy.SuppressedText) : PctText(seekerPct, MunicipalityPrivacy.Count(seekerCount))));
            if (samenhang)
            {
                if (interest.Sectors.Count == 0)
                {
                    lines.Add(new MunicipalityBarRowDto("Vacatures", null, MunicipalityStat.Hidden, MunicipalityPct.Hidden, 0, "navy", "geen vaste sector"));
                }
                else
                {
                    var vacCount = open.Count(v => v.Sectors.Any(s => interest.Sectors.Contains(s)));
                    var vacPct = MunicipalityPrivacy.Percent(vacCount, open.Count);
                    lines.Add(new MunicipalityBarRowDto("Vacatures", null, MunicipalityPrivacy.Count(vacCount), vacPct, Pct(vacPct), "navy", vacPct.Value is { } vp ? $"{vp}% vacatures" : "minder dan 5 vacatures"));
                }
            }

            rows.Add(new MunicipalityPairedRowDto(interest.Label, _tab == MunicipalityCatalog.TabSamenhang ? interest.SectorsText : null, lines));
        }

        if (_tab != MunicipalityCatalog.TabSamenhang)
        {
            rows = rows.OrderByDescending(r => r.Lines[0].Pct.Value ?? -1).ToList();
        }

        return new MunicipalityInterestsDto(
            pupils is null ? MunicipalityStat.Hidden : MunicipalityPrivacy.Count(pupilN),
            test.Label.ToLower(Nl),
            MunicipalityPrivacy.Count(seekers.Count),
            rows);
    }

    private List<MunicipalityInsightDto> Insights(HiddenTalentResult hidden, MunicipalityBarriersDto barriers, IReadOnlyList<SectorStats> sectors)
    {
        var list = new List<MunicipalityInsightDto>();
        var notSharing = _schools.Count(s => !s.Shares);
        if (notSharing > 0 && _schools.Count > 0)
        {
            var k = Math.Max(1, (int)Math.Round(_schools.Count / (double)notSharing, MidpointRounding.AwayFromZero));
            list.Add(new MunicipalityInsightDto(
                "gold",
                "Scholen · Bereik",
                [
                    new($"{notSharing} {(notSharing == 1 ? "school deelt" : "scholen delen")}", true),
                    new(" nog geen cijfers. Daardoor ontbreekt ", false),
                    new(k == 1 ? "elke gekoppelde school" : $"1 op de {k} gekoppelde scholen", true),
                    new(" in dit dashboard.", false),
                ],
                "Bekijk deze scholen →",
                MunicipalityCatalog.TabScholen,
                null));
        }

        if (hidden.TopSector is { } sector)
        {
            list.Add(new MunicipalityInsightDto(
                "teal",
                $"Verborgen talent · {sector}",
                [
                    new($"{hidden.TopFits} werkzoekenden", true),
                    new($" passen goed bij werk in de sector {sector.ToLower(Nl)} hier. ", false),
                    new($"{hidden.TopNotSearching}", true),
                    new(" van hen zoeken er zelf niet naar.", false),
                ],
                "Bekijk verborgen talent →",
                MunicipalityCatalog.TabSamenhang,
                "verborgen-talent"));
        }

        var worst = sectors.Where(s => s.NoReaction.Value is not null).OrderByDescending(s => s.NoReaction.Value).FirstOrDefault();
        if (worst is not null)
        {
            list.Add(new MunicipalityInsightDto(
                "coral",
                "Vacatures · Zonder reactie",
                [
                    new($"Vacatures in de sector {worst.Sector.ToLower(Nl)} krijgen het minst vaak een reactie: ", false),
                    new($"{worst.NoReaction.Value}%", true),
                    new(" heeft na 14 dagen nog geen sollicitatie.", false),
                ],
                "Bekijk vacatures per sector →",
                MunicipalityCatalog.TabVacatures,
                null));
        }

        if (barriers.HeroNumber is not null && barriers.Rows.Count > 0)
        {
            list.Add(new MunicipalityInsightDto(
                "gold",
                "Werkzoekenden · Drempels",
                [
                    new($"Bij {barriers.HeroNumber.ToLower(Nl)} goede matches", true),
                    new($" is {barriers.Rows[0].Label.ToLower(Nl)} de drempel.", false),
                ],
                "Bekijk de drempels →",
                MunicipalityCatalog.TabWerkzoekenden,
                null));
        }

        return list.Take(3).ToList();
    }

    // ------------------------------------------------------------------ Scholen

    private MunicipalityScholenTabDto Scholen()
    {
        var rows = new List<MunicipalitySchoolRowDto>();
        foreach (var school in _school is null ? _schools : [_school])
        {
            var regionKern = string.Join(" · ", new[] { school.RegionName, school.PlaceName }.Where(x => !string.IsNullOrWhiteSpace(x)));
            var (label, tone) = StatusOf(school);
            if (!school.Shares)
            {
                rows.Add(new MunicipalitySchoolRowDto(school.Name, regionKern, _test.ShortLabel, null, null, label, tone));
                continue;
            }

            var p = Pupils([school], _period, _end);
            rows.Add(new MunicipalitySchoolRowDto(
                school.Name,
                regionKern,
                _test.ShortLabel,
                p.HasAggregates ? MunicipalityPrivacy.Count(p.Completed) : null,
                p.HasAggregates ? p.Codes : null,
                label,
                tone));
        }

        var schools = SelectedSchools().ToList();
        var visible = PupilsVisible(schools);
        var totals = visible ? Pupils(schools, _period, _end) : null;

        var reachRows = new List<MunicipalityBarRowDto>();
        if (_school is null)
        {
            foreach (var region in _data.Regions.Where(r => _region is null || r.Id == _region.Id))
            {
                var regionSchools = _data.Schools.Where(s => s.RegionId == region.Id).ToList();
                var sharing = regionSchools.Count(s => s.Shares);
                if (!MunicipalityPrivacy.RegionVisible(sharing))
                {
                    continue;
                }

                var p = Pupils(regionSchools, _period, _end);
                if (!p.HasAggregates)
                {
                    continue;
                }

                var pct = MunicipalityPrivacy.Percent(p.Completed, p.Codes);
                reachRows.Add(new MunicipalityBarRowDto(
                    region.Name,
                    $"{sharing} scholen",
                    MunicipalityPrivacy.Count(p.Completed),
                    pct,
                    Pct(pct),
                    pct.Value is >= 80 ? "gold" : "teal",
                    $"{FmtStat(MunicipalityPrivacy.Count(p.Completed))} van {Fmt(p.Codes)}"));
            }
        }

        var reach = new MunicipalityReachDto(
            totals is null ? MunicipalityPct.Hidden : MunicipalityPrivacy.Percent(totals.Completed, totals.Codes),
            totals is null ? MunicipalityStat.Hidden : MunicipalityPrivacy.Count(totals.Completed),
            totals?.Codes ?? 0,
            reachRows);

        var points = new List<MunicipalityMonthPointDto>();
        if (totals is not null)
        {
            Dictionary<string, int>? comparePerMonth = null;
            if (_compare is not null && _compareEnd is { } ce)
            {
                comparePerMonth = Pupils(schools, _compare, _compare.RangeEndUtc).PerMonth;
            }

            var shift = _compare is null ? 0 : ((_period.StartMonth.Year - _compare.StartMonth.Year) * 12) + _period.StartMonth.Month - _compare.StartMonth.Month;
            foreach (var month in _period.Months().TakeLast(12))
            {
                var cur = month.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) < _end
                    ? MunicipalityPrivacy.Count(totals.PerMonth.GetValueOrDefault(MunicipalityPeriod.MonthKey(month)))
                    : null;
                MunicipalityStat? cmp = comparePerMonth is null
                    ? null
                    : MunicipalityPrivacy.Count(comparePerMonth.GetValueOrDefault(MunicipalityPeriod.MonthKey(month.AddMonths(-shift))));
                points.Add(new MunicipalityMonthPointDto(MunicipalityPeriod.MonthLabel(month), cur ?? MunicipalityStat.Hidden, cmp));
            }
        }

        var monthly = new MunicipalityMonthlyDto(_period.Label, _compare?.Label, points);

        var n = totals?.ContentN ?? 0;
        var dreamRows = new List<MunicipalityBarRowDto>();
        var other = 0;
        var undecided = 0;
        if (totals is not null)
        {
            foreach (var (key, count) in totals.Dreams)
            {
                if (string.Equals(key, Jobsy.Core.Scholen.ClassResultsAggregator.UndecidedDreamJobKey, StringComparison.OrdinalIgnoreCase))
                {
                    undecided += count;
                }
                else if (count < MunicipalityPrivacy.MinCount || string.Equals(key, "Overig", StringComparison.OrdinalIgnoreCase) || DreamTitle(key) is null)
                {
                    other += count;
                }
            }

            dreamRows = totals.Dreams
                .Where(kv => kv.Value >= MunicipalityPrivacy.MinCount && DreamTitle(kv.Key) is not null
                             && !string.Equals(kv.Key, Jobsy.Core.Scholen.ClassResultsAggregator.UndecidedDreamJobKey, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(kv => kv.Value)
                .ThenBy(kv => kv.Key)
                .Take(8)
                .Select(kv => CountRow(DreamTitle(kv.Key)!, kv.Value, n, "gold"))
                .ToList();
            foreach (var extra in totals.Dreams.Where(kv => kv.Value >= MunicipalityPrivacy.MinCount && DreamTitle(kv.Key) is not null
                                                            && !string.Equals(kv.Key, Jobsy.Core.Scholen.ClassResultsAggregator.UndecidedDreamJobKey, StringComparison.OrdinalIgnoreCase))
                         .OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key).Skip(8))
            {
                other += extra.Value;
            }

            if (dreamRows.Count > 0 && undecided >= MunicipalityPrivacy.MinCount)
            {
                dreamRows.Add(CountRow("Weet ik nog niet", undecided, n, "muted"));
            }
        }

        var opportunityKeys = ParseKeys(_data.Municipality.OpportunityDreamJobKeysJson);
        var opportunity = totals is null
            ? []
            : opportunityKeys
                .Where(k => DreamTitle(k) is not null)
                .Select(k => CountRow(DreamTitle(k)!, totals.Dreams.GetValueOrDefault(k), n, "teal"))
                .OrderByDescending(r => r.Count.Value ?? -1)
                .ToList();

        var subjectN = totals?.SubjectN ?? 0;
        var subjects = totals is null || subjectN == 0
            ? []
            : MunicipalityCatalog.SubjectKeys
                .Select(k => (Key: k, Count: totals.Subjects.GetValueOrDefault(k)))
                .OrderByDescending(x => x.Count)
                .Select((x, i) =>
                {
                    var stat = MunicipalityPrivacy.Count(x.Count);
                    var pct = MunicipalityPrivacy.Percent(x.Count, subjectN);
                    var tone = i switch { < 2 => "gold", < 4 => "teal", < 7 => "sky", < 10 => "muted", _ => "coral" };
                    return new MunicipalityBarRowDto(
                        Jobsy.Core.Scholen.PupilVakSubjectLabels.Nl(x.Key),
                        null,
                        stat,
                        pct,
                        Fraction(stat, subjectN),
                        tone,
                        pct.Value is { } v ? $"{Fmt(x.Count)} ({v}%)" : MunicipalityPrivacy.SuppressedText);
                })
                .ToList();

        return new MunicipalityScholenTabDto(
            _test.Label,
            rows,
            reach,
            monthly,
            totals is null ? MunicipalityStat.Hidden : MunicipalityPrivacy.Count(n),
            dreamRows,
            MunicipalityPrivacy.Count(other),
            MunicipalityPrivacy.Count(undecided),
            opportunityKeys.Count > 0,
            opportunity,
            subjects.Count > 0,
            subjects);
    }

    private static (string Label, string Tone) StatusOf(AreaSchool school)
    {
        if (school.InviteOpen && school.Consent != MunicipalityConsentStatus.Granted)
        {
            return ("Uitnodiging verstuurd", "muted");
        }

        return school.Consent switch
        {
            MunicipalityConsentStatus.Granted => ("Toestemming gegeven", "ok"),
            MunicipalityConsentStatus.Withdrawn => ("Toestemming ingetrokken", "alert"),
            _ => ("Nog geen toestemming", "warn"),
        };
    }

    public static (string Label, string Tone) SchoolStatus(AreaSchool school) => StatusOf(school);

    // ------------------------------------------------------------------ Werkzoekenden

    private MunicipalityWerkzoekendenTabDto Werkzoekenden()
    {
        var started = _seekers.Where(j => j.StartedAtUtc is { } s && s < _end).ToList();
        var steps = new (string Label, int Count)[]
        {
            ("1. Start geopend", started.Count),
            ("2. Profiel en kern", started.Count(j => j.ProfileDoneAtUtc is { } p && p < _end)),
            ("3. Start afgerond", started.Count(j => j.CompletedBy(_end))),
            ("4. Test gedaan", started.Count(j => j.CompletedBy(_end) && j.TestDoneAtUtc is { } t && t < _end)),
            ("5. Gesolliciteerd", started.Count(j => j.CompletedBy(_end) && j.FirstAppliedAtUtc is { } a && a < _end)),
            ("6. Uitgenodigd", started.Count(j => j.CompletedBy(_end) && j.InvitedAtUtc is { } i && i < _end)),
            ("7. Aangenomen*", started.Count(j => j.CompletedBy(_end) && j.HiredAtUtc is { } h && h < _end)),
        };
        var first = Math.Max(1, steps[0].Count);
        var funnel = new List<MunicipalityFunnelStepDto>();
        (string Label, int Drop)? biggest = null;
        for (var i = 0; i < steps.Length; i++)
        {
            int? drop = null;
            if (i > 0 && steps[i - 1].Count >= MunicipalityPrivacy.MinCount && steps[i].Count >= MunicipalityPrivacy.MinCount)
            {
                drop = (int)Math.Round((steps[i - 1].Count - steps[i].Count) * 100.0 / steps[i - 1].Count, MidpointRounding.AwayFromZero);
                if (biggest is null || drop > biggest.Value.Drop)
                {
                    biggest = (steps[i].Label[3..].TrimEnd('*').ToLower(Nl), drop.Value);
                }
            }

            var stat = MunicipalityPrivacy.Count(steps[i].Count);
            funnel.Add(new MunicipalityFunnelStepDto(steps[i].Label, stat, drop, Fraction(stat, first)));
        }

        var note = "* Aangenomen = gemeld door werkgevers in Lobsy.";
        if (biggest is { } b && b.Drop > 0)
        {
            note += $" De grootste uitval zit bij de stap ‘{b.Label}’ (-{b.Drop}%).";
        }

        var done = _seekers.Where(j => j.CompletedBy(_end)).ToList();
        var n = done.Count;
        var sectorCounts = Jobsy.Core.Rules.WorkTypeLabels.All
            .Select(s => (Sector: s, Count: done.Count(j => (j.Prefs?.Roles ?? []).Any(r => string.Equals(r?.Trim(), s, StringComparison.OrdinalIgnoreCase)))))
            .OrderByDescending(x => x.Count)
            .Take(5)
            .Select((x, i) => PctRow(x.Sector, x.Count, n, i < 2 ? "teal" : i < 4 ? "gold" : "sky"))
            .ToList();
        var hours = new List<MunicipalityBarRowDto>
        {
            PctRow("Minder dan 16 uur", done.Count(j => Mid(j) is < 16), n, "muted"),
            PctRow("16 tot 24 uur", done.Count(j => Mid(j) is >= 16 and < 24), n, "gold"),
            PctRow("24 tot 32 uur", done.Count(j => Mid(j) is >= 24 and < 32), n, "gold"),
            PctRow("32 uur of meer", done.Count(j => Mid(j) is >= 32), n, "teal"),
        };
        var times = new List<MunicipalityBarRowDto>
        {
            PctRow("Overdag ma–vr", done.Count(WantsDaytime), n, "navy"),
            PctRow("Vast of tijdelijk", done.Count(j => j.HasContract("vast") || j.HasContract("tijdelijk")), n, "teal"),
            PctRow("Uitzend", done.Count(j => j.HasContract("uitzend")), n, "gold"),
            PctRow("Oproep of flex", done.Count(j => j.HasContract("oproep") || j.HasStatus(Jobsy.Core.Rules.WorkStatusCatalog.Flex)), n, "coral"),
        };

        return new MunicipalityWerkzoekendenTabDto(
            funnel,
            note,
            MunicipalityPrivacy.Count(n),
            sectorCounts,
            hours,
            times,
            Barriers(includeCompetency: true),
            BikeReach());
    }

    private static decimal? Mid(AreaJobSeeker j)
    {
        var min = j.Prefs?.MinHoursPerWeek;
        var max = j.Prefs?.MaxHoursPerWeek;
        if (min is null && max is null)
        {
            return null;
        }

        return ((min ?? max) + (max ?? min)) / 2;
    }

    private static bool WantsDaytime(AreaJobSeeker j)
    {
        var slots = j.Prefs?.Availability?.ToDictionary(kv => kv.Key, kv => (IReadOnlyCollection<string>)kv.Value);
        return MunicipalityAreaLoader.ClassifySlots(slots) is var (dayOnly, other) && (dayOnly || (slots is not null && HasWeekdayDay(slots)));
    }

    private static bool WantsEveningOrOnCall(AreaJobSeeker j)
    {
        var slots = j.Prefs?.Availability?.ToDictionary(kv => kv.Key, kv => (IReadOnlyCollection<string>)kv.Value);
        var noDaytime = slots is null || !HasWeekdayDay(slots);
        var (_, other) = MunicipalityAreaLoader.ClassifySlots(slots);
        return (noDaytime && other) || j.HasContract("oproep");
    }

    private static bool HasWeekdayDay(IReadOnlyDictionary<string, IReadOnlyCollection<string>> slots)
        => slots.Any(kv => kv.Key is not ("Za" or "Zo" or "za" or "zo")
                           && kv.Value.Any(p => p.Equals("Ochtend", StringComparison.OrdinalIgnoreCase) || p.Equals("Middag", StringComparison.OrdinalIgnoreCase)));

    // ------------------------------------------------------------------ Competenties

    private MunicipalityCompetentiesTabDto Competenties()
    {
        var schools = SelectedSchools().ToList();
        var totals = PupilsVisible(schools) ? Pupils(schools, _period, _end) : null;
        var scored = totals?.CompetencyN ?? 0;
        var stacks = new List<MunicipalityStackRowDto>();
        if (totals is not null && scored > 0)
        {
            foreach (var (code, label) in MunicipalityCatalog.PupilCompetencies)
            {
                var strong = totals.Strong.GetValueOrDefault(code);
                var grow = totals.Grow.GetValueOrDefault(code);
                var mid = Math.Max(0, scored - strong - grow);
                var strongStat = MunicipalityPrivacy.Count(strong);
                stacks.Add(new MunicipalityStackRowDto(
                    label,
                    strongStat,
                    Fraction(strongStat, scored),
                    Fraction(MunicipalityPrivacy.Count(mid), scored),
                    Fraction(MunicipalityPrivacy.Count(grow), scored),
                    $"{FmtStat(strongStat)} van {Fmt(scored)} sterk"));
            }

            stacks = stacks.OrderByDescending(s => s.Strong.Value ?? -1).ToList();
        }

        var seekers = _seekers.Where(j => j.CompletedBy(_end)).ToList();
        var tested = seekers.Where(j => j.Competencies.Count > 0).ToList();
        var seekerRows = MunicipalityCatalog.JobSeekerCompetencies
            .Select(c =>
            {
                var strong = tested.Count(j => j.Competencies.GetValueOrDefault(c.Key) is >= MunicipalityCatalog.JobSeekerStrongMinPercent);
                var stat = MunicipalityPrivacy.Count(strong);
                return new MunicipalityBarRowDto(c.Label, c.Hint, stat, MunicipalityPrivacy.Percent(strong, tested.Count), Fraction(stat, tested.Count), "teal", $"{FmtStat(stat)} van {Fmt(tested.Count)} sterk");
            })
            .OrderByDescending(r => r.Count.Value ?? -1)
            .Select((r, i) => r with { Tone = i < 2 ? "teal" : "gold" })
            .ToList();

        return new MunicipalityCompetentiesTabDto(
            _test.Label,
            _test.Set == Jobsy.Core.Enums.PupilQuestionSet.Groep78,
            totals is null ? MunicipalityStat.Hidden : MunicipalityPrivacy.Count(scored),
            stacks,
            MunicipalityPrivacy.Count(tested.Count),
            MunicipalityPrivacy.Count(seekers.Count),
            seekerRows,
            Interests(_test));
    }

    // ------------------------------------------------------------------ Vacatures

    private sealed record SectorStats(string Sector, int Open, int Applications, MunicipalityPct NoReaction, MunicipalityStat? AvgDays);

    private IEnumerable<AreaVacancy> FilteredVacancies()
        => _vacancies.Where(v => (_kind.Length == 0 || v.Kinds.Contains(_kind)) && (_sector.Length == 0 || v.Sectors.Contains(_sector)));

    private (int Published, int WithoutReaction) NoReactionCounts(IEnumerable<AreaVacancy> vacancies)
    {
        var cutoff = _data.NowUtc.AddDays(-MunicipalityCatalog.NoReactionDays);
        var eligible = vacancies.Where(v => v.PublishedAtUtc is { } p && InPeriod(p) && p <= cutoff).ToList();
        var without = eligible.Count(v => !_applications.Any(a => a.VacancyId == v.Id && a.CreatedAtUtc <= v.PublishedAtUtc!.Value.AddDays(MunicipalityCatalog.NoReactionDays)));
        return (eligible.Count, without);
    }

    private DateTime? FilledAt(AreaVacancy v)
    {
        var hire = _applications.Where(a => a.VacancyId == v.Id && a.HiredAtUtc is not null).Select(a => a.HiredAtUtc).Min();
        if (hire is not null)
        {
            return hire;
        }

        return v.Status == Jobsy.Core.Enums.VacancyStatus.Fulfilled ? v.ClosedAtUtc : null;
    }

    private List<SectorStats> SectorRows(IEnumerable<AreaVacancy> source)
    {
        var list = source.ToList();
        var result = new List<SectorStats>();
        foreach (var sector in Jobsy.Core.Rules.WorkTypeLabels.All)
        {
            var inSector = list.Where(v => v.Sectors.Contains(sector)).ToList();
            if (inSector.Count == 0)
            {
                continue;
            }

            var ids = inSector.Select(v => v.Id).ToHashSet();
            var (published, without) = NoReactionCounts(inSector);
            var filled = inSector.Select(v => (v, At: FilledAt(v))).Where(x => x.At is { } f && InPeriod(f) && x.v.PublishedAtUtc is not null).ToList();
            MunicipalityStat? avg = filled.Count >= MunicipalityPrivacy.MinCount
                ? new MunicipalityStat((int)Math.Round(filled.Average(x => (x.At!.Value - x.v.PublishedAtUtc!.Value).TotalDays), MidpointRounding.AwayFromZero))
                : filled.Count > 0 ? MunicipalityStat.Hidden : null;
            result.Add(new SectorStats(
                sector,
                inSector.Count(v => v.OpenAt(_end)),
                _applications.Count(a => ids.Contains(a.VacancyId) && InPeriod(a.CreatedAtUtc)),
                MunicipalityPrivacy.Percent(without, published),
                avg));
        }

        return result.OrderByDescending(s => s.Open).ThenBy(s => s.Sector).ToList();
    }

    private MunicipalityVacaturesTabDto Vacatures()
    {
        var vacancies = FilteredVacancies().ToList();
        var done = _seekers.Where(j => j.CompletedBy(_end)).ToList();
        var mboHboPupils = MboHboPupils();

        var kinds = new List<MunicipalityVacancyKindRowDto>();
        foreach (var (key, label, color) in MunicipalityCatalog.VacancyKinds.Where(k => _kind.Length == 0 || k.Key == _kind))
        {
            var ofKind = vacancies.Where(v => v.Kinds.Contains(key)).ToList();
            var ids = ofKind.Select(v => v.Id).ToHashSet();
            var (published, without) = NoReactionCounts(ofKind);
            var filled = ofKind.Count(v => FilledAt(v) is { } f && InPeriod(f));
            var (side, isNote) = CandidateSide(key, done, mboHboPupils);
            kinds.Add(new MunicipalityVacancyKindRowDto(
                key,
                label,
                color,
                MunicipalityPrivacy.Count(ofKind.Count(v => v.OpenAt(_end))),
                MunicipalityPrivacy.Count(ofKind.Count(v => v.PublishedAtUtc is { } p && InPeriod(p))),
                MunicipalityPrivacy.Count(_data.Clicks.Count(c => ids.Contains(c.VacancyId) && InPeriod(c.AtUtc))),
                MunicipalityPrivacy.Count(_applications.Count(a => ids.Contains(a.VacancyId) && InPeriod(a.CreatedAtUtc))),
                MunicipalityPrivacy.Percent(without, published),
                MunicipalityPrivacy.Count(filled),
                side,
                isNote));
        }

        var sectors = SectorRows(vacancies)
            .Select(s => new MunicipalitySectorRowDto(
                s.Sector,
                MunicipalityPrivacy.Count(s.Open),
                MunicipalityPrivacy.Count(s.Applications),
                s.NoReaction,
                s.AvgDays))
            .ToList();

        var open = vacancies.Where(v => v.OpenAt(_end)).ToList();
        var n = done.Count;
        var hours = new List<MunicipalityPairedRowDto>
        {
            Paired("Overdag (ma–vr)", done.Count(WantsDaytime), n, open.Count(v => v.DaytimeWeekdaysOnly), open.Count),
            Paired("Avond, weekend of oproep", done.Count(WantsEveningOrOnCall), n, open.Count(v => v.EveningWeekendOrOnCall), open.Count),
            Paired("16 tot 32 uur per week", done.Count(j => Mid(j) is >= 16 and <= 32), n, open.Count(v => VacancyMid(v) is >= 16 and <= 32), open.Count),
            Paired(
                "Vast of tijdelijk contract",
                done.Count(j => j.HasContract("vast") || j.HasContract("tijdelijk")),
                n,
                open.Count(v => v.ContractType is { } c && (c.Equals("Vast", StringComparison.OrdinalIgnoreCase) || c.Equals("Tijdelijk", StringComparison.OrdinalIgnoreCase))),
                open.Count),
        };

        var stages = _vacancies.Where(v => v.Kinds.Contains(MunicipalityCatalog.KindStage) && (_sector.Length == 0 || v.Sectors.Contains(_sector))).ToList();
        var openStages = stages.Where(v => v.OpenAt(_end)).ToList();
        var stageIds = stages.Select(v => v.Id).ToHashSet();
        var perLevel = new[] { ("MBO-stages", "MBO"), ("VMBO-stages", "VMBO"), ("HBO-stages", "HBO") }
            .Select(x =>
            {
                var count = openStages.Count(v => string.Equals(v.EducationLevel, x.Item2, StringComparison.OrdinalIgnoreCase)
                                                  || (x.Item2 == "HBO" && string.Equals(v.EducationLevel, "WO", StringComparison.OrdinalIgnoreCase)));
                var stat = MunicipalityPrivacy.Count(count);
                return new MunicipalityBarRowDto(x.Item1, null, stat, MunicipalityPct.Hidden, Fraction(stat, openStages.Count), "sky", stat.IsHidden ? MunicipalityPrivacy.SuppressedText : $"{count} plekken");
            })
            .ToList();
        var students = mboHboPupils + done.Count(j => j.HasStatus(Jobsy.Core.Rules.WorkStatusCatalog.Student) || j.HasStatus(Jobsy.Core.Rules.WorkStatusCatalog.Stagiair));
        var internships = new MunicipalityInternshipsDto(
            MunicipalityPrivacy.Count(openStages.Count),
            MunicipalityPrivacy.Count(students),
            perLevel,
            MunicipalityPrivacy.Count(_applications.Count(a => stageIds.Contains(a.VacancyId) && InPeriod(a.CreatedAtUtc))),
            MunicipalityPrivacy.Count(stages.Count(v => FilledAt(v) is { } f && InPeriod(f))));

        var seniorsV = _vacancies.Where(v => v.Kinds.Contains(MunicipalityCatalog.Kind65Plus) && (_sector.Length == 0 || v.Sectors.Contains(_sector))).ToList();
        var openSeniors = seniorsV.Where(v => v.OpenAt(_end)).ToList();
        var seniorIds = seniorsV.Select(v => v.Id).ToHashSet();
        var seniorApps = _applications.Count(a => seniorIds.Contains(a.VacancyId) && InPeriod(a.CreatedAtUtc));
        var light = openSeniors.Count(v => string.Equals(v.PhysicalLoad, "Licht", StringComparison.OrdinalIgnoreCase));
        var medium = openSeniors.Count(v => string.Equals(v.PhysicalLoad, "Middel", StringComparison.OrdinalIgnoreCase));
        var seniorRows = new List<MunicipalityBarRowDto>
        {
            new("Licht fysiek werk", null, MunicipalityPrivacy.Count(light), MunicipalityPct.Hidden, Fraction(MunicipalityPrivacy.Count(light), openSeniors.Count), "senior", light >= MunicipalityPrivacy.MinCount ? $"{light} vacatures" : MunicipalityPrivacy.SuppressedText),
            new("Middel fysiek werk", null, MunicipalityPrivacy.Count(medium), MunicipalityPct.Hidden, Fraction(MunicipalityPrivacy.Count(medium), openSeniors.Count), "muted", medium >= MunicipalityPrivacy.MinCount ? $"{medium} vacatures" : MunicipalityPrivacy.SuppressedText),
            new("Sollicitaties op 65+-vacatures", null, MunicipalityPrivacy.Count(seniorApps), MunicipalityPct.Hidden, seniorApps >= MunicipalityPrivacy.MinCount ? Math.Min(1, seniorApps / (double)Math.Max(seniorApps, openSeniors.Count * 3)) : 0, "teal", seniorApps >= MunicipalityPrivacy.MinCount ? $"{seniorApps} sollicitaties" : MunicipalityPrivacy.SuppressedText),
        };
        var seniorSeekers = done.Count(j => j.Age is >= MunicipalityCatalog.SeniorAge || j.HasStatus(Jobsy.Core.Rules.WorkStatusCatalog.GepensioneerdWerkt));
        var seniors = new MunicipalitySeniorsDto(
            MunicipalityPrivacy.Count(openSeniors.Count),
            MunicipalityPrivacy.Count(seniorSeekers),
            seniorRows,
            MunicipalityPrivacy.Count(seniorsV.Count(v => FilledAt(v) is { } f && InPeriod(f))));

        return new MunicipalityVacaturesTabDto(kinds, sectors, hours, internships, seniors);
    }

    private static decimal? VacancyMid(AreaVacancy v)
    {
        if (v.MinHours is null && v.MaxHours is null)
        {
            return null;
        }

        return ((v.MinHours ?? v.MaxHours) + (v.MaxHours ?? v.MinHours)) / 2;
    }

    private int MboHboPupils()
    {
        var currentYear = Jobsy.Core.Scholen.SchoolYear.Current(DateOnly.FromDateTime(_end.AddDays(-1)));
        var ids = _schools.Where(s => s.Shares).Select(s => s.SchoolId).ToHashSet();
        if (!PupilsVisible(_schools))
        {
            return 0;
        }

        return _data.YearAggregates
            .Where(a => a.SchoolId is { } id && ids.Contains(id) && a.QuestionSet == Jobsy.Core.Enums.PupilQuestionSet.MboHbo && a.SchoolYearStart == currentYear)
            .Sum(a => a.PupilCount);
    }

    private static (string Text, bool IsNote) CandidateSide(string kind, IReadOnlyList<AreaJobSeeker> seekers, int mboHboPupils)
    {
        string Line(int count, string rest) => count >= MunicipalityPrivacy.MinCount ? $"{count} {rest}" : $"{MunicipalityPrivacy.SuppressedText} {rest}";
        return kind switch
        {
            MunicipalityCatalog.KindRegulier => (Line(seekers.Count(j => j.HasStatus(Jobsy.Core.Rules.WorkStatusCatalog.Zoekend)), "werkzoekenden met status “zoekend”"), false),
            MunicipalityCatalog.KindUitzend => (Line(seekers.Count(j => j.HasContract("uitzend")), "met voorkeur “uitzend”"), false),
            MunicipalityCatalog.KindFlex => (Line(seekers.Count(j => j.HasContract("oproep") || j.HasStatus(Jobsy.Core.Rules.WorkStatusCatalog.Flex)), "met voorkeur oproep of flex"), false),
            MunicipalityCatalog.KindStage => (Line(mboHboPupils + seekers.Count(j => j.HasStatus(Jobsy.Core.Rules.WorkStatusCatalog.Student) || j.HasStatus(Jobsy.Core.Rules.WorkStatusCatalog.Stagiair)), "MBO/HBO-leerlingen, studenten en stagiairs"), false),
            MunicipalityCatalog.Kind65Plus => (Line(seekers.Count(j => j.Age is >= MunicipalityCatalog.SeniorAge || j.HasStatus(Jobsy.Core.Rules.WorkStatusCatalog.GepensioneerdWerkt)), "werkzoekenden van 65+ of gepensioneerd"), false),
            MunicipalityCatalog.KindVrijwillig => (Line(seekers.Count(j => j.Prefs?.Hobbies?.Any(h => string.Equals(h, "volunteering", StringComparison.OrdinalIgnoreCase)) == true), "met hobby vrijwilligerswerk"), false),
            _ => ("Bewust geen kandidaatkant: Lobsy legt geen doelgroep of beperking vast.", true),
        };
    }

    // ------------------------------------------------------------------ helpers

    private bool InPeriod(DateTime at) => at >= _period.RangeStartUtc && at < _end;

    private bool InCompare(DateTime at) => _compare is not null && _compareEnd is { } ce && at >= _compare.RangeStartUtc && at < ce;

    private static bool InMonth(DateTime at, DateTime monthStart) => at >= monthStart && at < monthStart.AddMonths(1);

    private IEnumerable<DateTime> MonthEnds(int count)
    {
        var endMonth = new DateTime(_end.Year, _end.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        for (var i = count - 1; i >= 0; i--)
        {
            var e = endMonth.AddMonths(-i);
            yield return i == 0 ? _end : e;
        }
    }

    private IEnumerable<DateTime> MonthStarts(int count)
    {
        var last = new DateTime(_end.AddTicks(-1).Year, _end.AddTicks(-1).Month, 1, 0, 0, 0, DateTimeKind.Utc);
        for (var i = count - 1; i >= 0; i--)
        {
            yield return last.AddMonths(-i);
        }
    }

    private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;

    private static string? DreamTitle(string key)
        => Jobsy.Core.Rules.DreamJobCatalog.All.FirstOrDefault(d => string.Equals(d.Key, key, StringComparison.OrdinalIgnoreCase))?.TitleNl;

    private static List<string> ParseKeys(string? json)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<List<string>>(json ?? "[]") ?? [];
        }
        catch (System.Text.Json.JsonException)
        {
            return [];
        }
    }

    private static double Fraction(MunicipalityStat stat, int whole)
        => stat.Value is { } v && whole > 0 ? Math.Clamp(v / (double)whole, 0, 1) : 0;

    private static double Pct(MunicipalityPct pct) => pct.Value is { } v ? Math.Clamp(v / 100.0, 0, 1) : 0;

    private static string Fmt(int n) => n.ToString("N0", Nl);

    private static string FmtStat(MunicipalityStat stat) => MunicipalityPrivacy.Format(stat);

    private static string PctText(MunicipalityPct pct, MunicipalityStat count)
        => pct.Value is { } v && count.Value is { } c ? $"{v}% ({Fmt(c)})" : MunicipalityPrivacy.SuppressedText;

    private static MunicipalityBarRowDto CountRow(string label, int count, int whole, string tone)
    {
        var stat = MunicipalityPrivacy.Count(count);
        return new MunicipalityBarRowDto(
            label,
            null,
            stat,
            MunicipalityPrivacy.Percent(count, whole),
            Fraction(stat, whole),
            stat.IsHidden ? "muted" : tone,
            stat.IsHidden ? MunicipalityPrivacy.SuppressedText : $"{Fmt(count)} van {Fmt(whole)}");
    }

    private static MunicipalityBarRowDto PctRow(string label, int count, int whole, string tone)
    {
        var pct = MunicipalityPrivacy.Percent(count, whole);
        return new MunicipalityBarRowDto(label, null, MunicipalityPrivacy.Count(count), pct, Pct(pct), pct.IsHidden ? "muted" : tone, pct.Value is { } v ? $"{v}%" : MunicipalityPrivacy.SuppressedText);
    }

    private static MunicipalityPairedRowDto Paired(string label, int demand, int demandWhole, int supply, int supplyWhole)
    {
        var d = MunicipalityPrivacy.Percent(demand, demandWhole);
        var s = MunicipalityPrivacy.Percent(supply, supplyWhole);
        return new MunicipalityPairedRowDto(
            label,
            null,
            [
                new("Vraag", null, MunicipalityPrivacy.Count(demand), d, Pct(d), "teal", d.Value is { } dv ? $"{dv}% vraag" : MunicipalityPrivacy.SuppressedText),
                new("Aanbod", null, MunicipalityPrivacy.Count(supply), s, Pct(s), "coral", s.Value is { } sv ? $"{sv}% aanbod" : MunicipalityPrivacy.SuppressedText),
            ]);
    }
}
