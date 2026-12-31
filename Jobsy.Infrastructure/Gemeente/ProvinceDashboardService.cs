using System.Globalization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Entities;
using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Rules;
using Jobsy.Infrastructure.Data;
using Jobsy.Infrastructure.Ops;
using Microsoft.EntityFrameworkCore;

namespace Jobsy.Infrastructure.Gemeente;

/// <summary>
/// Province dashboard: the gemeente dashboard pipeline run over all linked gemeenten (one region per gemeente),
/// with the province rules on top: small numbers per gemeente and per cell, protection against differencing
/// (province total minus the other gemeenten), and "te weinig scholen" below 2 sharing schools.
/// </summary>
public sealed class ProvinceDashboardService(JobsyDbContext db, TimeProvider? clock = null) : IProvinceDashboardService
{
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;

    public async Task<ProvinceDashboardDto> GetDashboardAsync(
        Guid provinceId,
        Guid? municipalityId,
        ProvinceDashboardQuery query,
        CancellationToken cancellationToken = default)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var province = await db.Provinces.AsNoTracking().FirstOrDefaultAsync(p => p.Id == provinceId, cancellationToken)
                       ?? throw new KeyNotFoundException("Provincie niet gevonden.");
        var municipalities = await LinkedAsync(provinceId, cancellationToken);
        var scopeIndex = municipalityId is { } mid ? municipalities.FindIndex(m => m.Id == mid) : (int?)null;
        if (scopeIndex is -1)
        {
            throw new KeyNotFoundException("Deze gemeente hoort niet bij jouw provincie.");
        }

        var tab = ProvinceCatalog.NormalizeTab(query.Tab, allowGemeenten: scopeIndex is null);
        var period = MunicipalityPeriod.Resolve(query.Period, query.FromMonth, query.ToMonth, now);
        var benches = scopeIndex is not null && (string.IsNullOrWhiteSpace(query.Compare) || query.Compare == ProvinceCatalog.CompareProvince);
        var compareKey = benches ? ProvinceCatalog.CompareProvince : MunicipalityPeriod.NormalizeCompare(query.Compare);
        var compare = benches ? null : period.CompareWith(compareKey);
        var earliest = new[] { period.RangeStartUtc, compare?.RangeStartUtc ?? period.RangeStartUtc, now.AddMonths(-7) }.Min();

        var data = await MunicipalityAreaLoader.LoadProvinceAsync(db, province, municipalities, now, earliest, cancellationToken);
        var ids = municipalities.Select(m => m.Id).ToList();
        var events = (await db.MunicipalitySchoolConsentEvents.AsNoTracking()
                .Where(e => ids.Contains(e.MunicipalityId))
                .Select(e => new { e.SchoolId, e.Decision, e.AtUtc })
                .ToListAsync(cancellationToken))
            .Select(e => (e.SchoolId, e.Decision, e.AtUtc))
            .ToList();

        var builderTab = tab == ProvinceCatalog.TabGemeenten ? MunicipalityCatalog.TabSamenhang : tab;
        MunicipalityDashboardBuilder Builder(Guid? region) => new(
            data,
            new MunicipalityDashboardQuery(builderTab, region, query.Period, query.FromMonth, query.ToMonth, compareKey, null, query.Test, query.VacancyKind, query.Sector),
            builderTab,
            period,
            benches ? MunicipalityPeriod.CompareNone : compareKey,
            compare,
            events);

        var whole = Builder(null).ProvinceSlice();
        var slices = municipalities.Select(m => Builder(m.Id).ProvinceSlice()).ToList();
        var view = new ProvinceView(province, municipalities, data, whole, slices, scopeIndex, benches, tab, period, compareKey, query, now);
        return view.Build();
    }

    public async Task<ProvinceGemeentenPageDto> GetGemeentenAsync(Guid provinceId, CancellationToken cancellationToken = default)
    {
        var province = await db.Provinces.AsNoTracking().FirstOrDefaultAsync(p => p.Id == provinceId, cancellationToken)
                       ?? throw new KeyNotFoundException("Provincie niet gevonden.");
        var municipalities = await LinkedAsync(provinceId, cancellationToken);
        var ids = municipalities.Select(m => m.Id).ToList();
        var links = await db.MunicipalitySchoolLinks.AsNoTracking()
            .Where(l => ids.Contains(l.MunicipalityId))
            .Select(l => new { l.MunicipalityId, l.ConsentStatus })
            .ToListAsync(cancellationToken);

        var rows = new List<ProvinceGemeenteListRowDto>();
        foreach (var m in Ordered(province, municipalities))
        {
            rows.Add(new ProvinceGemeenteListRowDto(
                m.Id,
                m.Name,
                ProvinceCatalog.RegionOf(province.Name, m.Name),
                true,
                m.ContactFunction,
                links.Count(l => l.MunicipalityId == m.Id && l.ConsentStatus == MunicipalityConsentStatus.Granted).ToString(CultureInfo.InvariantCulture)));
        }

        foreach (var name in NotConnected(province, municipalities))
        {
            rows.Add(new ProvinceGemeenteListRowDto(null, name, ProvinceCatalog.RegionOf(province.Name, name), false, null, "–"));
        }

        return new ProvinceGemeentenPageDto(
            province.Name,
            IsDemo(province.Id),
            municipalities.Count,
            rows.Count,
            links.Count(l => l.ConsentStatus == MunicipalityConsentStatus.Granted),
            links.Count,
            rows);
    }

    internal static bool IsDemo(Guid provinceId) => provinceId == AcceptatieGemeenteZeelandDemoEnsurer.ProvinceId;

    private async Task<List<Municipality>> LinkedAsync(Guid provinceId, CancellationToken ct)
    {
        var province = await db.Provinces.AsNoTracking().FirstAsync(p => p.Id == provinceId, ct);
        var linked = await db.Municipalities.AsNoTracking()
            .Where(m => m.ProvinceId == provinceId && m.IsActive)
            .ToListAsync(ct);
        return Ordered(province, linked).ToList();
    }

    /// <summary>Linked gemeenten in the order of the province list, then the rest by name.</summary>
    private static IEnumerable<Municipality> Ordered(Province province, IReadOnlyList<Municipality> linked)
    {
        var names = MunicipalityJsonCounts.ParseKeys(province.MunicipalityNamesJson);
        return linked
            .OrderBy(m => names.FindIndex(n => string.Equals(n, m.Name, StringComparison.OrdinalIgnoreCase)) is var i && i >= 0 ? i : int.MaxValue)
            .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase);
    }

    internal static IReadOnlyList<string> NotConnected(Province province, IReadOnlyList<Municipality> linked)
        => MunicipalityJsonCounts.ParseKeys(province.MunicipalityNamesJson)
            .Where(n => !linked.Any(m => string.Equals(m.Name, n, StringComparison.OrdinalIgnoreCase)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}

/// <summary>Turns raw slices into display-safe figures for one province view.</summary>
internal sealed class ProvinceView
{
    private static readonly CultureInfo Nl = CultureInfo.GetCultureInfo("nl-NL");

    private readonly Province _province;
    private readonly IReadOnlyList<Municipality> _municipalities;
    private readonly MunicipalityAreaData _data;
    private readonly ProvinceSlice _whole;
    private readonly IReadOnlyList<ProvinceSlice> _slices;
    private readonly int? _scope;
    private readonly bool _benches;
    private readonly string _tab;
    private readonly MunicipalityPeriod _period;
    private readonly string _compareKey;
    private readonly ProvinceDashboardQuery _query;
    private readonly DateTime _now;

    public ProvinceView(
        Province province,
        IReadOnlyList<Municipality> municipalities,
        MunicipalityAreaData data,
        ProvinceSlice whole,
        IReadOnlyList<ProvinceSlice> slices,
        int? scope,
        bool benches,
        string tab,
        MunicipalityPeriod period,
        string compareKey,
        ProvinceDashboardQuery query,
        DateTime now)
    {
        _province = province;
        _municipalities = municipalities;
        _data = data;
        _whole = whole;
        _slices = slices;
        _scope = scope;
        _benches = benches;
        _tab = tab;
        _period = period;
        _compareKey = compareKey;
        _query = query;
        _now = now;
    }

    private ProvinceSlice S => _scope is { } i ? _slices[i] : _whole;

    private string? ScopeName => _scope is { } i ? _municipalities[i].Name : null;

    private bool PupilsVisible => S.PupilsVisible;

    private int ConnectedTotal => _municipalities.Count + ProvinceDashboardService.NotConnected(_province, _municipalities).Count;

    // ------------------------------------------------------------------ disclosure

    private readonly record struct Fig(int Value, ProvinceCellState State)
    {
        public bool Shown => State == ProvinceCellState.Shown;

        public string Text => ProvinceDisclosure.Text(State, Value);
    }

    private static IReadOnlyList<ProvinceCellState> SchoolStates(IReadOnlyList<ProvinceSlice> slices)
        => slices.Select(s => s.PupilsVisible ? ProvinceCellState.Shown : ProvinceCellState.TooFewSchools).ToList();

    /// <summary>Per-gemeente states for one figure, protected against "province minus the others".</summary>
    private IReadOnlyList<ProvinceCellState> AcrossGemeenten(Func<ProvinceSlice, int> f, bool school)
        => ProvinceDisclosure.Protect(
            _slices.Select(f).ToList(),
            school ? SchoolStates(_slices) : null,
            school ? _slices.Select(s => s.SharingSchools).ToList() : null);

    /// <summary>A figure of the current view: for one gemeente it is guarded across all gemeenten of the province.</summary>
    private Fig Get(Func<ProvinceSlice, int> f, bool school = false)
    {
        var value = f(S);
        if (_scope is not { } i)
        {
            if (school && !_whole.PupilsVisible)
            {
                return new Fig(value, ProvinceCellState.TooFewSchools);
            }

            return new Fig(value, value < MunicipalityPrivacy.MinCount ? ProvinceCellState.Small : ProvinceCellState.Shown);
        }

        return new Fig(value, AcrossGemeenten(f, school)[i]);
    }

    private Fig Get(string key, bool school = false) => Get(s => s[key], school);

    private Fig Province(string key, bool school = false)
    {
        var value = _whole[key];
        if (school && !_whole.PupilsVisible)
        {
            return new Fig(value, ProvinceCellState.TooFewSchools);
        }

        return new Fig(value, value < MunicipalityPrivacy.MinCount ? ProvinceCellState.Small : ProvinceCellState.Shown);
    }

    /// <summary>A breakdown whose total is shown too: guarded per cell, then protected within the list.</summary>
    private List<Fig> List(IReadOnlyList<string> keys, bool school = false)
    {
        var figs = keys.Select(k => Get(k, school)).ToList();
        var states = ProvinceDisclosure.Protect(figs.Select(f => f.Value).ToList(), figs.Select(f => f.State).ToList());
        return figs.Select((f, i) => f with { State = states[i] }).ToList();
    }

    private static int PctOf(int part, int whole) => whole <= 0 ? 0 : (int)Math.Round(part * 100.0 / whole, MidpointRounding.AwayFromZero);

    private static string Pct(Fig part, Fig whole)
    {
        if (!part.Shown)
        {
            return part.Text;
        }

        return whole.Shown && part.Value <= whole.Value ? $"{PctOf(part.Value, whole.Value)}%" : MunicipalityPrivacy.SuppressedText;
    }

    private static string CountPct(Fig part, Fig whole)
        => part.Shown && whole.Shown && whole.Value > 0 ? $"{part.Text} · {PctOf(part.Value, whole.Value)}%" : part.Text;

    private static ProvinceBarDto Bar(string label, Fig fig, int max, string tone, string? text = null, string? sub = null)
        => new(label, sub, fig.Shown && max > 0 ? Math.Clamp(fig.Value / (double)max, 0, 1) : 0, tone, fig.Shown ? text ?? fig.Text : fig.Text);

    private static string Fmt(int n) => n.ToString("N0", Nl);

    // ------------------------------------------------------------------ build

    public ProvinceDashboardDto Build()
    {
        var seek = Get("seek");
        var open = Get("open");
        return new ProvinceDashboardDto(
            _province.Id,
            _province.Name,
            _scope is { } i ? _municipalities[i].Id : null,
            ScopeName,
            _tab,
            ProvinceDashboardService.IsDemo(_province.Id),
            Filters(),
            S.SharingSchools,
            S.LinkedSchools,
            PupilsVisible,
            DateOnly.FromDateTime(_now),
            _period.Label,
            $"{_municipalities.Count}/{ConnectedTotal}",
            seek.Text,
            open.Text,
            _tab == MunicipalityCatalog.TabSamenhang ? Samenhang() : null,
            _tab == ProvinceCatalog.TabGemeenten ? Gemeenten() : null,
            _tab == MunicipalityCatalog.TabScholen ? Scholen() : null,
            _tab == MunicipalityCatalog.TabWerkzoekenden ? Werkzoekenden() : null,
            _tab == MunicipalityCatalog.TabCompetenties ? Competenties() : null,
            _tab == MunicipalityCatalog.TabVacatures ? Vacatures() : null);
    }

    private ProvinceFiltersDto Filters()
    {
        var gemeenten = new List<MunicipalityOptionDto> { new(string.Empty, "Alle gemeenten") };
        gemeenten.AddRange(_municipalities.Select(m => new MunicipalityOptionDto(m.Id.ToString(), m.Name)));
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
        };
        if (_scope is not null)
        {
            compares.Add(new MunicipalityOptionDto(ProvinceCatalog.CompareProvince, "Hele provincie"));
        }

        compares.Add(new MunicipalityOptionDto(MunicipalityPeriod.CompareNone, "Geen vergelijking"));
        var schools = new List<MunicipalityOptionDto> { new(string.Empty, PupilsVisible ? "Alle delende scholen" : "Te weinig scholen") };
        var tests = MunicipalityCatalog.Tests.Select(t => new MunicipalityOptionDto(t.Key, t.Label)).ToList();
        var kinds = new List<MunicipalityOptionDto> { new(string.Empty, "Alle 7 soorten") };
        kinds.AddRange(MunicipalityCatalog.VacancyKinds.Select(k => new MunicipalityOptionDto(k.Key, k.Label)));
        var sectors = new List<MunicipalityOptionDto> { new(string.Empty, "Alle sectoren") };
        sectors.AddRange(WorkTypeLabels.All.OrderBy(s => s).Select(s => new MunicipalityOptionDto(s, s)));
        var test = MunicipalityCatalog.ResolveTest(_query.Test);
        var kind = MunicipalityCatalog.VacancyKinds.Any(k => k.Key == _query.VacancyKind) ? _query.VacancyKind! : string.Empty;
        var sector = WorkTypeLabels.All.Contains(_query.Sector ?? string.Empty) ? _query.Sector! : string.Empty;
        return new ProvinceFiltersDto(
            gemeenten,
            periods,
            compares,
            schools,
            tests,
            kinds,
            sectors,
            _scope is { } i ? _municipalities[i].Id.ToString() : string.Empty,
            _period.Key,
            MunicipalityPeriod.MonthKey(_period.StartMonth),
            MunicipalityPeriod.MonthKey(_period.EndMonthExclusive.AddMonths(-1)),
            _compareKey,
            test.Key,
            kind,
            sector,
            [ScopeName ?? "Alle gemeenten", _period.Label]);
    }

    private static readonly string[] SectorColumns = ["all", "open", "apps", "noreply", "filled"];
    private static readonly string[] StageLabels = ["MBO-stages", "VMBO-stages", "HBO-stages"];
    private static readonly string[] SeniorLabels = ["Licht lichamelijk werk", "Zwaarder lichamelijk werk"];

    private string? Bench(string text) => _benches ? $"Provincie: {text}" : null;

    // ------------------------------------------------------------------ Samenhang

    private ProvinceSamenhangDto Samenhang()
    {
        var talentSectors = TalentSectors();
        return new ProvinceSamenhangDto(
            Insights(talentSectors),
            Kpis(),
            talentSectors.Select(sector =>
            {
                var fit = Get("talent.fit." + sector);
                var ns = Get("talent.ns." + sector);
                var max = Math.Max(1, talentSectors.Max(s => S["talent.fit." + s]));
                return new ProvincePairedDto(sector, null, [Bar("Past goed bij vacatures in deze sector", fit, max, "teal"), Bar("Zoekt zelf nog niet in deze sector", ns, max, "gold")]);
            }).ToList(),
            _scope is null ? RegionTiles() : [],
            _scope is null ? [] : ScopeCompare(),
            Barriers(false),
            Get("start").Text,
            Transport(false),
            InterestSeries(true),
            InterestRows(true));
    }

    private List<string> TalentSectors()
        => WorkTypeLabels.All
            .Where(s => _whole["talent.fit." + s] > 0)
            .OrderByDescending(s => _whole["talent.fit." + s])
            .ThenBy(s => s, StringComparer.Ordinal)
            .Take(5)
            .ToList();

    private List<ProvinceKpiDto> Kpis()
    {
        var test = MunicipalityCatalog.ResolveTest(_query.Test);
        var pupils = Get("pupils", school: true);
        var codes = Get("codes", school: true);
        var seek = Get("seek");
        var start = Get("start");
        var all = Get("all");
        var emp = Get("emp");
        var mun = Get("mun");
        var apps = Get("apps");
        var noreply = Get("noreply");
        var pPupils = Province("pupils", true);
        var pCodes = Province("codes", true);
        var pApps = Province("apps");
        var openFoot = _scope is null
            ? $"{emp.Text} van werkgevers + {mun.Text} van gemeenten"
            : mun.Value > 0 ? "Inclusief vacatures van de gemeente" : $"{emp.Text} van werkgevers";
        return
        [
            new("Scholen die meedoen", Fmt(S.SharingSchools), $"van {Fmt(S.LinkedSchools)} gekoppelde scholen", "Scholen die hun cijfers delen",
                Bench($"{Fmt(_whole.SharingSchools)} van {Fmt(_whole.LinkedSchools)} scholen")),
            new("Leerlingen met afgeronde test", pupils.Text, PupilsVisible ? $"van {codes.Text} uitgedeelde codes · {Pct(pupils, codes)}" : null,
                $"{test.Label}, alleen scholen die delen", PupilsVisible && _whole.PupilsVisible ? Bench($"{Pct(pPupils, pCodes)} van de codes afgerond") : null),
            new("Werkzoekenden met afgeronde start", start.Text, $"van {seek.Text} werkzoekenden", $"{Pct(start, seek)} heeft de start afgerond",
                Bench(Pct(Province("start"), Province("seek")))),
            new("Open vacatures", Get("open").Text, $"van {all.Text} vacatures in totaal", openFoot, Bench(Province("open").Text)),
            new("Sollicitaties via Lobsy", apps.Text, null, $"Na 14 dagen geen reactie: {Pct(noreply, apps)}",
                Bench($"{Pct(Province("noreply"), pApps)} na 14 dagen geen reactie")),
            new("Aangenomen (gemeld in Lobsy)", Get("hired").Text, null, $"Vervulde vacatures: {Get("filled").Text}", Bench($"{Province("hired").Text} aangenomen")),
        ];
    }

    private List<ProvinceInsightDto> Insights(IReadOnlyList<string> talentSectors)
    {
        var tabTalent = MunicipalityCatalog.TabWerkzoekenden;
        if (_scope is null)
        {
            var hidden = _municipalities.Where((m, i) => !_slices[i].PupilsVisible).Select(m => m.Name).ToList();
            var schoolText = hidden.Count == 0
                ? new List<MunicipalityTextPart> { new("In ", false), new($"alle {_municipalities.Count} gemeenten", true), new(" delen minstens 2 scholen hun cijfers.", false) }
                : [
                    new("In ", false),
                    new($"{hidden.Count} van de {_municipalities.Count} gemeenten", true),
                    new($" delen minder dan 2 scholen hun cijfers. {JoinNames(hidden)} {(hidden.Count == 1 ? "is" : "zijn")} daarom apart niet zichtbaar.", false),
                ];

            var top = talentSectors.Where(s => _whole["talent.ns." + s] >= MunicipalityPrivacy.MinCount).OrderByDescending(s => _whole["talent.ns." + s]).FirstOrDefault();
            var talent = top is null
                ? new ProvinceInsightDto("teal", "Verborgen talent", [new("Er is nog geen sector met genoeg verborgen talent om te tonen.", false)], "Bekijk werkzoekenden", tabTalent)
                : new ProvinceInsightDto("teal", $"Verborgen talent · {top}", [new($"{Fmt(_whole["talent.ns." + top])} werkzoekenden", true), new($" passen bij werk in de {top.ToLower(Nl)}, maar zoeken daar zelf niet naar.", false)], "Bekijk werkzoekenden", tabTalent);

            var states = AcrossGemeentenPct("noreply", "apps");
            var worst = Enumerable.Range(0, _municipalities.Count)
                .Where(i => states[i] is not null)
                .OrderByDescending(i => states[i])
                .Select(i => (int?)i)
                .FirstOrDefault();
            var provincePct = Pct(Province("noreply"), Province("apps"));
            var reply = worst is { } w
                ? new ProvinceInsightDto("coral", "Vacatures · Zonder reactie", [new("In ", false), new(_municipalities[w].Name, true), new($" heeft {states[w]}% van de sollicitaties na 14 dagen nog geen reactie. In de hele provincie is dat {provincePct}.", false)], "Bekijk vacatures", MunicipalityCatalog.TabVacatures)
                : new ProvinceInsightDto("coral", "Vacatures · Zonder reactie", [new($"In de hele provincie heeft {provincePct} van de sollicitaties na 14 dagen nog geen reactie.", false)], "Bekijk vacatures", MunicipalityCatalog.TabVacatures);
            return
            [
                new("gold", "Scholen · Bereik", schoolText, "Vergelijk gemeenten", ProvinceCatalog.TabGemeenten),
                talent,
                reply,
            ];
        }

        var scope = ScopeName!;
        var pupils = Get("pupils", true);
        var codes = Get("codes", true);
        var school = PupilsVisible && pupils.Shown
            ? new List<MunicipalityTextPart> { new($"{pupils.Text} van de {codes.Text} leerlingen", true), new(" hebben de test afgerond.", false) }
            : [new($"In {scope} delen te weinig scholen hun cijfers om schoolcijfers te tonen.", false)];
        var sector = talentSectors.OrderByDescending(s => S["talent.ns." + s]).FirstOrDefault();
        List<MunicipalityTextPart> talentText;
        if (sector is null)
        {
            talentText = [new("Er is nog geen sector met verborgen talent.", false)];
        }
        else
        {
            var ns = Get("talent.ns." + sector);
            talentText = ns.Shown
                ? [new($"{ns.Text} werkzoekenden", true), new($" passen bij werk in de {sector.ToLower(Nl)}, maar zoeken daar zelf niet naar.", false)]
                : [new($"Een kleine groep werkzoekenden past bij werk in de {sector.ToLower(Nl)}, maar zoekt daar zelf niet naar: ", false), new(ns.Text, true), new(".", false)];
        }

        var nostart = Get("nostart");
        var startText = nostart.Shown
            ? new List<MunicipalityTextPart> { new($"{nostart.Text} werkzoekenden", true), new(" hebben de start nog niet afgerond.", false) }
            : [new(nostart.State == ProvinceCellState.Small ? "Minder dan 5" : nostart.Text, true), new(" werkzoekenden hebben de start nog niet afgerond.", false)];
        return
        [
            new("gold", "Scholen · Bereik", school, "Bekijk scholen", MunicipalityCatalog.TabScholen),
            new("teal", sector is null ? "Verborgen talent" : $"Verborgen talent · {sector}", talentText, "Bekijk werkzoekenden", tabTalent),
            new("coral", "Werkzoekenden · Start", startText, "Bekijk werkzoekenden", tabTalent),
        ];
    }

    /// <summary>Percentage per gemeente, or null where the part or whole is hidden after protection.</summary>
    private List<int?> AcrossGemeentenPct(string partKey, string wholeKey)
    {
        var part = AcrossGemeenten(s => s[partKey], false);
        var whole = AcrossGemeenten(s => s[wholeKey], false);
        return _slices.Select((s, i) => part[i] == ProvinceCellState.Shown && whole[i] == ProvinceCellState.Shown
            ? (int?)PctOf(s[partKey], s[wholeKey])
            : null).ToList();
    }

    private static string JoinNames(IReadOnlyList<string> names)
        => names.Count <= 1 ? string.Join(string.Empty, names) : string.Join(", ", names.Take(names.Count - 1)) + " en " + names[^1];

    private List<ProvinceRegionTileDto> RegionTiles()
    {
        var groups = _municipalities
            .Select((m, i) => (Region: ProvinceCatalog.RegionOf(_province.Name, m.Name), Index: i, m.Name))
            .GroupBy(x => x.Region)
            .ToList();
        string Value(string key, IReadOnlyList<int> members)
        {
            var states = AcrossGemeenten(s => s[key], false);
            var hidden = members.Where(i => states[i] != ProvinceCellState.Shown).ToList();
            var sum = members.Sum(i => _slices[i][key]);
            var hiddenSum = hidden.Sum(i => _slices[i][key]);
            if (sum < MunicipalityPrivacy.MinCount)
            {
                return MunicipalityPrivacy.SuppressedText;
            }

            return hidden.Count == 0 || hiddenSum == 0 || (hidden.Count >= 2 && hiddenSum >= MunicipalityPrivacy.MinCount)
                ? Fmt(sum)
                : ProvinceDisclosure.SecondaryText;
        }

        return groups.Select(g =>
        {
            var members = g.Select(x => x.Index).ToList();
            return new ProvinceRegionTileDto(
                g.Key,
                string.Join(" · ", g.Select(x => x.Name)),
                Value("seek", members),
                Value("start", members),
                Value("open", members),
                Value("apps", members));
        }).ToList();
    }

    private List<IReadOnlyList<string>> ScopeCompare()
    {
        var pupils = Get("pupils", true);
        var codes = Get("codes", true);
        return
        [
            ["Leerlingen die de test afmaakten", PupilsVisible ? Pct(pupils, codes) : ProvinceDisclosure.TooFewSchoolsText, Pct(Province("pupils", true), Province("codes", true))],
            ["Werkzoekenden klaar met de start", Pct(Get("start"), Get("seek")), Pct(Province("start"), Province("seek"))],
            ["Na 14 dagen geen reactie", Pct(Get("noreply"), Get("apps")), Pct(Province("noreply"), Province("apps"))],
        ];
    }

    private static readonly (string Key, string Label)[] BarrierLabels =
    [
        ("ervaring", "Ervaring"),
        ("uren", "Uren en dagdelen"),
        ("reistijd", "Vervoer nodig"),
        ("rijbewijs", "Rijbewijs nodig"),
        ("diploma", "Diploma of certificaat"),
        ("competentie", "Nog meer leren"),
    ];

    private List<ProvinceBarDto> Barriers(bool detail)
    {
        var start = Get("start");
        return BarrierLabels
            .Where(b => detail || b.Key != "competentie")
            .Select(b => (b.Label, Fig: Get("barrier." + b.Key)))
            .OrderByDescending(x => _whole["barrier." + BarrierLabels.First(b => b.Label == x.Label).Key])
            .Select(x => Bar(x.Label, x.Fig, start.Value, "coral", CountPct(x.Fig, start)))
            .ToList();
    }

    private ProvinceTransportDto Transport(bool detailed)
    {
        string? BikePct(ProvinceSlice s) => s["nocar"] >= MunicipalityPrivacy.MinCount
            ? $"{PctOf(s["bike.permille"], s["nocar"] * 1000)}%"
            : null;
        var noCar = Get("nocar");
        if (_scope is { } i)
        {
            var own = noCar.Shown ? BikePct(_slices[i]) : null;
            if (own is null)
            {
                return new ProvinceTransportDto(noCar.Text, null, [], true);
            }

            var province = BikePct(_whole);
            return new ProvinceTransportDto(
                noCar.Text,
                own,
                [
                    new ProvinceBarDto(ScopeName!, null, PctOf(_slices[i]["bike.permille"], _slices[i]["nocar"] * 1000) / 100.0, "teal", own),
                    new ProvinceBarDto(_province.Name, null, province is null ? 0 : PctOf(_whole["bike.permille"], _whole["nocar"] * 1000) / 100.0, "gold", province ?? MunicipalityPrivacy.SuppressedText),
                ],
                false);
        }

        var states = AcrossGemeenten(s => s["nocar"], false);
        var rows = _municipalities.Select((m, k) =>
        {
            var shown = states[k] == ProvinceCellState.Shown;
            var pct = shown ? BikePct(_slices[k]) : null;
            var sub = detailed ? $"{ProvinceDisclosure.Text(states[k], _slices[k]["nocar"])} zonder auto" : null;
            return new ProvinceBarDto(m.Name, sub, pct is null ? 0 : PctOf(_slices[k]["bike.permille"], _slices[k]["nocar"] * 1000) / 100.0, "teal", pct ?? ProvinceDisclosure.Text(shown ? ProvinceCellState.Small : states[k], 0));
        }).ToList();
        return new ProvinceTransportDto(noCar.Text, BikePct(_whole), rows, false);
    }

    private static readonly char[] InterestOrder = ['R', 'S', 'A', 'I', 'E', 'C'];

    private List<string> InterestSeries(bool withVacancies)
    {
        var series = new List<string>
        {
            PupilsVisible ? $"Leerlingen ({Get("pupils.n", true).Text})" : "Leerlingen (te weinig scholen)",
            $"Werkzoekenden ({Get("test").Text})",
        };
        if (withVacancies)
        {
            series.Add("Open vacatures in passende sectoren");
        }

        return series;
    }

    private List<ProvincePairedDto> InterestRows(bool withVacancies)
    {
        var rows = new List<ProvincePairedDto>();
        var interests = InterestOrder.Select(c => MunicipalityCatalog.Interests.First(i => i.Code == c)).ToList();
        var figs = interests.Select(i => (
            Interest: i,
            Pupils: Get("interest.pupils." + i.Code, true),
            Seekers: Get("interest.seekers." + i.Code),
            Open: i.Sectors.Count == 0 ? (Fig?)null : Get("interest.open." + i.Code))).ToList();
        var max = Math.Max(1, figs.SelectMany(f => new[] { f.Pupils, f.Seekers }.Concat(f.Open is { } o ? [o] : [])).Where(f => f.Shown).Select(f => f.Value).DefaultIfEmpty(1).Max());
        foreach (var f in figs)
        {
            var lines = new List<ProvinceBarDto> { Bar("Leerlingen", f.Pupils, max, "gold"), Bar("Werkzoekenden", f.Seekers, max, "teal") };
            if (withVacancies)
            {
                lines.Add(f.Open is { } o ? Bar("Open vacatures", o, max, "sky") : new ProvinceBarDto("Open vacatures", null, 0, "sky", "geen sector"));
            }

            rows.Add(new ProvincePairedDto(f.Interest.Label, f.Interest.SectorsText, lines));
        }

        return rows;
    }

    // ------------------------------------------------------------------ Gemeenten

    private ProvinceGemeentenTabDto Gemeenten()
    {
        var notConnected = ProvinceDashboardService.NotConnected(_province, _municipalities);
        string[] keys = ["pupils", "seek", "start", "open", "apps", "filled"];
        var states = keys.ToDictionary(k => k, k => AcrossGemeenten(s => s[k], k == "pupils"));
        var noreply = AcrossGemeentenPct("noreply", "apps");
        var rows = new List<ProvinceCompareRowDto>();
        for (var i = 0; i < _municipalities.Count; i++)
        {
            var s = _slices[i];
            string Cell(string k) => ProvinceDisclosure.Text(states[k][i], s[k]);
            var noreplyText = noreply[i] is { } p
                ? $"{p}%"
                : states["apps"][i] == ProvinceCellState.Secondary ? ProvinceDisclosure.SecondaryText : MunicipalityPrivacy.SuppressedText;
            rows.Add(new ProvinceCompareRowDto(
                _municipalities[i].Id,
                _municipalities[i].Name,
                ProvinceCatalog.RegionOf(_province.Name, _municipalities[i].Name),
                [$"{s.SharingSchools} van {s.LinkedSchools}", Cell("pupils"), Cell("seek"), Cell("start"), Cell("open"), Cell("apps"), noreplyText, Cell("filled")]));
        }

        foreach (var name in notConnected)
        {
            rows.Add(new ProvinceCompareRowDto(null, name, ProvinceCatalog.RegionOf(_province.Name, name), Enumerable.Repeat("–", 8).ToList()));
        }

        var footer = new List<string>
        {
            $"{_whole.SharingSchools} van {_whole.LinkedSchools}",
            Province("pupils", true).Text,
            Province("seek").Text,
            Province("start").Text,
            Province("open").Text,
            Province("apps").Text,
            Pct(Province("noreply"), Province("apps")),
            Province("filled").Text,
        };

        var tiles = new List<ProvinceTileDto>();
        if (ProvinceCatalog.LayoutFor(_province.Name) is { } layout)
        {
            foreach (var t in layout.Tiles)
            {
                var i = _municipalities.ToList().FindIndex(m => string.Equals(m.Name, t.Name, StringComparison.OrdinalIgnoreCase));
                if (i < 0)
                {
                    tiles.Add(new ProvinceTileDto(null, t.Name, t.Row, t.Column, t.Span, "p-tile--off", string.Empty, string.Empty));
                    continue;
                }

                var openShown = states["open"][i] == ProvinceCellState.Shown;
                tiles.Add(new ProvinceTileDto(
                    _municipalities[i].Id,
                    t.Name,
                    t.Row,
                    t.Column,
                    t.Span,
                    ProvinceCatalog.TileLevel(openShown ? _slices[i]["open"] : 0),
                    ProvinceDisclosure.Text(states["open"][i], _slices[i]["open"]),
                    ProvinceDisclosure.Text(states["seek"][i], _slices[i]["seek"])));
            }
        }

        var pupilsPct = AcrossGemeentenSchoolPct();
        var startPct = AcrossGemeentenPct("start", "seek");
        var multiples = new List<ProvinceMultipleDto>
        {
            Multiple("Leerlingen met afgeronde test", Pct(Province("pupils", true), Province("codes", true)), "gold", pupilsPct),
            Multiple("Werkzoekenden klaar met de start", Pct(Province("start"), Province("seek")), "teal", startPct.Select(p => p is { } v ? ((int?)v, (string?)null) : (null, null)).ToList()),
            Multiple("Na 14 dagen geen reactie", Pct(Province("noreply"), Province("apps")), "coral", noreply.Select(p => p is { } v ? ((int?)v, (string?)null) : (null, null)).ToList()),
        };

        var all = AcrossGemeenten(s => s["all"], false);
        var maxPair = Math.Max(1, _slices.Select(s => Math.Max(s["seek"], s["all"])).DefaultIfEmpty(1).Max());
        var pairs = _municipalities.Select((m, i) => new ProvincePairedDto(
            m.Name,
            ProvinceCatalog.RegionOf(_province.Name, m.Name),
            [
                Bar("Werkzoekenden", new Fig(_slices[i]["seek"], states["seek"][i]), maxPair, "teal"),
                Bar("Alle vacatures", new Fig(_slices[i]["all"], all[i]), maxPair, "gold"),
            ])).ToList();

        var emp = Province("emp");
        var mun = Province("mun");
        return new ProvinceGemeentenTabDto(
            [
                new("Aangesloten gemeenten", Fmt(_municipalities.Count), $"van {ConnectedTotal} {(ProvinceDashboardService.IsDemo(_province.Id) ? "in deze demo" : "gemeenten")}",
                    notConnected.Count == 0 ? "Alle gemeenten doen mee" : $"{notConnected.Count} {(notConnected.Count == 1 ? "gemeente doet" : "gemeenten doen")} nog niet mee", null),
                new("Werkzoekenden", Province("seek").Text, null, $"Verdeeld over {_municipalities.Count} gemeenten", null),
                new("Vacatures in totaal", Province("all").Text, null, $"{emp.Text} van werkgevers + {mun.Text} van gemeenten", null),
                new("Afgeronde tests", Province("pupils", true).Text, null, $"Door leerlingen van {_whole.SharingSchools} scholen die delen", null),
            ],
            rows,
            footer,
            tiles,
            multiples,
            Province("seek").Text,
            Province("all").Text,
            pairs);
    }

    private List<(int? Pct, string? Text)> AcrossGemeentenSchoolPct()
    {
        var part = AcrossGemeenten(s => s["pupils"], true);
        var whole = AcrossGemeenten(s => s["codes"], true);
        return _slices.Select((s, i) =>
        {
            if (part[i] == ProvinceCellState.TooFewSchools)
            {
                return ((int?)null, (string?)ProvinceDisclosure.TooFewSchoolsText);
            }

            return part[i] == ProvinceCellState.Shown && whole[i] == ProvinceCellState.Shown
                ? (PctOf(s["pupils"], s["codes"]), null)
                : (null, ProvinceDisclosure.Text(part[i] == ProvinceCellState.Shown ? whole[i] : part[i], 0));
        }).ToList();
    }

    private ProvinceMultipleDto Multiple(string title, string provincePct, string tone, IReadOnlyList<(int? Pct, string? Text)> values)
        => new(title, provincePct, tone, _municipalities.Select((m, i) => values[i].Pct is { } p
            ? new ProvinceBarDto(m.Name, null, p / 100.0, tone, $"{p}%")
            : new ProvinceBarDto(m.Name, null, 0, tone, values[i].Text ?? MunicipalityPrivacy.SuppressedText)).ToList());

    // ------------------------------------------------------------------ Scholen

    private ProvinceScholenTabDto Scholen()
    {
        var test = MunicipalityCatalog.ResolveTest(_query.Test);
        var visibleByGemeente = _municipalities.Select((m, i) => (m.Id, _slices[i].PupilsVisible)).ToDictionary(x => x.Id, x => x.PupilsVisible);
        var schools = _data.Schools
            .Where(s => _scope is not { } i || s.RegionId == _municipalities[i].Id)
            .Select(s =>
            {
                var (status, tone) = s.Consent switch
                {
                    MunicipalityConsentStatus.Granted => ("Toestemming gegeven", "ok"),
                    MunicipalityConsentStatus.Declined or MunicipalityConsentStatus.Withdrawn => ("Deelt geen cijfers", "muted"),
                    _ => ("Nog geen keuze gemaakt", "warn"),
                };
                var result = !s.Shares
                    ? "telt niet mee"
                    : s.RegionId is { } r && visibleByGemeente.GetValueOrDefault(r) ? "alleen samen geteld" : ProvinceDisclosure.TooFewSchoolsText;
                return new ProvinceSchoolRowDto(s.Name, s.RegionName ?? string.Empty, test.ShortLabel, status, tone, result);
            })
            .ToList();

        var pupils = Get("pupils", true);
        var codes = Get("codes", true);
        var reach = new List<ProvinceBarDto>();
        if (_scope is null)
        {
            var part = AcrossGemeenten(s => s["pupils"], true);
            var whole = AcrossGemeenten(s => s["codes"], true);
            for (var i = 0; i < _municipalities.Count; i++)
            {
                var s = _slices[i];
                var sub = $"{s.SharingSchools} van {s.LinkedSchools} scholen delen";
                if (part[i] == ProvinceCellState.Shown && whole[i] == ProvinceCellState.Shown)
                {
                    reach.Add(new ProvinceBarDto(_municipalities[i].Name, sub, PctOf(s["pupils"], s["codes"]) / 100.0, "gold", $"{Fmt(s["pupils"])} van {Fmt(s["codes"])}"));
                }
                else
                {
                    reach.Add(new ProvinceBarDto(_municipalities[i].Name, sub, 0, "gold", ProvinceDisclosure.Text(part[i] == ProvinceCellState.Shown ? whole[i] : part[i], 0)));
                }
            }
        }
        else
        {
            reach.Add(Bar(ScopeName!, pupils, Math.Max(1, codes.Value), "gold", CountPct(pupils, codes)));
        }

        var showReach = PupilsVisible && pupils.Shown && codes.Shown;
        var points = new List<MunicipalityMonthPointDto>();
        if (PupilsVisible)
        {
            for (var m = 0; m < S.PupilMonths.Count; m++)
            {
                var index = m;
                var cur = Get(s => index < s.PupilMonths.Count ? s.PupilMonths[index].Count : 0, true);
                MunicipalityStat? cmp = null;
                if (S.ComparePupilMonths.Count > index)
                {
                    var c = Get(s => s.ComparePupilMonths.Count > index ? s.ComparePupilMonths[index] ?? 0 : 0, true);
                    cmp = c.Shown ? new MunicipalityStat(c.Value) : MunicipalityStat.Hidden;
                }

                points.Add(new MunicipalityMonthPointDto(S.PupilMonths[index].Label, cur.Shown ? new MunicipalityStat(cur.Value) : MunicipalityStat.Hidden, cmp));
            }
        }

        var n = Get("pupils.n", true);
        var dreamKeys = _whole.Counts.Keys
            .Where(k => k.StartsWith("dream.", StringComparison.Ordinal))
            .Select(k => k[6..])
            .Where(k => DreamTitle(k) is not null && !string.Equals(k, Jobsy.Core.Scholen.ClassResultsAggregator.UndecidedDreamJobKey, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(k => _whole["dream." + k])
            .ThenBy(k => k, StringComparer.Ordinal)
            .Take(8)
            .ToList();
        var undecidedKey = "dream." + Jobsy.Core.Scholen.ClassResultsAggregator.UndecidedDreamJobKey;
        var dreams = new List<ProvinceBarDto>();
        var other = Get(s => s["pupils.n"] - dreamKeys.Sum(k => s["dream." + k]) - s[undecidedKey], true);
        if (PupilsVisible)
        {
            var figs = List([.. dreamKeys.Select(k => "dream." + k), undecidedKey], true);
            var max = Math.Max(1, figs.Where(f => f.Shown).Select(f => f.Value).DefaultIfEmpty(1).Max());
            for (var i = 0; i < dreamKeys.Count; i++)
            {
                dreams.Add(Bar(DreamTitle(dreamKeys[i])!, figs[i], max, "gold", CountPct(figs[i], n)));
            }

            dreams.Add(Bar("Weet ik nog niet", figs[^1], max, "gold", CountPct(figs[^1], n)));
        }

        var opportunityKeys = MunicipalityJsonCounts.ParseKeys(_data.Municipality.OpportunityDreamJobKeysJson).Where(k => DreamTitle(k) is not null).ToList();
        var opportunity = new List<ProvinceBarDto>();
        if (PupilsVisible)
        {
            var figs = opportunityKeys.Select(k => (Key: k, Fig: Get("dream." + k, true))).OrderByDescending(x => x.Fig.Value).ToList();
            var max = Math.Max(1, figs.Where(f => f.Fig.Shown).Select(f => f.Fig.Value).DefaultIfEmpty(1).Max());
            opportunity = figs.Select(x => Bar(DreamTitle(x.Key)!, x.Fig, max, "teal", CountPct(x.Fig, n))).ToList();
        }

        var subjects = new List<ProvinceBarDto>();
        var subjectN = Get("subject.n", true);
        if (PupilsVisible && subjectN.Value > 0)
        {
            subjects = MunicipalityCatalog.SubjectKeys
                .Select(k => (Key: k, Fig: Get("subject." + k, true)))
                .OrderByDescending(x => x.Fig.Value)
                .Select(x => Bar(Jobsy.Core.Scholen.PupilVakSubjectLabels.Nl(x.Key), x.Fig, Math.Max(1, subjectN.Value), "teal", CountPct(x.Fig, subjectN)))
                .ToList();
        }

        return new ProvinceScholenTabDto(
            schools,
            showReach ? Pct(pupils, codes) : null,
            showReach ? $"{pupils.Text} van {codes.Text} uitgedeelde codes afgerond" : null,
            reach,
            new MunicipalityMonthlyDto(_period.Label, null, points),
            n.Text,
            dreams,
            other.Text,
            opportunity,
            subjects);
    }

    private static string? DreamTitle(string key)
        => DreamJobCatalog.All.FirstOrDefault(d => string.Equals(d.Key, key, StringComparison.OrdinalIgnoreCase))?.TitleNl;

    // ------------------------------------------------------------------ Werkzoekenden

    private ProvinceWerkzoekendenTabDto Werkzoekenden()
    {
        var seek = Get("seek");
        var start = Get("start");
        (string Label, string Key)[] steps =
        [
            ("1. Begonnen in Lobsy", "seek"),
            ("2. Start afgerond", "start"),
            ("3. Test afgerond", "test"),
            ("4. Gesolliciteerd na de test", "funnel.applied"),
            ("5. Uitgenodigd na de test", "funnel.invited"),
            ("6. Aangenomen", "funnel.hired"),
        ];
        var funnel = steps.Select(s => { var f = Get(s.Key); return Bar(s.Label, f, Math.Max(1, seek.Value), "teal", CountPct(f, seek)); }).ToList();

        var sectorKeys = WorkTypeLabels.All
            .OrderByDescending(s => _whole["wish.sector." + s])
            .ThenBy(s => s, StringComparer.Ordinal)
            .Take(5)
            .ToList();
        var sectors = sectorKeys.Select(s => { var f = Get("wish.sector." + s); return Bar(s, f, Math.Max(1, start.Value), "teal", CountPct(f, start)); }).ToList();
        (string Key, string Label)[] hourBands = [("lt16", "Minder dan 16 uur"), ("16-24", "16 tot 24 uur"), ("24-32", "24 tot 32 uur"), ("32plus", "32 uur of meer")];
        var hourFigs = List(hourBands.Select(h => "wish.hours." + h.Key).ToList());
        var hours = hourBands.Select((h, i) => Bar(h.Label, hourFigs[i], Math.Max(1, start.Value), "teal", CountPct(hourFigs[i], start))).ToList();
        (string Key, string Label)[] timeKeys =
        [
            ("daytime", "Overdag, maandag tot vrijdag"),
            ("contract", "Vast of tijdelijk contract"),
            ("uitzend", "Uitzendwerk"),
            ("flex", "Oproep of flexwerk"),
        ];
        var times = timeKeys.Select(t => { var f = Get("wish.time." + t.Key); return Bar(t.Label, f, Math.Max(1, start.Value), "teal", CountPct(f, start)); }).ToList();

        var ageFigs = List(ProvinceCatalog.AgeBands.Select(b => "age." + b.Key).ToList());
        var ages = ProvinceCatalog.AgeBands.Select((b, i) => Bar(b.Label, ageFigs[i], Math.Max(1, seek.Value), "gold", CountPct(ageFigs[i], seek))).ToList();

        return new ProvinceWerkzoekendenTabDto(
            funnel,
            Get("apps").Text,
            start.Text,
            seek.Text,
            sectors,
            hours,
            times,
            ages,
            Barriers(true),
            Transport(true));
    }

    // ------------------------------------------------------------------ Competenties

    private static readonly Dictionary<string, (string Label, string Sub)> SeekerCompetencyLabels = new(StringComparer.Ordinal)
    {
        ["Samenwerken"] = ("Samenwerken", "Samenwerken en overleggen met collega’s."),
        ["Resultaatgerichtheid"] = ("Afspraak nakomen", "Werk netjes afmaken."),
        ["Stressbestendigheid"] = ("Omgaan met drukte", "Rustig blijven als het druk is."),
        ["Innovatie"] = ("Problemen oplossen", "Zelf een goede oplossing bedenken."),
    };

    private ProvinceCompetentiesTabDto Competenties()
    {
        var total = Get("comp.n", true);
        var stacks = new List<ProvinceStackDto>();
        if (PupilsVisible && total.Value > 0)
        {
            foreach (var (code, label) in MunicipalityCatalog.PupilCompetencies)
            {
                var strong = Get("comp.strong." + code, true);
                var grow = Get("comp.grow." + code, true);
                var middle = Get(s => Math.Max(0, s["comp.n"] - s["comp.strong." + code] - s["comp.grow." + code]), true);
                if (!strong.Shown || !grow.Shown || !middle.Shown)
                {
                    var hiddenText = MunicipalityPrivacy.SuppressedText;
                    stacks.Add(new ProvinceStackDto(label, 0, 0, 0, hiddenText, true, [label, hiddenText, hiddenText, hiddenText]));
                    continue;
                }

                var t = (double)total.Value;
                stacks.Add(new ProvinceStackDto(
                    label,
                    strong.Value / t,
                    middle.Value / t,
                    grow.Value / t,
                    $"{strong.Text} sterk · {middle.Text} midden · {grow.Text} om in te groeien",
                    false,
                    [label, strong.Text, middle.Text, grow.Text]));
            }

            stacks = stacks.OrderByDescending(s => s.Strong).ToList();
        }

        var tested = Get("test");
        var seekers = MunicipalityCatalog.JobSeekerCompetencies
            .Select(c =>
            {
                var f = Get("comp.seeker." + c.Key);
                var (label, sub) = SeekerCompetencyLabels.GetValueOrDefault(c.Key, (c.Label, c.Hint));
                return Bar(label, f, Math.Max(1, tested.Value), "teal", CountPct(f, tested), sub);
            })
            .ToList();

        return new ProvinceCompetentiesTabDto(
            total.Text,
            stacks,
            tested.Text,
            Get("start").Text,
            seekers,
            InterestSeries(false),
            InterestRows(false));
    }

    // ------------------------------------------------------------------ Vacatures

    private static readonly Dictionary<string, (string Label, string Color, string Wish)> KindTexts = new(StringComparer.Ordinal)
    {
        [MunicipalityCatalog.KindRegulier] = ("Reguliere vacature", "var(--v2-gold)", "werkzoekenden zoeken vast werk"),
        [MunicipalityCatalog.KindUitzend] = ("Uitzendbureau", "var(--v2-sky)", "werkzoekenden willen uitzendwerk"),
        [MunicipalityCatalog.KindFlex] = ("Flexwerk", "var(--v2-teal)", "werkzoekenden willen flexwerk"),
        [MunicipalityCatalog.KindStage] = ("Stageplekken", "var(--v2-coral)", "leerlingen en studenten zoeken een stage"),
        [MunicipalityCatalog.Kind65Plus] = ("Geschikt voor 65+", "var(--v2-gold)", "werkzoekenden van 65 jaar of ouder"),
        [MunicipalityCatalog.KindVrijwillig] = ("Vrijwilligerswerk", "var(--v2-teal)", "werkzoekenden willen vrijwilligerswerk"),
        [MunicipalityCatalog.KindInclusief] = ("Inclusieve vacature", "var(--v2-sky)", "Lobsy legt geen beperking van mensen vast."),
    };

    private ProvinceVacaturesTabDto Vacatures()
    {
        var all = Get("all");
        var emp = Get("emp");
        var mun = Get("mun");
        var open = Get("open");
        var apps = Get("apps");
        var noreply = Get("noreply");
        var filled = Get("filled");
        var start = Get("start");
        var kpis = new List<ProvinceKpiDto>
        {
            new("Alle vacatures", all.Text, null,
                _scope is null ? $"{emp.Text} van werkgevers + {mun.Text} van gemeenten" : mun.Value > 0 ? "Inclusief vacatures van de gemeente" : $"{emp.Text} van werkgevers", null),
            new("Open vacatures", open.Text, null, "Hierop kun je nu solliciteren", null),
            new("Sollicitaties", apps.Text, null, $"Na 14 dagen geen reactie: {Pct(noreply, apps)}", null),
            new("Vervulde vacatures", filled.Text, null, "Vacatures waarvoor iemand is gevonden", null),
        };

        var kinds = MunicipalityCatalog.VacancyKinds
            .Where(k => _query.VacancyKind is not { Length: > 0 } q || q == k.Key)
            .Select(k =>
            {
                var t = KindTexts[k.Key];
                var kApps = Get($"kind.{k.Key}.apps");
                var wish = k.Key == MunicipalityCatalog.KindInclusief
                    ? t.Wish
                    : Get("side." + k.Key) is var side && side.Shown ? $"{side.Text} {t.Wish}" : side.Text;
                return new ProvinceKindRowDto(
                    t.Label,
                    t.Color,
                    Get($"kind.{k.Key}.open").Text,
                    kApps.Text,
                    Pct(Get($"kind.{k.Key}.noreply"), kApps),
                    Get($"kind.{k.Key}.filled").Text,
                    wish);
            })
            .ToList();

        var sectorNames = WorkTypeLabels.All
            .Where(s => _whole[$"sector.{s}.all"] > 0)
            .OrderByDescending(s => _whole[$"sector.{s}.all"])
            .ThenBy(s => s, StringComparer.Ordinal)
            .ToList();
        var columns = SectorColumns
            .ToDictionary(c => c, c => List(sectorNames.Select(s => $"sector.{s}.{c}").ToList()));
        var sectors = sectorNames.Select((s, i) =>
        {
            var nr = columns["noreply"][i];
            var ap = columns["apps"][i];
            var pct = nr.State == ProvinceCellState.Secondary || ap.State == ProvinceCellState.Secondary ? ProvinceDisclosure.SecondaryText : Pct(nr, ap);
            return (IReadOnlyList<string>)[s, columns["all"][i].Text, columns["open"][i].Text, ap.Text, pct, columns["filled"][i].Text];
        }).ToList();
        var published = Get("published");

        var openN = open;
        (string Label, string Wish, string Offer)[] hourRows =
        [
            ("Overdag, maandag tot vrijdag", "wish.time.daytime", "offer.daytime"),
            ("Avond, weekend of oproep", "wish.evening", "offer.evening"),
            ("16 tot 32 uur per week", "wish.16-32", "offer.16-32"),
            ("Vast of tijdelijk contract", "wish.time.contract", "offer.contract"),
        ];
        var hours = hourRows.Select(h =>
        {
            var w = Get(h.Wish);
            var o = Get(h.Offer);
            var wp = Pct(w, start);
            var op = Pct(o, openN);
            return new ProvincePairedDto(h.Label, null,
            [
                new ProvinceBarDto("Werkzoekenden", null, wp.EndsWith('%') ? PctOf(w.Value, start.Value) / 100.0 : 0, "teal", wp),
                new ProvinceBarDto("Open vacatures", null, op.EndsWith('%') ? PctOf(o.Value, openN.Value) / 100.0 : 0, "gold", op),
            ]);
        }).ToList();

        var stageFigs = List(["stage.MBO", "stage.VMBO", "stage.HBO"]);
        var stageMax = Math.Max(1, stageFigs.Where(f => f.Shown).Select(f => f.Value).DefaultIfEmpty(1).Max());
        var stages = StageLabels.Select((l, i) => Bar(l, stageFigs[i], stageMax, "teal")).ToList();
        var seniorFigs = List(["senior.light", "senior.heavy"]);
        var seniorMax = Math.Max(1, seniorFigs.Where(f => f.Shown).Select(f => f.Value).DefaultIfEmpty(1).Max());
        var seniors = SeniorLabels.Select((l, i) => Bar(l, seniorFigs[i], seniorMax, "gold")).ToList();

        return new ProvinceVacaturesTabDto(
            kpis,
            kinds,
            ["Totaal", open.Text, apps.Text, Pct(noreply, apps), filled.Text, string.Empty],
            sectors,
            ["Totaal geplaatst", published.Text, open.Text, apps.Text, Pct(noreply, apps), filled.Text],
            published.Text,
            all.Value > published.Value,
            start.Text,
            open.Text,
            hours,
            Get($"kind.{MunicipalityCatalog.KindStage}.open").Text,
            Get("side." + MunicipalityCatalog.KindStage).Text,
            Get($"kind.{MunicipalityCatalog.KindStage}.apps").Text,
            Get($"kind.{MunicipalityCatalog.KindStage}.filled").Text,
            stages,
            Get($"kind.{MunicipalityCatalog.Kind65Plus}.open").Text,
            Get("side." + MunicipalityCatalog.Kind65Plus).Text,
            Get($"kind.{MunicipalityCatalog.Kind65Plus}.apps").Text,
            Get($"kind.{MunicipalityCatalog.Kind65Plus}.filled").Text,
            seniors);
    }
}
