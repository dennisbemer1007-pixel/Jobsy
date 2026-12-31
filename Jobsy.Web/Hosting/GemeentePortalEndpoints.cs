using Jobsy.Core.Authorization;
using Jobsy.Core.Contracts.Gemeente;
using Jobsy.Core.Features;
using Jobsy.Core.Gemeente;
using Jobsy.Web.Gemeente;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;

namespace Jobsy.Web.Hosting;

/// <summary>SSR routes for the gemeente portal (no Blazor). Every POST checks the antiforgery token.</summary>
public static class GemeentePortalEndpoints
{
    private static readonly AuthorizeAttribute MunicipalityOnly = new() { Roles = JobsyRoles.Municipality };
    private const string LoadFailed = "De gegevens konden niet worden geladen. Probeer het over een paar minuten opnieuw.";
    private const string TryAgain = "Je sessie is verlopen. Probeer het opnieuw.";

    public static IEndpointRouteBuilder MapGemeentePortalEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(GemeenteRoutes.RootHref, RedirectToDashboard).RequireAuthorization(MunicipalityOnly);
        app.MapGet(GemeenteRoutes.DashboardHref, RedirectToDashboard).RequireAuthorization(MunicipalityOnly);
        app.MapGet(GemeenteRoutes.DashboardHref + "/{tab}", DashboardAsync).RequireAuthorization(MunicipalityOnly);
        app.MapGet(GemeenteRoutes.UitlegHref, UitlegAsync).RequireAuthorization(MunicipalityOnly);
        app.MapGet(GemeenteRoutes.ScholenHref, ScholenAsync).RequireAuthorization(MunicipalityOnly);
        app.MapGet(GemeenteRoutes.VacaturesHref, VacaturesAsync).RequireAuthorization(MunicipalityOnly);
        return app;
    }

    public static IEndpointRouteBuilder MapGemeentePortalFormEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost(GemeenteRoutes.ScholenHref + "/toevoegen", AddSchoolAsync).RequireAuthorization(MunicipalityOnly);
        app.MapPost(GemeenteRoutes.ScholenHref + "/{schoolId:guid}/uitnodiging", ResendInviteAsync).RequireAuthorization(MunicipalityOnly);
        app.MapPost(GemeenteRoutes.ScholenHref + "/{schoolId:guid}/directeur", ChangeDirectorAsync).RequireAuthorization(MunicipalityOnly);
        app.MapPost(GemeenteRoutes.ScholenHref + "/{schoolId:guid}/ontkoppelen", UnlinkAsync).RequireAuthorization(MunicipalityOnly);
        app.MapPost(GemeenteRoutes.VacaturesHref, SaveVacancyAsync).RequireAuthorization(MunicipalityOnly);
        app.MapPost(GemeenteRoutes.VacaturesHref + "/{vacancyId:guid}/sluiten", CloseVacancyAsync).RequireAuthorization(MunicipalityOnly);
        app.MapPost(GemeenteRoutes.VacaturesHref + "/{vacancyId:guid}/heropenen", ReopenVacancyAsync).RequireAuthorization(MunicipalityOnly);
        return app;
    }

    // ------------------------------------------------------------------ rendering

    private static async Task<IResult> PageAsync(
        HttpContext http,
        IFeatureFlags features,
        string path,
        string title,
        Func<Task<(string Body, string? Scope)>> build,
        CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        if (!await MunicipalityFeatureGate.IsEnabledAsync(features, ct))
        {
            return Html(GemeenteFrame.RenderDocument(title, string.Empty, path, null, featureDisabled: true));
        }

        string body;
        string? scope;
        try
        {
            (body, scope) = await build();
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ApiErrorException or System.Text.Json.JsonException or TaskCanceledException)
        {
            (body, scope) = (GemeenteFrame.ErrorBody(LoadFailed), null);
        }

        return Html(GemeenteFrame.RenderDocument(title, body, path, scope));
    }

    private static IResult Html(string html) => Results.Content(html, "text/html; charset=utf-8");

    private static IResult RedirectToDashboard(HttpContext http)
        => Results.Redirect(GemeenteRoutes.TabHref(MunicipalityCatalog.TabSamenhang) + http.Request.QueryString.Value);

    private static string Antiforgery(IAntiforgery antiforgery, HttpContext http)
        => GemeenteHtml.AntiforgeryField(antiforgery.GetAndStoreTokens(http));

    private static Task<IResult> DashboardAsync(string tab, HttpContext http, JobsyApiClient api, IFeatureFlags features, CancellationToken ct)
    {
        var normalized = MunicipalityCatalog.NormalizeTab(tab);
        if (!string.Equals(normalized, tab, StringComparison.Ordinal))
        {
            return Task.FromResult(Results.Redirect(GemeenteRoutes.TabHref(normalized) + http.Request.QueryString.Value));
        }

        var query = GemeenteDashboardPage.ParseQuery(normalized, http.Request.Query);
        var title = MunicipalityCatalog.Tabs.First(t => t.Key == normalized).Label + " · Dashboard";
        return PageAsync(http, features, http.Request.Path, title, async () =>
        {
            var dto = await api.GetMunicipalityDashboardAsync(query, ct);
            return dto is null
                ? (GemeenteFrame.ErrorBody(LoadFailed), null)
                : (GemeenteDashboardPage.Render(dto, http.Request.QueryString.Value ?? string.Empty), dto.MunicipalityName);
        }, ct);
    }

    private static Task<IResult> UitlegAsync(HttpContext http, JobsyApiClient api, IFeatureFlags features, CancellationToken ct)
        => PageAsync(http, features, GemeenteRoutes.UitlegHref, "Hoe tellen we dit?", async () =>
        {
            var page = await api.GetMunicipalitySchoolsAsync(ct);
            return (GemeenteUitlegPage.Render(), page?.MunicipalityName);
        }, ct);

    private static Task<IResult> ScholenAsync(HttpContext http, JobsyApiClient api, IFeatureFlags features, IAntiforgery antiforgery, CancellationToken ct)
    {
        Guid? director = Guid.TryParse(http.Request.Query["directeur"], out var d) ? d : null;
        Guid? unlink = Guid.TryParse(http.Request.Query["ontkoppel"], out var u) ? u : null;
        return ScholenPageAsync(http, api, features, antiforgery, GemeenteFlash.Take(http), null, director, unlink, null, ct);
    }

    private static Task<IResult> ScholenPageAsync(
        HttpContext http,
        JobsyApiClient api,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        GemeenteFlash? flash,
        GemeenteScholenPage.AddForm? add,
        Guid? editDirector,
        Guid? confirmUnlink,
        GemeenteScholenPage.DirectorForm? director,
        CancellationToken ct)
        => PageAsync(http, features, GemeenteRoutes.ScholenHref, "Scholen beheren", async () =>
        {
            var page = await api.GetMunicipalitySchoolsAsync(ct);
            return page is null
                ? (GemeenteFrame.ErrorBody(LoadFailed), null)
                : (GemeenteScholenPage.Render(page, Antiforgery(antiforgery, http), flash, add, editDirector, confirmUnlink, director), page.MunicipalityName);
        }, ct);

    private static Task<IResult> VacaturesAsync(HttpContext http, JobsyApiClient api, IFeatureFlags features, IAntiforgery antiforgery, CancellationToken ct)
    {
        Guid? edit = Guid.TryParse(http.Request.Query["bewerk"], out var id) ? id : null;
        return VacaturesPageAsync(http, api, features, antiforgery, GemeenteFlash.Take(http), edit, null, ct);
    }

    private static Task<IResult> VacaturesPageAsync(
        HttpContext http,
        JobsyApiClient api,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        GemeenteFlash? flash,
        Guid? edit,
        GemeenteVacaturesPage.FormState? form,
        CancellationToken ct)
        => PageAsync(http, features, GemeenteRoutes.VacaturesHref, "Vacatures van de gemeente", async () =>
        {
            var page = await api.GetMunicipalityVacanciesAsync(ct);
            if (page is null)
            {
                return (GemeenteFrame.ErrorBody(LoadFailed), null);
            }

            if (form is null && edit is { } editId)
            {
                MunicipalityVacancyFormDto? values;
                try
                {
                    values = await api.GetMunicipalityVacancyAsync(editId, ct);
                }
                catch (HttpRequestException)
                {
                    values = null;
                }

                if (values is not null)
                {
                    form = new GemeenteVacaturesPage.FormState(values, null, new Dictionary<string, string>(), page.Vacancies.FirstOrDefault(v => v.Id == editId)?.StatusKey);
                }
                else
                {
                    flash = new GemeenteFlash(false, "Deze vacature is niet gevonden.");
                }
            }

            return (GemeenteVacaturesPage.Render(page, Antiforgery(antiforgery, http), flash, form), page.MunicipalityName);
        }, ct);

    // ------------------------------------------------------------------ actions

    private static async Task<IResult?> RejectAsync(HttpContext http, IAntiforgery antiforgery, IFeatureFlags features, string back, CancellationToken ct)
    {
        if (!await MunicipalityFeatureGate.IsEnabledAsync(features, ct))
        {
            return Results.Redirect(back);
        }

        if (!await antiforgery.IsRequestValidAsync(http))
        {
            GemeenteFlash.Set(http, false, TryAgain);
            return Results.Redirect(back);
        }

        return null;
    }

    private static async Task<IResult> RunAsync(HttpContext http, CultureState culture, string back, Func<Task<MunicipalityActionResultDto>> action)
    {
        try
        {
            var result = await action();
            GemeenteFlash.Set(http, result.Ok, result.Message);
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ApiErrorException or TaskCanceledException)
        {
            GemeenteFlash.Set(http, false, PortalActionError.From(ex, culture));
        }

        return Results.Redirect(back);
    }

    private static async Task<IResult> AddSchoolAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
    {
        if (await RejectAsync(http, antiforgery, features, GemeenteRoutes.ScholenHref, ct) is { } rejected)
        {
            return rejected;
        }

        culture.InitializeFromRequest(http);
        var form = await http.Request.ReadFormAsync(ct);
        var add = new GemeenteScholenPage.AddForm(
            form["brin"].ToString().Trim().ToUpperInvariant(),
            form["naam"].ToString().Trim(),
            form["regio"].ToString().Trim(),
            form["kern"].ToString().Trim(),
            form["directeur"].ToString().Trim(),
            form["email"].ToString().Trim());

        try
        {
            if (form["actie"].ToString() == "controleer")
            {
                var check = await api.CheckMunicipalityBrinAsync(add.Brin, ct);
                var filled = check is { ExistsInLobsy: true, SchoolName: { Length: > 0 } name } && add.Name.Length == 0 ? add with { Name = name } : add;
                return await ScholenPageAsync(http, api, features, antiforgery, null, filled with { Check = check }, null, null, null, ct);
            }

            var result = await api.AddMunicipalitySchoolAsync(
                new MunicipalitySchoolRequest(add.Brin, add.Name, Guid.TryParse(add.RegionId, out var regionId) ? regionId : null, add.Place, add.DirectorName, add.DirectorEmail),
                ct);
            if (!result.Ok)
            {
                return await ScholenPageAsync(http, api, features, antiforgery, null, add with { Error = result.Message }, null, null, null, ct);
            }

            GemeenteFlash.Set(http, true, result.Message);
            return Results.Redirect(GemeenteRoutes.ScholenHref);
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ApiErrorException or TaskCanceledException)
        {
            return await ScholenPageAsync(http, api, features, antiforgery, null, add with { Error = PortalActionError.From(ex, culture) }, null, null, null, ct);
        }
    }

    private static async Task<IResult> ResendInviteAsync(
        Guid schoolId,
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
        => await RejectAsync(http, antiforgery, features, GemeenteRoutes.ScholenHref, ct)
           ?? await RunAsync(http, culture, GemeenteRoutes.ScholenHref, () => api.ResendMunicipalitySchoolInviteAsync(schoolId, ct));

    private static async Task<IResult> UnlinkAsync(
        Guid schoolId,
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
        => await RejectAsync(http, antiforgery, features, GemeenteRoutes.ScholenHref, ct)
           ?? await RunAsync(http, culture, GemeenteRoutes.ScholenHref, () => api.UnlinkMunicipalitySchoolAsync(schoolId, ct));

    private static async Task<IResult> ChangeDirectorAsync(
        Guid schoolId,
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
    {
        if (await RejectAsync(http, antiforgery, features, GemeenteRoutes.ScholenHref, ct) is { } rejected)
        {
            return rejected;
        }

        culture.InitializeFromRequest(http);
        var form = await http.Request.ReadFormAsync(ct);
        var director = new GemeenteScholenPage.DirectorForm(schoolId, form["naam"].ToString().Trim(), form["email"].ToString().Trim());
        try
        {
            var result = await api.ChangeMunicipalitySchoolDirectorAsync(schoolId, new MunicipalityDirectorRequest(director.Name, director.Email), ct);
            if (!result.Ok)
            {
                return await ScholenPageAsync(http, api, features, antiforgery, null, null, null, null, director with { Error = result.Message }, ct);
            }

            GemeenteFlash.Set(http, true, result.Message);
            return Results.Redirect(GemeenteRoutes.ScholenHref);
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ApiErrorException or TaskCanceledException)
        {
            return await ScholenPageAsync(http, api, features, antiforgery, null, null, null, null, director with { Error = PortalActionError.From(ex, culture) }, ct);
        }
    }

    private static async Task<IResult> SaveVacancyAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
    {
        if (await RejectAsync(http, antiforgery, features, GemeenteRoutes.VacaturesHref, ct) is { } rejected)
        {
            return rejected;
        }

        culture.InitializeFromRequest(http);
        var form = await http.Request.ReadFormAsync(ct);
        var request = GemeenteVacaturesPage.ReadForm(form);
        string? statusKey = null;
        try
        {
            var result = await api.SaveMunicipalityVacancyAsync(request, ct);
            if (result.Ok)
            {
                GemeenteFlash.Set(http, true, result.Message);
                return Results.Redirect(GemeenteRoutes.VacaturesHref + (result.Id is { } id ? $"#vacature-{id}" : string.Empty));
            }

            if (request.Id is { } existing)
            {
                statusKey = (await api.GetMunicipalityVacanciesAsync(ct))?.Vacancies.FirstOrDefault(v => v.Id == existing)?.StatusKey;
            }

            var state = new GemeenteVacaturesPage.FormState(GemeenteVacaturesPage.ToForm(request), result.Message, result.FieldErrors, statusKey);
            return await VacaturesPageAsync(http, api, features, antiforgery, null, null, state, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ApiErrorException or TaskCanceledException)
        {
            var state = new GemeenteVacaturesPage.FormState(GemeenteVacaturesPage.ToForm(request), PortalActionError.From(ex, culture), new Dictionary<string, string>(), statusKey);
            return await VacaturesPageAsync(http, api, features, antiforgery, null, null, state, ct);
        }
    }

    private static async Task<IResult> CloseVacancyAsync(
        Guid vacancyId,
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
        => await RejectAsync(http, antiforgery, features, GemeenteRoutes.VacaturesHref, ct)
           ?? await RunAsync(http, culture, GemeenteRoutes.VacaturesHref, () => api.CloseMunicipalityVacancyAsync(vacancyId, ct));

    private static async Task<IResult> ReopenVacancyAsync(
        Guid vacancyId,
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IFeatureFlags features,
        IAntiforgery antiforgery,
        CancellationToken ct)
        => await RejectAsync(http, antiforgery, features, GemeenteRoutes.VacaturesHref, ct)
           ?? await RunAsync(http, culture, GemeenteRoutes.VacaturesHref, () => api.ReopenMunicipalityVacancyAsync(vacancyId, ct));
}
