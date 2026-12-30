using System.Net;
using System.Security.Claims;
using System.Text;
using Jobsy.Web.Hosting;
using Jobsy.Web.Localization;
using Jobsy.Web.Navigation;
using Jobsy.Web.Scholen;
using Jobsy.Web.Seo;

namespace Jobsy.Web.Gemeente;

/// <summary>Full HTML documents for gemeente SSR (no Blazor _framework).</summary>
public static class GemeentePortalSsrFrame
{
    public static string RenderDocument(
        string pageTitle,
        string bodyHtml,
        GemeentePortalShell shell,
        CultureState culture,
        ClaimsPrincipal? user = null,
        string? routePath = null)
    {
        var path = PageSeoCatalog.Normalize(routePath ?? shell.CurrentPath);
        var styles = PageAssetCatalog.StylesheetsForGemeenteSsr(path);
        var lang = culture.Language;

        var sb = new StringBuilder();
        sb.Append("<!DOCTYPE html><html lang=\"");
        sb.Append(WebUtility.HtmlEncode(lang));
        sb.Append("\"><head><meta charset=\"utf-8\" /><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
        sb.Append("<title>");
        sb.Append(WebUtility.HtmlEncode(pageTitle));
        sb.Append(" · Lobsy</title>");
        foreach (var href in styles)
        {
            sb.Append("<link rel=\"stylesheet\" href=\"");
            sb.Append(WebUtility.HtmlEncode(href));
            sb.Append("\" />");
        }

        sb.Append("</head><body><div class=\"sch-shell\" lang=\"");
        sb.Append(WebUtility.HtmlEncode(lang));
        sb.Append("\">");

        AppendTopbar(sb, shell, culture);
        sb.Append("<div class=\"sch-body\">");
        AppendSidebar(sb, shell, culture);
        sb.Append("<main class=\"sch-main\">");
        if (shell.FeatureDisabled)
        {
            sb.Append("<p class=\"state-message error\">");
            sb.Append(WebUtility.HtmlEncode(culture["Gemeente.FeatureDisabled"]));
            sb.Append("</p>");
        }
        else
        {
            sb.Append(bodyHtml);
        }

        sb.Append("</main></div>");
        AppendBottomNav(sb, shell, culture);

        sb.Append("<footer class=\"sch-legal\"><a href=\"");
        sb.Append(PublicRoutes.Privacy);
        sb.Append("\">");
        sb.Append(WebUtility.HtmlEncode(culture["Footer.Privacy"]));
        sb.Append("</a><a href=\"");
        sb.Append(PublicRoutes.Method);
        sb.Append("\">");
        sb.Append(WebUtility.HtmlEncode(culture["Footer.Method"]));
        sb.Append("</a><a href=\"");
        sb.Append(PublicRoutes.Accessibility);
        sb.Append("\">");
        sb.Append(WebUtility.HtmlEncode(culture["PublicFooter.Accessibility"]));
        sb.Append("</a></footer>");

        if (!shell.FeatureDisabled && AssistantChatHost.IsAvailableFor(user))
        {
            BusinessCoachSsr.AppendDock(sb, culture, hasBottomNav: true);
        }

        sb.Append("</div>");
        sb.Append("<script src=\"");
        sb.Append(WwwrootAssetCatalog.UrlLeadingSlash("js/jobsy-dom-safe.js"));
        sb.Append("\" defer></script><script src=\"");
        sb.Append(WwwrootAssetCatalog.UrlLeadingSlash("js/scholen-portal-ssr.js"));
        sb.Append("\" defer></script><script src=\"");
        sb.Append(WwwrootAssetCatalog.UrlLeadingSlash("js/lobsy-coach-ssr.js"));
        sb.Append("\" defer></script></body></html>");
        return sb.ToString();
    }

    private static void AppendTopbar(StringBuilder sb, GemeentePortalShell shell, CultureState culture)
    {
        sb.Append("<header class=\"sch-topbar\"><a class=\"sch-topbar__brand\" href=\"");
        sb.Append(WebUtility.HtmlEncode(shell.HomeHref));
        sb.Append("\">");
        sb.Append(WebUtility.HtmlEncode(culture["Gemeente.ProductLabel"]));
        sb.Append("</a><div class=\"sch-topbar__scope\"><div class=\"sch-topbar__scope-text\"><span class=\"sch-topbar__scope-name\">");
        sb.Append(WebUtility.HtmlEncode(shell.ScopeLabel));
        sb.Append("</span><span class=\"sch-topbar__scope-role\">");
        sb.Append(WebUtility.HtmlEncode(shell.RoleLabel));
        sb.Append("</span></div></div><div class=\"sch-topbar__account\"><span class=\"sch-topbar__role\">");
        sb.Append(WebUtility.HtmlEncode(shell.RoleLabel));
        sb.Append("</span><a class=\"sch-topbar__link\" href=\"/account/logout\">");
        sb.Append(WebUtility.HtmlEncode(culture["Auth.Logout"]));
        sb.Append("</a></div></header>");
    }

    private static void AppendSidebar(StringBuilder sb, GemeentePortalShell shell, CultureState culture)
    {
        sb.Append("<aside class=\"sch-sidebar\" aria-label=\"");
        sb.Append(WebUtility.HtmlEncode(culture["Nav.Main"]));
        sb.Append("\">");
        AppendSidebarSection(sb, shell, culture, "Gemeente.Nav.GroupOverview", GemeenteNav.Sidebar[0]);
        AppendSidebarSection(sb, shell, culture, "Gemeente.Nav.GroupSchools", GemeenteNav.Sidebar[1]);
        AppendSidebarSection(sb, shell, culture, "Gemeente.Nav.GroupWork", GemeenteNav.Sidebar[2]);
        sb.Append("<div class=\"sch-sidebar__footer\"><p class=\"sch-sidebar__help\">");
        sb.Append(WebUtility.HtmlEncode(culture["Gemeente.Nav.Help"]));
        sb.Append("</p><p class=\"sch-sidebar__note\">");
        sb.Append(WebUtility.HtmlEncode(culture["Gemeente.Footer.Aggregates"]));
        sb.Append("</p></div></aside>");
    }

    private static void AppendSidebarSection(
        StringBuilder sb,
        GemeentePortalShell shell,
        CultureState culture,
        string groupKey,
        GemeenteNav.NavItem item)
    {
        sb.Append("<p class=\"sch-sidebar__group\">");
        sb.Append(WebUtility.HtmlEncode(culture[groupKey]));
        sb.Append("</p><ul class=\"sch-sidebar__list\"><li>");
        AppendSidebarLink(sb, shell, culture, item);
        sb.Append("</li></ul>");
    }

    private static void AppendSidebarLink(
        StringBuilder sb,
        GemeentePortalShell shell,
        CultureState culture,
        GemeenteNav.NavItem item)
    {
        var active = GemeenteNav.IsActive(shell.CurrentPath, item.Href);
        sb.Append("<a class=\"sch-sidebar__link");
        if (active)
        {
            sb.Append(" is-active");
        }

        sb.Append("\" href=\"");
        sb.Append(WebUtility.HtmlEncode(item.Href));
        sb.Append('"');
        if (active)
        {
            sb.Append(" aria-current=\"page\"");
        }

        sb.Append('>');
        sb.Append(WebUtility.HtmlEncode(culture[item.LabelKey]));
        sb.Append("</a>");
    }

    private static void AppendBottomNav(StringBuilder sb, GemeentePortalShell shell, CultureState culture)
    {
        sb.Append("<nav class=\"sch-bottom-nav\" aria-label=\"");
        sb.Append(WebUtility.HtmlEncode(culture["Nav.Main"]));
        sb.Append("\">");
        foreach (var item in GemeenteNav.BottomNav)
        {
            var active = GemeenteNav.IsActive(shell.CurrentPath, item.Href);
            var label = BottomNavLabel(culture, item.LabelKey);
            sb.Append("<a class=\"sch-bottom-nav__item");
            if (active)
            {
                sb.Append(" is-active");
            }

            sb.Append("\" href=\"");
            sb.Append(WebUtility.HtmlEncode(item.Href));
            sb.Append('"');
            if (active)
            {
                sb.Append(" aria-current=\"page\"");
            }

            sb.Append('>');
            sb.Append(WebUtility.HtmlEncode(label));
            sb.Append("</a>");
        }

        sb.Append("</nav>");
    }

    private static string BottomNavLabel(CultureState culture, string labelKey)
    {
        var shortKey = labelKey + ".Short";
        var shortLabel = culture[shortKey];
        return string.Equals(shortLabel, shortKey, StringComparison.Ordinal) ? culture[labelKey] : shortLabel;
    }
}
