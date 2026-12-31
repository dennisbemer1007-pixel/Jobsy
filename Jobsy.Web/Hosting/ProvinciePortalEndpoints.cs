using System.Net;
using Jobsy.Core.Authorization;
using Jobsy.Core.Features;
using Jobsy.Core.Gemeente;
using Jobsy.Web.Gemeente;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Authorization;

namespace Jobsy.Web.Hosting;

/// <summary>SSR routes for the province portal ("Lobsy voor provincies"). Read-only: there are no POST routes.</summary>
public static class ProvinciePortalEndpoints
{
    private static readonly AuthorizeAttribute ProvinceOnly = new() { Roles = JobsyRoles.Province };
    private const string LoadFailed = "De gegevens konden niet worden geladen. Probeer het over een paar minuten opnieuw.";

    public static IEndpointRouteBuilder MapProvinciePortalEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(ProvincieRoutes.RootHref, RedirectToDashboard).RequireAuthorization(ProvinceOnly);
        app.MapGet(ProvincieRoutes.DashboardHref, RedirectToDashboard).RequireAuthorization(ProvinceOnly);
        app.MapGet(ProvincieRoutes.DashboardHref + "/{tab}", DashboardAsync).RequireAuthorization(ProvinceOnly);
        app.MapGet(ProvincieRoutes.GemeentenHref, GemeentenAsync).RequireAuthorization(ProvinceOnly);
        app.MapGet(ProvincieRoutes.GemeentenHref + "/{municipalityId:guid}/dashboard", (Guid municipalityId, HttpContext http, JobsyApiClient api, IFeatureFlags features, CancellationToken ct)
            => MeekijkenAsync(municipalityId, MunicipalityCatalog.TabSamenhang, http, api, features, ct)).RequireAuthorization(ProvinceOnly);
        app.MapGet(ProvincieRoutes.GemeentenHref + "/{municipalityId:guid}/dashboard/{tab}", MeekijkenAsync).RequireAuthorization(ProvinceOnly);
        app.MapGet(ProvincieRoutes.UitlegHref, UitlegAsync).RequireAuthorization(ProvinceOnly);
        return app;
    }

    private sealed record Page(string Body, string? Scope, IResult? Instead = null);

    private static async Task<IResult> PageAsync(HttpContext http, IFeatureFlags features, string title, Func<Task<Page>> build, CancellationToken ct)
    {
        http.Response.Headers.CacheControl = "no-store";
        var path = http.Request.Path.Value ?? ProvincieRoutes.RootHref;
        if (!await MunicipalityFeatureGate.IsEnabledAsync(features, ct))
        {
            return Html(GemeenteFrame.RenderDocument(title, string.Empty, path, null, featureDisabled: true, PortalChrome.Provincie));
        }

        Page page;
        try
        {
            page = await build();
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return Results.NotFound();
        }
        catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ApiErrorException or System.Text.Json.JsonException or TaskCanceledException)
        {
            page = new Page(GemeenteFrame.ErrorBody(LoadFailed), null);
        }

        return page.Instead ?? Html(GemeenteFrame.RenderDocument(title, page.Body, path, page.Scope, chrome: PortalChrome.Provincie));
    }

    private static IResult Html(string html) => Results.Content(html, "text/html; charset=utf-8");

    private static IResult RedirectToDashboard(HttpContext http)
        => Results.Redirect(ProvincieRoutes.TabHref(MunicipalityCatalog.TabSamenhang) + http.Request.QueryString.Value);

    /// <summary>The "Gemeente" filter moves between the province dashboard and looking at one gemeente.</summary>
    private static string? GemeenteSwitch(HttpContext http, Guid? current, string tab)
    {
        if (!http.Request.Query.ContainsKey("gemeente"))
        {
            return null;
        }

        Guid? wanted = Guid.TryParse(http.Request.Query["gemeente"], out var g) ? g : null;
        var rest = string.Join('&', http.Request.Query
            .Where(q => q.Key != "gemeente" && !(q.Key == "vergelijk" && q.Value == ProvinceCatalog.CompareProvince && wanted is null))
            .SelectMany(q => q.Value.Select(v => $"{Uri.EscapeDataString(q.Key)}={Uri.EscapeDataString(v ?? string.Empty)}")));
        var query = rest.Length == 0 ? string.Empty : "?" + rest;
        if (wanted == current)
        {
            return (current is { } c ? ProvincieRoutes.GemeenteHref(c, tab) : ProvincieRoutes.TabHref(tab)) + query;
        }

        return wanted is { } id
            ? ProvincieRoutes.GemeenteHref(id, tab == ProvinceCatalog.TabGemeenten ? null : tab) + query
            : ProvincieRoutes.TabHref(tab) + query;
    }

    private static Task<IResult> DashboardAsync(string tab, HttpContext http, JobsyApiClient api, IFeatureFlags features, CancellationToken ct)
    {
        var normalized = ProvinceCatalog.NormalizeTab(tab);
        if (!string.Equals(normalized, tab, StringComparison.Ordinal))
        {
            return Task.FromResult(Results.Redirect(ProvincieRoutes.TabHref(normalized) + http.Request.QueryString.Value));
        }

        if (GemeenteSwitch(http, null, normalized) is { } target)
        {
            return Task.FromResult(Results.Redirect(target));
        }

        var query = ProvincieDashboardPage.ParseQuery(normalized, http.Request.Query, scoped: false);
        var title = ProvinceCatalog.Tabs.First(t => t.Key == normalized).Label + " · Dashboard";
        return PageAsync(http, features, title, async () =>
        {
            var dto = await api.GetProvinceDashboardAsync(null, query, ct);
            return dto is null
                ? new Page(GemeenteFrame.ErrorBody(LoadFailed), null)
                : new Page(ProvincieDashboardPage.Render(dto, http.Request.QueryString.Value ?? string.Empty), dto.ProvinceName);
        }, ct);
    }

    private static Task<IResult> MeekijkenAsync(Guid municipalityId, string tab, HttpContext http, JobsyApiClient api, IFeatureFlags features, CancellationToken ct)
    {
        if (string.Equals(tab, ProvinceCatalog.TabGemeenten, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(Results.Redirect(ProvincieRoutes.TabHref(ProvinceCatalog.TabGemeenten)));
        }

        var normalized = ProvinceCatalog.NormalizeTab(tab, allowGemeenten: false);
        if (!string.Equals(normalized, tab, StringComparison.Ordinal) && http.Request.Path.Value?.EndsWith("/dashboard", StringComparison.Ordinal) != true)
        {
            return Task.FromResult(Results.Redirect(ProvincieRoutes.GemeenteHref(municipalityId, normalized) + http.Request.QueryString.Value));
        }

        if (GemeenteSwitch(http, municipalityId, normalized) is { } target)
        {
            return Task.FromResult(Results.Redirect(target));
        }

        var query = ProvincieDashboardPage.ParseQuery(normalized, http.Request.Query, scoped: true);
        return PageAsync(http, features, "Meekijken · Dashboard", async () =>
        {
            var dto = await api.GetProvinceDashboardAsync(municipalityId, query, ct);
            return dto is null
                ? new Page(GemeenteFrame.ErrorBody(LoadFailed), null)
                : new Page(ProvincieDashboardPage.Render(dto, http.Request.QueryString.Value ?? string.Empty), dto.ProvinceName);
        }, ct);
    }

    private static Task<IResult> GemeentenAsync(HttpContext http, JobsyApiClient api, IFeatureFlags features, CancellationToken ct)
    {
        var show = ProvincieGemeentenPage.NormalizeShow(http.Request.Query["toon"].ToString());
        return PageAsync(http, features, "Gemeenten", async () =>
        {
            var page = await api.GetProvinceGemeentenAsync(ct);
            return page is null
                ? new Page(GemeenteFrame.ErrorBody(LoadFailed), null)
                : new Page(ProvincieGemeentenPage.Render(page, show), page.ProvinceName);
        }, ct);
    }

    private static Task<IResult> UitlegAsync(HttpContext http, JobsyApiClient api, IFeatureFlags features, CancellationToken ct)
        => PageAsync(http, features, "Hoe tellen we dit?", async () =>
        {
            var page = await api.GetProvinceGemeentenAsync(ct);
            return page is null
                ? new Page(GemeenteFrame.ErrorBody(LoadFailed), null)
                : new Page(ProvincieUitlegPage.Render(page.IsDemo, page.Connected), page.ProvinceName);
        }, ct);
}
