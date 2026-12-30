using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Features;
using Jobsy.Web.Gemeente;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;

namespace Jobsy.Web.Hosting;

/// <summary>SSR GET routes for gemeente portal (no Blazor).</summary>
public static class MunicipalityPortalEndpoints
{
    private static readonly AuthorizeAttribute MunicipalityOnly = new() { Roles = JobsyRoles.Municipality };

    public static IEndpointRouteBuilder MapGemeentePortalEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(FeatureRoutes.MunicipalityPortalPath, DashboardAsync).RequireAuthorization(MunicipalityOnly);
        app.MapGet($"{FeatureRoutes.MunicipalityPortalPath}/scholen", ScholenAsync).RequireAuthorization(MunicipalityOnly);
        app.MapGet($"{FeatureRoutes.MunicipalityPortalPath}/vacatures", VacaturesAsync).RequireAuthorization(MunicipalityOnly);
        return app;
    }

    private static Task<IResult> DashboardAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
    {
        var filters = GemeenteDashboardSsrHtml.ParseFilters(http.Request.Query);
        return MunicipalityPortalRender.HtmlAsync(
            http,
            culture,
            features,
            FeatureRoutes.MunicipalityPortalPath,
            culture["Gemeente.DashboardTitle"],
            async () =>
            {
                try
                {
                    DateOnly? from = DateOnly.TryParse(filters.PeriodFrom, out var pf) ? pf : null;
                    DateOnly? to = DateOnly.TryParse(filters.PeriodTo, out var pt) ? pt : null;
                    var dash = await api.GetMunicipalityDashboardAsync(
                        filters.Audience,
                        string.IsNullOrWhiteSpace(filters.RegioId) ? null : filters.RegioId,
                        string.IsNullOrWhiteSpace(filters.SchoolId) ? null : filters.SchoolId,
                        string.IsNullOrWhiteSpace(filters.Kern) ? null : filters.Kern,
                        string.IsNullOrWhiteSpace(filters.Group) ? null : filters.Group,
                        filters.Period,
                        from,
                        to,
                        ct);
                    if (dash is null)
                    {
                        return MunicipalityPortalRender.ErrorBody(culture["Gemeente.LoadFailed"]);
                    }

                    var tokens = antiforgery.GetAndStoreTokens(http);
                    return GemeenteDashboardSsrHtml.Dashboard(
                        dash,
                        filters,
                        GemeentePortalSsrHelpers.AntiforgeryField(tokens),
                        culture);
                }
                catch
                {
                    return MunicipalityPortalRender.ErrorBody(culture["Gemeente.LoadFailed"]);
                }
            },
            ct);
    }

    private static Task<IResult> ScholenAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
    {
        var path = $"{FeatureRoutes.MunicipalityPortalPath}/scholen";
        var showForm = http.Request.Query.ContainsKey("nieuw");

        return MunicipalityPortalRender.HtmlAsync(
            http,
            culture,
            features,
            path,
            culture["Gemeente.ScholenTitle"],
            async () =>
            {
                MunicipalitySchoolsPageDto? page;
                try
                {
                    page = await api.GetMunicipalitySchoolsAsync(ct);
                }
                catch
                {
                    return MunicipalityPortalRender.ErrorBody(culture["Gemeente.LoadFailed"]);
                }

                if (page is null)
                {
                    return MunicipalityPortalRender.ErrorBody(culture["Gemeente.LoadFailed"]);
                }

                var tokens = antiforgery.GetAndStoreTokens(http);
                return GemeenteScholenSsrHtml.ListPage(
                    page,
                    showForm,
                    GemeentePortalSsrHelpers.AntiforgeryField(tokens),
                    ResolveFormError(http),
                    culture);
            },
            ct);
    }

    private static Task<IResult> VacaturesAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
    {
        var path = $"{FeatureRoutes.MunicipalityPortalPath}/vacatures";
        var showForm = http.Request.Query.ContainsKey("nieuw")
                       || http.Request.Query.ContainsKey("bewerk");
        Guid? editId = Guid.TryParse(http.Request.Query["bewerk"], out var id) ? id : null;

        return MunicipalityPortalRender.HtmlAsync(
            http,
            culture,
            features,
            path,
            culture["Gemeente.VacaturesTitle"],
            async () =>
            {
                MunicipalityVacancyListDto? list;
                try
                {
                    list = await api.GetMunicipalityVacanciesAsync(ct);
                }
                catch
                {
                    return MunicipalityPortalRender.ErrorBody(culture["Gemeente.LoadFailed"]);
                }

                if (list is null)
                {
                    return MunicipalityPortalRender.ErrorBody(culture["Gemeente.LoadFailed"]);
                }

                GemeenteVacaturesSsrHtml.VacancyFormModel? form = null;
                if (showForm)
                {
                    if (editId is Guid eid)
                    {
                        var row = list.Vacancies.FirstOrDefault(v => v.Id == eid);
                        form = new GemeenteVacaturesSsrHtml.VacancyFormModel(
                            eid,
                            row?.Title ?? "",
                            "",
                            KindFromLabel(row?.KindLabel),
                            row?.SectorLabel ?? "",
                            row?.Place ?? "",
                            "",
                            "",
                            SuitableFor65Plus: string.Equals(row?.KindLabel, "Geschikt voor 65+", StringComparison.Ordinal),
                            RecruitsAbroad: false);
                    }
                    else
                    {
                        form = new GemeenteVacaturesSsrHtml.VacancyFormModel(
                            null,
                            "",
                            "",
                            "regulier",
                            "",
                            "",
                            "",
                            "",
                            false,
                            false);
                    }
                }

                var tokens = antiforgery.GetAndStoreTokens(http);
                return GemeenteVacaturesSsrHtml.ListPage(
                    list,
                    showForm,
                    form,
                    GemeentePortalSsrHelpers.AntiforgeryField(tokens),
                    ResolveFormError(http),
                    culture);
            },
            ct);
    }

    private static string KindFromLabel(string? kindLabel) => kindLabel switch
    {
        "Stage" => "stage",
        "Vrijwilligerswerk" => "vrijwilligerswerk",
        _ => "regulier",
    };

    private static string? ResolveFormError(HttpContext http)
    {
        var error = http.Request.Query["error"].ToString();
        return string.IsNullOrWhiteSpace(error) ? null : PortalActionError.From(error);
    }
}
