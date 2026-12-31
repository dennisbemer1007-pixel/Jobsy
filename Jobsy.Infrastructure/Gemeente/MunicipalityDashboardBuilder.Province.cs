using Jobsy.Core.Enums;
using Jobsy.Core.Gemeente;
using Jobsy.Core.Rules;

namespace Jobsy.Infrastructure.Gemeente;

/// <summary>
/// Raw totals of one area (one gemeente of a province, or the whole province) for the province views.
/// These counts never leave the server as they are: <see cref="ProvinceDisclosure"/> applies the small-number
/// and differencing rules first.
/// </summary>
internal sealed class ProvinceSlice
{
    public required int LinkedSchools { get; init; }
    public required int SharingSchools { get; init; }
    public required bool PupilsVisible { get; init; }
    public required Dictionary<string, int> Counts { get; init; }
    public required IReadOnlyList<(string Label, int Count)> PupilMonths { get; init; }
    public required IReadOnlyList<int?> ComparePupilMonths { get; init; }

    public int this[string key] => Counts.GetValueOrDefault(key);
}

internal sealed partial class MunicipalityDashboardBuilder
{
    /// <summary>Totals for the province views, reusing the same area filters and definitions as the gemeente dashboard.</summary>
    internal ProvinceSlice ProvinceSlice()
    {
        var c = new Dictionary<string, int>(StringComparer.Ordinal);
        var sharingSchools = _schools.Where(s => s.Shares).ToList();
        var visible = MunicipalityPrivacy.RegionVisible(sharingSchools.Count);
        var pupils = Pupils(sharingSchools, _period, _end);
        c["schools"] = _schools.Count;
        c["sharing"] = sharingSchools.Count;
        c["pupils"] = pupils.Completed;
        c["codes"] = pupils.Codes;
        c["pupils.n"] = pupils.ContentN;
        c["comp.n"] = pupils.CompetencyN;
        c["subject.n"] = pupils.SubjectN;
        foreach (var (key, n) in pupils.Dreams)
        {
            c["dream." + key] = n;
        }

        foreach (var (key, n) in pupils.Riasec)
        {
            c["interest.pupils." + key] = n;
        }

        foreach (var (key, n) in pupils.Subjects)
        {
            c["subject." + key] = n;
        }

        foreach (var (code, _) in MunicipalityCatalog.PupilCompetencies)
        {
            c["comp.strong." + code] = pupils.Strong.GetValueOrDefault(code);
            c["comp.grow." + code] = pupils.Grow.GetValueOrDefault(code);
        }

        SeekerCounts(c);
        VacancyCounts(c);

        var months = _period.Months().Where(m => m.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) < _end).TakeLast(12).ToList();
        var pupilMonths = months
            .Select(m => (MunicipalityPeriod.MonthLabel(m), pupils.PerMonth.GetValueOrDefault(MunicipalityPeriod.MonthKey(m))))
            .ToList();
        var comparePupilMonths = new List<int?>();
        if (_compare is not null)
        {
            var shift = ((_period.StartMonth.Year - _compare.StartMonth.Year) * 12) + _period.StartMonth.Month - _compare.StartMonth.Month;
            var before = Pupils(sharingSchools, _compare, _compare.RangeEndUtc).PerMonth;
            comparePupilMonths.AddRange(months.Select(m => (int?)before.GetValueOrDefault(MunicipalityPeriod.MonthKey(m.AddMonths(-shift)))));
        }

        return new ProvinceSlice
        {
            LinkedSchools = _schools.Count,
            SharingSchools = sharingSchools.Count,
            PupilsVisible = visible,
            Counts = c,
            PupilMonths = pupilMonths,
            ComparePupilMonths = comparePupilMonths,
        };
    }

    private void SeekerCounts(Dictionary<string, int> c)
    {
        var started = _seekers.Where(j => j.StartedAtUtc is { } s && s < _end).ToList();
        var done = started.Where(j => j.CompletedBy(_end)).ToList();
        var tested = done.Where(j => j.TestDoneAtUtc is { } t && t < _end).ToList();
        c["seek"] = started.Count;
        c["start"] = done.Count;
        c["test"] = tested.Count;
        c["nostart"] = started.Count - done.Count;
        c["funnel.applied"] = tested.Count(j => j.FirstAppliedAtUtc is { } a && a < _end);
        c["funnel.invited"] = tested.Count(j => j.InvitedAtUtc is { } i && i < _end);
        c["funnel.hired"] = tested.Count(j => j.HiredAtUtc is { } h && h < _end);

        foreach (var band in ProvinceCatalog.AgeBands)
        {
            c["age." + band.Key] = started.Count(j => j.Age is { } a && a >= band.Min && a < band.MaxExclusive);
        }

        var openById = _vacancies.Where(v => v.OpenAt(_data.NowUtc)).ToDictionary(v => v.Id);
        foreach (var seeker in done)
        {
            var good = seeker.RecentMatches.Where(m => IsGood(m.ColorBand) && openById.ContainsKey(m.Id)).ToList();
            var wanted = (seeker.Prefs?.Roles ?? [])
                .Select(r => WorkTypeLabels.All.FirstOrDefault(a => string.Equals(a, r?.Trim(), StringComparison.OrdinalIgnoreCase)))
                .Where(r => r is not null)
                .ToHashSet(StringComparer.Ordinal);
            foreach (var sector in good.SelectMany(m => openById[m.Id].Sectors).Distinct())
            {
                Add(c, "talent.fit." + sector);
                if (!wanted.Contains(sector))
                {
                    Add(c, "talent.ns." + sector);
                }
            }

            foreach (var barrier in good.SelectMany(m => MunicipalityCatalog.BarriersOf(m.GapCodes, seeker.HasCar)).Distinct())
            {
                Add(c, "barrier." + barrier);
            }

            foreach (var sector in WorkTypeLabels.All.Where(wanted.Contains))
            {
                Add(c, "wish.sector." + sector);
            }

            var mid = Mid(seeker);
            Add(c, "wish.hours." + (mid switch { null => "unknown", < 16 => "lt16", < 24 => "16-24", < 32 => "24-32", _ => "32plus" }));
            if (WantsDaytime(seeker))
            {
                Add(c, "wish.time.daytime");
            }

            if (seeker.HasContract("vast") || seeker.HasContract("tijdelijk"))
            {
                Add(c, "wish.time.contract");
            }

            if (seeker.HasContract("uitzend"))
            {
                Add(c, "wish.time.uitzend");
            }

            if (seeker.HasContract("oproep") || seeker.HasStatus(WorkStatusCatalog.Flex))
            {
                Add(c, "wish.time.flex");
            }

            if (WantsEveningOrOnCall(seeker))
            {
                Add(c, "wish.evening");
            }

            if (mid is >= 16 and <= 32)
            {
                Add(c, "wish.16-32");
            }
        }

        foreach (var seeker in tested)
        {
            foreach (var code in seeker.Interests)
            {
                Add(c, "interest.seekers." + code);
            }

            foreach (var (key, _, _) in MunicipalityCatalog.JobSeekerCompetencies)
            {
                if (seeker.Competencies.GetValueOrDefault(key) is >= MunicipalityCatalog.JobSeekerStrongMinPercent)
                {
                    Add(c, "comp.seeker." + key);
                }
            }
        }

        c["side." + MunicipalityCatalog.KindRegulier] = done.Count(j => j.HasContract("vast"));
        c["side." + MunicipalityCatalog.KindUitzend] = done.Count(j => j.HasContract("uitzend"));
        c["side." + MunicipalityCatalog.KindFlex] = done.Count(j => j.HasContract("oproep") || j.HasStatus(WorkStatusCatalog.Flex));
        c["side." + MunicipalityCatalog.Kind65Plus] = done.Count(j => j.Age is >= MunicipalityCatalog.SeniorAge || j.HasStatus(WorkStatusCatalog.GepensioneerdWerkt));
        c["side." + MunicipalityCatalog.KindVrijwillig] = done.Count(j => j.Prefs?.Hobbies?.Any(h => string.Equals(h, "volunteering", StringComparison.OrdinalIgnoreCase)) == true);
        c["side." + MunicipalityCatalog.KindStage] = MboHboPupils() + done.Count(j => j.HasStatus(WorkStatusCatalog.Student) || j.HasStatus(WorkStatusCatalog.Stagiair));

        var radiusKm = TravelReach.MaxCrowFliesKm(TransportMode.Bike, (int)MunicipalityCatalog.BikeMinutes);
        var open = _data.Vacancies.Where(v => v.OpenAt(_data.NowUtc)).ToList();
        var noCar = done.Where(j => !j.HasCar).ToList();
        c["nocar"] = noCar.Count;
        c["bike.permille"] = open.Count == 0
            ? 0
            : (int)Math.Round(noCar.Sum(j => open.Count(v => GeoDistance.HaversineKm(j.Kern.Centre, v.Location) <= radiusKm) * 1000.0 / open.Count));
    }

    private void VacancyCounts(Dictionary<string, int> c)
    {
        var vacancies = FilteredVacancies().ToList();
        var vacancyIds = vacancies.Select(v => v.Id).ToHashSet();
        var created = vacancies.Where(v => v.CreatedAtUtc < _end).ToList();
        var municipal = created.Count(v => _data.MunicipalCompanyIds.Contains(v.CompanyId));
        c["all"] = created.Count;
        c["mun"] = municipal;
        c["emp"] = created.Count - municipal;
        c["open"] = vacancies.Count(v => v.OpenAt(_end));
        var periodApps = _applications.Where(a => vacancyIds.Contains(a.VacancyId) && InPeriod(a.CreatedAtUtc)).ToList();
        c["apps"] = periodApps.Count;
        c["noreply"] = periodApps.Count(NoReply);
        c["filled"] = vacancies.Count(v => FilledAt(v) is { } f && InPeriod(f));
        c["hired"] = _applications.Count(a => vacancyIds.Contains(a.VacancyId) && a.HiredAtUtc is { } h && InPeriod(h));

        foreach (var (key, _, _) in MunicipalityCatalog.VacancyKinds)
        {
            var ofKind = vacancies.Where(v => v.Kinds.Contains(key)).ToList();
            var ids = ofKind.Select(v => v.Id).ToHashSet();
            var apps = periodApps.Where(a => ids.Contains(a.VacancyId)).ToList();
            c["kind." + key + ".open"] = ofKind.Count(v => v.OpenAt(_end));
            c["kind." + key + ".apps"] = apps.Count;
            c["kind." + key + ".noreply"] = apps.Count(NoReply);
            c["kind." + key + ".filled"] = ofKind.Count(v => FilledAt(v) is { } f && InPeriod(f));
        }

        foreach (var sector in WorkTypeLabels.All)
        {
            var inSector = vacancies.Where(v => v.Sectors.Contains(sector) && v.PublishedAtUtc is { } p && p < _end).ToList();
            var ids = inSector.Select(v => v.Id).ToHashSet();
            var apps = periodApps.Where(a => ids.Contains(a.VacancyId)).ToList();
            c["sector." + sector + ".all"] = inSector.Count;
            c["sector." + sector + ".open"] = inSector.Count(v => v.OpenAt(_end));
            c["sector." + sector + ".apps"] = apps.Count;
            c["sector." + sector + ".noreply"] = apps.Count(NoReply);
            c["sector." + sector + ".filled"] = inSector.Count(v => FilledAt(v) is { } f && InPeriod(f));
        }

        c["published"] = vacancies.Count(v => v.PublishedAtUtc is { } p && p < _end);

        var open = vacancies.Where(v => v.OpenAt(_end)).ToList();
        c["offer.daytime"] = open.Count(v => v.DaytimeWeekdaysOnly);
        c["offer.evening"] = open.Count(v => v.EveningWeekendOrOnCall);
        c["offer.16-32"] = open.Count(v => VacancyMid(v) is >= 16 and <= 32);
        c["offer.contract"] = open.Count(v => v.ContractType is { } t
                                              && (t.Equals("Vast", StringComparison.OrdinalIgnoreCase) || t.Equals("Tijdelijk", StringComparison.OrdinalIgnoreCase)));
        foreach (var interest in MunicipalityCatalog.Interests.Where(i => i.Sectors.Count > 0))
        {
            c["interest.open." + interest.Code] = open.Count(v => v.Sectors.Any(s => interest.Sectors.Contains(s)));
        }

        var openStages = open.Where(v => v.Kinds.Contains(MunicipalityCatalog.KindStage)).ToList();
        c["stage.MBO"] = openStages.Count(v => string.Equals(v.EducationLevel, "MBO", StringComparison.OrdinalIgnoreCase));
        c["stage.VMBO"] = openStages.Count(v => string.Equals(v.EducationLevel, "VMBO", StringComparison.OrdinalIgnoreCase));
        c["stage.HBO"] = openStages.Count(v => v.EducationLevel is { } e
                                               && (e.Equals("HBO", StringComparison.OrdinalIgnoreCase) || e.Equals("WO", StringComparison.OrdinalIgnoreCase)));
        var openSeniors = open.Where(v => v.Kinds.Contains(MunicipalityCatalog.Kind65Plus)).ToList();
        c["senior.light"] = openSeniors.Count(v => string.Equals(v.PhysicalLoad, "Licht", StringComparison.OrdinalIgnoreCase));
        c["senior.heavy"] = openSeniors.Count(v => !string.Equals(v.PhysicalLoad, "Licht", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>An application without any employer reaction within <see cref="MunicipalityCatalog.NoReactionDays"/> days.</summary>
    private bool NoReply(AreaApplication a)
    {
        var due = a.CreatedAtUtc.AddDays(MunicipalityCatalog.NoReactionDays);
        return due <= _data.NowUtc && (a.FirstReactionAtUtc is null || a.FirstReactionAtUtc > due);
    }

    private static void Add(Dictionary<string, int> c, string key) => c[key] = c.GetValueOrDefault(key) + 1;
}
