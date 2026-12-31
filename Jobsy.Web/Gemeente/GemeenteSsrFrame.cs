using System.Text;
using Jobsy.Web.Hosting;
using Jobsy.Web.Navigation;
using static Jobsy.Web.Gemeente.GemeenteHtml;

namespace Jobsy.Web.Gemeente;

/// <summary>What differs between the gemeente and the province portal shell.</summary>
public sealed record PortalChrome(
    string Brand,
    string RolePill,
    string HomeHref,
    string UitlegHref,
    IReadOnlyList<GemeenteRoutes.NavItem> Items,
    Func<string, GemeenteRoutes.NavItem, bool> IsActive,
    bool HelpLinkInSidebar,
    bool BottomNavIcons,
    IReadOnlyList<string> SidebarNotes,
    IReadOnlyList<string> Stylesheets,
    string FeatureOffText,
    Func<string, string?, string> DocumentTitle)
{
    public static readonly PortalChrome Gemeente = new(
        "Lobsy voor gemeenten",
        "Gemeente",
        GemeenteRoutes.TabHref(Jobsy.Core.Gemeente.MunicipalityCatalog.TabSamenhang),
        GemeenteRoutes.UitlegHref,
        GemeenteRoutes.Items,
        GemeenteRoutes.IsActive,
        HelpLinkInSidebar: true,
        BottomNavIcons: true,
        ["Je ziet nooit namen of losse antwoorden. Alleen totalen vanaf 5 personen."],
        PageAssetCatalog.StylesheetsForGemeenteSsr(),
        GemeenteFrame.FeatureOffText,
        (title, _) => $"{title} · Lobsy voor gemeenten");

    public static readonly PortalChrome Provincie = new(
        "Lobsy voor provincies",
        "Provincie",
        ProvincieRoutes.TabHref(Jobsy.Core.Gemeente.MunicipalityCatalog.TabSamenhang),
        ProvincieRoutes.UitlegHref,
        ProvincieRoutes.Items,
        ProvincieRoutes.IsActive,
        HelpLinkInSidebar: false,
        BottomNavIcons: false,
        ["Je ziet nooit namen of losse antwoorden. Alleen totalen vanaf 5 personen.", "De provincie kan alleen meekijken."],
        PageAssetCatalog.StylesheetsForProvincieSsr(),
        "Lobsy voor provincies staat nog niet aan.",
        (title, scope) => $"{title} · {scope ?? "Provincie"} · Lobsy");
}

/// <summary>Full HTML document for the gemeente and province portals (SSR, no Blazor).</summary>
public static class GemeenteFrame
{
    public const string FeatureOffText = "Lobsy voor gemeenten staat nog niet aan.";

    public static string RenderDocument(string pageTitle, string bodyHtml, string currentPath, string? scopeName, bool featureDisabled = false, PortalChrome? chrome = null)
    {
        var c = chrome ?? PortalChrome.Gemeente;
        var sb = new StringBuilder(bodyHtml.Length + 6000);
        sb.Append("<!DOCTYPE html><html lang=\"nl\"><head><meta charset=\"utf-8\" /><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
        sb.Append("<meta name=\"robots\" content=\"noindex\" /><title>").Append(E(c.DocumentTitle(pageTitle, scopeName))).Append("</title>");
        foreach (var href in c.Stylesheets)
        {
            sb.Append("<link rel=\"stylesheet\" href=\"").Append(E(href)).Append("\" />");
        }

        sb.Append("<script src=\"").Append(E(PageAssetCatalog.GemeentePortalScript)).Append("\"></script>");
        sb.Append("</head><body><div class=\"sch-shell\" lang=\"nl\">");

        sb.Append("<header class=\"sch-topbar\"><div class=\"sch-topbar__left\"><a class=\"sch-topbar__brand\" href=\"")
            .Append(E(c.HomeHref))
            .Append("\"><span class=\"sch-topbar__brand-dot\"></span>").Append(E(c.Brand)).Append("</a>");
        if (!string.IsNullOrWhiteSpace(scopeName))
        {
            sb.Append("<span class=\"sch-topbar__divider\"></span><div class=\"sch-topbar__scope\"><span class=\"sch-topbar__scope-name\">")
                .Append(E(scopeName)).Append("</span><span class=\"sch-topbar__role-pill\">").Append(E(c.RolePill)).Append("</span></div>");
        }

        sb.Append("</div><div class=\"sch-topbar__account\"><a class=\"sch-topbar__link\" href=\"/account/logout\">Uitloggen</a></div></header>");

        sb.Append("<div class=\"sch-body\"><aside class=\"sch-sidebar\" aria-label=\"Hoofdmenu\"><ul class=\"sch-sidebar__list\">");
        foreach (var item in c.Items)
        {
            var active = c.IsActive(currentPath, item);
            sb.Append("<li><a class=\"sch-sidebar__link").Append(active ? " is-active" : string.Empty).Append("\" href=\"").Append(E(item.Href)).Append('"')
                .Append(active ? " aria-current=\"page\"" : string.Empty).Append('>').Append(Icon(item.Icon, 18)).Append(E(item.Label)).Append("</a></li>");
        }

        sb.Append("</ul><div class=\"sch-sidebar__footer\">");
        if (c.HelpLinkInSidebar)
        {
            sb.Append("<a class=\"sch-sidebar__help-link\" href=\"").Append(E(c.UitlegHref)).Append("\">Hoe tellen we dit? →</a>");
        }

        foreach (var note in c.SidebarNotes)
        {
            sb.Append("<p class=\"sch-sidebar__note\">").Append(E(note)).Append("</p>");
        }

        sb.Append("</div></aside>");

        sb.Append("<main class=\"sch-main\" id=\"main\">");
        if (featureDisabled)
        {
            sb.Append("<div class=\"v2-error-box\" role=\"status\">").Append(E(c.FeatureOffText)).Append("</div>");
        }
        else
        {
            sb.Append(bodyHtml);
        }

        sb.Append("</main></div><nav class=\"sch-bottom-nav\" aria-label=\"Hoofdmenu\">");
        foreach (var item in c.Items)
        {
            var active = c.IsActive(currentPath, item);
            sb.Append("<a class=\"sch-bottom-nav__item").Append(active ? " is-active" : string.Empty).Append("\" href=\"").Append(E(item.Href)).Append('"')
                .Append(active ? " aria-current=\"page\"" : string.Empty).Append('>');
            if (c.BottomNavIcons)
            {
                sb.Append(Icon(item.Icon, 18)).Append("<span>").Append(E(item.ShortLabel)).Append("</span>");
            }
            else
            {
                sb.Append(E(item.ShortLabel));
            }

            sb.Append("</a>");
        }

        sb.Append("</nav><footer class=\"sch-legal\"><a href=\"").Append(PublicRoutes.Privacy).Append("\">Privacyverklaring</a><a href=\"")
            .Append(PublicRoutes.Accessibility).Append("\">Toegankelijkheid (WCAG 2.1 AA)</a><a href=\"").Append(E(c.UitlegHref))
            .Append("\">Hoe tellen we dit?</a></footer></div></body></html>");
        return sb.ToString();
    }

    public static string ErrorBody(string message)
        => $"""<div class="v2-error-box" role="alert">{E(message)}</div>""";
}
