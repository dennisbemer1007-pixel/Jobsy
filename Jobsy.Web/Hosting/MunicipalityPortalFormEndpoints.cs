using Jobsy.Core.Authorization;
using Jobsy.Core.Features;
using Jobsy.Web.Gemeente;
using Jobsy.Web.Localization;
using Jobsy.Web.Scholen;
using Jobsy.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;

namespace Jobsy.Web.Hosting;

/// <summary>SSR POST routes for gemeente portal (no Blazor).</summary>
public static class MunicipalityPortalFormEndpoints
{
    private static readonly AuthorizeAttribute MunicipalityOnly = new() { Roles = JobsyRoles.Municipality };

    public static IEndpointRouteBuilder MapGemeentePortalFormEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost($"{FeatureRoutes.MunicipalityPortalPath}/filters", FiltersAsync).RequireAuthorization(MunicipalityOnly);
        app.MapPost($"{FeatureRoutes.MunicipalityPortalPath}/vacatures", SaveVacancyAsync).RequireAuthorization(MunicipalityOnly);
        app.MapPost($"{FeatureRoutes.MunicipalityPortalPath}/scholen", CreateSchoolAsync).RequireAuthorization(MunicipalityOnly);
        return app;
    }

    private static async Task<IResult> CreateSchoolAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IAntiforgery antiforgery,
        CancellationToken ct)
    {
        var returnPath = $"{FeatureRoutes.MunicipalityPortalPath}/scholen";
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            return Results.Redirect(returnPath + "?error=" + Uri.EscapeDataString(culture["Common.Error.TryAgain"]));
        }

        var form = await http.Request.ReadFormAsync(ct);
        var request = new Jobsy.Core.Contracts.Gemeente.MunicipalityCreateSchoolRequest(
            form["name"].ToString(),
            form["city"].ToString(),
            form["schoolKind"].ToString(),
            string.IsNullOrWhiteSpace(form["brinCode"]) ? null : form["brinCode"].ToString(),
            form["directorName"].ToString(),
            form["directorEmail"].ToString());

        try
        {
            var id = await api.CreateMunicipalitySchoolAsync(request, ct);
            if (id is null)
            {
                return Results.Redirect(returnPath + "?nieuw=1&error=" + Uri.EscapeDataString(PortalActionError.Fallback));
            }

            return Results.Redirect(returnPath);
        }
        catch (Exception ex)
        {
            return Results.Redirect(returnPath + "?nieuw=1&error=" + Uri.EscapeDataString(PortalActionError.From(ex, culture)));
        }
    }

    private static async Task<IResult> FiltersAsync(
        HttpContext http,
        CultureState culture,
        IAntiforgery antiforgery,
        CancellationToken ct)
    {
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            return Results.Redirect($"{FeatureRoutes.MunicipalityPortalPath}?error={Uri.EscapeDataString(culture["Common.Error.TryAgain"])}");
        }

        var form = await http.Request.ReadFormAsync(ct);
        var audience = form["audience"].ToString();
        if (string.IsNullOrWhiteSpace(audience))
        {
            audience = "samen";
        }

        var query = new List<string> { $"audience={Uri.EscapeDataString(audience)}" };
        AppendQuery(query, "regioId", form["regioId"].ToString());
        AppendQuery(query, "schoolId", form["schoolId"].ToString());
        AppendQuery(query, "kern", form["kern"].ToString());
        AppendQuery(query, "group", form["group"].ToString());
        AppendQuery(query, "period", form["period"].ToString());
        AppendQuery(query, "periodFrom", form["periodFrom"].ToString());
        AppendQuery(query, "periodTo", form["periodTo"].ToString());

        var target = FeatureRoutes.MunicipalityPortalPath + "?" + string.Join('&', query);
        return Results.Redirect(target);
    }

    private static async Task<IResult> SaveVacancyAsync(
        HttpContext http,
        JobsyApiClient api,
        CultureState culture,
        IAntiforgery antiforgery,
        CancellationToken ct)
    {
        var returnPath = $"{FeatureRoutes.MunicipalityPortalPath}/vacatures";
        if (!await antiforgery.IsRequestValidAsync(http))
        {
            return Results.Redirect(returnPath + "?error=" + Uri.EscapeDataString(culture["Common.Error.TryAgain"]));
        }

        var form = await http.Request.ReadFormAsync(ct);
        if (!GemeenteVacaturesSsrHtml.TryParseForm(form, out _, out var request))
        {
            return Results.Redirect(returnPath + "?nieuw=1&error=" + Uri.EscapeDataString("Vul titel, omschrijving en plaats in."));
        }

        try
        {
            var id = await api.SaveMunicipalityVacancyAsync(request, ct);
            if (id is null)
            {
                return Results.Redirect(returnPath + "?error=" + Uri.EscapeDataString(PortalActionError.Fallback));
            }

            return Results.Redirect(returnPath);
        }
        catch (Exception ex)
        {
            var path = request.Id is Guid
                ? $"{returnPath}?bewerk={request.Id:D}"
                : $"{returnPath}?nieuw=1";
            return Results.Redirect(path + "&error=" + Uri.EscapeDataString(PortalActionError.From(ex, culture)));
        }
    }

    private static void AppendQuery(List<string> query, string key, string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            query.Add($"{key}={Uri.EscapeDataString(value)}");
        }
    }
}
